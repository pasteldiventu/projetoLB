using MySqlConnector;
using ProjetoLB.Models;

namespace ProjetoLB.Data;

public static class MedicoRepository
{
    public static List<Medico> Listar()
    {
        var lista = new List<Medico>();
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var cmd = new MySqlCommand("SELECT id, nome, idade FROM medico ORDER BY nome", conn);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            lista.Add(new Medico
            {
                Id = dr.GetInt32(0),
                Nome = dr.GetString(1),
                Idade = dr.GetInt32(2)
            });
        }
        return lista;
    }

    public static Medico? ObterPorId(int id)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var cmd = new MySqlCommand("SELECT id, nome, idade FROM medico WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var dr = cmd.ExecuteReader();
        return dr.Read() ? new Medico { Id = dr.GetInt32(0), Nome = dr.GetString(1), Idade = dr.GetInt32(2) } : null;
    }

    public static void Inserir(Medico m)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            using var cmd = new MySqlCommand("INSERT INTO medico (nome, idade) VALUES (@nome, @idade)", conn, trans);
            cmd.Parameters.AddWithValue("@nome", m.Nome.Trim());
            cmd.Parameters.AddWithValue("@idade", m.Idade);
            cmd.ExecuteNonQuery();
            trans.Commit();
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    public static void Atualizar(Medico m)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            using var cmd = new MySqlCommand("UPDATE medico SET nome = @nome, idade = @idade WHERE id = @id", conn, trans);
            cmd.Parameters.AddWithValue("@nome", m.Nome.Trim());
            cmd.Parameters.AddWithValue("@idade", m.Idade);
            cmd.Parameters.AddWithValue("@id", m.Id);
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
            using var cmd = new MySqlCommand("DELETE FROM medico WHERE id = @id", conn, trans);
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
