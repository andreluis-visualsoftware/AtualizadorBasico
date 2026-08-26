using System;
using System.Collections.Generic;
using System.IO;

namespace AtualizadorBasico.Services;

public class IniConfigReader
{
    public ServidorConfig LerConfiguracao(string caminhoIni)
    {
        if (!File.Exists(caminhoIni))
            throw new FileNotFoundException($"Arquivo CONFIG.INI não encontrado: {caminhoIni}");

        var secaoAtual = "";
        var chaves = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var linha in File.ReadLines(caminhoIni))
        {
            var linhaLimpa = linha.Trim();
            if (string.IsNullOrEmpty(linhaLimpa) || linhaLimpa.StartsWith(';'))
                continue;

            if (linhaLimpa.StartsWith('[') && linhaLimpa.EndsWith(']'))
            {
                secaoAtual = linhaLimpa.Substring(1, linhaLimpa.Length - 2);
                continue;
            }

            if (secaoAtual.Equals("Servidor", StringComparison.OrdinalIgnoreCase))
            {
                var idx = linhaLimpa.IndexOf('=');
                if (idx > 0)
                {
                    var chave = linhaLimpa.Substring(0, idx).Trim();
                    var valor = linhaLimpa.Substring(idx + 1).Trim();
                    chaves[chave] = valor;
                }
            }
        }

        var host = chaves.TryGetValue("IPServidor", out var h) ? h : throw new InvalidOperationException("IPServidor não encontrado no CONFIG.INI");
        var portaStr = chaves.TryGetValue("PortaServidor", out var p) ? p : "3306";
        var usuario = chaves.TryGetValue("UsuarioServidor", out var u) ? u : throw new InvalidOperationException("UsuarioServidor não encontrado no CONFIG.INI");
        var database = chaves.TryGetValue("Database", out var d) && !string.IsNullOrEmpty(d) ? d : "vsbd";

        if (!int.TryParse(portaStr, out var porta))
            porta = 3306;

        return new ServidorConfig
        {
            Host = host,
            Porta = porta,
            Usuario = usuario,
            Database = database
        };
    }
}
