namespace ProjetoLB;

partial class FormPrincipal
{
    private System.ComponentModel.IContainer? components;
    private Button? btnCadastroMedicos;
    private Button? btnCadastroPacientes;
    private Button? btnCadastroAmbulatorios;
    private Button? btnCadastroDepartamentos;
    private Button? btnCadastroFuncionarios;
    private Button? btnCadastroConsultas;
    private Button? btnConsultasIndividuais;
    private Button? btnRemarcacaoRemocao;
    private Button? btnRelatorios;
    private Button? btnMedicoAmbulatorio;

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.Text = "Projeto LB - Cadastro e Consultas Médicas";
        this.Size = new Size(500, 458);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;

        var lblTitulo = new Label
        {
            Text = "Menu Principal",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Location = new Point(20, 20),
            AutoSize = true
        };

        var y = 60;
        const int dy = 38;

        btnCadastroMedicos = new Button
        {
            Text = "Cadastro de Médicos",
            Location = new Point(20, y),
            Size = new Size(220, 32)
        };
        btnCadastroMedicos.Click += btnCadastroMedicos_Click;
        y += dy;

        btnCadastroPacientes = new Button
        {
            Text = "Cadastro de Pacientes",
            Location = new Point(20, y),
            Size = new Size(220, 32)
        };
        btnCadastroPacientes.Click += btnCadastroPacientes_Click;
        y += dy;

        btnCadastroAmbulatorios = new Button
        {
            Text = "Cadastro de Ambulatórios",
            Location = new Point(20, y),
            Size = new Size(220, 32)
        };
        btnCadastroAmbulatorios.Click += btnCadastroAmbulatorios_Click;
        y += dy;

        btnCadastroDepartamentos = new Button
        {
            Text = "Cadastro de Departamentos",
            Location = new Point(20, y),
            Size = new Size(220, 32)
        };
        btnCadastroDepartamentos.Click += btnCadastroDepartamentos_Click;
        y += dy;

        btnCadastroFuncionarios = new Button
        {
            Text = "Cadastro de Funcionários",
            Location = new Point(20, y),
            Size = new Size(220, 32)
        };
        btnCadastroFuncionarios.Click += btnCadastroFuncionarios_Click;
        y += dy;

        btnCadastroConsultas = new Button
        {
            Text = "Cadastro de Consultas",
            Location = new Point(20, y),
            Size = new Size(220, 32)
        };
        btnCadastroConsultas.Click += btnCadastroConsultas_Click;
        y += dy;

        btnConsultasIndividuais = new Button
        {
            Text = "Consultas Individuais",
            Location = new Point(20, y),
            Size = new Size(220, 32)
        };
        btnConsultasIndividuais.Click += btnConsultasIndividuais_Click;
        y += dy;

        btnRemarcacaoRemocao = new Button
        {
            Text = "Remarcação e Remoção de Consultas",
            Location = new Point(20, y),
            Size = new Size(220, 32)
        };
        btnRemarcacaoRemocao.Click += btnRemarcacaoRemocao_Click;
        y += dy;

        btnRelatorios = new Button
        {
            Text = "Relatórios",
            Location = new Point(20, y),
            Size = new Size(220, 32)
        };
        btnRelatorios.Click += btnRelatorios_Click;
        y += dy;

        btnMedicoAmbulatorio = new Button
        {
            Text = "Médico atende em Ambulatório",
            Location = new Point(20, y),
            Size = new Size(220, 32)
        };
        btnMedicoAmbulatorio.Click += btnMedicoAmbulatorio_Click;

        Controls.Add(lblTitulo);
        Controls.Add(btnCadastroMedicos);
        Controls.Add(btnCadastroPacientes);
        Controls.Add(btnCadastroAmbulatorios);
        Controls.Add(btnCadastroDepartamentos);
        Controls.Add(btnCadastroFuncionarios);
        Controls.Add(btnCadastroConsultas);
        Controls.Add(btnConsultasIndividuais);
        Controls.Add(btnRemarcacaoRemocao);
        Controls.Add(btnRelatorios);
        Controls.Add(btnMedicoAmbulatorio);
    }
}
