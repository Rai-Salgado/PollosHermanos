namespace PollosHermanosV2
{
    partial class Manager1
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
            btnS = new Button();
            label1 = new Label();
            btnI = new Button();
            btnU = new Button();
            btnD = new Button();
            dgvP = new DataGridView();
            conexionDBBindingSource = new BindingSource(components);
            label2 = new Label();
            label3 = new Label();
            dgvC = new DataGridView();
            conexionDBBindingSource1 = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)dgvP).BeginInit();
            ((System.ComponentModel.ISupportInitialize)conexionDBBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvC).BeginInit();
            ((System.ComponentModel.ISupportInitialize)conexionDBBindingSource1).BeginInit();
            SuspendLayout();
            // 
            // btnS
            // 
            btnS.Location = new Point(41, 113);
            btnS.Name = "btnS";
            btnS.Size = new Size(160, 86);
            btnS.TabIndex = 0;
            btnS.Text = "Consultar Productos";
            btnS.UseVisualStyleBackColor = true;
            btnS.Click += btnS_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(335, 9);
            label1.Name = "label1";
            label1.Size = new Size(468, 60);
            label1.TabIndex = 1;
            label1.Text = "Gestión de Productos";
            // 
            // btnI
            // 
            btnI.Location = new Point(41, 239);
            btnI.Name = "btnI";
            btnI.Size = new Size(160, 86);
            btnI.TabIndex = 2;
            btnI.Text = "Insertar";
            btnI.UseVisualStyleBackColor = true;
            btnI.Click += btnI_Click;
            // 
            // btnU
            // 
            btnU.Location = new Point(41, 364);
            btnU.Name = "btnU";
            btnU.Size = new Size(160, 86);
            btnU.TabIndex = 3;
            btnU.Text = "Actualizar";
            btnU.UseVisualStyleBackColor = true;
            btnU.Click += btnU_Click;
            // 
            // btnD
            // 
            btnD.Location = new Point(41, 498);
            btnD.Name = "btnD";
            btnD.Size = new Size(160, 86);
            btnD.TabIndex = 4;
            btnD.Text = "Eliminar Producto";
            btnD.UseVisualStyleBackColor = true;
            btnD.Click += btnD_Click;
            // 
            // dgvP
            // 
            dgvP.AutoGenerateColumns = false;
            dgvP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvP.DataSource = conexionDBBindingSource;
            dgvP.Location = new Point(269, 161);
            dgvP.Name = "dgvP";
            dgvP.RowHeadersWidth = 51;
            dgvP.RowTemplate.Height = 29;
            dgvP.Size = new Size(764, 182);
            dgvP.TabIndex = 5;
            // 
            // conexionDBBindingSource
            // 
            conexionDBBindingSource.DataSource = typeof(ConexionDB);
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(601, 113);
            label2.Name = "label2";
            label2.Size = new Size(133, 35);
            label2.TabIndex = 6;
            label2.Text = "Productos";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = SystemColors.Control;
            label3.Location = new Point(568, 385);
            label3.Name = "label3";
            label3.Size = new Size(194, 35);
            label3.TabIndex = 7;
            label3.Text = "Complementos";
            // 
            // dgvC
            // 
            dgvC.AutoGenerateColumns = false;
            dgvC.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvC.DataSource = conexionDBBindingSource1;
            dgvC.Location = new Point(269, 443);
            dgvC.Name = "dgvC";
            dgvC.RowHeadersWidth = 51;
            dgvC.RowTemplate.Height = 29;
            dgvC.Size = new Size(764, 188);
            dgvC.TabIndex = 8;
            // 
            // conexionDBBindingSource1
            // 
            conexionDBBindingSource1.DataSource = typeof(ConexionDB);
            // 
            // Manager1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSalmon;
            ClientSize = new Size(1063, 656);
            Controls.Add(dgvC);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dgvP);
            Controls.Add(btnD);
            Controls.Add(btnU);
            Controls.Add(btnI);
            Controls.Add(label1);
            Controls.Add(btnS);
            Name = "Manager1";
            Text = "Manager1";
            Load += Manager1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvP).EndInit();
            ((System.ComponentModel.ISupportInitialize)conexionDBBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvC).EndInit();
            ((System.ComponentModel.ISupportInitialize)conexionDBBindingSource1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnS;
        private Label label1;
        private Button btnI;
        private Button btnU;
        private Button btnD;
        private DataGridView dgvP;
        private BindingSource conexionDBBindingSource;
        private Label label2;
        private Label label3;
        private DataGridView dgvC;
        private BindingSource conexionDBBindingSource1;
    }
}