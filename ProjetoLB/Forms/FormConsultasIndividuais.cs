using ProjetoLB.Data;

namespace ProjetoLB.Forms;

public class FormConsultasIndividuais : Form
{
    private ComboBox cboTipo;
    private DataGridView dgv;
    private Button btnFechar;

    public FormConsultasIndividuais()
    {
        Text = "Consultas Individuais";
        Size = new Size(700, 450);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;

        var lblTipo = new Label { Text = "Listar:", Location = new Point(12, 16), AutoSize = true };
        cboTipo = new ComboBox
        {
            Location = new Point(12, 34),
            Size = new Size(250, 23),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cboTipo.Items.AddRange(new object[] { "Médicos", "Pacientes", "Ambulatórios", "Funcionários", "Consultas (médicos e pacientes)" });
        cboTipo.SelectedIndex = 0;
        cboTipo.SelectedIndexChanged += (_, _) => Carregar();

        dgv = new DataGridView
        {
            Location = new Point(12, 70),
            Size = new Size(660, 330),
            AllowUserToAddRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        btnFechar = new Button { Text = "Fechar", Location = new Point(592, 408), Size = new Size(80, 28) };
        btnFechar.Click += (_, _) => Close();

        Controls.Add(lblTipo);
        Controls.Add(cboTipo);
        Controls.Add(dgv);
        Controls.Add(btnFechar);

        Carregar();
    }

    private void Carregar()
    {
        dgv.Columns.Clear();
        dgv.Rows.Clear();
        switch (cboTipo.SelectedIndex)
        {
            case 0: // Médicos
                dgv.Columns.Add("Id", "Id");
                dgv.Columns.Add("Nome", "Nome");
                dgv.Columns.Add("Idade", "Idade");
                foreach (var m in MedicoRepository.Listar())
                    dgv.Rows.Add(m.Id, m.Nome, m.Idade);
                break;
            case 1: // Pacientes
                dgv.Columns.Add("Id", "Id");
                dgv.Columns.Add("Nome", "Nome");
                foreach (var p in PacienteRepository.Listar())
                    dgv.Rows.Add(p.Id, p.Nome);
                break;
            case 2: // Ambulatórios
                dgv.Columns.Add("Numero", "Número");
                dgv.Columns.Add("Capacidade", "Capacidade");
                dgv.Columns.Add("Andar", "Andar");
                foreach (var a in AmbulatorioRepository.Listar())
                    dgv.Rows.Add(a.Numero, a.Capacidade, a.Andar);
                break;
            case 3: // Funcionários
                dgv.Columns.Add("Id", "Id");
                dgv.Columns.Add("Nome", "Nome");
                dgv.Columns.Add("Salario", "Salário");
                dgv.Columns.Add("Departamento", "Departamento");
                foreach (var f in FuncionarioRepository.Listar())
                    dgv.Rows.Add(f.Id, f.Nome, f.Salario.ToString("N2"), f.NomeDepartamento ?? "");
                break;
            case 4: // Consultas
                dgv.Columns.Add("Id", "Id");
                dgv.Columns.Add("Medico", "Médico");
                dgv.Columns.Add("Paciente", "Paciente");
                dgv.Columns.Add("Ambulatorio", "Ambulatório");
                dgv.Columns.Add("Data", "Data");
                dgv.Columns.Add("Horario", "Horário");
                foreach (var c in ConsultaRepository.Listar())
                    dgv.Rows.Add(c.Id, c.NomeMedico, c.NomePaciente, c.NumeroAmbulatorio, c.Data.ToShortDateString(), c.Horario.ToString(@"hh\:mm"));
                break;
        }
    }
}
