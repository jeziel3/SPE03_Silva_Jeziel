namespace TallerPractico_TreeView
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
            tvAsignaturas = new TreeView();
            txtAsignaturas = new TextBox();
            btnAgregar = new Button();
            btnExpandir = new Button();
            btnContraer = new Button();
            lblSeleccion = new Label();
            lblNombre = new Label();
            btnRaiz = new Button();
            SuspendLayout();
            // 
            // tvAsignaturas
            // 
            tvAsignaturas.Location = new Point(98, 55);
            tvAsignaturas.Name = "tvAsignaturas";
            tvAsignaturas.Size = new Size(295, 156);
            tvAsignaturas.TabIndex = 0;
            tvAsignaturas.AfterSelect += tvAsignaturas_AfterSelect;
            tvAsignaturas.Click += tvAsignaturas_Click;
            // 
            // txtAsignaturas
            // 
            txtAsignaturas.Location = new Point(442, 55);
            txtAsignaturas.Name = "txtAsignaturas";
            txtAsignaturas.Size = new Size(289, 23);
            txtAsignaturas.TabIndex = 1;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(442, 140);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 2;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnExpandir
            // 
            btnExpandir.Location = new Point(549, 140);
            btnExpandir.Name = "btnExpandir";
            btnExpandir.Size = new Size(75, 23);
            btnExpandir.TabIndex = 3;
            btnExpandir.Text = "Expandir";
            btnExpandir.UseVisualStyleBackColor = true;
            btnExpandir.Click += btnExpandir_Click;
            // 
            // btnContraer
            // 
            btnContraer.Location = new Point(656, 140);
            btnContraer.Name = "btnContraer";
            btnContraer.Size = new Size(75, 23);
            btnContraer.TabIndex = 4;
            btnContraer.Text = "Contraer";
            btnContraer.UseVisualStyleBackColor = true;
            btnContraer.Click += btnContraer_Click;
            // 
            // lblSeleccion
            // 
            lblSeleccion.AutoSize = true;
            lblSeleccion.Location = new Point(134, 237);
            lblSeleccion.Name = "lblSeleccion";
            lblSeleccion.Size = new Size(133, 15);
            lblSeleccion.TabIndex = 5;
            lblSeleccion.Text = "Elemento Seleccionado:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(134, 284);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(123, 15);
            lblNombre.TabIndex = 6;
            lblNombre.Text = "Nombre del elemento";
            // 
            // btnRaiz
            // 
            btnRaiz.Location = new Point(442, 206);
            btnRaiz.Name = "btnRaiz";
            btnRaiz.Size = new Size(101, 23);
            btnRaiz.TabIndex = 7;
            btnRaiz.Text = "Agregar Raiz";
            btnRaiz.UseVisualStyleBackColor = true;
            btnRaiz.Click += btnRaiz_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1347, 606);
            Controls.Add(btnRaiz);
            Controls.Add(lblNombre);
            Controls.Add(lblSeleccion);
            Controls.Add(btnContraer);
            Controls.Add(btnExpandir);
            Controls.Add(btnAgregar);
            Controls.Add(txtAsignaturas);
            Controls.Add(tvAsignaturas);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TreeView tvAsignaturas;
        private TextBox txtAsignaturas;
        private Button btnAgregar;
        private Button btnExpandir;
        private Button btnContraer;
        private Label lblSeleccion;
        private Label lblNombre;
        private Button btnRaiz;
    }
}
