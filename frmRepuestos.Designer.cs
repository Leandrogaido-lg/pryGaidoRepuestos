namespace pryGaidoRepuestos
{
    partial class frmRepuestos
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
            groupBox1 = new GroupBox();
            lblOrigen = new Label();
            lblMarca = new Label();
            lblDescripcion = new Label();
            lblRepuesto = new Label();
            lblPrecio = new Label();
            btnAgregar = new Button();
            cbxOrigen = new ComboBox();
            txtDescripcion = new TextBox();
            cbxMarca = new ComboBox();
            mtbPrecio = new MaskedTextBox();
            mtbRepuestos = new MaskedTextBox();
            groupBox2 = new GroupBox();
            optImportado = new RadioButton();
            label5 = new Label();
            lblOrigen2 = new Label();
            optNacional = new RadioButton();
            cbxMarca2 = new ComboBox();
            ltbResultado = new ListBox();
            btnConsultar = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblOrigen);
            groupBox1.Controls.Add(lblMarca);
            groupBox1.Controls.Add(lblDescripcion);
            groupBox1.Controls.Add(lblRepuesto);
            groupBox1.Controls.Add(lblPrecio);
            groupBox1.Controls.Add(btnAgregar);
            groupBox1.Controls.Add(cbxOrigen);
            groupBox1.Controls.Add(txtDescripcion);
            groupBox1.Controls.Add(cbxMarca);
            groupBox1.Controls.Add(mtbPrecio);
            groupBox1.Controls.Add(mtbRepuestos);
            groupBox1.Location = new Point(50, 36);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(685, 181);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ingreso de Repuesto";
            // 
            // lblOrigen
            // 
            lblOrigen.AutoSize = true;
            lblOrigen.Location = new Point(362, 78);
            lblOrigen.Name = "lblOrigen";
            lblOrigen.Size = new Size(43, 15);
            lblOrigen.TabIndex = 13;
            lblOrigen.Text = "Origen";
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(26, 48);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(40, 15);
            lblMarca.TabIndex = 10;
            lblMarca.Text = "Marca";
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(26, 108);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(69, 15);
            lblDescripcion.TabIndex = 9;
            lblDescripcion.Text = "Descripcion";
            // 
            // lblRepuesto
            // 
            lblRepuesto.AutoSize = true;
            lblRepuesto.Location = new Point(26, 78);
            lblRepuesto.Name = "lblRepuesto";
            lblRepuesto.Size = new Size(86, 15);
            lblRepuesto.TabIndex = 8;
            lblRepuesto.Text = "Num Repuesto";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(26, 133);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(40, 15);
            lblPrecio.TabIndex = 7;
            lblPrecio.Text = "Precio";
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = SystemColors.ButtonShadow;
            btnAgregar.Location = new Point(446, 125);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(77, 23);
            btnAgregar.TabIndex = 6;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            // 
            // cbxOrigen
            // 
            cbxOrigen.FormattingEnabled = true;
            cbxOrigen.Items.AddRange(new object[] { "Importado", "Nacional" });
            cbxOrigen.Location = new Point(426, 75);
            cbxOrigen.Name = "cbxOrigen";
            cbxOrigen.Size = new Size(121, 23);
            cbxOrigen.TabIndex = 5;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(118, 105);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(121, 23);
            txtDescripcion.TabIndex = 4;
            // 
            // cbxMarca
            // 
            cbxMarca.FormattingEnabled = true;
            cbxMarca.Items.AddRange(new object[] { "Peugeot (P)", "Fiat (F)", "Renault (R)" });
            cbxMarca.Location = new Point(118, 45);
            cbxMarca.Name = "cbxMarca";
            cbxMarca.Size = new Size(121, 23);
            cbxMarca.TabIndex = 3;
            // 
            // mtbPrecio
            // 
            mtbPrecio.Location = new Point(118, 133);
            mtbPrecio.Mask = "000000";
            mtbPrecio.Name = "mtbPrecio";
            mtbPrecio.Size = new Size(121, 23);
            mtbPrecio.TabIndex = 1;
            // 
            // mtbRepuestos
            // 
            mtbRepuestos.Location = new Point(118, 76);
            mtbRepuestos.Mask = "000000";
            mtbRepuestos.Name = "mtbRepuestos";
            mtbRepuestos.Size = new Size(121, 23);
            mtbRepuestos.TabIndex = 2;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(optImportado);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(lblOrigen2);
            groupBox2.Controls.Add(optNacional);
            groupBox2.Controls.Add(cbxMarca2);
            groupBox2.Controls.Add(ltbResultado);
            groupBox2.Controls.Add(btnConsultar);
            groupBox2.Location = new Point(50, 240);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(685, 198);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Consulta de Repuestos";
            // 
            // optImportado
            // 
            optImportado.AutoSize = true;
            optImportado.Location = new Point(169, 99);
            optImportado.Name = "optImportado";
            optImportado.Size = new Size(81, 19);
            optImportado.TabIndex = 11;
            optImportado.TabStop = true;
            optImportado.Text = "Importado";
            optImportado.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(26, 48);
            label5.Name = "label5";
            label5.Size = new Size(40, 15);
            label5.TabIndex = 11;
            label5.Text = "Marca";
            // 
            // lblOrigen2
            // 
            lblOrigen2.AutoSize = true;
            lblOrigen2.Location = new Point(23, 99);
            lblOrigen2.Name = "lblOrigen2";
            lblOrigen2.Size = new Size(43, 15);
            lblOrigen2.TabIndex = 12;
            lblOrigen2.Text = "Origen";
            // 
            // optNacional
            // 
            optNacional.AutoSize = true;
            optNacional.Location = new Point(91, 99);
            optNacional.Name = "optNacional";
            optNacional.Size = new Size(72, 19);
            optNacional.TabIndex = 10;
            optNacional.TabStop = true;
            optNacional.Text = "Nacional";
            optNacional.UseVisualStyleBackColor = true;
            // 
            // cbxMarca2
            // 
            cbxMarca2.FormattingEnabled = true;
            cbxMarca2.Items.AddRange(new object[] { "P", "F", "R" });
            cbxMarca2.Location = new Point(91, 45);
            cbxMarca2.Name = "cbxMarca2";
            cbxMarca2.Size = new Size(121, 23);
            cbxMarca2.TabIndex = 9;
            // 
            // ltbResultado
            // 
            ltbResultado.FormattingEnabled = true;
            ltbResultado.ItemHeight = 15;
            ltbResultado.Location = new Point(328, 40);
            ltbResultado.Name = "ltbResultado";
            ltbResultado.Size = new Size(338, 109);
            ltbResultado.TabIndex = 8;
            // 
            // btnConsultar
            // 
            btnConsultar.BackColor = SystemColors.ButtonShadow;
            btnConsultar.Location = new Point(169, 145);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(75, 23);
            btnConsultar.TabIndex = 7;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = false;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // frmRepuestos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(754, 453);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmRepuestos";
            Text = "Gestion de Repuestos";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private MaskedTextBox mtbPrecio;
        private MaskedTextBox mtbRepuestos;
        private TextBox txtDescripcion;
        private ComboBox cbxMarca;
        private Button btnAgregar;
        private ComboBox cbxOrigen;
        private RadioButton optImportado;
        private RadioButton optNacional;
        private ComboBox cbxMarca2;
        private ListBox ltbResultado;
        private Button btnConsultar;
        private Label lblOrigen;
        private Label lblMarca;
        private Label lblDescripcion;
        private Label lblRepuesto;
        private Label lblPrecio;
        private Label label5;
        private Label lblOrigen2;
    }
}
