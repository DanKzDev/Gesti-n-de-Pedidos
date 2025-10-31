using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Parcial_2
{
    public partial class Pedidos : Page
    {
        private DataTable dtDetallesPedido;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                InicializarDetallesPedido();
                CargarClientes();
                CargarVendedores();
                CargarMetodosEnvio();
                CargarMetodosPago();
                CargarProductos();
                CargarPedidos();
            }
            else
            {
                dtDetallesPedido = (DataTable)ViewState["DetallesPedido"];
            }
        }

        private void InicializarDetallesPedido()
        {
            dtDetallesPedido = new DataTable();
            dtDetallesPedido.Columns.Add("ProductoID", typeof(int));
            dtDetallesPedido.Columns.Add("Codigo", typeof(string));
            dtDetallesPedido.Columns.Add("Nombre", typeof(string));
            dtDetallesPedido.Columns.Add("Cantidad", typeof(int));
            dtDetallesPedido.Columns.Add("PrecioUnitario", typeof(decimal));
            dtDetallesPedido.Columns.Add("Subtotal", typeof(decimal));
            ViewState["DetallesPedido"] = dtDetallesPedido;
        }

        private void CargarClientes()
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ProtegemosTuSaludDB"].ConnectionString))
            {
                string query = "SELECT ClienteID, Nombre + ' ' + Apellido AS NombreCompleto FROM Clientes ORDER BY Nombre";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        ddlCliente.DataSource = cmd.ExecuteReader();
                        ddlCliente.DataTextField = "NombreCompleto";
                        ddlCliente.DataValueField = "ClienteID";
                        ddlCliente.DataBind();
                        ddlCliente.Items.Insert(0, new ListItem("Seleccione un cliente...", ""));
                    }
                    catch (Exception ex)
                    {
                        MostrarError("Error al cargar los clientes: " + ex.Message);
                    }
                }
            }
        }

        private void CargarVendedores()
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ProtegemosTuSaludDB"].ConnectionString))
            {
                string query = "SELECT VendedorID, Nombre + ' ' + Apellido AS NombreCompleto FROM Vendedores ORDER BY Nombre";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        ddlVendedor.DataSource = cmd.ExecuteReader();
                        ddlVendedor.DataTextField = "NombreCompleto";
                        ddlVendedor.DataValueField = "VendedorID";
                        ddlVendedor.DataBind();
                        ddlVendedor.Items.Insert(0, new ListItem("Seleccione un vendedor...", ""));
                    }
                    catch (Exception ex)
                    {
                        MostrarError("Error al cargar los vendedores: " + ex.Message);
                    }
                }
            }
        }

        private void CargarMetodosEnvio()
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ProtegemosTuSaludDB"].ConnectionString))
            {
                string query = "SELECT MetodoEnvioID, Nombre FROM MetodoEnvio ORDER BY Nombre";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        ddlMetodoEnvio.DataSource = cmd.ExecuteReader();
                        ddlMetodoEnvio.DataTextField = "Nombre";
                        ddlMetodoEnvio.DataValueField = "MetodoEnvioID";
                        ddlMetodoEnvio.DataBind();
                        ddlMetodoEnvio.Items.Insert(0, new ListItem("Seleccione método de envío...", ""));
                    }
                    catch (Exception ex)
                    {
                        MostrarError("Error al cargar los métodos de envío: " + ex.Message);
                    }
                }
            }
        }

        private void CargarMetodosPago()
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ProtegemosTuSaludDB"].ConnectionString))
            {
                string query = "SELECT MetodoPagoID, Nombre FROM MetodoPago ORDER BY Nombre";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        ddlMetodoPago.DataSource = cmd.ExecuteReader();
                        ddlMetodoPago.DataTextField = "Nombre";
                        ddlMetodoPago.DataValueField = "MetodoPagoID";
                        ddlMetodoPago.DataBind();
                        ddlMetodoPago.Items.Insert(0, new ListItem("Seleccione método de pago...", ""));
                    }
                    catch (Exception ex)
                    {
                        MostrarError("Error al cargar los métodos de pago: " + ex.Message);
                    }
                }
            }
        }

        private void CargarProductos()
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ProtegemosTuSaludDB"].ConnectionString))
            {
                string query = "SELECT ProductoID, Codigo + ' - ' + Nombre AS Descripcion FROM Productos WHERE Stock > 0 ORDER BY Nombre";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        ddlProducto.DataSource = cmd.ExecuteReader();
                        ddlProducto.DataTextField = "Descripcion";
                        ddlProducto.DataValueField = "ProductoID";
                        ddlProducto.DataBind();
                        ddlProducto.Items.Insert(0, new ListItem("Seleccione un producto...", ""));
                    }
                    catch (Exception ex)
                    {
                        MostrarError("Error al cargar los productos: " + ex.Message);
                    }
                }
            }
        }

        protected void ddlProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlProducto.SelectedValue)) return;

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ProtegemosTuSaludDB"].ConnectionString))
            {
                string query = "SELECT Precio FROM Productos WHERE ProductoID = @ProductoID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductoID", ddlProducto.SelectedValue);
                    try
                    {
                        conn.Open();
                        decimal precio = Convert.ToDecimal(cmd.ExecuteScalar());
                        lblPrecioUnitario.Text = precio.ToString("C");
                        if (!string.IsNullOrEmpty(txtCantidad.Text))
                        {
                            int cantidad = Convert.ToInt32(txtCantidad.Text);
                            lblSubtotalItem.Text = (precio * cantidad).ToString("C");
                        }
                    }
                    catch (Exception ex)
                    {
                        MostrarError("Error al obtener el precio del producto: " + ex.Message);
                    }
                }
            }
        }

        protected void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlProducto.SelectedValue) || string.IsNullOrEmpty(txtCantidad.Text))
            {
                MostrarError("Seleccione un producto y especifique la cantidad.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ProtegemosTuSaludDB"].ConnectionString))
            {
                string query = "SELECT ProductoID, Codigo, Nombre, Precio, Stock FROM Productos WHERE ProductoID = @ProductoID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductoID", ddlProducto.SelectedValue);
                    try
                    {
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            int cantidad = Convert.ToInt32(txtCantidad.Text);
                            int stock = Convert.ToInt32(reader["Stock"]);
                            if (cantidad > stock)
                            {
                                MostrarError($"Stock insuficiente. Stock disponible: {stock}");
                                return;
                            }

                            decimal precio = Convert.ToDecimal(reader["Precio"]);
                            DataRow[] filas = dtDetallesPedido.Select($"ProductoID = {reader["ProductoID"]}");
                            
                            if (filas.Length > 0)
                            {
                                filas[0]["Cantidad"] = Convert.ToInt32(filas[0]["Cantidad"]) + cantidad;
                                filas[0]["Subtotal"] = Convert.ToDecimal(filas[0]["PrecioUnitario"]) * Convert.ToInt32(filas[0]["Cantidad"]);
                            }
                            else
                            {
                                DataRow dr = dtDetallesPedido.NewRow();
                                dr["ProductoID"] = reader["ProductoID"];
                                dr["Codigo"] = reader["Codigo"];
                                dr["Nombre"] = reader["Nombre"];
                                dr["Cantidad"] = cantidad;
                                dr["PrecioUnitario"] = precio;
                                dr["Subtotal"] = precio * cantidad;
                                dtDetallesPedido.Rows.Add(dr);
                            }

                            gvDetallesPedido.DataSource = dtDetallesPedido;
                            gvDetallesPedido.DataBind();
                            ActualizarTotales();
                            LimpiarSeleccionProducto();
                        }
                    }
                    catch (Exception ex)
                    {
                        MostrarError("Error al agregar el producto: " + ex.Message);
                    }
                }
            }
        }

        private void ActualizarTotales()
        {
            decimal subtotal = dtDetallesPedido.AsEnumerable().Sum(r => Convert.ToDecimal(r["Subtotal"]));
            decimal iva = subtotal * 0.19m;
            decimal costoEnvio = ObtenerCostoEnvio();
            decimal total = subtotal + iva + costoEnvio;

            lblSubtotal.Text = subtotal.ToString("C");
            lblIVA.Text = iva.ToString("C");
            lblCostoEnvio.Text = costoEnvio.ToString("C");
            lblTotal.Text = total.ToString("C");
        }

        private decimal ObtenerCostoEnvio()
        {
            if (string.IsNullOrEmpty(ddlMetodoEnvio.SelectedValue)) return 0;

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ProtegemosTuSaludDB"].ConnectionString))
            {
                string query = "SELECT CostoBase FROM MetodoEnvio WHERE MetodoEnvioID = @MetodoEnvioID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MetodoEnvioID", ddlMetodoEnvio.SelectedValue);
                    try
                    {
                        conn.Open();
                        return Convert.ToDecimal(cmd.ExecuteScalar());
                    }
                    catch
                    {
                        return 0;
                    }
                }
            }
        }

        protected void ddlMetodoPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlMetodoPago.SelectedItem.Text.Contains("Tarjeta"))
            {
                datosTarjeta.Visible = true;
            }
            else
            {
                datosTarjeta.Visible = false;
            }
        }

        protected void btnFinalizarPedido_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid || dtDetallesPedido.Rows.Count == 0)
            {
                MostrarError("Por favor, complete todos los campos requeridos y agregue al menos un producto.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ProtegemosTuSaludDB"].ConnectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // Insertar el pedido
                    string queryPedido = @"INSERT INTO Pedidos (ClienteID, VendedorID, FechaPedido, EstadoID, 
                                         MetodoEnvioID, MetodoPagoID, FechaEstimadaEntrega, Subtotal, IVA, 
                                         CostoEnvio, Total) 
                                         VALUES (@ClienteID, @VendedorID, GETDATE(), 1, @MetodoEnvioID, 
                                         @MetodoPagoID, @FechaEstimadaEntrega, @Subtotal, @IVA, @CostoEnvio, @Total);
                                         SELECT SCOPE_IDENTITY();";

                    using (SqlCommand cmd = new SqlCommand(queryPedido, conn, transaction))
                    {
                        decimal subtotal = dtDetallesPedido.AsEnumerable().Sum(r => Convert.ToDecimal(r["Subtotal"]));
                        decimal iva = subtotal * 0.19m;
                        decimal costoEnvio = ObtenerCostoEnvio();
                        decimal total = subtotal + iva + costoEnvio;

                        cmd.Parameters.AddWithValue("@ClienteID", ddlCliente.SelectedValue);
                        cmd.Parameters.AddWithValue("@VendedorID", ddlVendedor.SelectedValue);
                        cmd.Parameters.AddWithValue("@MetodoEnvioID", ddlMetodoEnvio.SelectedValue);
                        cmd.Parameters.AddWithValue("@MetodoPagoID", ddlMetodoPago.SelectedValue);
                        cmd.Parameters.AddWithValue("@FechaEstimadaEntrega", DateTime.Now.AddDays(5));
                        cmd.Parameters.AddWithValue("@Subtotal", subtotal);
                        cmd.Parameters.AddWithValue("@IVA", iva);
                        cmd.Parameters.AddWithValue("@CostoEnvio", costoEnvio);
                        cmd.Parameters.AddWithValue("@Total", total);

                        int pedidoID = Convert.ToInt32(cmd.ExecuteScalar());

                        // Insertar los detalles del pedido
                        foreach (DataRow dr in dtDetallesPedido.Rows)
                        {
                            string queryDetalle = @"INSERT INTO DetallePedido (PedidoID, ProductoID, Cantidad, 
                                                  PrecioUnitario, Subtotal, IVA) 
                                                  VALUES (@PedidoID, @ProductoID, @Cantidad, @PrecioUnitario, 
                                                  @Subtotal, @IVA)";

                            using (SqlCommand cmdDetalle = new SqlCommand(queryDetalle, conn, transaction))
                            {
                                decimal subtotalItem = Convert.ToDecimal(dr["Subtotal"]);
                                decimal ivaItem = subtotalItem * 0.19m;

                                cmdDetalle.Parameters.AddWithValue("@PedidoID", pedidoID);
                                cmdDetalle.Parameters.AddWithValue("@ProductoID", dr["ProductoID"]);
                                cmdDetalle.Parameters.AddWithValue("@Cantidad", dr["Cantidad"]);
                                cmdDetalle.Parameters.AddWithValue("@PrecioUnitario", dr["PrecioUnitario"]);
                                cmdDetalle.Parameters.AddWithValue("@Subtotal", subtotalItem);
                                cmdDetalle.Parameters.AddWithValue("@IVA", ivaItem);

                                cmdDetalle.ExecuteNonQuery();
                            }

                            // Actualizar el stock
                            string queryStock = "UPDATE Productos SET Stock = Stock - @Cantidad WHERE ProductoID = @ProductoID";
                            using (SqlCommand cmdStock = new SqlCommand(queryStock, conn, transaction))
                            {
                                cmdStock.Parameters.AddWithValue("@ProductoID", dr["ProductoID"]);
                                cmdStock.Parameters.AddWithValue("@Cantidad", dr["Cantidad"]);
                                cmdStock.ExecuteNonQuery();
                            }
                        }

                        // Insertar los datos del pago
                        if (ddlMetodoPago.SelectedItem.Text.Contains("Tarjeta"))
                        {
                            string queryPago = @"INSERT INTO DetallesPago (PedidoID, MetodoPagoID, NumeroTarjeta, 
                                               FechaVencimiento, CVV, EstadoPago) 
                                               VALUES (@PedidoID, @MetodoPagoID, @NumeroTarjeta, @FechaVencimiento, 
                                               @CVV, 'Procesado')";

                            using (SqlCommand cmdPago = new SqlCommand(queryPago, conn, transaction))
                            {
                                cmdPago.Parameters.AddWithValue("@PedidoID", pedidoID);
                                cmdPago.Parameters.AddWithValue("@MetodoPagoID", ddlMetodoPago.SelectedValue);
                                cmdPago.Parameters.AddWithValue("@NumeroTarjeta", txtNumeroTarjeta.Text);
                                cmdPago.Parameters.AddWithValue("@FechaVencimiento", 
                                    DateTime.ParseExact(txtFechaVencimiento.Text, "MM/yy", null));
                                cmdPago.Parameters.AddWithValue("@CVV", txtCVV.Text);

                                cmdPago.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        LimpiarFormulario();
                        CargarPedidos();
                        MostrarMensaje("Pedido creado exitosamente.");
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MostrarError("Error al crear el pedido: " + ex.Message);
                }
            }
        }

        private void LimpiarFormulario()
        {
            ddlCliente.SelectedIndex = 0;
            ddlVendedor.SelectedIndex = 0;
            ddlMetodoEnvio.SelectedIndex = 0;
            ddlMetodoPago.SelectedIndex = 0;
            LimpiarSeleccionProducto();
            InicializarDetallesPedido();
            gvDetallesPedido.DataSource = dtDetallesPedido;
            gvDetallesPedido.DataBind();
            ActualizarTotales();
            datosTarjeta.Visible = false;
            txtNumeroTarjeta.Text = string.Empty;
            txtFechaVencimiento.Text = string.Empty;
            txtCVV.Text = string.Empty;
        }

        private void LimpiarSeleccionProducto()
        {
            ddlProducto.SelectedIndex = 0;
            txtCantidad.Text = string.Empty;
            lblPrecioUnitario.Text = string.Empty;
            lblSubtotalItem.Text = string.Empty;
        }

        protected void gvDetallesPedido_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EliminarItem")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                dtDetallesPedido.Rows.RemoveAt(index);
                gvDetallesPedido.DataSource = dtDetallesPedido;
                gvDetallesPedido.DataBind();
                ActualizarTotales();
            }
        }

        private void CargarPedidos(string filtro = "")
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ProtegemosTuSaludDB"].ConnectionString))
            {
                string query = @"SELECT P.PedidoID, P.FechaPedido, C.Nombre + ' ' + C.Apellido AS Cliente, 
                               P.Total, EP.Nombre AS Estado
                               FROM Pedidos P
                               INNER JOIN Clientes C ON P.ClienteID = C.ClienteID
                               INNER JOIN EstadoPedido EP ON P.EstadoID = EP.EstadoID
                               WHERE (@Filtro = '' OR P.PedidoID LIKE @Filtro + '%' 
                               OR C.Nombre LIKE @Filtro + '%' OR C.Apellido LIKE @Filtro + '%')
                               ORDER BY P.FechaPedido DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Filtro", filtro);
                    try
                    {
                        conn.Open();
                        gvPedidos.DataSource = cmd.ExecuteReader();
                        gvPedidos.DataBind();
                    }
                    catch (Exception ex)
                    {
                        MostrarError("Error al cargar los pedidos: " + ex.Message);
                    }
                }
            }
        }

        protected string GetEstadoClass(string estado)
        {
            switch (estado.ToLower())
            {
                case "pendiente":
                    return "warning";
                case "pagado":
                    return "info";
                case "procesado":
                    return "primary";
                case "enviado":
                    return "success";
                case "entregado":
                    return "secondary";
                default:
                    return "light";
            }
        }

        private void MostrarError(string mensaje)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showalert", 
                $"alert('{mensaje}');", true);
        }

        private void MostrarMensaje(string mensaje)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showalert", 
                $"alert('{mensaje}');", true);
        }

        protected void btnBuscarPedido_Click(object sender, EventArgs e)
        {
            CargarPedidos(txtBuscarPedido.Text.Trim());
        }

        protected void ddlMetodoEnvio_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarTotales();
            if (!string.IsNullOrEmpty(ddlMetodoEnvio.SelectedValue))
            {
                lblFechaEstimada.Text = DateTime.Now.AddDays(
                    ddlMetodoEnvio.SelectedItem.Text.Contains("Express") ? 2 : 5
                ).ToString("d");
            }
        }

        protected void ddlCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Aquí puedes agregar lógica adicional cuando se selecciona un cliente
        }

        protected void gvPedidos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "VerDetalles")
            {
                // Implementar la lógica para mostrar los detalles del pedido
                string pedidoID = e.CommandArgument.ToString();
                Response.Redirect($"DetallePedido.aspx?id={pedidoID}");
            }
            else if (e.CommandName == "ImprimirFactura")
            {
                // Implementar la lógica para imprimir la factura
                string pedidoID = e.CommandArgument.ToString();
                Response.Redirect($"Factura.aspx?id={pedidoID}");
            }
        }
    }
}