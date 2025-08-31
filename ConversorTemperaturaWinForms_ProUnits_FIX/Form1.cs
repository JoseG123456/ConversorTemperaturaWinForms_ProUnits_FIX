using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ConversorTemperaturaWinForms_ProUnits_FIX
{
    public partial class Form1 : Form
    {
        const double EPS = 1e-6;
        static readonly Regex rxNum = new Regex(@"[-+]?\d+(?:[.,]\d+)?", RegexOptions.Compiled);

        public Form1()
        {
            InitializeComponent();
            this.AcceptButton = btnConvertir;
            this.CancelButton = btnLimpiar;
            tips.SetToolTip(txtCelsius, "Admite valores con unidades: 25, 25 C, 25°C");
            tips.SetToolTip(txtFahrenheit, "Admite 77, 77 F, 77°F");
            tips.SetToolTip(txtKelvin, "Admite 300, 300 K");
        }

        static class Temp
        {
            public static double CToF(double c) => c * 9.0 / 5.0 + 32.0;
            public static double CToK(double c) => c + 273.15;
            public static double FToC(double f) => (f - 32.0) * 5.0 / 9.0;
            public static double KToC(double k) => k - 273.15;
        }

        static bool TryExtractNumber(string s, out double v)
        {
            v = 0;
            if (string.IsNullOrWhiteSpace(s)) return false;
            var m = rxNum.Match(s.Trim());
            if (!m.Success) return false;
            var norm = m.Value.Replace(',', '.');
            return double.TryParse(norm, NumberStyles.Float, CultureInfo.InvariantCulture, out v);
        }

        private void OnlyNumeric_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar)) return;
            if (e.KeyChar == '.' || e.KeyChar == ',' || e.KeyChar == ' ' || e.KeyChar == '°') return;
            if (e.KeyChar == '-' || e.KeyChar == '+') return;
            char ch = char.ToUpperInvariant(e.KeyChar);
            if (ch == 'C' || ch == 'F' || ch == 'K') return;
            e.Handled = true;
        }

        private void Any_TextChanged(object sender, EventArgs e)
        {
            err.SetError((Control)sender, "");
            bool hasAny = TryExtractNumber(txtCelsius.Text, out _) ||
                          TryExtractNumber(txtFahrenheit.Text, out _) ||
                          TryExtractNumber(txtKelvin.Text, out _);
            btnConvertir.Enabled = hasAny;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCelsius.Clear();
            txtFahrenheit.Clear();
            txtKelvin.Clear();
            err.Clear();
            txtCelsius.Focus();
        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
            bool hasC = TryExtractNumber(txtCelsius.Text, out double C);
            bool hasF = TryExtractNumber(txtFahrenheit.Text, out double F);
            bool hasK = TryExtractNumber(txtKelvin.Text, out double K);

            int n = (hasC?1:0) + (hasF?1:0) + (hasK?1:0);
            if (n == 0)
            {
                MessageBox.Show("Debe ingresar datos numericos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (hasK && K < 0)
            {
                err.SetError(txtKelvin, "Kelvin no puede ser negativo.");
                return;
            }

            if (n == 1)
            {
                if (hasC) { F = Temp.CToF(C); K = Temp.CToK(C); }
                else if (hasF) { C = Temp.FToC(F); K = Temp.CToK(C); }
                else { C = Temp.KToC(K); F = Temp.CToF(C); }
                PaintOut(C, F, K);
                AddHistory(C, F, K);
                return;
            }

            if (n == 2)
            {
                if (hasC && hasF)
                {
                    double c2 = Temp.FToC(F);
                    if (Math.Abs(c2 - C) > EPS) { MessageBox.Show("Celsius y Fahrenheit no coinciden.", "Aviso"); return; }
                    K = Temp.CToK(C);
                }
                else if (hasC && hasK)
                {
                    double c2 = Temp.KToC(K);
                    if (Math.Abs(c2 - C) > EPS) { MessageBox.Show("Celsius y Kelvin no coinciden.", "Aviso"); return; }
                    F = Temp.CToF(C);
                }
                else
                {
                    double c2 = Temp.KToC(K);
                    double f2 = Temp.CToF(c2);
                    if (Math.Abs(f2 - F) > EPS) { MessageBox.Show("Fahrenheit y Kelvin no coinciden.", "Aviso"); return; }
                    C = c2;
                }
                PaintOut(C, F, K);
                AddHistory(C, F, K);
                return;
            }

            double cFromF = Temp.FToC(F);
            double cFromK = Temp.KToC(K);
            if (Math.Abs(cFromF - C) > EPS || Math.Abs(cFromK - C) > EPS)
            { MessageBox.Show("Los tres valores no son consistentes.", "Aviso"); return; }
            PaintOut(C, F, K);
            AddHistory(C, F, K);
        }

        void PaintOut(double C, double F, double K)
        {
            var fmt = "0.####";
            txtCelsius.Text = C.ToString(fmt, CultureInfo.InvariantCulture) + " C";
            txtFahrenheit.Text = F.ToString(fmt, CultureInfo.InvariantCulture) + " F";
            txtKelvin.Text = K.ToString(fmt, CultureInfo.InvariantCulture) + " K";
        }

        void AddHistory(double C, double F, double K)
        {
            lstHistorial.Items.Insert(0, $"C={C:0.####}  F={F:0.####}  K={K:0.####}");
            if (lstHistorial.Items.Count > 50) lstHistorial.Items.RemoveAt(50);
        }

        private void lstHistorial_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
