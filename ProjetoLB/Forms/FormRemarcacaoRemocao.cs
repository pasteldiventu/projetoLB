using ProjetoLB.Data;
using ProjetoLB.Models;

namespace ProjetoLB.Forms;

public class FormRemarcacaoRemocao : Form
{
    private DataGridView dgv;
    private Button btnRemarcar, btnExcluirUma, btnExcluirPorMedico, btnExcluirPorHorario, btnFechar;
    private ComboBox cboMedico;
    private DateTimePicker dtpData, dtpHorario;

    public FormRemarcacaoRemocao()
    {
        Text = "Remarcação e Remoção de Consultas";
        Size = new Size(750, 480);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;

        dgv = new DataGridView
        {
            Location = new Point(12, 12),
            Size = new Size(710, 260),
            AllowUserToAddRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        dgv.Columns.Add("Id", "Id");
        dgv.Columns.Add("Medico", "Médico");
        dgv.Columns.Add("Paciente", "Paciente");
        dgv.Columns.Add("Ambulatorio", "Ambulatório");
        dgv.Columns.Add("Data", "Data");
        dgv.Columns.Add("Horario", "Horário");

        var grpRemarcar = new GroupBox { Text = "Remarcar consulta", Location = new Point(12, 280), Size = new Size(200, 80) };
        btnRemarcar = new Button { Text = "Remarcar selecionada", Location = new Point(8, 28), Size = new Size(180, 28) };
        btnRemarcar.Click += (_, _) => RemarcarConsulta();
        grpRemarcar.Controls.Add(btnRemarcar);

        var grpExcluirUma = new GroupBox { Text = "Excluir uma consulta", Location = new Point(220, 280), Size = new Size(180, 80) };
        btnExcluirUma = new Button { Text = "Excluir selecionada", Location = new Point(8, 28), Size = new Size(160, 28) };
        btnExcluirUma.Click += (_, _) => ExcluirUma();
        grpExcluirUma.Controls.Add(btnExcluirUma);

        var grpPorMedico = new GroupBox { Text = "Excluir por médico", Location = new Point(12, 368), Size = new Size(320, 88) };
        var lblMed = new Label { Text = "Médico:", Location = new Point(8, 24), AutoSize = true };
        cboMedico = new ComboBox { Location = new Point(8, 44), Size = new Size(300, 23), DropDownStyle = ComboBoxStyle.DropDownList };
        var medicos = MedicoRepository.Listar();
        cboMedico.DisplayMember = "Nome";
        cboMedico.ValueMember = "Id";
        cboMedico.DataSource = medicos;
        if (medicos.Count > 0) cboMedico.SelectedIndex = 0;
        btnExcluirPorMedico = new Button { Text = "Excluir todas as consultas deste médico", Location = new Point(8, 68), Size = new Size(280, 28) };
        btnExcluirPorMedico.Click += (_, _) => ExcluirPorMedico();
        grpPorMedico.Controls.Add(lblMed);
        grpPorMedico.Controls.Add(cboMedico);
        grpPorMedico.Controls.Add(btnExcluirPorMedico);

        var grpPorHorario = new GroupBox { Text = "Excluir por horário", Location = new Point(408, 280), Size = new Size(314, 168) };
        var lblData = new Label { Text = "Data:", Location = new Point(8, 24), AutoSize = true };
        dtpData = new DateTimePicker { Location = new Point(8, 44), Size = new Size(140, 23), Format = DateTimePickerFormat.Short };
        var lblHora = new Label { Text = "Horário:", Location = new Point(160, 24), AutoSize = true };
        dtpHorario = new DateTimePicker { Location = new Point(160, 44), Size = new Size(100, 23), Format = DateTimePickerFormat.Time, ShowUpDown = true };
        btnExcluirPorHorario = new Button { Text = "Excluir consultas neste horário", Location = new Point(8, 78), Size = new Size(290, 28) };
        btnExcluirPorHorario.Click += (_, _) => ExcluirPorHorario();
        grpPorHorario.Controls.Add(lblData);
        grpPorHorario.Controls.Add(dtpData);
        grpPorHorario.Controls.Add(lblHora);
        grpPorHorario.Controls.Add(dtpHorario);
        grpPorHorario.Controls.Add(btnExcluirPorHorario);

        btnFechar = new Button { Text = "Fechar", Location = new Point(642, 438), Size = new Size(80, 28) };
        btnFechar.Click += (_, _) => Close();

        Controls.Add(dgv);
        Controls.Add(grpRemarcar);
        Controls.Add(grpExcluirUma);
        Controls.Add(grpPorMedico);
        Controls.Add(grpPorHorario);
        Controls.Add(btnFechar);

        Carregar();
    }

    private void Carregar()
    {
        dgv.Rows.Clear();
        foreach (var c in ConsultaRepository.Listar())
            dgv.Rows.Add(c.Id, c.NomeMedico, c.NomePaciente, c.NumeroAmbulatorio, c.Data.ToShortDateString(), c.Horario.ToString(@"hh\:mm"));
    }

    private void RemarcarConsulta()
    {
        if (dgv.CurrentRow == null) { MessageBox.Show("Selecione uma consulta."); return; }
        var id = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);
        var c = ConsultaRepository.ObterPorId(id);
        if (c == null) return;
        using var f = new FormConsultaEdicao(c);
        if (f.ShowDialog() == DialogResult.OK) Carregar();
    }

    private void ExcluirUma()
    {
        if (dgv.CurrentRow == null) { MessageBox.Show("Selecione uma consulta."); return; }
        var id = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);
        if (MessageBox.Show("Excluir esta consulta?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            ConsultaRepository.Excluir(id);
            Carregar();
            MessageBox.Show("Consulta excluída.");
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void ExcluirPorMedico()
    {
        if (cboMedico.SelectedValue == null) return;
        var idMed = (int)cboMedico.SelectedValue;
        if (MessageBox.Show("Excluir todas as consultas deste médico?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            var n = ConsultaRepository.ExcluirPorMedico(idMed);
            Carregar();
            MessageBox.Show($"{n} consulta(s) excluída(s).");
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void ExcluirPorHorario()
    {
        if (MessageBox.Show("Excluir todas as consultas nesta data e horário?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            var n = ConsultaRepository.ExcluirPorHorario(dtpData.Value.Date, dtpHorario.Value.TimeOfDay);
            Carregar();
            MessageBox.Show($"{n} consulta(s) excluída(s).");
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
