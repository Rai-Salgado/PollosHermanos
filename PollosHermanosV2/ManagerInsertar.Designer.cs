namespace PollosHermanosV2
{
    partial class ManagerInsertar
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
            label1 = new Label();
            btnIP = new Button();
            button2 = new Button();
            lblNP = new Label();
            lblPP = new Label();
            txtN = new TextBox();
            txtP = new TextBox();
            panel1 = new Panel();
            panel2 = new Panel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(43, 9);
            label1.Name = "label1";
            label1.Size = new Size(387, 46);
            label1.TabIndex = 0;
            label1.Text = "Ventana de Inserciones";
            // 
            // btnIP
            // 
            btnIP.Location = new Point(18, 18);
            btnIP.Name = "btnIP";
            btnIP.Size = new Size(125, 57);
            btnIP.TabIndex = 1;
            btnIP.Text = "Nuevo Producto";
            btnIP.UseVisualStyleBackColor = true;
            btnIP.Click += btnIP_Click;
            // 
            // button2
            // 
            button2.Location = new Point(18, 91);
            button2.Name = "button2";
            button2.Size = new Size(125, 57);
            button2.TabIndex = 2;
            button2.Text = "Nuevo Complemento";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // lblNP
            // 
            lblNP.AutoSize = true;
            lblNP.Location = new Point(15, 11);
            lblNP.Name = "lblNP";
            lblNP.Size = new Size(67, 20);
            lblNP.TabIndex = 4;
            lblNP.Text = "Nombre:";
            // 
            // lblPP
            // 
            lblPP.AutoSize = true;
            lblPP.Location = new Point(15, 73);
            lblPP.Name = "lblPP";
            lblPP.Size = new Size(53, 20);
            lblPP.TabIndex = 5;
            lblPP.Text = "Precio:";
            // 
            // txtN
            // 
            txtN.Location = new Point(15, 34);
            txtN.Name = "txtN";
            txtN.Size = new Size(277, 27);
            txtN.TabIndex = 7;
            // 
            // txtP
            // 
            txtP.Location = new Point(15, 96);
            txtP.Name = "txtP";
            txtP.Size = new Size(125, 27);
            txtP.TabIndex = 10;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnIP);
            panel1.Controls.Add(button2);
            panel1.Location = new Point(25, 92);
            panel1.Name = "panel1";
            panel1.Size = new Size(162, 172);
            panel1.TabIndex = 11;
            // 
            // panel2
            // 
            panel2.Controls.Add(lblNP);
            panel2.Controls.Add(txtN);
            panel2.Controls.Add(txtP);
            panel2.Controls.Add(lblPP);
            panel2.Location = new Point(211, 92);
            panel2.Name = "panel2";
            panel2.Size = new Size(310, 161);
            panel2.TabIndex = 12;
            // 
            // ManagerInsertar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(544, 345);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label1);
            Name = "ManagerInsertar";
            Text = "ManagerInsertar";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnIP;
        private Button button2;
        private Label lblNP;
        private Label lblPP;
        private TextBox txtN;
        private TextBox txtP;
        private Panel panel1;
        private Panel panel2;
    }
}