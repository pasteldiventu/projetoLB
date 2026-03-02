using ProjetoLB.Data;
using ProjetoLB.Models;

namespace ProjetoLB.Forms;

public class FormMedicoEdicao : Form
{
    private readonly Medico? _medico;
    private TextBox txtNome;
    private NumericUpDown numIdade;
    private Button btnSalvar, btnCancelar;

    public FormMedicoEdicao(Medico? medico)
    {
        _medico = medico;
        Text = medico == null ? "Novo Médico" : "Editar Médico";
        Size = new Size(320, 180);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;

        var lblNome = new Label { Text = "Nome:", Location = new Point(12, 20), AutoSize = true };
        txtNome = new TextBox { Location = new Point(12, 38), Size = new Size(280, 23), MaxLength = 150 };
        var lblIdade = new Label { Text = "Idade:", Location = new Point(12, 68), AutoSize = true };
        numIdade = new NumericUpDown { Location = new Point(12, 86), Size = new Size(80, 23), Minimum = 1, Maximum = 149, Value = 30 };

        if (medico != null) { txtNome.Text = medico.Nome; numIdade.Value = medico.Idade; }

        btnSalvar = new Button { Text = "Salvar", Location = new Point(12, 120), Size = new Size(80, 28), DialogResult = DialogResult.OK };
        btnCancelar = new Button { Text = "Cancelar", Location = new Point(98, 120), Size = new Size(80, 28), DialogResult = DialogResult.Cancel };
        AcceptButton = btnSalvar;
        CancelButton = btnCancelar;

        btnSalvar.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text)) { MessageBox.Show("Informe o nome."); return; }
            try
            {
                if (_medico == null)
                    MedicoRepository.Inserir(new Medico { Nome = txtNome.Text.Trim(), Idade = (int)numIdade.Value });
                else
                    MedicoRepository.Atualizar(new Medico { Id = _medico.Id, Nome = txtNome.Text.Trim(), Idade = (int)numIdade.Value });
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        };

        Controls.Add(lblNome);
        Controls.Add(txtNome);
        Controls.Add(lblIdade);
        Controls.Add(numIdade);
        Controls.Add(btnSalvar);
        Controls.Add(btnCancelar);
    }
}
