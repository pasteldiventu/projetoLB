using MySqlConnector;

namespace ProjetoLB.Data;

public static class MedicoAtendeAmbulatorioRepository
{
    public static void Inserir(int idMedico, int numeroAmbulatorio)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            using var cmd = new MySqlCommand("INSERT INTO medico_atende_ambulatorio (id_medico, numero_ambulatorio) VALUES (@id_med, @num_amb)", conn, trans);
            cmd.Parameters.AddWithValue("@id_med", idMedico);
            cmd.Parameters.AddWithValue("@num_amb", numeroAmbulatorio);
            cmd.ExecuteNonQuery();
            trans.Commit();
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    public static void Excluir(int idMedico, int numeroAmbulatorio)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            using var cmd = new MySqlCommand("DELETE FROM medico_atende_ambulatorio WHERE id_medico = @id_med AND numero_ambulatorio = @num_amb", conn, trans);
            cmd.Parameters.AddWithValue("@id_med", idMedico);
            cmd.Parameters.AddWithValue("@num_amb", numeroAmbulatorio);
            cmd.ExecuteNonQuery();
            trans.Commit();
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    public static List<int> AmbulatoriosPorMedico(int idMedico)
    {
        var lista = new List<int>();
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var cmd = new MySqlCommand("SELECT numero_ambulatorio FROM medico_atende_ambulatorio WHERE id_medico = @id", conn);
        cmd.Parameters.AddWithValue("@id", idMedico);
        using var dr = cmd.ExecuteReader();
        while (dr.Read()) lista.Add(dr.GetInt32(0));
        return lista;
    }
}
