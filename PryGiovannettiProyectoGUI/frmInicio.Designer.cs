namespace PryGiovannettiProyectoGUI
{
    partial class FrmRegistro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRegistro));
            lblNombre = new Label();
            txtNombre = new TextBox();
            btnAceptar = new Button();
            lblResultado = new Label();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(53, 73);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(175, 25);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Ingrese Su Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(39, 112);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(198, 27);
            txtNombre.TabIndex = 1;
            // 
            // btnAceptar
            // 
            btnAceptar.BackColor = SystemColors.ActiveCaption;
            btnAceptar.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAceptar.ForeColor = Color.Black;
            btnAceptar.Location = new Point(82, 154);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(109, 44);
            btnAceptar.TabIndex = 2;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = false;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.BackColor = Color.SkyBlue;
            lblResultado.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultado.Location = new Point(39, 220);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(24, 23);
            lblResultado.TabIndex = 3;
            lblResultado.Text = "--";
            // 
            // FrmRegistro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(285, 262);
            Controls.Add(lblResultado);
            Controls.Add(btnAceptar);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmRegistro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mi Primer Formulario";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private TextBox txtNombre;
        private Button btnAceptar;
        private Label lblResultado;
    }
}
