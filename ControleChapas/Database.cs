using Microsoft.Data.Sqlite;
using System.IO;

public static class Database
{
    private static string dbPath = "controle_chapas.db";
    private static string connectionString = $"Data Source={dbPath}";

    public static SqliteConnection GetConnection()
    {
        return new SqliteConnection(connectionString);
    }

    public static void Initialize()
    {
        if (!File.Exists(dbPath))
        {
            using var connection = GetConnection();
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @" CREATE TABLE IF NOT EXISTS chapas_registro (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    data_registro TEXT NOT NULL,
                    numero_op TEXT NOT NULL,
                    cliente TEXT NOT NULL,
                    nome_trabalho TEXT NOT NULL,
                    quantidade_chapas INTEGER NOT NULL,
                    operador TEXT NOT NULL,
                    criado_em TEXT NOT NULL
                );
            ";
            command.ExecuteNonQuery();
        }
    }
}
