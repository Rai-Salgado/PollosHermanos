namespace PollosHermanosV2
{
    partial class ManagerActualizar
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
            panel2 = new Panel();
            txtSt = new TextBox();
            txtID = new TextBox();
            label3 = new Label();
            label2 = new Label();
            lblNP = new Label();
            txtN = new TextBox();
            txtP = new TextBox();
            lblPP = new Label();
            panel1 = new Panel();
            btnUpdate = new Button();
            label1 = new Label();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(txtSt);
            panel2.Controls.Add(txtID);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(lblNP);
            panel2.Controls.Add(txtN);
            panel2.Controls.Add(txtP);
            panel2.Controls.Add(lblPP);
            panel2.Location = new Point(211, 103);
            panel2.Name = "panel2";
            panel2.Size = new Size(367, 311);
            panel2.TabIndex = 15;
            // 
            // txtSt
            // 
            txtSt.Location = new Point(13, 254);
            txtSt.Name = "txtSt";
            txtSt.Size = new Size(125, 27);
            txtSt.TabIndex = 14;
            // 
            // txtID
            // 
            txtID.Enabled = false;
            txtID.Location = new Point(13, 49);
            txtID.Name = "txtID";
            txtID.Size = new Size(125, 27);
            txtID.TabIndex = 13;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 231);
            label3.Name = "label3";
            label3.Size = new Size(48, 20);
            label3.TabIndex = 12;
            label3.Text = "Stock:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 19);
            label2.Name = "label2";
            label2.Size = new Size(27, 20);
            label2.TabIndex = 11;
            label2.Text = "ID:";
            // 
            // lblNP
            // 
            lblNP.AutoSize = true;
            lblNP.Location = new Point(13, 91);
            lblNP.Name = "lblNP";
            lblNP.Size = new Size(67, 20);
            lblNP.TabIndex = 4;
            lblNP.Text = "Nombre:";
            // 
            // txtN
            // 
            txtN.Location = new Point(13, 114);
            txtN.Name = "txtN";
            txtN.Size = new Size(277, 27);
            txtN.TabIndex = 7;
            // 
            // txtP
            // 
            txtP.Location = new Point(13, 186);
            txtP.Name = "txtP";
            txtP.Size = new Size(125, 27);
            txtP.TabIndex = 10;
            // 
            // lblPP
            // 
            lblPP.AutoSize = true;
            lblPP.Location = new Point(13, 163);
            lblPP.Name = "lblPP";
            lblPP.Size = new Size(53, 20);
            lblPP.TabIndex = 5;
            lblPP.Text = "Precio:";
            // 
            // panel1
            // 
            panel1.Controls.Add(btnUpdate);
            panel1.Location = new Point(25, 103);
            panel1.Name = "panel1";
            panel1.Size = new Size(162, 93);
            panel1.TabIndex = 14;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(18, 19);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(125, 57);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Actualizar";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(43, 20);
            label1.Name = "label1";
            label1.Size = new Size(454, 46);
            label1.TabIndex = 13;
            label1.Text = "Ventana de Actualizaciones";
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // ManagerActualizar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label1);
            Name = "ManagerActualizar";
            Text = "ManagerActualizar";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel2;
        private Label lblNP;
        private TextBox txtN;
        private TextBox txtP;
        private Label lblPP;
        private Panel panel1;
        private Button btnUpdate;
        private Label label1;
        private TextBox txtID;
        private Label label3;
        private Label label2;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private TextBox txtSt;
    }
}