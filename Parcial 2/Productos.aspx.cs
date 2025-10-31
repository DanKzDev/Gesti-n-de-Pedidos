using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Parcial_2
{
    public partial class Productos : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarProductos();
            }
        }

        private void CargarProductos(string filtro = "")
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ProtegemosTuSaludDB"].ConnectionString))
            {
                string query = @"SELECT ProductoID, Codigo, Nombre, Descripcion, Precio, Stock, StockMinimo 
                               FROM Productos 
                               WHERE (@Filtro = '' OR Nombre LIKE @Filtro + '%' OR Codigo LIKE @Filtro + '%')
                               ORDER BY Nombre";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Filtro", filtro);
                    try
                    {
                        conn.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvProductos.DataSource = dt;
                        gvProductos.DataBind();
                    }
                    catch (Exception ex)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", 
                            "alert('Error al cargar los productos: " + ex.Message + "');", true);
                    }
                }
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ProtegemosTuSaludDB"].ConnectionString))
                {
                    string query = @"INSERT INTO Productos (Codigo, Nombre, Descripcion, Precio, Stock, StockMinimo) 
                                   VALUES (@Codigo, @Nombre, @Descripcion, @Precio, @Stock, @StockMinimo)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Codigo", txtCodigo.Text);
                        cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                        cmd.Parameters.AddWithValue("@Descripcion", string.IsNullOrEmpty(txtDescripcion.Text) ? (object)DBNull.Value : txtDescripcion.Text);
                        cmd.Parameters.AddWithValue("@Precio", Convert.ToDecimal(txtPrecio.Text));
                        cmd.Parameters.AddWithValue("@Stock", Convert.ToInt32(txtStock.Text));
                        cmd.Parameters.AddWithValue("@StockMinimo", Convert.ToInt32(txtStockMinimo.Text));

                        try
                        {
                            conn.Open();
                            cmd.ExecuteNonQuery();
                            LimpiarFormulario();
                            CargarProductos();
                            ScriptManager.RegisterStartupScript(this, GetType(), "showalert", 
                                "alert('Producto guardado exitosamente.');", true);
                        }
                        catch (Exception ex)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "showalert", 
                                "alert('Error al guardar el producto: " + ex.Message + "');", true);
                        }
                    }
                }
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtCodigo.Text = string.Empty;
            txtNombre.Text = string.Empty;
            txtDescripcion.Text = string.Empty;
            txtPrecio.Text = string.Empty;
            txtStock.Text = string.Empty;
            txtStockMinimo.Text = string.Empty;
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarProductos(txtBuscar.Text.Trim());
        }

        protected void gvProductos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditarProducto")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvProductos.Rows[index];
                string codigo = row.Cells[0].Text;
                CargarDatosProducto(codigo);
            }
            else if (e.CommandName == "EliminarProducto")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvProductos.Rows[index];
                string codigo = row.Cells[0].Text;
                EliminarProducto(codigo);
            }
        }

        private void CargarDatosProducto(string codigo)
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ProtegemosTuSaludDB"].ConnectionString))
            {
                string query = "SELECT * FROM Productos WHERE Codigo = @Codigo";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Codigo", codigo);
                    try
                    {
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            txtCodigo.Text = reader["Codigo"].ToString();
                            txtNombre.Text = reader["Nombre"].ToString();
                            txtDescripcion.Text = reader["Descripcion"].ToString();
                            txtPrecio.Text = reader["Precio"].ToString();
                            txtStock.Text = reader["Stock"].ToString();
                            txtStockMinimo.Text = reader["StockMinimo"].ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", 
                            "alert('Error al cargar los datos del producto: " + ex.Message + "');", true);
                    }
                }
            }
        }

        private void EliminarProducto(string codigo)
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ProtegemosTuSaludDB"].ConnectionString))
            {
                string query = "DELETE FROM Productos WHERE Codigo = @Codigo";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Codigo", codigo);
                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        CargarProductos();
                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", 
                            "alert('Producto eliminado exitosamente.');", true);
                    }
                    catch (Exception ex)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", 
                            "alert('Error al eliminar el producto: " + ex.Message + "');", true);
                    }
                }
            }
        }
    }
}