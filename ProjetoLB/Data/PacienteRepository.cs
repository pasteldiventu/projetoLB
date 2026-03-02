using MySqlConnector;
using ProjetoLB.Models;

namespace ProjetoLB.Data;

public static class PacienteRepository
{
    public static List<Paciente> Listar()
    {
        var lista = new List<Paciente>();
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var cmd = new MySqlCommand("SELECT id, nome FROM paciente ORDER BY nome", conn);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
            lista.Add(new Paciente { Id = dr.GetInt32(0), Nome = dr.GetString(1) });
        return lista;
    }

    public static Paciente? ObterPorId(int id)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var cmd = new MySqlCommand("SELECT id, nome FROM paciente WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var dr = cmd.ExecuteReader();
        return dr.Read() ? new Paciente { Id = dr.GetInt32(0), Nome = dr.GetString(1) } : null;
    }

    public static void Inserir(Paciente p)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            using var cmd = new MySqlCommand("INSERT INTO paciente (nome) VALUES (@nome)", conn, trans);
            cmd.Parameters.AddWithValue("@nome", p.Nome.Trim());
            cmd.ExecuteNonQuery();
            trans.Commit();
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    public static void Atualizar(Paciente p)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            using var cmd = new MySqlCommand("UPDATE paciente SET nome = @nome WHERE id = @id", conn, trans);
            cmd.Parameters.AddWithValue("@nome", p.Nome.Trim());
            cmd.Parameters.AddWithValue("@id", p.Id);
            cmd.ExecuteNonQuery();
            trans.Commit();
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    public static void Excluir(int id)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            using var cmd = new MySqlCommand("DELETE FROM paciente WHERE id = @id", conn, trans);
            cmd.Parameters.AddWithValue("@id", id);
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
