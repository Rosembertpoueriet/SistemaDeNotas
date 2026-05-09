namespace SistemaDeNotas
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
            cboTipo = new ComboBox();
            btnEjecutar = new Button();
            txtNota = new TextBox();
            btnNota = new Button();
            listBox1 = new ListBox();
            progressBar1 = new ProgressBar();
            SuspendLayout();
            // 
            // cboTipo
            // 
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.FormattingEnabled = true;
            cboTipo.Items.AddRange(new object[] { "Ingresar nota", "Ver Reporte", "Estadisticas", "Limpiar todo" });
            cboTipo.Location = new Point(12, 12);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(121, 23);
            cboTipo.TabIndex = 0;
            cboTipo.SelectedIndexChanged += cboTipo_SelectedIndexChanged;
            // 
            // btnEjecutar
            // 
            btnEjecutar.Location = new Point(12, 41);
            btnEjecutar.Name = "btnEjecutar";
            btnEjecutar.Size = new Size(75, 23);
            btnEjecutar.TabIndex = 1;
            btnEjecutar.Text = "Ejecutar";
            btnEjecutar.UseVisualStyleBackColor = true;
            btnEjecutar.Click += btnEjecutar_Click;
            // 
            // txtNota
            // 
            txtNota.Location = new Point(110, 132);
            txtNota.Name = "txtNota";
            txtNota.Size = new Size(100, 23);
            txtNota.TabIndex = 2;
            txtNota.Text = "Nota";
            // 
            // btnNota
            // 
            btnNota.Location = new Point(2, 128);
            btnNota.Name = "btnNota";
            btnNota.Size = new Size(102, 28);
            btnNota.TabIndex = 3;
            btnNota.Text = "Ver Reporte";
            btnNota.UseVisualStyleBackColor = true;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(2, 162);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(244, 169);
            listBox1.TabIndex = 4;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(34, 104);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(350, 17);
            progressBar1.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(402, 343);
            Controls.Add(progressBar1);
            Controls.Add(listBox1);
            Controls.Add(btnNota);
            Controls.Add(txtNota);
            Controls.Add(btnEjecutar);
            Controls.Add(cboTipo);
            Name = "Form1";
            Text = "Sistema de Notas";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboTipo;
        private Button btnEjecutar;
        private TextBox txtNota;
        private Button btnNota;
        private ListBox listBox1;
        private ProgressBar progressBar1;
    }
}
