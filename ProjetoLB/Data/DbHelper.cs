using System.Configuration;
using MySqlConnector;

namespace ProjetoLB.Data;

public static class DbHelper
{
    public static string ConnectionString =>
        ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString
        ?? "Server=localhost;Database=projetolb;User Id=root;Password=;CharSet=utf8mb4;";

    public static MySqlConnection CreateConnection()
    {
        return new MySqlConnection(ConnectionString);
    }
}
