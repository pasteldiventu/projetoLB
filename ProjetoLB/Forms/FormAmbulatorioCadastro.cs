using ProjetoLB.Data;
using ProjetoLB.Models;

namespace ProjetoLB.Forms;

public class FormAmbulatorioCadastro : Form
{
    private DataGridView dgv;
    private Button btnNovo, btnEditar, btnExcluir, btnFechar;

    public FormAmbulatorioCadastro()
    {
        Text = "Cadastro de Ambulatórios";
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
        dgv.Columns.Add("Numero", "Número");
        dgv.Columns.Add("Capacidade", "Capacidade");
        dgv.Columns.Add("Andar", "Andar");

        btnNovo = new Button { Text = "Novo", Location = new Point(12, 300), Size = new Size(80, 28) };
        btnEditar = new Button { Text = "Editar", Location = new Point(98, 300), Size = new Size(80, 28) };
        btnExcluir = new Button { Text = "Excluir", Location = new Point(184, 300), Size = new Size(80, 28) };
        btnFechar = new Button { Text = "Fechar", Location = new Point(392, 300), Size = new Size(80, 28) };

        btnNovo.Click += (_, _) => EditarAmbulatorio(null);
        btnEditar.Click += (_, _) =>
        {
            if (dgv.CurrentRow == null) return;
            var num = Convert.ToInt32(dgv.CurrentRow.Cells["Numero"].Value);
            var a = AmbulatorioRepository.ObterPorNumero(num);
            if (a != null) EditarAmbulatorio(a);
        };
        btnExcluir.Click += (_, _) => ExcluirAmbulatorio();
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
        foreach (var a in AmbulatorioRepository.Listar())
            dgv.Rows.Add(a.Numero, a.Capacidade, a.Andar);
    }

    private void EditarAmbulatorio(Ambulatorio? a)
    {
        using var f = new FormAmbulatorioEdicao(a);
        if (f.ShowDialog() == DialogResult.OK) Carregar();
    }

    private void ExcluirAmbulatorio()
    {
        if (dgv.CurrentRow == null) return;
        var num = Convert.ToInt32(dgv.CurrentRow.Cells["Numero"].Value);
        if (MessageBox.Show("Excluir este ambulatório?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            AmbulatorioRepository.Excluir(num);
            Carregar();
            MessageBox.Show("Ambulatório excluído.");
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
