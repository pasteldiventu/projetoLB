using ProjetoLB.Data;
using ProjetoLB.Models;

namespace ProjetoLB.Forms;

public class FormDepartamentoEdicao : Form
{
    private readonly Departamento? _departamento;
    private TextBox txtNome;
    private Button btnSalvar, btnCancelar;

    public FormDepartamentoEdicao(Departamento? departamento)
    {
        _departamento = departamento;
        Text = departamento == null ? "Novo Departamento" : "Editar Departamento";
        Size = new Size(320, 150);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;

        var lblNome = new Label { Text = "Nome:", Location = new Point(12, 20), AutoSize = true };
        txtNome = new TextBox { Location = new Point(12, 38), Size = new Size(280, 23), MaxLength = 100 };
        if (departamento != null) txtNome.Text = departamento.Nome;

        btnSalvar = new Button { Text = "Salvar", Location = new Point(12, 80), Size = new Size(80, 28), DialogResult = DialogResult.OK };
        btnCancelar = new Button { Text = "Cancelar", Location = new Point(98, 80), Size = new Size(80, 28), DialogResult = DialogResult.Cancel };
        AcceptButton = btnSalvar;
        CancelButton = btnCancelar;

        btnSalvar.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text)) { MessageBox.Show("Informe o nome."); return; }
            try
            {
                if (_departamento == null)
                    DepartamentoRepository.Inserir(new Departamento { Nome = txtNome.Text.Trim() });
                else
                    DepartamentoRepository.Atualizar(new Departamento { Id = _departamento.Id, Nome = txtNome.Text.Trim() });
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
