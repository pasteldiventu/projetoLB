namespace ProjetoLB.Models;

public class Consulta
{
    public int Id { get; set; }
    public int IdMedico { get; set; }
    public string? NomeMedico { get; set; }
    public int IdPaciente { get; set; }
    public string? NomePaciente { get; set; }
    public int NumeroAmbulatorio { get; set; }
    public DateTime Data { get; set; }
    public TimeSpan Horario { get; set; }
}
