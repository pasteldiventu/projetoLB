using MySqlConnector;
using ProjetoLB.Models;

namespace ProjetoLB.Data;

public static class ConsultaRepository
{
    public static List<Consulta> Listar()
    {
        var lista = new List<Consulta>();
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        const string sql = @"SELECT c.id, c.id_medico, m.nome, c.id_paciente, p.nome, c.numero_ambulatorio, c.data, c.horario
FROM consulta c
INNER JOIN medico m ON c.id_medico = m.id
INNER JOIN paciente p ON c.id_paciente = p.id
ORDER BY c.data, c.horario";
        using var cmd = new MySqlCommand(sql, conn);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            lista.Add(new Consulta
            {
                Id = dr.GetInt32(0),
                IdMedico = dr.GetInt32(1),
                NomeMedico = dr.GetString(2),
                IdPaciente = dr.GetInt32(3),
                NomePaciente = dr.GetString(4),
                NumeroAmbulatorio = dr.GetInt32(5),
                Data = dr.GetDateTime(6),
                Horario = dr.GetTimeSpan(7)
            });
        }
        return lista;
    }

    public static Consulta? ObterPorId(int id)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        const string sql = @"SELECT c.id, c.id_medico, m.nome, c.id_paciente, p.nome, c.numero_ambulatorio, c.data, c.horario
FROM consulta c
INNER JOIN medico m ON c.id_medico = m.id
INNER JOIN paciente p ON c.id_paciente = p.id
WHERE c.id = @id";
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var dr = cmd.ExecuteReader();
        if (!dr.Read()) return null;
        return new Consulta
        {
            Id = dr.GetInt32(0),
            IdMedico = dr.GetInt32(1),
            NomeMedico = dr.GetString(2),
            IdPaciente = dr.GetInt32(3),
            NomePaciente = dr.GetString(4),
            NumeroAmbulatorio = dr.GetInt32(5),
            Data = dr.GetDateTime(6),
            Horario = dr.GetTimeSpan(7)
        };
    }

    public static void Inserir(Consulta c)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            using var cmd = new MySqlCommand(
                "INSERT INTO consulta (id_medico, id_paciente, numero_ambulatorio, data, horario) VALUES (@id_med, @id_pac, @num_amb, @data, @horario)", conn, trans);
            cmd.Parameters.AddWithValue("@id_med", c.IdMedico);
            cmd.Parameters.AddWithValue("@id_pac", c.IdPaciente);
            cmd.Parameters.AddWithValue("@num_amb", c.NumeroAmbulatorio);
            cmd.Parameters.AddWithValue("@data", c.Data.Date);
            cmd.Parameters.AddWithValue("@horario", c.Horario);
            cmd.ExecuteNonQuery();
            trans.Commit();
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    public static void Atualizar(Consulta c)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            using var cmd = new MySqlCommand(
                "UPDATE consulta SET id_medico = @id_med, id_paciente = @id_pac, numero_ambulatorio = @num_amb, data = @data, horario = @horario WHERE id = @id", conn, trans);
            cmd.Parameters.AddWithValue("@id_med", c.IdMedico);
            cmd.Parameters.AddWithValue("@id_pac", c.IdPaciente);
            cmd.Parameters.AddWithValue("@num_amb", c.NumeroAmbulatorio);
            cmd.Parameters.AddWithValue("@data", c.Data.Date);
            cmd.Parameters.AddWithValue("@horario", c.Horario);
            cmd.Parameters.AddWithValue("@id", c.Id);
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
            using var cmd = new MySqlCommand("DELETE FROM consulta WHERE id = @id", conn, trans);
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

    /// <summary>Remove todas as consultas do médico informado.</summary>
    public static int ExcluirPorMedico(int idMedico)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            using var cmd = new MySqlCommand("DELETE FROM consulta WHERE id_medico = @id_med", conn, trans);
            cmd.Parameters.AddWithValue("@id_med", idMedico);
            int n = cmd.ExecuteNonQuery();
            trans.Commit();
            return n;
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    /// <summary>Remove consultas em determinado horário (e opcionalmente data).</summary>
    public static int ExcluirPorHorario(DateTime data, TimeSpan horario)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            using var cmd = new MySqlCommand("DELETE FROM consulta WHERE data = @data AND horario = @horario", conn, trans);
            cmd.Parameters.AddWithValue("@data", data.Date);
            cmd.Parameters.AddWithValue("@horario", horario);
            int n = cmd.ExecuteNonQuery();
            trans.Commit();
            return n;
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }
}
