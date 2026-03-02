using System.Data;
using MySqlConnector;

namespace ProjetoLB.Data;

public static class RelatoriosRepository
{
    /// <summary>a) Todas as consultas médicas.</summary>
    public static DataTable TodasConsultasMedicas()
    {
        const string sql = @"SELECT c.id, m.nome AS medico, p.nome AS paciente, a.numero AS ambulatorio, c.data, c.horario
FROM consulta c
INNER JOIN medico m ON c.id_medico = m.id
INNER JOIN paciente p ON c.id_paciente = p.id
INNER JOIN ambulatorio a ON c.numero_ambulatorio = a.numero
ORDER BY c.data, c.horario";
        return ExecutarConsulta(sql);
    }

    /// <summary>b) Número do ambulatório com maior capacidade entre os que nenhum médico atende.</summary>
    public static DataTable AmbulatorioMaiorCapacidadeSemMedico()
    {
        const string sql = @"SELECT a.numero, a.capacidade, a.andar
FROM ambulatorio a
WHERE a.numero NOT IN (SELECT numero_ambulatorio FROM medico_atende_ambulatorio)
ORDER BY a.capacidade DESC
LIMIT 1";
        return ExecutarConsulta(sql);
    }

    /// <summary>c) Nomes dos funcionários com salário superior aos do departamento escolhido.</summary>
    public static DataTable FuncionariosSalarioSuperiorAoDepartamento(int idDepartamento)
    {
        const string sql = @"SELECT f.nome, f.salario, d.nome AS departamento
FROM funcionario f
INNER JOIN departamento d ON f.id_departamento = d.id
WHERE f.salario > (SELECT MAX(salario) FROM funcionario WHERE id_departamento = @id_dept)";
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id_dept", idDepartamento);
        var dt = new DataTable();
        using var da = new MySqlDataAdapter(cmd);
        da.Fill(dt);
        return dt;
    }

    /// <summary>d) Salários de todos os funcionários ou por departamento.</summary>
    public static DataTable SalariosFuncionarios(int? idDepartamento)
    {
        string sql = @"SELECT f.nome, f.salario, d.nome AS departamento
FROM funcionario f
INNER JOIN departamento d ON f.id_departamento = d.id";
        if (idDepartamento.HasValue)
        {
            sql += " WHERE f.id_departamento = @id_dept";
        }
        sql += " ORDER BY f.nome";
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        if (idDepartamento.HasValue) cmd.Parameters.AddWithValue("@id_dept", idDepartamento.Value);
        var dt = new DataTable();
        using var da = new MySqlDataAdapter(cmd);
        da.Fill(dt);
        return dt;
    }

    /// <summary>e) Nomes dos médicos com consulta em uma data.</summary>
    public static DataTable MedicosComConsultaNaData(DateTime data)
    {
        const string sql = @"SELECT DISTINCT m.id, m.nome, m.idade
FROM medico m
INNER JOIN consulta c ON m.id = c.id_medico
WHERE c.data = @data
ORDER BY m.nome";
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@data", data.Date);
        var dt = new DataTable();
        using var da = new MySqlDataAdapter(cmd);
        da.Fill(dt);
        return dt;
    }

    /// <summary>f) Nomes dos médicos que têm consulta com um paciente.</summary>
    public static DataTable MedicosComConsultaComPaciente(int idPaciente)
    {
        const string sql = @"SELECT DISTINCT m.id, m.nome, m.idade
FROM medico m
INNER JOIN consulta c ON m.id = c.id_medico
WHERE c.id_paciente = @id_pac
ORDER BY m.nome";
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id_pac", idPaciente);
        var dt = new DataTable();
        using var da = new MySqlDataAdapter(cmd);
        da.Fill(dt);
        return dt;
    }

    /// <summary>g) Idades dos médicos e total por idade.</summary>
    public static DataTable IdadesMedicosTotalPorIdade()
    {
        const string sql = @"SELECT idade, COUNT(*) AS total_medicos FROM medico GROUP BY idade ORDER BY idade";
        return ExecutarConsulta(sql);
    }

    /// <summary>h) Andares com ambulatórios e média de capacidade por andar.</summary>
    public static DataTable AndaresMediaCapacidade()
    {
        const string sql = @"SELECT andar, AVG(capacidade) AS media_capacidade FROM ambulatorio GROUP BY andar ORDER BY andar";
        return ExecutarConsulta(sql);
    }

    /// <summary>i) Dados dos pacientes com consulta em horário anterior a todos os horários da data.</summary>
    public static DataTable PacientesConsultaAntesTodosHorariosData(DateTime data)
    {
        const string sql = @"SELECT DISTINCT p.id, p.nome
FROM paciente p
INNER JOIN consulta c ON p.id = c.id_paciente
WHERE c.data = @data
  AND c.horario < (SELECT MIN(horario) FROM consulta WHERE data = @data)";
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@data", data.Date);
        var dt = new DataTable();
        using var da = new MySqlDataAdapter(cmd);
        da.Fill(dt);
        return dt;
    }

    static DataTable ExecutarConsulta(string sql)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        var dt = new DataTable();
        using var da = new MySqlDataAdapter(cmd);
        da.Fill(dt);
        return dt;
    }
}
