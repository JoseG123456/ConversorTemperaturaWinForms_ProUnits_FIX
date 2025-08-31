namespace ConversorTemperaturaWinForms_ProUnits_FIX
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtCelsius;
        private System.Windows.Forms.TextBox txtFahrenheit;
        private System.Windows.Forms.TextBox txtKelvin;
        private System.Windows.Forms.Button btnConvertir;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label lblCelsius;
        private System.Windows.Forms.Label lblFahrenheit;
        private System.Windows.Forms.Label lblKelvin;
        private System.Windows.Forms.ErrorProvider err;
        private System.Windows.Forms.ToolTip tips;
        private System.Windows.Forms.TableLayoutPanel tlp;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private System.Windows.Forms.ListBox lstHistorial;
        private System.Windows.Forms.GroupBox grpHistorial;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtCelsius = new System.Windows.Forms.TextBox();
            this.txtFahrenheit = new System.Windows.Forms.TextBox();
            this.txtKelvin = new System.Windows.Forms.TextBox();
            this.btnConvertir = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.lblCelsius = new System.Windows.Forms.Label();
            this.lblFahrenheit = new System.Windows.Forms.Label();
            this.lblKelvin = new System.Windows.Forms.Label();
            this.err = new System.Windows.Forms.ErrorProvider(this.components);
            this.tips = new System.Windows.Forms.ToolTip(this.components);
            this.tlp = new System.Windows.Forms.TableLayoutPanel();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.lstHistorial = new System.Windows.Forms.ListBox();
            this.grpHistorial = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.err)).BeginInit();
            this.tlp.SuspendLayout();
            this.flowButtons.SuspendLayout();
            this.grpHistorial.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtCelsius
            // 
            this.txtCelsius.Location = new System.Drawing.Point(107, 3);
            this.txtCelsius.Name = "txtCelsius";
            this.txtCelsius.Size = new System.Drawing.Size(90, 27);
            this.txtCelsius.TabIndex = 1;
            this.txtCelsius.TextChanged += new System.EventHandler(this.Any_TextChanged);
            this.txtCelsius.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.OnlyNumeric_KeyPress);
            // 
            // txtFahrenheit
            // 
            this.txtFahrenheit.Location = new System.Drawing.Point(107, 36);
            this.txtFahrenheit.Name = "txtFahrenheit";
            this.txtFahrenheit.Size = new System.Drawing.Size(90, 27);
            this.txtFahrenheit.TabIndex = 3;
            this.txtFahrenheit.TextChanged += new System.EventHandler(this.Any_TextChanged);
            this.txtFahrenheit.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.OnlyNumeric_KeyPress);
            // 
            // txtKelvin
            // 
            this.txtKelvin.Location = new System.Drawing.Point(107, 69);
            this.txtKelvin.Name = "txtKelvin";
            this.txtKelvin.Size = new System.Drawing.Size(90, 27);
            this.txtKelvin.TabIndex = 5;
            this.txtKelvin.TextChanged += new System.EventHandler(this.Any_TextChanged);
            this.txtKelvin.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.OnlyNumeric_KeyPress);
            // 
            // btnConvertir
            // 
            this.btnConvertir.Enabled = false;
            this.btnConvertir.Location = new System.Drawing.Point(3, 3);
            this.btnConvertir.Name = "btnConvertir";
            this.btnConvertir.Size = new System.Drawing.Size(75, 23);
            this.btnConvertir.TabIndex = 0;
            this.btnConvertir.Text = "Convertir";
            this.btnConvertir.Click += new System.EventHandler(this.btnConvertir_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(84, 3);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(75, 23);
            this.btnLimpiar.TabIndex = 1;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // lblCelsius
            // 
            this.lblCelsius.AutoSize = true;
            this.lblCelsius.Location = new System.Drawing.Point(3, 0);
            this.lblCelsius.Name = "lblCelsius";
            this.lblCelsius.Size = new System.Drawing.Size(77, 20);
            this.lblCelsius.TabIndex = 0;
            this.lblCelsius.Text = "Celsius (C)";
            // 
            // lblFahrenheit
            // 
            this.lblFahrenheit.AutoSize = true;
            this.lblFahrenheit.Location = new System.Drawing.Point(3, 33);
            this.lblFahrenheit.Name = "lblFahrenheit";
            this.lblFahrenheit.Size = new System.Drawing.Size(98, 20);
            this.lblFahrenheit.TabIndex = 2;
            this.lblFahrenheit.Text = "Fahrenheit (F)";
            // 
            // lblKelvin
            // 
            this.lblKelvin.AutoSize = true;
            this.lblKelvin.Location = new System.Drawing.Point(3, 66);
            this.lblKelvin.Name = "lblKelvin";
            this.lblKelvin.Size = new System.Drawing.Size(72, 20);
            this.lblKelvin.TabIndex = 4;
            this.lblKelvin.Text = "Kelvin (K)";
            // 
            // err
            // 
            this.err.ContainerControl = this;
            // 
            // tlp
            // 
            this.tlp.ColumnCount = 2;
            this.tlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp.Controls.Add(this.lblCelsius, 0, 0);
            this.tlp.Controls.Add(this.txtCelsius, 1, 0);
            this.tlp.Controls.Add(this.lblFahrenheit, 0, 1);
            this.tlp.Controls.Add(this.txtFahrenheit, 1, 1);
            this.tlp.Controls.Add(this.lblKelvin, 0, 2);
            this.tlp.Controls.Add(this.txtKelvin, 1, 2);
            this.tlp.Controls.Add(this.flowButtons, 0, 3);
            this.tlp.Dock = System.Windows.Forms.DockStyle.Left;
            this.tlp.Location = new System.Drawing.Point(16, 16);
            this.tlp.Margin = new System.Windows.Forms.Padding(0);
            this.tlp.Name = "tlp";
            this.tlp.RowCount = 4;
            this.tlp.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlp.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlp.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlp.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlp.Size = new System.Drawing.Size(200, 228);
            this.tlp.TabIndex = 1;
            // 
            // flowButtons
            // 
            this.flowButtons.AutoSize = true;
            this.tlp.SetColumnSpan(this.flowButtons, 2);
            this.flowButtons.Controls.Add(this.btnConvertir);
            this.flowButtons.Controls.Add(this.btnLimpiar);
            this.flowButtons.Location = new System.Drawing.Point(3, 102);
            this.flowButtons.Name = "flowButtons";
            this.flowButtons.Size = new System.Drawing.Size(162, 29);
            this.flowButtons.TabIndex = 6;
            // 
            // lstHistorial
            // 
            this.lstHistorial.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstHistorial.ItemHeight = 20;
            this.lstHistorial.Location = new System.Drawing.Point(3, 23);
            this.lstHistorial.Name = "lstHistorial";
            this.lstHistorial.Size = new System.Drawing.Size(234, 202);
            this.lstHistorial.TabIndex = 0;
            this.lstHistorial.SelectedIndexChanged += new System.EventHandler(this.lstHistorial_SelectedIndexChanged);
            // 
            // grpHistorial
            // 
            this.grpHistorial.Controls.Add(this.lstHistorial);
            this.grpHistorial.Dock = System.Windows.Forms.DockStyle.Right;
            this.grpHistorial.Location = new System.Drawing.Point(304, 16);
            this.grpHistorial.Name = "grpHistorial";
            this.grpHistorial.Size = new System.Drawing.Size(240, 228);
            this.grpHistorial.TabIndex = 0;
            this.grpHistorial.TabStop = false;
            this.grpHistorial.Text = "Historial";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(560, 260);
            this.Controls.Add(this.grpHistorial);
            this.Controls.Add(this.tlp);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Conversor de Temperatura";
            ((System.ComponentModel.ISupportInitialize)(this.err)).EndInit();
            this.tlp.ResumeLayout(false);
            this.tlp.PerformLayout();
            this.flowButtons.ResumeLayout(false);
            this.grpHistorial.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
