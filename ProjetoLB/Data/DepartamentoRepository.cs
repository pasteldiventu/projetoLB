using MySqlConnector;
using ProjetoLB.Models;

namespace ProjetoLB.Data;

public static class DepartamentoRepository
{
    public static List<Departamento> Listar()
    {
        var lista = new List<Departamento>();
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var cmd = new MySqlCommand("SELECT id, nome FROM departamento ORDER BY nome", conn);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
            lista.Add(new Departamento { Id = dr.GetInt32(0), Nome = dr.GetString(1) });
        return lista;
    }

    public static Departamento? ObterPorId(int id)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var cmd = new MySqlCommand("SELECT id, nome FROM departamento WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var dr = cmd.ExecuteReader();
        return dr.Read() ? new Departamento { Id = dr.GetInt32(0), Nome = dr.GetString(1) } : null;
    }

    public static void Inserir(Departamento d)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            using var cmd = new MySqlCommand("INSERT INTO departamento (nome) VALUES (@nome)", conn, trans);
            cmd.Parameters.AddWithValue("@nome", d.Nome.Trim());
            cmd.ExecuteNonQuery();
            trans.Commit();
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    public static void Atualizar(Departamento d)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            using var cmd = new MySqlCommand("UPDATE departamento SET nome = @nome WHERE id = @id", conn, trans);
            cmd.Parameters.AddWithValue("@nome", d.Nome.Trim());
            cmd.Parameters.AddWithValue("@id", d.Id);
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
            using var cmd = new MySqlCommand("DELETE FROM departamento WHERE id = @id", conn, trans);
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
