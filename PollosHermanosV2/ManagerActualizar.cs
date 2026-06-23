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
    public partial class ManagerActualizar : Form
    {
        private string connectionString = "Server=RAI\\SQLEXPRESS;Database=PollosHermanos;Trusted_Connection=True;TrustServerCertificate=True;";
        private Manager1 manager1 = new Manager1();
        private int UpdateTabla; 

        public ManagerActualizar()
        {
            InitializeComponent();
        }

        public void Rellenar(int id, string nombre, decimal precio, int stock, int tabla)
        {
            txtID.Text = id.ToString();
            txtN.Text = nombre.ToString();
            txtP.Text = precio.ToString();
            txtSt.Text = stock.ToString();
            UpdateTabla = tabla;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtP.Text != null && txtN.Text != null && txtSt.Text != null && float.Parse(txtP.Text.ToString()) >= 0 && int.Parse(txtSt.Text.ToString()) >= 0)
            {
                int id = int.Parse(txtID.Text.ToString());
                string nombre = txtN.Text.ToString();
                float precio = float.Parse(txtP.Text.ToString());
                int stock = int.Parse(txtSt.Text.ToString());
                string procedure = "", pid = "";

                if(UpdateTabla == 1)
                {
                    procedure = "sp_Producto_Actualizar";
                    pid = "@ProductoID";
                }
                else
                {
                    procedure = "sp_Complemento_Actualizar";
                    pid = "@ComplementoID";
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand(procedure, conn, transaction))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue(pid,id);
                            cmd.Parameters.AddWithValue("@Nombre", nombre);
                            cmd.Parameters.AddWithValue("@Precio", precio);
                            cmd.Parameters.AddWithValue("@Stock", stock);
                            cmd.ExecuteNonQuery();
                        }
                        transaction.Commit();
                        MessageBox.Show("Registro actualizado con éxito.");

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
