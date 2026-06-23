using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PollosHermanosV2
{
    public partial class NuevoPedido : Form
    {
        public NuevoPedido()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void NuevoPedido_Load(object sender, EventArgs e)
        {
            CargarProductos();
        }

        private void CargarProductos()
        {
            string connectionString = "Server=RAI\\SQLEXPRESS;Database=PollosHermanos;Trusted_Connection=True;TrustServerCertificate=True;";
            string query = "SELECT ProductoID, Nombre, Precio, Stock FROM Productos WHERE Stock > 0 ORDER BY Stock DESC";
            string queryC = "SELECT ComplementoID, Nombre, Precio, Stock FROM Complementos";


            //TRY-CATCH para el Pollo
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    if (dataTable.Rows.Count > 0)
                    {
                        MessageBox.Show($"Se encontraron {dataTable.Rows.Count} productos.");
                        dgvProductos.DataSource = null;
                        dgvProductos.DataSource = dataTable;

                        dgvProductos.AutoGenerateColumns = true;
                        dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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

            //TRY-CATCH para Complementos
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    SqlDataAdapter adapter = new SqlDataAdapter(queryC, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dgvComplementos.DataSource = dataTable;
                    dgvComplementos.AutoGenerateColumns = true;
                    dgvComplementos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los complementos: " + ex.Message);
            }

            dgvResumenPedido.Columns.Clear();
            dgvResumenPedido.Columns.Add("Nombre", "Nombre");
            dgvResumenPedido.Columns.Add("Cantidad", "Cantidad");
            dgvResumenPedido.Columns.Add("PrecioUnitario", "Precio Unitario");
            dgvResumenPedido.Columns.Add("Subtotal", "Subtotal");

            dgvResumenPedido.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResumenPedido.AllowUserToAddRows = false;

        }


        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvComplementos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count > 0)
            {

                if (cbxPollo.SelectedItem == null)
                {
                    MessageBox.Show("Por favor, selecciona una cantidad válida mayor a 0.");
                    return;
                }
                // Obtener datos del producto seleccionado
                string nombre = dgvProductos.SelectedRows[0].Cells["Nombre"].Value.ToString();
                decimal precio = Convert.ToDecimal(dgvProductos.SelectedRows[0].Cells["Precio"].Value);
                int cantidad = Convert.ToInt32(cbxPollo.SelectedItem);

                // Calcular subtotal
                decimal subtotal = cantidad * precio;

                // Agregar al DataGridView del resumen
                dgvResumenPedido.Rows.Add(nombre, cantidad, precio.ToString(), subtotal.ToString());

                MessageBox.Show("Producto agregado al pedido.");


            }
            else
            {
                MessageBox.Show("Por favor, selecciona un producto.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dgvComplementos.SelectedRows.Count > 0)
            {
                if (cbxComplemento.SelectedItem == null)
                {
                    MessageBox.Show("Por favor, selecciona una cantidad válida mayor a 0.");
                    return;
                }

                string nombre = dgvComplementos.SelectedRows[0].Cells["Nombre"].Value.ToString();
                decimal precio = Convert.ToDecimal(dgvComplementos.SelectedRows[0].Cells["Precio"].Value);
                int cantidad = Convert.ToInt32(cbxComplemento.SelectedItem);


                decimal subtotal = cantidad * precio;


                dgvResumenPedido.Rows.Add(nombre, cantidad, precio.ToString(), subtotal.ToString());

                MessageBox.Show("Complemento agregado al pedido.");


            }
            else
            {
                MessageBox.Show("Por favor, selecciona un complemento.");
            }
        }
        private void ActualizarTotalCompra()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvResumenPedido.Rows)
            {
                // Omitir filas nulas o vacías
                if (row.Cells["Subtotal"].Value != null &&
                    !string.IsNullOrEmpty(row.Cells["Subtotal"].Value.ToString()))
                {
                    // Eliminar el formato de moneda
                    string subtotalText = row.Cells["Subtotal"].Value.ToString();
                    subtotalText = subtotalText.Replace("$", "").Trim();

                    // Intentar convertir el valor a decimal
                    decimal subtotal;
                    if (decimal.TryParse(subtotalText, out subtotal))
                    {
                        total += subtotal;
                    }
                    else
                    {
                        MessageBox.Show($"Error al convertir el subtotal en la fila {row.Index + 1}.");
                    }
                }
            }

            lblTotal.Text = "Total de la Compra: " + total.ToString();

        }
        // DATOS DEL USUARIO PARA UN NUEVO PEDIDO

        //VALIDAR QUE EL USUARIO YA EXISTE
        private bool UsuarioExiste(string nombre, string domicilio, string telefono)
        {
            string connectionString = "Server=RAI\\SQLEXPRESS;Database=PollosHermanos;Trusted_Connection=True;TrustServerCertificate=True;";
            string query = "SELECT COUNT(*) FROM Clientes WHERE Nombre = @Nombre AND Direccion = @Domicilio AND Telefono = @Telefono";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Nombre", nombre);
                command.Parameters.AddWithValue("@Domicilio", domicilio);
                command.Parameters.AddWithValue("@Telefono", telefono);

                try
                {
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    return count > 0; // Si count > 0 el usuario ya existe
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al verificar el cliente: " + ex.Message);
                    return false;
                }
            }
        }

        private void GuardarUsuario(string nombre, string domicilio, string telefono)
        {
            string connectionString = "Server=RAI\\SQLEXPRESS;Database=PollosHermanos;Trusted_Connection=True;TrustServerCertificate=True;";
            string query = "INSERT INTO Clientes (Nombre, Direccion, Telefono) VALUES (@Nombre, @Domicilio, @Telefono)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Nombre", nombre);
                command.Parameters.AddWithValue("@Domicilio", domicilio);
                command.Parameters.AddWithValue("@Telefono", telefono);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery(); // Ejecutar el comando de inserción
                    MessageBox.Show("Cliente guardado con éxito.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar el cliente: " + ex.Message);
                }
            }
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Obtener los datos ingresados por el usuario
            string nombre = txtNombre.Text.Trim();
            string domicilio = txtDomicilio.Text.Trim();
            string telefono = txtTelefono.Text.Trim();

            // Validar que los campos no estén vacíos
            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(domicilio) || string.IsNullOrEmpty(telefono))
            {
                MessageBox.Show("Por favor, completa todos los campos.");
                return;
            }

            // Validar si el usuario ya existe en la base de datos
            if (UsuarioExiste(nombre, domicilio, telefono))
            {
                MessageBox.Show("Ya existe un cliente con estos datos.");
                return;
            }

            // Insertar el nuevo usuario en la base de datos
            GuardarUsuario(nombre, domicilio, telefono);

            /*txtNombre.Text = string.Empty;
            txtDomicilio.Text = string.Empty;
            txtTelefono.Text = string.Empty;*/
        }

        //Clases para la validacion del Pedido
        //----------------------------------------------------------------------------------------------------------------------------------------------------------------------
        string connectionString = "Server=RAI\\SQLEXPRESS;Database=PollosHermanos;Trusted_Connection=True;TrustServerCertificate=True;";
        public int ObtenerClienteID(string nombre2, string domicilio, string telefono)
        {

            string query = "SELECT ClienteID FROM Clientes WHERE Nombre = @Nombre AND Direccion = @Domicilio AND Telefono = @Telefono";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Nombre", nombre2);
                command.Parameters.AddWithValue("@Domicilio", domicilio);
                command.Parameters.AddWithValue("@Telefono", telefono);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0; // Retorna el ClienteID o 0 si no existe
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al obtener el ClienteID: " + ex.Message);
                    return -1;
                }
            }
        }

        public decimal CalcularTotalCompra()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvResumenPedido.Rows)
            {
                if (row.Cells["Subtotal"].Value != null &&
                    !string.IsNullOrEmpty(row.Cells["Subtotal"].Value.ToString()))
                {
                    string subtotalText = row.Cells["Subtotal"].Value.ToString().Replace("$", "").Trim();
                    if (decimal.TryParse(subtotalText, out decimal subtotal))
                    {
                        total += subtotal;
                    }
                }
            }

            return total;
        }



        public int InsertarCliente(string nombre, string domicilio, string telefono)
        {

            string query = "INSERT INTO Clientes (Nombre, Direccion, Telefono) OUTPUT INSERTED.ClienteID VALUES (@Nombre, @Domicilio, @Telefono)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Nombre", nombre);
                command.Parameters.AddWithValue("@Domicilio", domicilio);
                command.Parameters.AddWithValue("@Telefono", telefono);

                try
                {
                    connection.Open();
                    return (int)command.ExecuteScalar(); // Retorna el ClienteID generado
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al insertar el cliente: " + ex.Message);
                    return -1;
                }
            }
        }

        public int InsertarVenta(int clienteID, decimal total)
        {

            string query = "INSERT INTO Ventas (ClienteID, Total) OUTPUT INSERTED.VentaID VALUES (@ClienteID, @Total)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ClienteID", clienteID);
                command.Parameters.AddWithValue("@Total", total);

                try
                {
                    connection.Open();
                    return (int)command.ExecuteScalar(); // Retorna el VentaID generado
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al insertar la venta: " + ex.Message);
                    return -1;
                }
            }
        }

        public void InsertarDetalleVenta(int ventaID, int? productoID, int? complementoID, int cantidad, decimal subtotal)
        {

            string query = "INSERT INTO DetalleVenta (VentaID, ProductoID, ComplementoID, Cantidad, Subtotal) " +
                           "VALUES (@VentaID, @ProductoID, @ComplementoID, @Cantidad, @Subtotal)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@VentaID", ventaID);
                command.Parameters.AddWithValue("@ProductoID", (object)productoID ?? DBNull.Value);
                command.Parameters.AddWithValue("@ComplementoID", (object)complementoID ?? DBNull.Value);
                command.Parameters.AddWithValue("@Cantidad", cantidad);
                command.Parameters.AddWithValue("@Subtotal", subtotal);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al insertar el detalle de la venta: " + ex.Message);
                }
            }
        }
        public void ActualizarStockProducto(int productoID, int cantidad)
        {

            string query = "UPDATE Productos SET Stock = Stock - @Cantidad WHERE ProductoID = @ProductoID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Cantidad", cantidad);
                command.Parameters.AddWithValue("@ProductoID", productoID);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar el stock del producto: " + ex.Message);
                }
            }
        }

        public void ActualizarStockComplemento(int complementoID, int cantidad)
        {

            string query = "UPDATE Complementos SET Stock = Stock - @Cantidad WHERE ComplementoID = @ComplementoID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Cantidad", cantidad);
                command.Parameters.AddWithValue("@ComplementoID", complementoID);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar el stock del complemento: " + ex.Message);
                }
            }
        }

        public int ObtenerComplementoID(string nombre2)
        {

            string query = "SELECT ComplementoID FROM Complementos WHERE Nombre = @Nombre";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Nombre", nombre2);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar(); // Ejecuta la consulta y obtiene el primer valor

                    return result != null ? Convert.ToInt32(result) : 0; // Retorna el ComplementoID si existe, o 0 si no
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al obtener el ComplementoID: " + ex.Message);
                    return -1; // Retorna -1 si ocurre un error
                }
            }
        }

        public int ObtenerProductoID(string nombre)
        {
            string query = "SELECT ProductoID FROM Productos WHERE Nombre = @Nombre";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Nombre", nombre);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar(); // Ejecuta la consulta y obtiene el resultado

                    // Verifica si el resultado es null antes de intentar convertirlo
                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToInt32(result); // Si no es null, convierte el resultado a entero
                    }
                    else
                    {
                        MessageBox.Show("Producto no encontrado.");
                        return 0; // Retorna 0 si no se encuentra el producto
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al obtener el ProductoID: " + ex.Message);
                    return -1; // Retorna -1 si ocurre un error
                }
            }
        }


        //Proceso para realizar Pedido

        private void button2_Click(object sender, EventArgs e)
        {
            bool verif = false;

            // Validar que haya productos en el carrito
            if (dgvResumenPedido.Rows.Count == 0)
            {
                MessageBox.Show("No hay productos en el carrito. Agrega productos antes de comprar.");
                return;
            }

            // Validar que los datos del cliente estén completos
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtDomicilio.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Por favor, completa los datos del cliente.");
                return;
            }

            // Obtener el total de la compra
            decimal total = CalcularTotalCompra();

            // Obtener o insertar el ClienteID
            string nombre = txtNombre.Text.Trim();
            string direccion = txtDomicilio.Text.Trim(); // Asegúrate de que este control se llama txtDireccion
            string telefono = txtTelefono.Text.Trim();

            int clienteID = ObtenerClienteID(nombre, direccion, telefono);


            if (clienteID == 0) // Si no existe, insertar un nuevo cliente
            {
                clienteID = InsertarCliente(txtNombre.Text.Trim(), txtDomicilio.Text.Trim(), txtTelefono.Text.Trim());
                if (clienteID == -1)
                {
                    MessageBox.Show("Error al registrar el cliente. No se puede continuar con la compra.");
                    return;
                }
            }

            // Insertar la venta en la tabla Ventas
            int ventaID = InsertarVenta(clienteID, total);
            if (ventaID > 0)
            {
                int productoID2 = 0, complementoID2 = 0, cantidad2 = 0;
                decimal subtotal = 0;
                // Registrar los detalles de la venta
                foreach (DataGridViewRow row in dgvResumenPedido.Rows)
                {
                    if (row.Cells["Nombre"].Value != null) // Verificar que la fila no esté vacía
                    {
                        string nombre2 = row.Cells["Nombre"].Value.ToString();
                        cantidad2 = Convert.ToInt32(row.Cells["Cantidad"].Value);
                        subtotal = Convert.ToDecimal(row.Cells["Subtotal"].Value);

                        // Obtener ProductoID o ComplementoID basado en el nombre

                        // Obtener ProductoID si aún no se ha asignado
                        if (productoID2 == 0)
                        {
                            productoID2 = ObtenerProductoID(nombre2);
                        }

                        // Obtener ComplementoID si aún no se ha asignado y productoID2 ya tiene un valor
                        if (productoID2 > 0 && complementoID2 == 0)
                        {
                            complementoID2 = ObtenerComplementoID(nombre2);
                        }


                        // Actualizar el stock
                        if (productoID2 > 0)
                            ActualizarStockProducto(productoID2, cantidad2);
                        else if (complementoID2 > 0)
                            ActualizarStockComplemento(complementoID2, cantidad2);
                    }
                }

                // Insertar el detalle en DetalleVenta
                InsertarDetalleVenta(ventaID, productoID2, complementoID2, cantidad2, subtotal);

                MessageBox.Show("Compra realizada con éxito.");
                NuevoPedido nuevoPedido = new NuevoPedido();
                this.Hide();

                Form1 form1 = new Form1();
                form1.Show();

                dgvResumenPedido.Rows.Clear();
                verif = true;
                button1.Visible = true;
                txtNombre.Text = "";
                txtDomicilio.Text = "";
                txtTelefono.Text = "";
                //LimpiarCarrito(); // Limpiar el carrito para una nueva compra
            }
            else
            {
                MessageBox.Show("Error al registrar la compra. Inténtalo de nuevo.");
            }

            if (dgvResumenPedido.Rows.Count == 0 && !verif)
            {
                MessageBox.Show("No hay productos en el carrito. Agrega productos antes de comprar.");
                return;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ActualizarTotalCompra();
            button1.Visible = false; // Mostrar el botón
        }
        //EVENTO - PRESIONAR ENTER PARA BUSCAR EL NOMBRE
        private void textBox4_KeyDown(object sender, KeyEventArgs e)
        {


        }
        // BUSCA LOS DATOS DEL USUARIO A PARTIR DEL ID
        private void RecuperarDatosCliente(int clienteID)
        {
            string connectionString = "Server=RAI\\SQLEXPRESS;Database=PollosHermanos;Trusted_Connection=True;TrustServerCertificate=True;";
            string query = "SELECT Nombre, Direccion, Telefono FROM Clientes WHERE ClienteID = @ClienteID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ClienteID", clienteID);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        // Llenar los campos con los datos recuperados
                        txtNombre.Text = reader["Nombre"].ToString();
                        txtDomicilio.Text = reader["Direccion"].ToString();
                        txtTelefono.Text = reader["Telefono"].ToString();
                        MessageBox.Show("Datos recuperados con éxito.");
                    }
                    else
                    {
                        MessageBox.Show("No se encontró un cliente con este ID.");
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al recuperar los datos del cliente: " + ex.Message);
                }
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            // Validar que el ID sea un número válido
            if (int.TryParse(txtID.Text.Trim(), out int clienteID))
            {
                // Llamar al método para recuperar los datos del cliente
                RecuperarDatosCliente(clienteID);
            }
            else
            {
                MessageBox.Show("Por favor, ingresa un ID válido.");
            }
        }

        private void NuevoPedido_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
        }
    }








}
