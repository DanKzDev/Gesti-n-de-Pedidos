using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Parcial_2
{
    public partial class Vendedores : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarVendedores();
            }
        }

        private void CargarVendedores()
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ProtegemosTuSaludDB"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT VendedorID, Cedula, Nombre, Apellido, Celular FROM Vendedores", conn))
                {
                    try
                    {
                        conn.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvVendedores.DataSource = dt;
                        gvVendedores.DataBind();
                    }
                    catch (Exception ex)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", 
                            "alert('Error al cargar los vendedores: " + ex.Message + "');", true);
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
                    string query = @"INSERT INTO Vendedores (Cedula, Nombre, Apellido, Direccion, TelFijo, Celular, 
                                   Correo, Edad, Sexo) VALUES (@Cedula, @Nombre, @Apellido, @Direccion, @TelFijo, 
                                   @Celular, @Correo, @Edad, @Sexo)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Cedula", txtCedula.Text);
                        cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                        cmd.Parameters.AddWithValue("@Apellido", txtApellido.Text);
                        cmd.Parameters.AddWithValue("@Direccion", txtDireccion.Text);
                        cmd.Parameters.AddWithValue("@TelFijo", string.IsNullOrEmpty(txtTelFijo.Text) ? (object)DBNull.Value : txtTelFijo.Text);
                        cmd.Parameters.AddWithValue("@Celular", txtCelular.Text);
                        cmd.Parameters.AddWithValue("@Correo", txtCorreo.Text);
                        cmd.Parameters.AddWithValue("@Edad", Convert.ToInt32(txtEdad.Text));
                        cmd.Parameters.AddWithValue("@Sexo", ddlSexo.SelectedValue);

                        try
                        {
                            conn.Open();
                            cmd.ExecuteNonQuery();
                            LimpiarFormulario();
                            CargarVendedores();
                            ScriptManager.RegisterStartupScript(this, GetType(), "showalert", 
                                "alert('Vendedor guardado exitosamente.');", true);
                        }
                        catch (Exception ex)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "showalert", 
                                "alert('Error al guardar el vendedor: " + ex.Message + "');", true);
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
            txtCedula.Text = string.Empty;
            txtNombre.Text = string.Empty;
            txtApellido.Text = string.Empty;
            txtDireccion.Text = string.Empty;
            txtTelFijo.Text = string.Empty;
            txtCelular.Text = string.Empty;
            txtCorreo.Text = string.Empty;
            txtEdad.Text = string.Empty;
            ddlSexo.SelectedIndex = 0;
        }

        protected void gvVendedores_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditarVendedor")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvVendedores.Rows[index];
                string cedula = row.Cells[0].Text;
                CargarDatosVendedor(cedula);
            }
            else if (e.CommandName == "EliminarVendedor")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvVendedores.Rows[index];
                string cedula = row.Cells[0].Text;
                EliminarVendedor(cedula);
            }
        }

        private void CargarDatosVendedor(string cedula)
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ProtegemosTuSaludDB"].ConnectionString))
            {
                string query = "SELECT * FROM Vendedores WHERE Cedula = @Cedula";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Cedula", cedula);
                    try
                    {
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            txtCedula.Text = reader["Cedula"].ToString();
                            txtNombre.Text = reader["Nombre"].ToString();
                            txtApellido.Text = reader["Apellido"].ToString();
                            txtDireccion.Text = reader["Direccion"].ToString();
                            txtTelFijo.Text = reader["TelFijo"].ToString();
                            txtCelular.Text = reader["Celular"].ToString();
                            txtCorreo.Text = reader["Correo"].ToString();
                            txtEdad.Text = reader["Edad"].ToString();
                            ddlSexo.SelectedValue = reader["Sexo"].ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", 
                            "alert('Error al cargar los datos del vendedor: " + ex.Message + "');", true);
                    }
                }
            }
        }

        private void EliminarVendedor(string cedula)
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ProtegemosTuSaludDB"].ConnectionString))
            {
                string query = "DELETE FROM Vendedores WHERE Cedula = @Cedula";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Cedula", cedula);
                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        CargarVendedores();
                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", 
                            "alert('Vendedor eliminado exitosamente.');", true);
                    }
                    catch (Exception ex)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", 
                            "alert('Error al eliminar el vendedor: " + ex.Message + "');", true);
                    }
                }
            }
        }
    }
}