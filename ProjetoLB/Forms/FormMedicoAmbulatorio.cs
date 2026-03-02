using ProjetoLB.Data;
using ProjetoLB.Models;

namespace ProjetoLB.Forms;

public class FormMedicoAmbulatorio : Form
{
    private ComboBox cboMedico;
    private ListBox lstAmbulatoriosDoMedico;
    private ComboBox cboAmbulatorioDisponivel;
    private Button btnVincular, btnDesvincular, btnFechar;

    public FormMedicoAmbulatorio()
    {
        Text = "Médico atende em Ambulatório";
        Size = new Size(420, 320);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;

        var lblMed = new Label { Text = "Médico:", Location = new Point(12, 12), AutoSize = true };
        cboMedico = new ComboBox { Location = new Point(12, 30), Size = new Size(380, 23), DropDownStyle = ComboBoxStyle.DropDownList };
        var medicos = MedicoRepository.Listar();
        cboMedico.DisplayMember = "Nome";
        cboMedico.ValueMember = "Id";
        cboMedico.DataSource = medicos;
        cboMedico.SelectedIndexChanged += (_, _) => CarregarAmbulatoriosDoMedico();
        if (medicos.Count > 0) cboMedico.SelectedIndex = 0;

        var lblVinculados = new Label { Text = "Ambulatórios onde este médico atende:", Location = new Point(12, 62), AutoSize = true };
        lstAmbulatoriosDoMedico = new ListBox { Location = new Point(12, 80), Size = new Size(180, 120) };
        var lblDisponivel = new Label { Text = "Vincular ao ambulatório:", Location = new Point(208, 62), AutoSize = true };
        cboAmbulatorioDisponivel = new ComboBox { Location = new Point(208, 80), Size = new Size(184, 23), DropDownStyle = ComboBoxStyle.DropDownList };

        btnVincular = new Button { Text = "Vincular", Location = new Point(208, 110), Size = new Size(80, 28) };
        btnDesvincular = new Button { Text = "Desvincular", Location = new Point(12, 208), Size = new Size(90, 28) };
        btnFechar = new Button { Text = "Fechar", Location = new Point(312, 248), Size = new Size(80, 28) };

        btnVincular.Click += (_, _) => Vincular();
        btnDesvincular.Click += (_, _) => Desvincular();
        btnFechar.Click += (_, _) => Close();

        Controls.Add(lblMed);
        Controls.Add(cboMedico);
        Controls.Add(lblVinculados);
        Controls.Add(lstAmbulatoriosDoMedico);
        Controls.Add(lblDisponivel);
        Controls.Add(cboAmbulatorioDisponivel);
        Controls.Add(btnVincular);
        Controls.Add(btnDesvincular);
        Controls.Add(btnFechar);

        CarregarAmbulatoriosDoMedico();
    }

    private void CarregarAmbulatoriosDoMedico()
    {
        lstAmbulatoriosDoMedico.Items.Clear();
        if (cboMedico.SelectedValue == null) return;
        var idMed = (int)cboMedico.SelectedValue;
        var nums = MedicoAtendeAmbulatorioRepository.AmbulatoriosPorMedico(idMed);
        var ambulatorios = AmbulatorioRepository.Listar();
        foreach (var num in nums)
        {
            var a = ambulatorios.FirstOrDefault(x => x.Numero == num);
            lstAmbulatoriosDoMedico.Items.Add(a != null ? $"Nº {a.Numero} (cap. {a.Capacidade})" : num.ToString());
        }
        AtualizarComboDisponivel();
    }

    private void AtualizarComboDisponivel()
    {
        if (cboMedico.SelectedValue == null) return;
        var idMed = (int)cboMedico.SelectedValue;
        var vinculados = MedicoAtendeAmbulatorioRepository.AmbulatoriosPorMedico(idMed);
        var todos = AmbulatorioRepository.Listar().Where(a => !vinculados.Contains(a.Numero)).ToList();
        cboAmbulatorioDisponivel.DisplayMember = "Numero";
        cboAmbulatorioDisponivel.ValueMember = "Numero";
        cboAmbulatorioDisponivel.DataSource = todos;
    }

    private void Vincular()
    {
        if (cboMedico.SelectedValue == null || cboAmbulatorioDisponivel.SelectedValue == null) return;
        try
        {
            MedicoAtendeAmbulatorioRepository.Inserir((int)cboMedico.SelectedValue, (int)cboAmbulatorioDisponivel.SelectedValue);
            CarregarAmbulatoriosDoMedico();
            MessageBox.Show("Vínculo adicionado.");
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void Desvincular()
    {
        if (cboMedico.SelectedValue == null || lstAmbulatoriosDoMedico.SelectedIndex < 0) { MessageBox.Show("Selecione um ambulatório na lista."); return; }
        var idMed = (int)cboMedico.SelectedValue;
        var nums = MedicoAtendeAmbulatorioRepository.AmbulatoriosPorMedico(idMed);
        var idx = lstAmbulatoriosDoMedico.SelectedIndex;
        if (idx < 0 || idx >= nums.Count) return;
        var numAmb = nums[idx];
        try
        {
            MedicoAtendeAmbulatorioRepository.Excluir(idMed, numAmb);
            CarregarAmbulatoriosDoMedico();
            MessageBox.Show("Vínculo removido.");
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
