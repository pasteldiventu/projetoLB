namespace ProjetoLB.Models;

public class Funcionario
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Salario { get; set; }
    public int IdDepartamento { get; set; }
    public string? NomeDepartamento { get; set; }
}
