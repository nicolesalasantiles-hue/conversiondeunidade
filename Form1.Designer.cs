namespace conversiondeunidade
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtCantidad = new TextBox();
            label3 = new Label();
            cmbConversion = new ComboBox();
            btnConvertir = new Button();
            lblResultado = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(200, 212);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 7;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(162, 62);
            label2.Name = "label2";
            label2.Size = new Size(122, 15);
            label2.TabIndex = 9;
            label2.Text = "\"cantidad a convertir\"";
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(175, 80);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(100, 23);
            txtCantidad.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(171, 116);
            label3.Name = "label3";
            label3.Size = new Size(118, 15);
            label3.TabIndex = 11;
            label3.Text = "\"Tipo de conversion\"";
            // 
            // cmbConversion
            // 
            cmbConversion.FormattingEnabled = true;
            cmbConversion.Items.AddRange(new object[] { "Km a Millas", "", "Millas a Km", "", "°C a °F", "", "°F a °C" });
            cmbConversion.Location = new Point(163, 143);
            cmbConversion.Name = "cmbConversion";
            cmbConversion.Size = new Size(121, 23);
            cmbConversion.TabIndex = 12;
            // 
            // btnConvertir
            // 
            btnConvertir.Location = new Point(184, 186);
            btnConvertir.Name = "btnConvertir";
            btnConvertir.Size = new Size(75, 23);
            btnConvertir.TabIndex = 13;
            btnConvertir.Text = "\"Convertir\"";
            btnConvertir.UseVisualStyleBackColor = true;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(206, 225);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(28, 15);
            lblResultado.TabIndex = 14;
            lblResultado.Text = "0.00";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResultado);
            Controls.Add(btnConvertir);
            Controls.Add(cmbConversion);
            Controls.Add(label3);
            Controls.Add(txtCantidad);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "LblResultado";
            Load += textBox2_TextChanged;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label2;
        private TextBox txtCantidad;
        private Label label3;
        private ComboBox cmbConversion;
        private Button btnConvertir;
        private Label lblResultado;
    }
}
