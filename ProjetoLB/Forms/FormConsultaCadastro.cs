using ProjetoLB.Data;
using ProjetoLB.Models;

namespace ProjetoLB.Forms;

public class FormConsultaCadastro : Form
{
    private ComboBox cboMedico, cboPaciente, cboAmbulatorio;
    private DateTimePicker dtpData;
    private DateTimePicker dtpHorario;
    private Button btnSalvar, btnFechar;

    public FormConsultaCadastro()
    {
        Text = "Cadastro de Consultas";
        Size = new Size(400, 280);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;

        var lblMed = new Label { Text = "Médico:", Location = new Point(12, 16), AutoSize = true };
        cboMedico = new ComboBox { Location = new Point(12, 34), Size = new Size(360, 23), DropDownStyle = ComboBoxStyle.DropDownList };
        var lblPac = new Label { Text = "Paciente:", Location = new Point(12, 62), AutoSize = true };
        cboPaciente = new ComboBox { Location = new Point(12, 80), Size = new Size(360, 23), DropDownStyle = ComboBoxStyle.DropDownList };
        var lblAmb = new Label { Text = "Ambulatório:", Location = new Point(12, 108), AutoSize = true };
        cboAmbulatorio = new ComboBox { Location = new Point(12, 126), Size = new Size(120, 23), DropDownStyle = ComboBoxStyle.DropDownList };
        var lblData = new Label { Text = "Data:", Location = new Point(12, 154), AutoSize = true };
        dtpData = new DateTimePicker { Location = new Point(12, 172), Size = new Size(140, 23), Format = DateTimePickerFormat.Short };
        var lblHora = new Label { Text = "Horário:", Location = new Point(170, 154), AutoSize = true };
        dtpHorario = new DateTimePicker { Location = new Point(170, 172), Size = new Size(100, 23), Format = DateTimePickerFormat.Time, ShowUpDown = true };

        var medicos = MedicoRepository.Listar();
        cboMedico.DisplayMember = "Nome";
        cboMedico.ValueMember = "Id";
        cboMedico.DataSource = medicos;

        var pacientes = PacienteRepository.Listar();
        cboPaciente.DisplayMember = "Nome";
        cboPaciente.ValueMember = "Id";
        cboPaciente.DataSource = pacientes;

        var ambulatorios = AmbulatorioRepository.Listar();
        cboAmbulatorio.DisplayMember = "Numero";
        cboAmbulatorio.ValueMember = "Numero";
        cboAmbulatorio.DataSource = ambulatorios;

        if (medicos.Count > 0) cboMedico.SelectedIndex = 0;
        if (pacientes.Count > 0) cboPaciente.SelectedIndex = 0;
        if (ambulatorios.Count > 0) cboAmbulatorio.SelectedIndex = 0;

        btnSalvar = new Button { Text = "Salvar", Location = new Point(12, 210), Size = new Size(80, 28) };
        btnFechar = new Button { Text = "Fechar", Location = new Point(292, 210), Size = new Size(80, 28) };
        btnFechar.Click += (_, _) => Close();

        btnSalvar.Click += (_, _) =>
        {
            if (cboMedico.SelectedValue == null || cboPaciente.SelectedValue == null || cboAmbulatorio.SelectedValue == null)
            { MessageBox.Show("Preencha médico, paciente e ambulatório."); return; }
            try
            {
                var c = new Consulta
                {
                    IdMedico = (int)cboMedico.SelectedValue,
                    IdPaciente = (int)cboPaciente.SelectedValue,
                    NumeroAmbulatorio = (int)cboAmbulatorio.SelectedValue,
                    Data = dtpData.Value.Date,
                    Horario = dtpHorario.Value.TimeOfDay
                };
                ConsultaRepository.Inserir(c);
                MessageBox.Show("Consulta cadastrada.");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        };

        Controls.Add(lblMed);
        Controls.Add(cboMedico);
        Controls.Add(lblPac);
        Controls.Add(cboPaciente);
        Controls.Add(lblAmb);
        Controls.Add(cboAmbulatorio);
        Controls.Add(lblData);
        Controls.Add(dtpData);
        Controls.Add(lblHora);
        Controls.Add(dtpHorario);
        Controls.Add(btnSalvar);
        Controls.Add(btnFechar);
    }
}
