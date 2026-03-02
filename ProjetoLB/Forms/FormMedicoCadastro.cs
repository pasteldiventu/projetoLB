using ProjetoLB.Data;
using ProjetoLB.Models;

namespace ProjetoLB.Forms;

public class FormMedicoCadastro : Form
{
    private DataGridView dgv;
    private Button btnNovo, btnEditar, btnExcluir, btnFechar;

    public FormMedicoCadastro()
    {
        Text = "Cadastro de Médicos";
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
        dgv.Columns.Add("Idade", "Idade");

        btnNovo = new Button { Text = "Novo", Location = new Point(12, 300), Size = new Size(80, 28) };
        btnEditar = new Button { Text = "Editar", Location = new Point(98, 300), Size = new Size(80, 28) };
        btnExcluir = new Button { Text = "Excluir", Location = new Point(184, 300), Size = new Size(80, 28) };
        btnFechar = new Button { Text = "Fechar", Location = new Point(392, 300), Size = new Size(80, 28) };

        btnNovo.Click += (_, _) => EditarMedico(null);
        btnEditar.Click += (_, _) =>
        {
            if (dgv.CurrentRow?.DataBoundItem is Medico m) EditarMedico(m);
            else if (dgv.CurrentRow != null && dgv.CurrentRow.Cells["Id"].Value is int id)
            {
                var medico = MedicoRepository.ObterPorId(id);
                if (medico != null) EditarMedico(medico);
            }
            else MessageBox.Show("Selecione um médico.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        };
        btnExcluir.Click += (_, _) => ExcluirMedico();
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
        foreach (var m in MedicoRepository.Listar())
            dgv.Rows.Add(m.Id, m.Nome, m.Idade);
    }

    private void EditarMedico(Medico? m)
    {
        using var f = new FormMedicoEdicao(m);
        if (f.ShowDialog() == DialogResult.OK) Carregar();
    }

    private void ExcluirMedico()
    {
        if (dgv.CurrentRow == null) { MessageBox.Show("Selecione um médico.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        var id = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);
        if (MessageBox.Show("Excluir este médico?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            MedicoRepository.Excluir(id);
            Carregar();
            MessageBox.Show("Médico excluído.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
