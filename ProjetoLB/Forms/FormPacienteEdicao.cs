using ProjetoLB.Data;
using ProjetoLB.Models;

namespace ProjetoLB.Forms;

public class FormPacienteEdicao : Form
{
    private readonly Paciente? _paciente;
    private TextBox txtNome;
    private Button btnSalvar, btnCancelar;

    public FormPacienteEdicao(Paciente? paciente)
    {
        _paciente = paciente;
        Text = paciente == null ? "Novo Paciente" : "Editar Paciente";
        Size = new Size(320, 150);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;

        var lblNome = new Label { Text = "Nome:", Location = new Point(12, 20), AutoSize = true };
        txtNome = new TextBox { Location = new Point(12, 38), Size = new Size(280, 23), MaxLength = 150 };
        if (paciente != null) txtNome.Text = paciente.Nome;

        btnSalvar = new Button { Text = "Salvar", Location = new Point(12, 80), Size = new Size(80, 28), DialogResult = DialogResult.OK };
        btnCancelar = new Button { Text = "Cancelar", Location = new Point(98, 80), Size = new Size(80, 28), DialogResult = DialogResult.Cancel };
        AcceptButton = btnSalvar;
        CancelButton = btnCancelar;

        btnSalvar.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text)) { MessageBox.Show("Informe o nome."); return; }
            try
            {
                if (_paciente == null)
                    PacienteRepository.Inserir(new Paciente { Nome = txtNome.Text.Trim() });
                else
                    PacienteRepository.Atualizar(new Paciente { Id = _paciente.Id, Nome = txtNome.Text.Trim() });
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        };

        Controls.Add(lblNome);
        Controls.Add(txtNome);
        Controls.Add(btnSalvar);
        Controls.Add(btnCancelar);
    }
}
