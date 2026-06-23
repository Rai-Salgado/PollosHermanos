
namespace PollosHermanosV2
{
    partial class Admin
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            btnCU = new Button();
            btnCP = new Button();
            dgvConsultas = new DataGridView();
            conexionDBBindingSource = new BindingSource(components);
            btnCCl = new Button();
            label2 = new Label();
            btnRV = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvConsultas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)conexionDBBindingSource).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(321, 23);
            label1.Name = "label1";
            label1.Size = new Size(324, 37);
            label1.TabIndex = 1;
            label1.Text = "Ventana Administración";
            // 
            // btnCU
            // 
            btnCU.Location = new Point(48, 212);
            btnCU.Name = "btnCU";
            btnCU.Size = new Size(119, 68);
            btnCU.TabIndex = 2;
            btnCU.Text = "Consultar Usuarios";
            btnCU.UseVisualStyleBackColor = true;
            btnCU.Click += btnCU_Click;
            // 
            // btnCP
            // 
            btnCP.Location = new Point(48, 370);
            btnCP.Name = "btnCP";
            btnCP.Size = new Size(119, 68);
            btnCP.TabIndex = 3;
            btnCP.Text = "Consultar Pedidos";
            btnCP.UseVisualStyleBackColor = true;
            btnCP.Click += btnCP_Click;
            // 
            // dgvConsultas
            // 
            dgvConsultas.AutoGenerateColumns = false;
            dgvConsultas.BackgroundColor = SystemColors.Control;
            dgvConsultas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConsultas.DataSource = conexionDBBindingSource;
            dgvConsultas.Location = new Point(220, 80);
            dgvConsultas.Name = "dgvConsultas";
            dgvConsultas.RightToLeft = RightToLeft.No;
            dgvConsultas.RowHeadersWidth = 51;
            dgvConsultas.RowTemplate.Height = 29;
            dgvConsultas.Size = new Size(709, 458);
            dgvConsultas.TabIndex = 4;
            // 
            // conexionDBBindingSource
            // 
            conexionDBBindingSource.DataSource = typeof(ConexionDB);
            // 
            // btnCCl
            // 
            btnCCl.Location = new Point(48, 113);
            btnCCl.Name = "btnCCl";
            btnCCl.Size = new Size(119, 68);
            btnCCl.TabIndex = 5;
            btnCCl.Text = "Consultar Clientes";
            btnCCl.UseVisualStyleBackColor = true;
            btnCCl.Click += btnCCl_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(12, 347);
            label2.Name = "label2";
            label2.Size = new Size(188, 20);
            label2.TabIndex = 6;
            label2.Text = "Administración de Ventas";
            label2.Click += label2_Click;
            // 
            // btnRV
            // 
            btnRV.Location = new Point(48, 462);
            btnRV.Name = "btnRV";
            btnRV.Size = new Size(119, 62);
            btnRV.TabIndex = 7;
            btnRV.Text = "Registro de Ventas";
            btnRV.UseVisualStyleBackColor = true;
            btnRV.Click += btnRV_Click;
            // 
            // Admin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSalmon;
            ClientSize = new Size(947, 550);
            Controls.Add(btnRV);
            Controls.Add(label2);
            Controls.Add(btnCCl);
            Controls.Add(dgvConsultas);
            Controls.Add(btnCP);
            Controls.Add(btnCU);
            Controls.Add(label1);
            Name = "Admin";
            Text = "Administracion";
            ((System.ComponentModel.ISupportInitialize)dgvConsultas).EndInit();
            ((System.ComponentModel.ISupportInitialize)conexionDBBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Button btnCU;
        private Button btnCP;
        private DataGridView dgvConsultas;
        private Button btnCCl;
        private Label label2;
        private Button btnRV;
        private BindingSource conexionDBBindingSource;
    }
}