using ProjetoLB.Data;
using ProjetoLB.Models;

namespace ProjetoLB.Forms;

public class FormPacienteCadastro : Form
{
    private DataGridView dgv;
    private Button btnNovo, btnEditar, btnExcluir, btnFechar;

    public FormPacienteCadastro()
    {
        Text = "Cadastro de Pacientes";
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

        btnNovo.Click += (_, _) => EditarPaciente(null);
        btnEditar.Click += (_, _) =>
        {
            if (dgv.CurrentRow == null) { MessageBox.Show("Selecione um paciente."); return; }
            var id = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);
            var p = PacienteRepository.ObterPorId(id);
            if (p != null) EditarPaciente(p);
        };
        btnExcluir.Click += (_, _) => ExcluirPaciente();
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
        foreach (var p in PacienteRepository.Listar())
            dgv.Rows.Add(p.Id, p.Nome);
    }

    private void EditarPaciente(Paciente? p)
    {
        using var f = new FormPacienteEdicao(p);
        if (f.ShowDialog() == DialogResult.OK) Carregar();
    }

    private void ExcluirPaciente()
    {
        if (dgv.CurrentRow == null) return;
        var id = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);
        if (MessageBox.Show("Excluir este paciente?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            PacienteRepository.Excluir(id);
            Carregar();
            MessageBox.Show("Paciente excluído.");
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
