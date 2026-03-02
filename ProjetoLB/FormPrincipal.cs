using ProjetoLB.Forms;

namespace ProjetoLB;

public partial class FormPrincipal : Form
{
    public FormPrincipal()
    {
        InitializeComponent();
    }

    private void btnCadastroMedicos_Click(object? sender, EventArgs e)
    {
        using var f = new FormMedicoCadastro();
        f.ShowDialog();
    }

    private void btnCadastroPacientes_Click(object? sender, EventArgs e)
    {
        using var f = new FormPacienteCadastro();
        f.ShowDialog();
    }

    private void btnCadastroAmbulatorios_Click(object? sender, EventArgs e)
    {
        using var f = new FormAmbulatorioCadastro();
        f.ShowDialog();
    }

    private void btnCadastroDepartamentos_Click(object? sender, EventArgs e)
    {
        using var f = new FormDepartamentoCadastro();
        f.ShowDialog();
    }

    private void btnCadastroFuncionarios_Click(object? sender, EventArgs e)
    {
        using var f = new FormFuncionarioCadastro();
        f.ShowDialog();
    }

    private void btnCadastroConsultas_Click(object? sender, EventArgs e)
    {
        using var f = new FormConsultaCadastro();
        f.ShowDialog();
    }

    private void btnConsultasIndividuais_Click(object? sender, EventArgs e)
    {
        using var f = new FormConsultasIndividuais();
        f.ShowDialog();
    }

    private void btnRemarcacaoRemocao_Click(object? sender, EventArgs e)
    {
        using var f = new FormRemarcacaoRemocao();
        f.ShowDialog();
    }

    private void btnRelatorios_Click(object? sender, EventArgs e)
    {
        using var f = new FormRelatorios();
        f.ShowDialog();
    }

    private void btnMedicoAmbulatorio_Click(object? sender, EventArgs e)
    {
        using var f = new FormMedicoAmbulatorio();
        f.ShowDialog();
    }
}
