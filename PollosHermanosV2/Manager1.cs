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
    public partial class Manager1 : Form
    {
        private string connectionString = "Server=RAI\\SQLEXPRESS;Database=PollosHermanos;Trusted_Connection=True;TrustServerCertificate=True;";

        public Manager1()
        {
            InitializeComponent();
        }

        public void CargarDatos()
        {
            string queryCPr = "exec sp_Producto_Consultar";
            string queryCCo = "exec sp_Complemento_Consultar";

            // Tabla Productos
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(queryCPr, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    if (dataTable.Rows.Count > 0)
                    {
                        dgvP.DataSource = null;
                        dgvP.DataSource = dataTable;

                        dgvP.AutoGenerateColumns = true;
                        dgvP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                    else
                    {
                        MessageBox.Show("No se encontraron productos en la base de datos.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
            }

            //Tabla Complementos
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    SqlDataAdapter adapter = new SqlDataAdapter(queryCCo, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dgvC.DataSource = dataTable;
                    dgvC.AutoGenerateColumns = true;
                    dgvC.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los complementos: " + ex.Message);
            }
        }


        private void btnS_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void btnI_Click(object sender, EventArgs e)
        {
            ManagerInsertar managerInsertar = new ManagerInsertar();
            managerInsertar.Show();
        }

        private void btnU_Click(object sender, EventArgs e)
        {
            // Actualizar Producto
            if (dgvP.SelectedRows.Count > 0 && dgvP.SelectedRows.Count < 2)
            {
                int id = Convert.ToInt32(dgvP.SelectedRows[0].Cells["ProductoID"].Value);
                string nombre = dgvP.SelectedRows[0].Cells["Nombre"].Value.ToString();
                decimal precio = Convert.ToDecimal(dgvP.SelectedRows[0].Cells["Precio"].Value);
                int stock = Convert.ToInt32(dgvP.SelectedRows[0].Cells["Stock"].Value);

                ManagerActualizar updateForm = new ManagerActualizar();
                updateForm.Rellenar(id, nombre, precio, stock, 1);
                updateForm.Show();
            }
            else if (dgvC.SelectedRows.Count > 0 && dgvC.SelectedRows.Count < 2)
            {
                // Actualizar Complemento
                int id = Convert.ToInt32(dgvC.SelectedRows[0].Cells["ComplementoID"].Value);
                string nombre = dgvC.SelectedRows[0].Cells["Nombre"].Value.ToString();
                decimal precio = Convert.ToDecimal(dgvC.SelectedRows[0].Cells["Precio"].Value);
                int stock = Convert.ToInt32(dgvC.SelectedRows[0].Cells["Stock"].Value);

                ManagerActualizar updateForm = new ManagerActualizar();
                updateForm.Rellenar(id, nombre, precio, stock, 2);
                updateForm.Show();
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un registro para actualizar.");
            }
        }
        private void btnD_Click(object sender, EventArgs e)
        {
            // Eliminar Producto
            if (dgvP.SelectedRows.Count > 0 && dgvP.SelectedRows.Count < 2)
            {
                int pid = Convert.ToInt32(dgvP.SelectedRows[0].Cells["ProductoID"].Value);
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand("sp_Producto_Eliminar", conn, transaction))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@ProductoID", pid);
                            cmd.ExecuteNonQuery();
                        }
                        transaction.Commit();
                        MessageBox.Show("Registro eliminado con éxito.");

                        CargarDatos();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
            else if (dgvC.SelectedRows.Count > 0 && dgvC.SelectedRows.Count < 2)
            {
                // Eliminar Complemento
                int cid = Convert.ToInt32(dgvC.SelectedRows[0].Cells["ComplementoID"].Value);
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand("sp_Complemento_Eliminar", conn, transaction))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@ComplementoID", cid);
                            cmd.ExecuteNonQuery();
                        }
                        transaction.Commit();
                        MessageBox.Show("Registro eliminado con éxito.");

                        CargarDatos();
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
                MessageBox.Show("Por favor, selecciona un registro para eliminar.");
            }
        }

        private void Manager1_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }
    }
}
