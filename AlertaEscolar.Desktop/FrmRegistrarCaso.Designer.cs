namespace AlertaEscolar.Desktop
{
    partial class FrmRegistrarCaso
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblTituloCaso = new Label();
            txtTituloCaso = new TextBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            btnGuardar = new Button();
            lblNombreEstudiante = new Label();
            lblSegundoApellidoEstudiante = new Label();
            txtNombreEstudiante = new TextBox();
            txtSegundoApellidoEstudiante = new TextBox();
            txtPrimerApellidoEstudiante = new TextBox();
            btnCancelar = new Button();
            lblPrimerApellidoEstudiante = new Label();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.MidnightBlue;
            lblTitulo.Location = new Point(30, 25);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(253, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Registrar nuevo caso";
            // 
            // lblTituloCaso
            // 
            lblTituloCaso.AutoSize = true;
            lblTituloCaso.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloCaso.Location = new Point(30, 100);
            lblTituloCaso.Name = "lblTituloCaso";
            lblTituloCaso.Size = new Size(114, 20);
            lblTituloCaso.TabIndex = 1;
            lblTituloCaso.Text = "Título del caso:";
            // 
            // txtTituloCaso
            // 
            txtTituloCaso.BorderStyle = BorderStyle.FixedSingle;
            txtTituloCaso.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTituloCaso.Location = new Point(30, 130);
            txtTituloCaso.MaxLength = 150;
            txtTituloCaso.Name = "txtTituloCaso";
            txtTituloCaso.Size = new Size(780, 27);
            txtTituloCaso.TabIndex = 2;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescripcion.Location = new Point(30, 395);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(154, 20);
            lblDescripcion.TabIndex = 3;
            lblDescripcion.Text = "Descripción del caso:";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(30, 427);
            txtDescripcion.MaxLength = 2000;
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.Size = new Size(780, 180);
            txtDescripcion.TabIndex = 10;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.SteelBlue;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(648, 636);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(160, 45);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar caso";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // lblNombreEstudiante
            // 
            lblNombreEstudiante.AutoSize = true;
            lblNombreEstudiante.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            lblNombreEstudiante.Location = new Point(30, 184);
            lblNombreEstudiante.Name = "lblNombreEstudiante";
            lblNombreEstudiante.Size = new Size(174, 20);
            lblNombreEstudiante.TabIndex = 3;
            lblNombreEstudiante.Text = "Nombre del estudiante:";
            // 
            // lblSegundoApellidoEstudiante
            // 
            lblSegundoApellidoEstudiante.AutoSize = true;
            lblSegundoApellidoEstudiante.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSegundoApellidoEstudiante.Location = new Point(30, 319);
            lblSegundoApellidoEstudiante.Name = "lblSegundoApellidoEstudiante";
            lblSegundoApellidoEstudiante.Size = new Size(311, 20);
            lblSegundoApellidoEstudiante.TabIndex = 9;
            lblSegundoApellidoEstudiante.Text = "Segundo apellido del estudiante (opcional):";
            // 
            // txtNombreEstudiante
            // 
            txtNombreEstudiante.BorderStyle = BorderStyle.FixedSingle;
            txtNombreEstudiante.Font = new Font("Segoe UI", 10.8F);
            txtNombreEstudiante.Location = new Point(30, 207);
            txtNombreEstudiante.MaxLength = 100;
            txtNombreEstudiante.Name = "txtNombreEstudiante";
            txtNombreEstudiante.Size = new Size(780, 27);
            txtNombreEstudiante.TabIndex = 4;
            // 
            // txtSegundoApellidoEstudiante
            // 
            txtSegundoApellidoEstudiante.Location = new Point(30, 342);
            txtSegundoApellidoEstudiante.MaxLength = 100;
            txtSegundoApellidoEstudiante.Name = "txtSegundoApellidoEstudiante";
            txtSegundoApellidoEstudiante.Size = new Size(780, 26);
            txtSegundoApellidoEstudiante.TabIndex = 8;
            // 
            // txtPrimerApellidoEstudiante
            // 
            txtPrimerApellidoEstudiante.Location = new Point(30, 275);
            txtPrimerApellidoEstudiante.MaxLength = 100;
            txtPrimerApellidoEstudiante.Name = "txtPrimerApellidoEstudiante";
            txtPrimerApellidoEstudiante.Size = new Size(780, 26);
            txtPrimerApellidoEstudiante.TabIndex = 6;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Gainsboro;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(459, 636);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(160, 45);
            btnCancelar.TabIndex = 12;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblPrimerApellidoEstudiante
            // 
            lblPrimerApellidoEstudiante.AutoSize = true;
            lblPrimerApellidoEstudiante.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrimerApellidoEstudiante.Location = new Point(30, 252);
            lblPrimerApellidoEstudiante.Name = "lblPrimerApellidoEstudiante";
            lblPrimerApellidoEstudiante.Size = new Size(222, 20);
            lblPrimerApellidoEstudiante.TabIndex = 5;
            lblPrimerApellidoEstudiante.Text = "Primer apellido del estudiante:";
            // 
            // FrmRegistrarCaso
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(936, 719);
            Controls.Add(txtPrimerApellidoEstudiante);
            Controls.Add(txtSegundoApellidoEstudiante);
            Controls.Add(txtNombreEstudiante);
            Controls.Add(lblSegundoApellidoEstudiante);
            Controls.Add(lblPrimerApellidoEstudiante);
            Controls.Add(lblNombreEstudiante);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(txtDescripcion);
            Controls.Add(lblDescripcion);
            Controls.Add(txtTituloCaso);
            Controls.Add(lblTituloCaso);
            Controls.Add(lblTitulo);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmRegistrarCaso";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Alerta Escolar - Registrar caso";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblTituloCaso;
        private TextBox txtTituloCaso;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private Button btnGuardar;
        private Button btnCancelar;
        private Label lblPrimerApellidoEstudiante;
        private Label lblNombreEstudiante;
        private Label lblSegundoApellidoEstudiante;
        private TextBox txtNombreEstudiante;
        private TextBox txtSegundoApellidoEstudiante;
        private TextBox txtPrimerApellidoEstudiante;
    }
}