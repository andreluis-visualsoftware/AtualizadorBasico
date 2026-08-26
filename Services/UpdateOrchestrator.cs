using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MySqlConnector;
using AtualizadorBasico.Models;

namespace AtualizadorBasico.Services;

public class UpdateProgress
{
    public int Atual { get; set; }
    public int Total { get; set; }
    public required FieldResultItem? Item { get; set; }
}

public class UpdateOrchestrator
{
    private readonly IniConfigReader _iniReader = new();
    private readonly DatabaseXmlReader _xmlReader = new();
    private readonly MariaDbSchemaService _dbService = new();

    public async Task ExecutarAsync(string pastaDestino, string senha, IProgress<UpdateProgress> progress)
    {
        var configIniPath = EncontrarArquivo(pastaDestino, "CONFIG.INI");
        var databaseXmlPath = EncontrarArquivo(pastaDestino, "Database.xml");

        if (string.IsNullOrEmpty(configIniPath))
            throw new FileNotFoundException($"Arquivo CONFIG.INI não encontrado em {pastaDestino}");

        if (string.IsNullOrEmpty(databaseXmlPath))
            throw new FileNotFoundException($"Arquivo Database.xml não encontrado em {pastaDestino}");

        var config = _iniReader.LerConfiguracao(configIniPath);
        var connectionString = new MySqlConnectionStringBuilder
        {
            Server = config.Host,
            Port = (uint)config.Porta,
            UserID = config.Usuario,
            Password = senha,
            Database = config.Database
        }.ConnectionString;

        await _dbService.TestConnectionAsync(connectionString);

        var tabelas = _xmlReader.LerTabelas(databaseXmlPath);
        var totalCampos = tabelas.Values.Sum(t => t.Campos.Count);
        var campoAtual = 0;

        using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        foreach (var (nomeTabelaXml, tabelaXml) in tabelas)
        {
            List<CampoDefinicao> camposExistentes;
            try
            {
                camposExistentes = await _dbService.GetExistingColumnsAsync(connection, nomeTabelaXml) ?? new();
            }
            catch (TableNotFoundException)
            {
                foreach (var campo in tabelaXml.Campos)
                {
                    campoAtual++;
                    var item = new FieldResultItem
                    {
                        Tabela = nomeTabelaXml,
                        Campo = campo.Name,
                        Status = ResultStatus.AvisoTabelaAusente,
                        Mensagem = "Tabela não existe no banco de dados"
                    };
                    progress.Report(new UpdateProgress { Atual = campoAtual, Total = totalCampos, Item = item });
                }
                continue;
            }

            var camposExistentesDict = camposExistentes.ToDictionary(c => c.Name, StringComparer.OrdinalIgnoreCase);

            foreach (var campoXml in tabelaXml.Campos)
            {
                campoAtual++;

                if (camposExistentesDict.ContainsKey(campoXml.Name))
                {
                    var item = new FieldResultItem
                    {
                        Tabela = nomeTabelaXml,
                        Campo = campoXml.Name,
                        Status = ResultStatus.Criado,
                        Mensagem = "Campo já existe no banco (não foi criado)"
                    };
                    progress.Report(new UpdateProgress { Atual = campoAtual, Total = totalCampos, Item = null });
                    continue;
                }

                try
                {
                    var sql = _dbService.BuildAddColumnSql(nomeTabelaXml, campoXml);
                    await _dbService.ExecuteAddColumnAsync(connection, sql);

                    var item = new FieldResultItem
                    {
                        Tabela = nomeTabelaXml,
                        Campo = campoXml.Name,
                        Status = ResultStatus.Criado,
                        Mensagem = "Campo criado com sucesso"
                    };
                    progress.Report(new UpdateProgress { Atual = campoAtual, Total = totalCampos, Item = item });
                }
                catch (Exception ex)
                {
                    var item = new FieldResultItem
                    {
                        Tabela = nomeTabelaXml,
                        Campo = campoXml.Name,
                        Status = ResultStatus.Erro,
                        Mensagem = $"Erro ao criar: {ex.Message}"
                    };
                    progress.Report(new UpdateProgress { Atual = campoAtual, Total = totalCampos, Item = item });
                }
            }
        }

        await connection.CloseAsync();
    }

    private static string? EncontrarArquivo(string pasta, string nomeArquivo)
    {
        var arquivos = Directory.GetFiles(pasta, "*.*", SearchOption.TopDirectoryOnly);
        return arquivos.FirstOrDefault(a => Path.GetFileName(a).Equals(nomeArquivo, StringComparison.OrdinalIgnoreCase));
    }
}
