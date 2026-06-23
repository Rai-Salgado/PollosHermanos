using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using Microsoft.Data.SqlClient;


namespace PollosHermanosV2
{
    public class ConexionDB
    {
        string cadena = "Server=RAI\\SQLEXPRESS;Database=PollosHermanos;Trusted_Connection=True;TrustServerCertificate=True;";
        public SqlConnection Conectarbd = new SqlConnection();

        public ConexionDB()
        {
            Conectarbd.ConnectionString = cadena;
        }

        public void Abrir()
        {
            try
            {
                Conectarbd.Open();
                Console.WriteLine("Conexión abierta.");
                MessageBox.Show("Conexión exitosa a la base de datos.");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir BD: " + ex.Message);
                MessageBox.Show("Detalles: " + ex.StackTrace);
            }

        }

        public void Cerrar()
        {
            if (Conectarbd.State == System.Data.ConnectionState.Open)
            {
                Conectarbd.Close();
                Console.WriteLine("Conexión cerrada.");
            }
        }
    }
}
