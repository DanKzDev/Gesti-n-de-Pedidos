using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace Parcial_2
{
    public partial class Factura : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string pedidoID = Request.QueryString["id"];
                if (string.IsNullOrEmpty(pedidoID))
                {
                    Response.Redirect("Pedidos.aspx");
                    return;
                }

                CargarDatosFactura(pedidoID);
            }
        }

        private void CargarDatosFactura(string pedidoID)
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
                                P.FechaEstimadaEntrega,
                                P.Subtotal,
                                P.IVA,
                                P.CostoEnvio,
                                P.Total
                               FROM Pedidos P
                               INNER JOIN Clientes C ON P.ClienteID = C.ClienteID
                               INNER JOIN Vendedores V ON P.VendedorID = V.VendedorID
                               INNER JOIN MetodoEnvio ME ON P.MetodoEnvioID = ME.MetodoEnvioID
                               INNER JOIN MetodoPago MP ON P.MetodoPagoID = MP.MetodoPagoID
                               INNER JOIN EstadoPedido EP ON P.EstadoID = EP.EstadoID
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
                                lblNumeroFactura.Text = reader["PedidoID"].ToString().PadLeft(8, '0');
                                lblFechaPedido.Text = Convert.ToDateTime(reader["FechaPedido"]).ToString("dd/MM/yyyy HH:mm");
                                
                                lblClienteNombre.Text = $"{reader["ClienteNombre"]} {reader["ClienteApellido"]}";
                                lblClienteCedula.Text = reader["ClienteCedula"].ToString();
                                lblClienteDireccion.Text = reader["ClienteDireccion"].ToString();
                                lblClienteEmail.Text = reader["ClienteEmail"].ToString();
                                lblClienteTelefono.Text = reader["ClienteTelefono"].ToString();

                                lblVendedor.Text = reader["NombreVendedor"].ToString();
                                lblMetodoEnvio.Text = reader["MetodoEnvio"].ToString();
                                lblMetodoPago.Text = reader["MetodoPago"].ToString();
                                lblEstadoPedido.Text = reader["EstadoPedido"].ToString();
                                lblFechaEntrega.Text = Convert.ToDateTime(reader["FechaEstimadaEntrega"]).ToString("dd/MM/yyyy");

                                lblSubtotal.Text = Convert.ToDecimal(reader["Subtotal"]).ToString("C");
                                lblIVA.Text = Convert.ToDecimal(reader["IVA"]).ToString("C");
                                lblCostoEnvio.Text = Convert.ToDecimal(reader["CostoEnvio"]).ToString("C");
                                lblTotal.Text = Convert.ToDecimal(reader["Total"]).ToString("C");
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
                            gvDetallesFactura.DataSource = dt;
                            gvDetallesFactura.DataBind();
                        }
                    }
                    catch (Exception ex)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert",
                            $"alert('Error al cargar los datos de la factura: {ex.Message}');", true);
                    }
                }
            }
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("Pedidos.aspx");
        }
    }
}