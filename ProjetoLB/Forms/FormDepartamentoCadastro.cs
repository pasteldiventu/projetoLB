using ProjetoLB.Data;
using ProjetoLB.Models;

namespace ProjetoLB.Forms;

public class FormDepartamentoCadastro : Form
{
    private DataGridView dgv;
    private Button btnNovo, btnEditar, btnExcluir, btnFechar;

    public FormDepartamentoCadastro()
    {
        Text = "Cadastro de Departamentos";
        Size = new Size(500, 400);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;

        dgv = new DataGridView
        {
            Location = new Point(12, 12),
            Size = new Size(460, 280),
            AllowUserToAddRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        dgv.Columns.Add("Id", "Id");
        dgv.Columns.Add("Nome", "Nome");

        btnNovo = new Button { Text = "Novo", Location = new Point(12, 300), Size = new Size(80, 28) };
        btnEditar = new Button { Text = "Editar", Location = new Point(98, 300), Size = new Size(80, 28) };
        btnExcluir = new Button { Text = "Excluir", Location = new Point(184, 300), Size = new Size(80, 28) };
        btnFechar = new Button { Text = "Fechar", Location = new Point(392, 300), Size = new Size(80, 28) };

        btnNovo.Click += (_, _) => EditarDepartamento(null);
        btnEditar.Click += (_, _) =>
        {
            if (dgv.CurrentRow == null) return;
            var id = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);
            var d = DepartamentoRepository.ObterPorId(id);
            if (d != null) EditarDepartamento(d);
        };
        btnExcluir.Click += (_, _) => ExcluirDepartamento();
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
        foreach (var d in DepartamentoRepository.Listar())
            dgv.Rows.Add(d.Id, d.Nome);
    }

    private void EditarDepartamento(Departamento? d)
    {
        using var f = new FormDepartamentoEdicao(d);
        if (f.ShowDialog() == DialogResult.OK) Carregar();
    }

    private void ExcluirDepartamento()
    {
        if (dgv.CurrentRow == null) return;
        var id = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);
        if (MessageBox.Show("Excluir este departamento?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            DepartamentoRepository.Excluir(id);
            Carregar();
            MessageBox.Show("Departamento excluído.");
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
