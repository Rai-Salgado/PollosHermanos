namespace PollosHermanosV2
{
    partial class NuevoPedido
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NuevoPedido));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            dgvProductos = new DataGridView();
            conexionDBBindingSource4 = new BindingSource(components);
            conexionDBBindingSource1 = new BindingSource(components);
            conexionDBBindingSource = new BindingSource(components);
            label3 = new Label();
            panel1 = new Panel();
            BtnBuscar = new Button();
            txtID = new TextBox();
            label9 = new Label();
            label8 = new Label();
            btnGuardar = new Button();
            txtTelefono = new TextBox();
            txtDomicilio = new TextBox();
            label7 = new Label();
            txtNombre = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            panel2 = new Panel();
            label10 = new Label();
            cbxPollo = new ComboBox();
            cbxComplemento = new ComboBox();
            label11 = new Label();
            dgvComplementos = new DataGridView();
            conexionDBBindingSource2 = new BindingSource(components);
            label12 = new Label();
            dgvResumenPedido = new DataGridView();
            label13 = new Label();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button1 = new Button();
            conexionDBBindingSource3 = new BindingSource(components);
            lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)conexionDBBindingSource4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)conexionDBBindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)conexionDBBindingSource).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvComplementos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)conexionDBBindingSource2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvResumenPedido).BeginInit();
            ((System.ComponentModel.ISupportInitialize)conexionDBBindingSource3).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(14, 16);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(118, 119);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.IndianRed;
            label1.Location = new Point(533, 32);
            label1.Name = "label1";
            label1.Size = new Size(350, 60);
            label1.TabIndex = 7;
            label1.Text = "NUEVO PEDIDO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(431, 185);
            label2.Name = "label2";
            label2.Size = new Size(361, 28);
            label2.TabIndex = 8;
            label2.Text = "1.Selecciona algunas de nuestras recetas";
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.AutoGenerateColumns = false;
            dgvProductos.BackgroundColor = Color.LightSalmon;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.DataSource = conexionDBBindingSource4;
            dgvProductos.GridColor = SystemColors.Control;
            dgvProductos.Location = new Point(414, 220);
            dgvProductos.Margin = new Padding(3, 4, 3, 4);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.RowHeadersWidth = 51;
            dgvProductos.RowTemplate.Height = 25;
            dgvProductos.Size = new Size(366, 136);
            dgvProductos.TabIndex = 9;
            dgvProductos.CellContentClick += dgvProductos_CellContentClick;
            // 
            // conexionDBBindingSource4
            // 
            conexionDBBindingSource4.DataSource = typeof(ConexionDB);
            // 
            // conexionDBBindingSource1
            // 
            conexionDBBindingSource1.DataSource = typeof(ConexionDB);
            // 
            // conexionDBBindingSource
            // 
            conexionDBBindingSource.DataSource = typeof(ConexionDB);
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            label3.ForeColor = Color.WhiteSmoke;
            label3.Location = new Point(477, 95);
            label3.Name = "label3";
            label3.Size = new Size(472, 28);
            label3.TabIndex = 10;
            label3.Text = "Bienvenido !! Sigue los pasos para formar tu pedido";
            // 
            // panel1
            // 
            panel1.BackColor = Color.IndianRed;
            panel1.Controls.Add(BtnBuscar);
            panel1.Controls.Add(txtID);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(btnGuardar);
            panel1.Controls.Add(txtTelefono);
            panel1.Controls.Add(txtDomicilio);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(txtNombre);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(14, 164);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(374, 568);
            panel1.TabIndex = 11;
            // 
            // BtnBuscar
            // 
            BtnBuscar.Location = new Point(302, 509);
            BtnBuscar.Margin = new Padding(3, 4, 3, 4);
            BtnBuscar.Name = "BtnBuscar";
            BtnBuscar.Size = new Size(45, 31);
            BtnBuscar.TabIndex = 11;
            BtnBuscar.Text = "🔍";
            BtnBuscar.UseVisualStyleBackColor = true;
            BtnBuscar.Click += BtnBuscar_Click;
            // 
            // txtID
            // 
            txtID.Location = new Point(249, 509);
            txtID.Margin = new Padding(3, 4, 3, 4);
            txtID.Name = "txtID";
            txtID.Size = new Size(45, 27);
            txtID.TabIndex = 10;
            txtID.KeyDown += textBox4_KeyDown;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point);
            label9.ForeColor = SystemColors.Control;
            label9.Location = new Point(95, 515);
            label9.Name = "label9";
            label9.Size = new Size(91, 20);
            label9.TabIndex = 9;
            label9.Text = "Ingresa tu ID";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point);
            label8.ForeColor = SystemColors.Control;
            label8.Location = new Point(25, 495);
            label8.Name = "label8";
            label8.Size = new Size(235, 20);
            label8.TabIndex = 8;
            label8.Text = "Ya te has registrado anteriormente?";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(121, 380);
            btnGuardar.Margin = new Padding(3, 4, 3, 4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(126, 67);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(75, 301);
            txtTelefono.Margin = new Padding(3, 4, 3, 4);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.PlaceholderText = "Telefono";
            txtTelefono.Size = new Size(229, 27);
            txtTelefono.TabIndex = 6;
            // 
            // txtDomicilio
            // 
            txtDomicilio.Location = new Point(75, 243);
            txtDomicilio.Margin = new Padding(3, 4, 3, 4);
            txtDomicilio.Name = "txtDomicilio";
            txtDomicilio.PlaceholderText = "Domicilio";
            txtDomicilio.Size = new Size(229, 27);
            txtDomicilio.TabIndex = 5;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point);
            label7.ForeColor = SystemColors.Control;
            label7.Location = new Point(174, 119);
            label7.Name = "label7";
            label7.Size = new Size(23, 20);
            label7.TabIndex = 4;
            label7.Text = ":D";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(75, 183);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Nombre";
            txtNombre.Size = new Size(229, 27);
            txtNombre.TabIndex = 3;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point);
            label6.ForeColor = SystemColors.Control;
            label6.Location = new Point(38, 99);
            label6.Name = "label6";
            label6.Size = new Size(331, 20);
            label6.TabIndex = 2;
            label6.Text = "Necesitamos tus datos en caso de futuras compras";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label5.ForeColor = Color.LightSalmon;
            label5.Location = new Point(121, 55);
            label5.Name = "label5";
            label5.Size = new Size(137, 28);
            label5.TabIndex = 1;
            label5.Text = "DEL USUARIO";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label4.ForeColor = Color.LightSalmon;
            label4.Location = new Point(149, 27);
            label4.Name = "label4";
            label4.Size = new Size(74, 28);
            label4.TabIndex = 0;
            label4.Text = "DATOS";
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkSalmon;
            panel2.Controls.Add(label1);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(pictureBox1);
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(1337, 149);
            panel2.TabIndex = 12;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label10.ForeColor = SystemColors.Control;
            label10.Location = new Point(480, 368);
            label10.Name = "label10";
            label10.Size = new Size(262, 28);
            label10.TabIndex = 13;
            label10.Text = "2.Elige cuantas piezas deseas";
            // 
            // cbxPollo
            // 
            cbxPollo.FormattingEnabled = true;
            cbxPollo.Items.AddRange(new object[] { "2", "4", "6", "10", "12", "16", "24" });
            cbxPollo.Location = new Point(502, 400);
            cbxPollo.Margin = new Padding(3, 4, 3, 4);
            cbxPollo.MaxLength = 2;
            cbxPollo.Name = "cbxPollo";
            cbxPollo.Size = new Size(85, 28);
            cbxPollo.TabIndex = 14;
            // 
            // cbxComplemento
            // 
            cbxComplemento.FormattingEnabled = true;
            cbxComplemento.Items.AddRange(new object[] { "2", "4", "6", "10", "12", "16", "24" });
            cbxComplemento.Location = new Point(502, 680);
            cbxComplemento.Margin = new Padding(3, 4, 3, 4);
            cbxComplemento.MaxLength = 2;
            cbxComplemento.Name = "cbxComplemento";
            cbxComplemento.Size = new Size(85, 28);
            cbxComplemento.TabIndex = 18;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label11.ForeColor = SystemColors.Control;
            label11.Location = new Point(486, 648);
            label11.Name = "label11";
            label11.Size = new Size(262, 28);
            label11.TabIndex = 17;
            label11.Text = "4.Elige cuantas piezas deseas";
            // 
            // dgvComplementos
            // 
            dgvComplementos.AllowUserToAddRows = false;
            dgvComplementos.AllowUserToDeleteRows = false;
            dgvComplementos.AutoGenerateColumns = false;
            dgvComplementos.BackgroundColor = Color.LightSalmon;
            dgvComplementos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvComplementos.DataSource = conexionDBBindingSource2;
            dgvComplementos.GridColor = SystemColors.Control;
            dgvComplementos.Location = new Point(414, 499);
            dgvComplementos.Margin = new Padding(3, 4, 3, 4);
            dgvComplementos.Name = "dgvComplementos";
            dgvComplementos.ReadOnly = true;
            dgvComplementos.RowHeadersWidth = 51;
            dgvComplementos.RowTemplate.Height = 25;
            dgvComplementos.Size = new Size(366, 136);
            dgvComplementos.TabIndex = 16;
            dgvComplementos.CellContentClick += dgvComplementos_CellContentClick;
            // 
            // conexionDBBindingSource2
            // 
            conexionDBBindingSource2.DataSource = typeof(ConexionDB);
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label12.ForeColor = SystemColors.Control;
            label12.Location = new Point(462, 465);
            label12.Name = "label12";
            label12.Size = new Size(284, 28);
            label12.TabIndex = 15;
            label12.Text = "3.Seleccione los complementos";
            // 
            // dgvResumenPedido
            // 
            dgvResumenPedido.BackgroundColor = SystemColors.Control;
            dgvResumenPedido.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResumenPedido.Location = new Point(821, 220);
            dgvResumenPedido.Margin = new Padding(3, 4, 3, 4);
            dgvResumenPedido.Name = "dgvResumenPedido";
            dgvResumenPedido.RowHeadersWidth = 51;
            dgvResumenPedido.RowTemplate.Height = 25;
            dgvResumenPedido.Size = new Size(480, 415);
            dgvResumenPedido.TabIndex = 19;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point);
            label13.ForeColor = Color.IndianRed;
            label13.Location = new Point(904, 164);
            label13.Name = "label13";
            label13.Size = new Size(344, 46);
            label13.TabIndex = 11;
            label13.Text = "Resumen del pedido";
            // 
            // button2
            // 
            button2.Location = new Point(1083, 643);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(187, 68);
            button2.TabIndex = 20;
            button2.Text = "COMPRAR";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(594, 400);
            button3.Margin = new Padding(3, 4, 3, 4);
            button3.Name = "button3";
            button3.Size = new Size(98, 31);
            button3.TabIndex = 21;
            button3.Text = "Agregar";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(594, 679);
            button4.Margin = new Padding(3, 4, 3, 4);
            button4.Name = "button4";
            button4.Size = new Size(98, 31);
            button4.TabIndex = 22;
            button4.Text = "Agregar";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button1
            // 
            button1.Location = new Point(879, 643);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(187, 68);
            button1.TabIndex = 23;
            button1.Text = "CALCULAR TOTAL";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // conexionDBBindingSource3
            // 
            conexionDBBindingSource3.DataSource = typeof(ConexionDB);
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblTotal.Location = new Point(904, 728);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(180, 28);
            lblTotal.TabIndex = 24;
            lblTotal.Text = "Total de la Compra:";
            // 
            // NuevoPedido
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSalmon;
            ClientSize = new Size(1333, 765);
            Controls.Add(lblTotal);
            Controls.Add(button1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(label13);
            Controls.Add(dgvResumenPedido);
            Controls.Add(cbxComplemento);
            Controls.Add(label11);
            Controls.Add(dgvComplementos);
            Controls.Add(label12);
            Controls.Add(cbxPollo);
            Controls.Add(label10);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(dgvProductos);
            Controls.Add(label2);
            Margin = new Padding(3, 4, 3, 4);
            Name = "NuevoPedido";
            Text = "NuevoPedido";
            FormClosed += NuevoPedido_FormClosed;
            Load += NuevoPedido_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ((System.ComponentModel.ISupportInitialize)conexionDBBindingSource4).EndInit();
            ((System.ComponentModel.ISupportInitialize)conexionDBBindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)conexionDBBindingSource).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvComplementos).EndInit();
            ((System.ComponentModel.ISupportInitialize)conexionDBBindingSource2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvResumenPedido).EndInit();
            ((System.ComponentModel.ISupportInitialize)conexionDBBindingSource3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private DataGridView dgvProductos;
        private BindingSource conexionDBBindingSource;
        private BindingSource conexionDBBindingSource1;
        private Label label3;
        private Panel panel1;
        private Label label5;
        private Label label4;
        private TextBox txtNombre;
        private Label label6;
        private TextBox txtTelefono;
        private TextBox txtDomicilio;
        private Label label7;
        private TextBox txtID;
        private Label label9;
        private Label label8;
        private Button btnGuardar;
        private Panel panel2;
        private Label label10;
        private ComboBox cbxPollo;
        private ComboBox cbxComplemento;
        private Label label11;
        private DataGridView dgvComplementos;
        private Label label12;
        private BindingSource conexionDBBindingSource2;
        private DataGridView dgvResumenPedido;
        private Label label13;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button1;
        private Button BtnBuscar;
        private BindingSource conexionDBBindingSource4;
        private BindingSource conexionDBBindingSource3;
        private Label lblTotal;
    }
}