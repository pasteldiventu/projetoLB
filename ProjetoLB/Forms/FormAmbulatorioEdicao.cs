using ProjetoLB.Data;
using ProjetoLB.Models;

namespace ProjetoLB.Forms;

public class FormAmbulatorioEdicao : Form
{
    private readonly Ambulatorio? _ambulatorio;
    private NumericUpDown numNumero, numCapacidade, numAndar;
    private Button btnSalvar, btnCancelar;

    public FormAmbulatorioEdicao(Ambulatorio? ambulatorio)
    {
        _ambulatorio = ambulatorio;
        Text = ambulatorio == null ? "Novo Ambulatório" : "Editar Ambulatório";
        Size = new Size(280, 180);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;

        var lblNum = new Label { Text = "Número:", Location = new Point(12, 16), AutoSize = true };
        numNumero = new NumericUpDown { Location = new Point(12, 34), Size = new Size(80, 23), Minimum = 1, Maximum = 9999, Value = 1, ReadOnly = _ambulatorio != null };
        if (ambulatorio != null) numNumero.Value = ambulatorio.Numero;

        var lblCap = new Label { Text = "Capacidade:", Location = new Point(12, 62), AutoSize = true };
        numCapacidade = new NumericUpDown { Location = new Point(12, 80), Size = new Size(80, 23), Minimum = 1, Maximum = 9999, Value = 10 };
        var lblAndar = new Label { Text = "Andar:", Location = new Point(120, 62), AutoSize = true };
        numAndar = new NumericUpDown { Location = new Point(120, 80), Size = new Size(80, 23), Minimum = 0, Maximum = 99, Value = 0 };
        if (ambulatorio != null) { numCapacidade.Value = ambulatorio.Capacidade; numAndar.Value = ambulatorio.Andar; }

        btnSalvar = new Button { Text = "Salvar", Location = new Point(12, 118), Size = new Size(80, 28), DialogResult = DialogResult.OK };
        btnCancelar = new Button { Text = "Cancelar", Location = new Point(98, 118), Size = new Size(80, 28), DialogResult = DialogResult.Cancel };
        AcceptButton = btnSalvar;
        CancelButton = btnCancelar;

        btnSalvar.Click += (_, _) =>
        {
            try
            {
                var a = new Ambulatorio { Numero = (int)numNumero.Value, Capacidade = (int)numCapacidade.Value, Andar = (int)numAndar.Value };
                if (_ambulatorio == null)
                    AmbulatorioRepository.Inserir(a);
                else
                    AmbulatorioRepository.Atualizar(a);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        };

        Controls.Add(lblNum);
        Controls.Add(numNumero);
        Controls.Add(lblCap);
        Controls.Add(numCapacidade);
        Controls.Add(lblAndar);
        Controls.Add(numAndar);
        Controls.Add(btnSalvar);
        Controls.Add(btnCancelar);
    }
}
