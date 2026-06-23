using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace PollosHermanosV2
{
    public partial class ManagerInsertar : Form
    {
        private string connectionString = "Server=RAI\\SQLEXPRESS;Database=PollosHermanos;Trusted_Connection=True;TrustServerCertificate=True;";
        private Manager1 manager1 = new Manager1();

        public ManagerInsertar()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(txtP.Text != null && txtN.Text != null && float.Parse(txtP.Text.ToString()) >= 0)
            {
                string nombre = txtN.Text.ToString();
                float precio = float.Parse(txtP.Text.ToString());

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open(); 
                    SqlTransaction transaction = conn.BeginTransaction(); 
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand("sp_Complemento_Insertar", conn, transaction)) 
                        { 
                            cmd.CommandType = CommandType.StoredProcedure; 
                            cmd.Parameters.AddWithValue("@Nombre", nombre); 
                            cmd.Parameters.AddWithValue("@Precio", precio); 
                            cmd.ExecuteNonQuery(); 
                        }
                        transaction.Commit(); 
                        MessageBox.Show("Registro insertado con éxito.");

                        manager1.CargarDatos();
                        this.Close();
                        } 
                    catch (Exception ex) 
                    { 
                        transaction.Rollback(); 
                        MessageBox.Show("Error: " + ex.Message); 
                    } 
                }
            }
            else
            {
                MessageBox.Show("Ingrese Datos Validos.");
            }
            
        }

        private void btnIP_Click(object sender, EventArgs e)
        {
            if (txtP.Text != null && txtN.Text != null && float.Parse(txtP.Text.ToString()) >= 0)
            {
                string nombre = txtN.Text.ToString();
                float precio = float.Parse(txtP.Text.ToString());

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand("sp_Producto_Insertar", conn, transaction))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@Nombre", nombre);
                            cmd.Parameters.AddWithValue("@Precio", precio);
                            cmd.ExecuteNonQuery();
                        }
                        transaction.Commit();
                        MessageBox.Show("Registro insertado con éxito.");

                        manager1.CargarDatos();
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Ingrese Datos Validos.");
            }
        }
    }
}
