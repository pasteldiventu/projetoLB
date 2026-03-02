using ProjetoLB.Data;
using ProjetoLB.Models;

namespace ProjetoLB.Forms;

public class FormFuncionarioCadastro : Form
{
    private DataGridView dgv;
    private Button btnNovo, btnEditar, btnExcluir, btnFechar;

    public FormFuncionarioCadastro()
    {
        Text = "Cadastro de Funcionários";
        Size = new Size(600, 400);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;

        dgv = new DataGridView
        {
            Location = new Point(12, 12),
            Size = new Size(560, 280),
            AllowUserToAddRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        dgv.Columns.Add("Id", "Id");
        dgv.Columns.Add("Nome", "Nome");
        dgv.Columns.Add("Salario", "Salário");
        dgv.Columns.Add("Departamento", "Departamento");

        btnNovo = new Button { Text = "Novo", Location = new Point(12, 300), Size = new Size(80, 28) };
        btnEditar = new Button { Text = "Editar", Location = new Point(98, 300), Size = new Size(80, 28) };
        btnExcluir = new Button { Text = "Excluir", Location = new Point(184, 300), Size = new Size(80, 28) };
        btnFechar = new Button { Text = "Fechar", Location = new Point(492, 300), Size = new Size(80, 28) };

        btnNovo.Click += (_, _) => EditarFuncionario(null);
        btnEditar.Click += (_, _) =>
        {
            if (dgv.CurrentRow == null) return;
            var id = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);
            var f = FuncionarioRepository.ObterPorId(id);
            if (f != null) EditarFuncionario(f);
        };
        btnExcluir.Click += (_, _) => ExcluirFuncionario();
        btnFechar.Click += (_, _) => Close();

        Controls.Add(dgv);
        Controls.Add(btnNovo);
        Controls.Add(btnEditar);
        Controls.Add(btnExcluir);
        Controls.Add(btnFechar);

        Carregar();
    }

    private void Carregar()
    {
        dgv.Rows.Clear();
        foreach (var f in FuncionarioRepository.Listar())
            dgv.Rows.Add(f.Id, f.Nome, f.Salario.ToString("N2"), f.NomeDepartamento ?? "");
    }

    private void EditarFuncionario(Funcionario? f)
    {
        using var form = new FormFuncionarioEdicao(f);
        if (form.ShowDialog() == DialogResult.OK) Carregar();
    }

    private void ExcluirFuncionario()
    {
        if (dgv.CurrentRow == null) return;
        var id = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);
        if (MessageBox.Show("Excluir este funcionário?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            FuncionarioRepository.Excluir(id);
            Carregar();
            MessageBox.Show("Funcionário excluído.");
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
