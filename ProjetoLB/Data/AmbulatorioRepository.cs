using MySqlConnector;
using ProjetoLB.Models;

namespace ProjetoLB.Data;

public static class AmbulatorioRepository
{
    public static List<Ambulatorio> Listar()
    {
        var lista = new List<Ambulatorio>();
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var cmd = new MySqlCommand("SELECT numero, capacidade, andar FROM ambulatorio ORDER BY numero", conn);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
            lista.Add(new Ambulatorio { Numero = dr.GetInt32(0), Capacidade = dr.GetInt32(1), Andar = dr.GetInt32(2) });
        return lista;
    }

    public static Ambulatorio? ObterPorNumero(int numero)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var cmd = new MySqlCommand("SELECT numero, capacidade, andar FROM ambulatorio WHERE numero = @n", conn);
        cmd.Parameters.AddWithValue("@n", numero);
        using var dr = cmd.ExecuteReader();
        return dr.Read() ? new Ambulatorio { Numero = dr.GetInt32(0), Capacidade = dr.GetInt32(1), Andar = dr.GetInt32(2) } : null;
    }

    public static void Inserir(Ambulatorio a)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            using var cmd = new MySqlCommand("INSERT INTO ambulatorio (numero, capacidade, andar) VALUES (@n, @cap, @andar)", conn, trans);
            cmd.Parameters.AddWithValue("@n", a.Numero);
            cmd.Parameters.AddWithValue("@cap", a.Capacidade);
            cmd.Parameters.AddWithValue("@andar", a.Andar);
            cmd.ExecuteNonQuery();
            trans.Commit();
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    public static void Atualizar(Ambulatorio a)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            using var cmd = new MySqlCommand("UPDATE ambulatorio SET capacidade = @cap, andar = @andar WHERE numero = @n", conn, trans);
            cmd.Parameters.AddWithValue("@cap", a.Capacidade);
            cmd.Parameters.AddWithValue("@andar", a.Andar);
            cmd.Parameters.AddWithValue("@n", a.Numero);
            cmd.ExecuteNonQuery();
            trans.Commit();
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    public static void Excluir(int numero)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            using var cmd = new MySqlCommand("DELETE FROM ambulatorio WHERE numero = @n", conn, trans);
            cmd.Parameters.AddWithValue("@n", numero);
            cmd.ExecuteNonQuery();
            trans.Commit();
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }
}
