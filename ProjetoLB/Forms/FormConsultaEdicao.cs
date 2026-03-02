using ProjetoLB.Data;
using ProjetoLB.Models;

namespace ProjetoLB.Forms;

public class FormConsultaEdicao : Form
{
    private readonly Consulta _consulta;
    private ComboBox cboMedico, cboPaciente, cboAmbulatorio;
    private DateTimePicker dtpData, dtpHorario;
    private Button btnSalvar, btnCancelar;

    public FormConsultaEdicao(Consulta consulta)
    {
        _consulta = consulta;
        Text = "Remarcar Consulta";
        Size = new Size(400, 280);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;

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
        cboMedico.SelectedValue = consulta.IdMedico;

        var pacientes = PacienteRepository.Listar();
        cboPaciente.DisplayMember = "Nome";
        cboPaciente.ValueMember = "Id";
        cboPaciente.DataSource = pacientes;
        cboPaciente.SelectedValue = consulta.IdPaciente;

        var ambulatorios = AmbulatorioRepository.Listar();
        cboAmbulatorio.DisplayMember = "Numero";
        cboAmbulatorio.ValueMember = "Numero";
        cboAmbulatorio.DataSource = ambulatorios;
        cboAmbulatorio.SelectedValue = consulta.NumeroAmbulatorio;

        dtpData.Value = consulta.Data;
        dtpHorario.Value = DateTime.Today.Add(consulta.Horario);

        btnSalvar = new Button { Text = "Salvar", Location = new Point(12, 210), Size = new Size(80, 28), DialogResult = DialogResult.OK };
        btnCancelar = new Button { Text = "Cancelar", Location = new Point(98, 210), Size = new Size(80, 28), DialogResult = DialogResult.Cancel };
        AcceptButton = btnSalvar;
        CancelButton = btnCancelar;

        btnSalvar.Click += (_, _) =>
        {
            if (cboMedico.SelectedValue == null || cboPaciente.SelectedValue == null || cboAmbulatorio.SelectedValue == null) return;
            try
            {
                ConsultaRepository.Atualizar(new Consulta
                {
                    Id = _consulta.Id,
                    IdMedico = (int)cboMedico.SelectedValue,
                    IdPaciente = (int)cboPaciente.SelectedValue,
                    NumeroAmbulatorio = (int)cboAmbulatorio.SelectedValue,
                    Data = dtpData.Value.Date,
                    Horario = dtpHorario.Value.TimeOfDay
                });
                DialogResult = DialogResult.OK;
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
        Controls.Add(btnCancelar);
    }
}
