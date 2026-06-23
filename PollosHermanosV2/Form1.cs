using System.Data;
using Azure.Identity;
using Microsoft.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace PollosHermanosV2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {

        }

        private void txtUsuario_Enter(object sender, EventArgs e)
        {


        }

        private void txtContra_Enter(object sender, EventArgs e)
        {



        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ConexionDB conexionDB = new ConexionDB();
            conexionDB.Abrir();
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void BtnNuevoPedido_Click(object sender, EventArgs e)
        {
            NuevoPedido nuevop = new NuevoPedido(); // Crear instancia del formulario
            nuevop.Show();

           
            this.Hide();


        }

        private void obtenerRol(string user,string pass, string connection)
        {
            using (SqlConnection conn = new SqlConnection(connection))
            {
                conn.Open(); 
                try
                {
                    string query = "SELECT Rol FROM Usuarios WHERE Nombre = @Username AND Pass = @Password"; 
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", user); 
                        cmd.Parameters.AddWithValue("@Password", pass); 
                        object result = cmd.ExecuteScalar(); 
                        if (result != null)
                        {
                            int rol = int.Parse(result.ToString());

                            switch (rol)
                            {
                                case 1:
                                    Admin admin = new Admin();
                                    admin.Show();
                                    break;

                                case 2:
                                    Manager1 manager1 = new Manager1();
                                    manager1.Show();
                                    break;
                            }
                        } 
                        else 
                        { 
                            MessageBox.Show("Nombre de usuario o contraseña incorrectos."); 
                        } 
                    }
                    txtUsuario.Text = "";
                    txtContra.Text = "";

                } 
                catch (Exception ex) 
                { MessageBox.Show("Error: " + ex.Message); 
                } 
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(txtUsuario.Text == null || txtContra.Text == null)
            {
                MessageBox.Show("Ingrese un Usuario o Contraseña Válidos.");
            }
            else
            {
                string username = txtUsuario.Text; 
                string password = txtContra.Text;
                try
                {
                    string connectionString = "Server=RAI\\SQLEXPRESS;Database=PollosHermanos;Trusted_Connection=True;TrustServerCertificate=True;";

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        SqlTransaction transaction = connection.BeginTransaction();
                        try
                        {
                            string query = "SELECT COUNT(*) FROM Usuarios WHERE Nombre = @Username AND Pass = @Password GROUP BY Rol"; 
                            using (SqlCommand cmd = new SqlCommand(query, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@Username", username); 
                                cmd.Parameters.AddWithValue("@Password", password); 

                                int userCount = (int)cmd.ExecuteScalar(); 
                                if (userCount > 0)
                                {
                                    MessageBox.Show("Inicio de sesión exitoso.");
                                    obtenerRol(username,password,connectionString);
                                    transaction.Commit();
                                }
                                else 
                                { 
                                    MessageBox.Show("Nombre de usuario o contraseña incorrectos."); 
                                    transaction.Commit(); 
                                } 
                            } 
                        } 
                        catch (Exception ex) 
                        { 
                            // Rollback de la transacción en caso de error
                            transaction.Rollback();
                            MessageBox.Show("Error al cargar el usuario: " + ex.Message);
                        }

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar el usuario: " + ex.Message);
                }
                
            }
            
        }
    }
}