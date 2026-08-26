using MySqlConnector;
using AtualizadorBasico.Models;

namespace AtualizadorBasico.Services;

public class TableNotFoundException : Exception
{
    public TableNotFoundException(string tableName) : base($"Tabela '{tableName}' não existe no banco de dados") { }
}

public class MariaDbSchemaService
{
    public async Task TestConnectionAsync(string connectionString)
    {
        using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        await connection.CloseAsync();
    }

    public async Task<List<CampoDefinicao>?> GetExistingColumnsAsync(MySqlConnection connection, string tabelaNome)
    {
        try
        {
            var campos = new List<CampoDefinicao>();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = $"SHOW FULL COLUMNS FROM `{MySqlHelper.EscapeString(tabelaNome)}`";

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var campo = new CampoDefinicao
                {
                    Name = reader.GetString(0),
                    Type = reader.GetString(1),
                    Nullable = reader.GetString(3).Equals("YES", StringComparison.OrdinalIgnoreCase),
                    Key = reader.GetString(4),
                    Default = reader.IsDBNull(5) ? "" : reader.GetString(5),
                    Extra = reader.GetString(6)
                };
                campos.Add(campo);
            }

            return campos;
        }
        catch (MySqlException ex) when (ex.Message.Contains("doesn't exist", StringComparison.OrdinalIgnoreCase))
        {
            throw new TableNotFoundException(tabelaNome);
        }
    }

    public string BuildAddColumnSql(string tabelaNome, CampoDefinicao campo)
    {
        var sql = $"ALTER TABLE `{MySqlHelper.EscapeString(tabelaNome)}` ADD COLUMN `{MySqlHelper.EscapeString(campo.Name)}` {campo.Type}";

        if (!campo.Nullable)
            sql += " NOT NULL";
        else if (campo.Nullable)
            sql += " NULL";

        if (!string.IsNullOrEmpty(campo.Default))
        {
            if (campo.Default.Equals("CURRENT_TIMESTAMP", StringComparison.OrdinalIgnoreCase) || campo.Default.Contains("()"))
                sql += $" DEFAULT {campo.Default}";
            else
                sql += $" DEFAULT '{MySqlHelper.EscapeString(campo.Default)}'";
        }

        if (!string.IsNullOrEmpty(campo.Extra))
            sql += $" {campo.Extra}";

        return sql;
    }

    public async Task ExecuteAddColumnAsync(MySqlConnection connection, string sql)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = sql;
        await cmd.ExecuteNonQueryAsync();
    }
}
