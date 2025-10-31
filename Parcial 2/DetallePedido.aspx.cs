using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Parcial_2
{
    public partial class DetallePedido : Page
    {
        private string pedidoID;

        protected void Page_Load(object sender, EventArgs e)
        {
            pedidoID = Request.QueryString["id"];
            if (string.IsNullOrEmpty(pedidoID))
            {
                Response.Redirect("Pedidos.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarEstadosPedido();
                CargarDetallePedido();
            }
        }

        private void CargarEstadosPedido()
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ProtegemosTuSaludDB"].ConnectionString))
            {
                string query = "SELECT EstadoID, Nombre FROM EstadoPedido ORDER BY EstadoID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        ddlEstadoPedido.DataSource = cmd.ExecuteReader();
                        ddlEstadoPedido.DataTextField = "Nombre";
                        ddlEstadoPedido.DataValueField = "EstadoID";
                        ddlEstadoPedido.DataBind();
                    }
                    catch (Exception ex)
                    {
                        MostrarError("Error al cargar los estados: " + ex.Message);
                    }
                }
            }
        }

        private void CargarDetallePedido()
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ProtegemosTuSaludDB"].ConnectionString))
            {
                string query = @"SELECT 
                                P.PedidoID,
                                P.FechaPedido,
                                C.Cedula AS ClienteCedula,
                                C.Nombre AS ClienteNombre,
                                C.Apellido AS ClienteApellido,
                                C.Direccion AS ClienteDireccion,
                                C.Correo AS ClienteEmail,
                                C.Celular AS ClienteTelefono,
                                V.Nombre + ' ' + V.Apellido AS NombreVendedor,
                                ME.Nombre AS MetodoEnvio,
                                MP.Nombre AS MetodoPago,
                                EP.Nombre AS EstadoPedido,
                                EP.EstadoID,
                                P.FechaEstimadaEntrega,
                                P.Subtotal,
                                P.IVA,
                                P.CostoEnvio,
                                P.Total,
                                ISNULL(DP.EstadoPago, 'Pendiente') AS EstadoPago
                               FROM Pedidos P
                               INNER JOIN Clientes C ON P.ClienteID = C.ClienteID
                               INNER JOIN Vendedores V ON P.VendedorID = V.VendedorID
                               INNER JOIN MetodoEnvio ME ON P.MetodoEnvioID = ME.MetodoEnvioID
                               INNER JOIN MetodoPago MP ON P.MetodoPagoID = MP.MetodoPagoID
                               INNER JOIN EstadoPedido EP ON P.EstadoID = EP.EstadoID
                               LEFT JOIN DetallesPago DP ON P.PedidoID = DP.PedidoID
                               WHERE P.PedidoID = @PedidoID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PedidoID", pedidoID);
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblNumeroPedido.Text = $"#{reader["PedidoID"]}";
                                lblFechaPedido.Text = Convert.ToDateTime(reader["FechaPedido"]).ToString("dd/MM/yyyy HH:mm");
                                
                                lblClienteNombre.Text = $"{reader["ClienteNombre"]} {reader["ClienteApellido"]}";
                                lblClienteCedula.Text = reader["ClienteCedula"].ToString();
                                lblClienteDireccion.Text = reader["ClienteDireccion"].ToString();
                                lblClienteEmail.Text = reader["ClienteEmail"].ToString();
                                lblClienteTelefono.Text = reader["ClienteTelefono"].ToString();

                                lblVendedor.Text = reader["NombreVendedor"].ToString();
                                lblMetodoEnvio.Text = reader["MetodoEnvio"].ToString();
                                lblMetodoPago.Text = reader["MetodoPago"].ToString();
                                
                                string estadoPedido = reader["EstadoPedido"].ToString();
                                lblEstadoPedido.Text = estadoPedido;
                                lblEstadoPedido.CssClass = $"badge bg-{ObtenerColorEstado(estadoPedido)}";
                                
                                string estadoPago = reader["EstadoPago"].ToString();
                                lblEstadoPago.Text = estadoPago;
                                lblEstadoPago.CssClass = $"badge bg-{ObtenerColorEstadoPago(estadoPago)}";

                                lblFechaEntrega.Text = Convert.ToDateTime(reader["FechaEstimadaEntrega"]).ToString("dd/MM/yyyy");

                                lblSubtotal.Text = Convert.ToDecimal(reader["Subtotal"]).ToString("C");
                                lblIVA.Text = Convert.ToDecimal(reader["IVA"]).ToString("C");
                                lblCostoEnvio.Text = Convert.ToDecimal(reader["CostoEnvio"]).ToString("C");
                                lblTotal.Text = Convert.ToDecimal(reader["Total"]).ToString("C");

                                ddlEstadoPedido.SelectedValue = reader["EstadoID"].ToString();
                            }
                        }

                        // Cargar los detalles del pedido
                        query = @"SELECT 
                                 P.Codigo,
                                 P.Nombre,
                                 DP.Cantidad,
                                 DP.PrecioUnitario,
                                 DP.Subtotal
                                FROM DetallePedido DP
                                INNER JOIN Productos P ON DP.ProductoID = P.ProductoID
                                WHERE DP.PedidoID = @PedidoID";

                        cmd.CommandText = query;
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            gvDetallesPedido.DataSource = dt;
                            gvDetallesPedido.DataBind();
                        }
                    }
                    catch (Exception ex)
                    {
                        MostrarError("Error al cargar los datos del pedido: " + ex.Message);
                    }
                }
            }
        }

        protected void btnActualizarEstado_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ProtegemosTuSaludDB"].ConnectionString))
            {
                string query = "UPDATE Pedidos SET EstadoID = @EstadoID WHERE PedidoID = @PedidoID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EstadoID", ddlEstadoPedido.SelectedValue);
                    cmd.Parameters.AddWithValue("@PedidoID", pedidoID);
                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        CargarDetallePedido();
                        MostrarMensaje("Estado actualizado exitosamente.");
                    }
                    catch (Exception ex)
                    {
                        MostrarError("Error al actualizar el estado: " + ex.Message);
                    }
                }
            }
        }

        protected void btnImprimir_Click(object sender, EventArgs e)
        {
            Response.Redirect($"Factura.aspx?id={pedidoID}");
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("Pedidos.aspx");
        }

        private string ObtenerColorEstado(string estado)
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

        private string ObtenerColorEstadoPago(string estado)
        {
            switch (estado.ToLower())
            {
                case "procesado":
                    return "success";
                case "pendiente":
                    return "warning";
                case "rechazado":
                    return "danger";
                default:
                    return "secondary";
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
    }
}