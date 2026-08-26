using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using AtualizadorBasico.Models;

namespace AtualizadorBasico.Services;

public class DatabaseXmlReader
{
    public Dictionary<string, TabelaDefinicao> LerTabelas(string caminhoXml)
    {
        if (!File.Exists(caminhoXml))
            throw new FileNotFoundException($"Arquivo Database.xml não encontrado: {caminhoXml}");

        var doc = XDocument.Load(caminhoXml);
        var root = doc.Root ?? throw new InvalidOperationException("XML vazio ou sem raiz");

        var tabelas = new Dictionary<string, TabelaDefinicao>();
        var tablesElement = root.Element("tables") ?? throw new InvalidOperationException("Elemento <tables> não encontrado no XML");

        foreach (var nomeTabela in new[] { "config", "empresas", "usuarios_auxiliar" })
        {
            var tabelaElement = tablesElement.Element(nomeTabela);
            if (tabelaElement == null)
                continue;

            var campos = new List<CampoDefinicao>();
            foreach (var campoElement in tabelaElement.Elements("campo"))
            {
                var campo = new CampoDefinicao
                {
                    Name = campoElement.Attribute("name")?.Value ?? "",
                    Type = campoElement.Attribute("type")?.Value ?? "",
                    Nullable = (campoElement.Attribute("null")?.Value ?? "NO").Equals("YES", StringComparison.OrdinalIgnoreCase),
                    Key = campoElement.Attribute("key")?.Value ?? "",
                    Default = campoElement.Attribute("default")?.Value ?? "",
                    Extra = campoElement.Attribute("extra")?.Value ?? ""
                };
                campos.Add(campo);
            }

            tabelas[nomeTabela] = new TabelaDefinicao { Nome = nomeTabela, Campos = campos };
        }

        return tabelas;
    }
}
