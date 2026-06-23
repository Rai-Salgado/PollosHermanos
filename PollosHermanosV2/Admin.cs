using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Azure.Identity;
using Microsoft.Data.SqlClient;

namespace PollosHermanosV2
{
    public partial class Admin : Form
    {
        private string connectionString = "Server=RAI\\SQLEXPRESS;Database=PollosHermanos;Trusted_Connection=True;TrustServerCertificate=True;";

        public Admin()
        {
            InitializeComponent();
        }

        private void btnCU_Click(object sender, EventArgs e)
        {
            string queryCU = "SELECT * FROM Usuarios";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(queryCU, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    if (dataTable.Rows.Count > 0)
                    {
                        dgvConsultas.DataSource = null;
                        dgvConsultas.DataSource = dataTable;

                        dgvConsultas.AutoGenerateColumns = true;
                        dgvConsultas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                    else
                    {
                        MessageBox.Show("No se encontraron registros en la base de datos.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
            }
        }

        private void btnCP_Click(object sender, EventArgs e)
        {
            string queryCP = "SELECT * FROM DetalleVenta";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(queryCP, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    if (dataTable.Rows.Count > 0)
                    {
                        dgvConsultas.DataSource = null;
                        dgvConsultas.DataSource = dataTable;

                        dgvConsultas.AutoGenerateColumns = true;
                        dgvConsultas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                    else
                    {
                        MessageBox.Show("No se encontraron registros en la base de datos.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
            }
        }

        private void btnCCl_Click(object sender, EventArgs e)
        {
            string queryCCl = "SELECT * FROM Clientes ORDER BY Nombre ASC";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(queryCCl, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    if (dataTable.Rows.Count > 0)
                    {
                        dgvConsultas.DataSource = null;
                        dgvConsultas.DataSource = dataTable;

                        dgvConsultas.AutoGenerateColumns = true;
                        dgvConsultas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                    else
                    {
                        MessageBox.Show("No se encontraron registros en la base de datos.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnRV_Click(object sender, EventArgs e)
        {
            string queryRV = "SELECT * FROM RegistroVentas";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(queryRV, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    if (dataTable.Rows.Count > 0)
                    {
                        dgvConsultas.DataSource = null;
                        dgvConsultas.DataSource = dataTable;

                        dgvConsultas.AutoGenerateColumns = true;
                        dgvConsultas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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
        }
    }
}
