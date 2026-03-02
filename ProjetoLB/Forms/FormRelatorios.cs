using ProjetoLB.Data;

namespace ProjetoLB.Forms;

public class FormRelatorios : Form
{
    private ComboBox cboRelatorio;
    private Panel pnlParametros;
    private DateTimePicker? dtpParamData;
    private ComboBox? cboDepartamento, cboPaciente;
    private Button btnGerar, btnFechar;
    private DataGridView dgv;

    public FormRelatorios()
    {
        Text = "Relatórios";
        Size = new Size(750, 520);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;

        var lblRel = new Label { Text = "Relatório:", Location = new Point(12, 16), AutoSize = true };
        cboRelatorio = new ComboBox
        {
            Location = new Point(12, 34),
            Size = new Size(400, 23),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cboRelatorio.Items.AddRange(new object[]
        {
            "a) Todas as consultas médicas",
            "b) Ambulatório maior capacidade (sem médico)",
            "c) Funcionários com salário superior ao departamento",
            "d) Salários dos funcionários (todos ou por departamento)",
            "e) Médicos com consulta em uma data",
            "f) Médicos com consulta com um paciente",
            "g) Idades dos médicos e total por idade",
            "h) Andares e média de capacidade por andar",
            "i) Pacientes com consulta antes de todos os horários da data"
        });
        cboRelatorio.SelectedIndex = 0;
        cboRelatorio.SelectedIndexChanged += (_, _) => AtualizarParametros();

        pnlParametros = new Panel { Location = new Point(12, 68), Size = new Size(400, 50), BorderStyle = BorderStyle.FixedSingle };

        btnGerar = new Button { Text = "Gerar", Location = new Point(420, 32), Size = new Size(80, 28) };
        btnGerar.Click += (_, _) => GerarRelatorio();

        dgv = new DataGridView
        {
            Location = new Point(12, 128),
            Size = new Size(710, 330),
            AllowUserToAddRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        btnFechar = new Button { Text = "Fechar", Location = new Point(642, 466), Size = new Size(80, 28) };
        btnFechar.Click += (_, _) => Close();

        Controls.Add(lblRel);
        Controls.Add(cboRelatorio);
        Controls.Add(pnlParametros);
        Controls.Add(btnGerar);
        Controls.Add(dgv);
        Controls.Add(btnFechar);

        AtualizarParametros();
    }

    private void AtualizarParametros()
    {
        pnlParametros.Controls.Clear();
        dtpParamData = null;
        cboDepartamento = null;
        cboPaciente = null;
        switch (cboRelatorio.SelectedIndex)
        {
            case 2: // c) departamento
                var lblDept = new Label { Text = "Departamento (referência):", Location = new Point(4, 8), AutoSize = true };
                cboDepartamento = new ComboBox { Location = new Point(4, 26), Size = new Size(280, 23), DropDownStyle = ComboBoxStyle.DropDownList };
                var depts = DepartamentoRepository.Listar();
                cboDepartamento.DisplayMember = "Nome";
                cboDepartamento.ValueMember = "Id";
                cboDepartamento.DataSource = depts;
                if (depts.Count > 0) cboDepartamento.SelectedIndex = 0;
                pnlParametros.Controls.Add(lblDept);
                pnlParametros.Controls.Add(cboDepartamento);
                break;
            case 3: // d) opcional departamento
                var lblDeptD = new Label { Text = "Departamento (opcional):", Location = new Point(4, 8), AutoSize = true };
                cboDepartamento = new ComboBox { Location = new Point(4, 26), Size = new Size(280, 23), DropDownStyle = ComboBoxStyle.DropDownList };
                var deptsD = new List<DeptComboItem> { new DeptComboItem(null, "(Todos)") };
                foreach (var d in DepartamentoRepository.Listar())
                    deptsD.Add(new DeptComboItem(d.Id, d.Nome));
                cboDepartamento.DisplayMember = "Nome";
                cboDepartamento.ValueMember = "Id";
                cboDepartamento.DataSource = deptsD;
                pnlParametros.Controls.Add(lblDeptD);
                pnlParametros.Controls.Add(cboDepartamento);
                break;
            case 4: // e) data
                var lblDataE = new Label { Text = "Data:", Location = new Point(4, 8), AutoSize = true };
                dtpParamData = new DateTimePicker { Location = new Point(4, 26), Size = new Size(140, 23), Format = DateTimePickerFormat.Short };
                pnlParametros.Controls.Add(lblDataE);
                pnlParametros.Controls.Add(dtpParamData);
                break;
            case 5: // f) paciente
                var lblPac = new Label { Text = "Paciente:", Location = new Point(4, 8), AutoSize = true };
                cboPaciente = new ComboBox { Location = new Point(4, 26), Size = new Size(280, 23), DropDownStyle = ComboBoxStyle.DropDownList };
                var pacs = PacienteRepository.Listar();
                cboPaciente.DisplayMember = "Nome";
                cboPaciente.ValueMember = "Id";
                cboPaciente.DataSource = pacs;
                if (pacs.Count > 0) cboPaciente.SelectedIndex = 0;
                pnlParametros.Controls.Add(lblPac);
                pnlParametros.Controls.Add(cboPaciente);
                break;
            case 8: // i) data
                var lblDataI = new Label { Text = "Data:", Location = new Point(4, 8), AutoSize = true };
                dtpParamData = new DateTimePicker { Location = new Point(4, 26), Size = new Size(140, 23), Format = DateTimePickerFormat.Short };
                pnlParametros.Controls.Add(lblDataI);
                pnlParametros.Controls.Add(dtpParamData);
                break;
        }
    }

    private void GerarRelatorio()
    {
        dgv.DataSource = null;
        dgv.Columns.Clear();
        dgv.Rows.Clear();
        try
        {
            System.Data.DataTable dt;
            switch (cboRelatorio.SelectedIndex)
            {
                case 0:
                    dt = RelatoriosRepository.TodasConsultasMedicas();
                    break;
                case 1:
                    dt = RelatoriosRepository.AmbulatorioMaiorCapacidadeSemMedico();
                    break;
                case 2:
                    if (cboDepartamento?.SelectedValue == null) { MessageBox.Show("Selecione um departamento."); return; }
                    dt = RelatoriosRepository.FuncionariosSalarioSuperiorAoDepartamento((int)cboDepartamento.SelectedValue);
                    break;
                case 3:
                    var itemDept = cboDepartamento?.SelectedItem as DeptComboItem;
                    var idDept = itemDept?.Id;
                    dt = RelatoriosRepository.SalariosFuncionarios(idDept);
                    break;
                case 4:
                    dt = RelatoriosRepository.MedicosComConsultaNaData(dtpParamData!.Value.Date);
                    break;
                case 5:
                    if (cboPaciente?.SelectedValue == null) { MessageBox.Show("Selecione um paciente."); return; }
                    dt = RelatoriosRepository.MedicosComConsultaComPaciente((int)cboPaciente.SelectedValue);
                    break;
                case 6:
                    dt = RelatoriosRepository.IdadesMedicosTotalPorIdade();
                    break;
                case 7:
                    dt = RelatoriosRepository.AndaresMediaCapacidade();
                    break;
                case 8:
                    dt = RelatoriosRepository.PacientesConsultaAntesTodosHorariosData(dtpParamData!.Value.Date);
                    break;
                default:
                    return;
            }
            dgv.DataSource = dt;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private sealed class DeptComboItem
    {
        public int? Id { get; }
        public string Nome { get; }
        public DeptComboItem(int? id, string nome) { Id = id; Nome = nome; }
    }
}
