using ProjetoLB.Data;
using ProjetoLB.Models;

namespace ProjetoLB.Forms;

public class FormFuncionarioEdicao : Form
{
    private readonly Funcionario? _funcionario;
    private TextBox txtNome;
    private NumericUpDown numSalario;
    private ComboBox cboDepartamento;
    private Button btnSalvar, btnCancelar;

    public FormFuncionarioEdicao(Funcionario? funcionario)
    {
        _funcionario = funcionario;
        Text = funcionario == null ? "Novo Funcionário" : "Editar Funcionário";
        Size = new Size(320, 200);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;

        var lblNome = new Label { Text = "Nome:", Location = new Point(12, 16), AutoSize = true };
        txtNome = new TextBox { Location = new Point(12, 34), Size = new Size(280, 23), MaxLength = 150 };
        var lblSal = new Label { Text = "Salário:", Location = new Point(12, 62), AutoSize = true };
        numSalario = new NumericUpDown { Location = new Point(12, 80), Size = new Size(120, 23), Minimum = 0.01m, Maximum = 999999999.99m, DecimalPlaces = 2, Value = 1000 };
        var lblDept = new Label { Text = "Departamento:", Location = new Point(12, 108), AutoSize = true };
        cboDepartamento = new ComboBox { Location = new Point(12, 126), Size = new Size(280, 23), DropDownStyle = ComboBoxStyle.DropDownList };

        var departamentos = DepartamentoRepository.Listar();
        cboDepartamento.DisplayMember = "Nome";
        cboDepartamento.ValueMember = "Id";
        cboDepartamento.DataSource = departamentos;

        if (funcionario != null)
        {
            txtNome.Text = funcionario.Nome;
            numSalario.Value = funcionario.Salario;
            cboDepartamento.SelectedValue = funcionario.IdDepartamento;
        }
        else if (departamentos.Count > 0)
            cboDepartamento.SelectedIndex = 0;

        btnSalvar = new Button { Text = "Salvar", Location = new Point(12, 158), Size = new Size(80, 28), DialogResult = DialogResult.OK };
        btnCancelar = new Button { Text = "Cancelar", Location = new Point(98, 158), Size = new Size(80, 28), DialogResult = DialogResult.Cancel };
        AcceptButton = btnSalvar;
        CancelButton = btnCancelar;

        btnSalvar.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text)) { MessageBox.Show("Informe o nome."); return; }
            if (cboDepartamento.SelectedValue == null) { MessageBox.Show("Selecione um departamento."); return; }
            try
            {
                var idDept = (int)cboDepartamento.SelectedValue;
                if (_funcionario == null)
                    FuncionarioRepository.Inserir(new Funcionario { Nome = txtNome.Text.Trim(), Salario = numSalario.Value, IdDepartamento = idDept });
                else
                    FuncionarioRepository.Atualizar(new Funcionario { Id = _funcionario.Id, Nome = txtNome.Text.Trim(), Salario = numSalario.Value, IdDepartamento = idDept });
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        };

        Controls.Add(lblNome);
        Controls.Add(txtNome);
        Controls.Add(lblSal);
        Controls.Add(numSalario);
        Controls.Add(lblDept);
        Controls.Add(cboDepartamento);
        Controls.Add(btnSalvar);
        Controls.Add(btnCancelar);
    }
}
