using MySqlConnector;
using ProjetoLB.Models;

namespace ProjetoLB.Data;

public static class FuncionarioRepository
{
    public static List<Funcionario> Listar()
    {
        var lista = new List<Funcionario>();
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var cmd = new MySqlCommand(
            "SELECT f.id, f.nome, f.salario, f.id_departamento, d.nome FROM funcionario f INNER JOIN departamento d ON f.id_departamento = d.id ORDER BY f.nome", conn);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            lista.Add(new Funcionario
            {
                Id = dr.GetInt32(0),
                Nome = dr.GetString(1),
                Salario = dr.GetDecimal(2),
                IdDepartamento = dr.GetInt32(3),
                NomeDepartamento = dr.GetString(4)
            });
        }
        return lista;
    }

    public static Funcionario? ObterPorId(int id)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var cmd = new MySqlCommand("SELECT id, nome, salario, id_departamento FROM funcionario WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var dr = cmd.ExecuteReader();
        return dr.Read()
            ? new Funcionario
            {
                Id = dr.GetInt32(0),
                Nome = dr.GetString(1),
                Salario = dr.GetDecimal(2),
                IdDepartamento = dr.GetInt32(3)
            }
            : null;
    }

    public static void Inserir(Funcionario f)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            using var cmd = new MySqlCommand("INSERT INTO funcionario (nome, salario, id_departamento) VALUES (@nome, @sal, @id_dept)", conn, trans);
            cmd.Parameters.AddWithValue("@nome", f.Nome.Trim());
            cmd.Parameters.AddWithValue("@sal", f.Salario);
            cmd.Parameters.AddWithValue("@id_dept", f.IdDepartamento);
            cmd.ExecuteNonQuery();
            trans.Commit();
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    public static void Atualizar(Funcionario f)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            using var cmd = new MySqlCommand("UPDATE funcionario SET nome = @nome, salario = @sal, id_departamento = @id_dept WHERE id = @id", conn, trans);
            cmd.Parameters.AddWithValue("@nome", f.Nome.Trim());
            cmd.Parameters.AddWithValue("@sal", f.Salario);
            cmd.Parameters.AddWithValue("@id_dept", f.IdDepartamento);
            cmd.Parameters.AddWithValue("@id", f.Id);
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
            using var cmd = new MySqlCommand("DELETE FROM funcionario WHERE id = @id", conn, trans);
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
