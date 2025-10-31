<%@ Page Title="Gestión de Vendedores" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Vendedores.aspx.cs" Inherits="Parcial_2.Vendedores" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h2 class="mb-4">Gestión de Vendedores</h2>
        
        <div class="row">
            <div class="col-md-6">
                <div class="card">
                    <div class="card-header">
                        <h3 class="card-title">Registro de Vendedor</h3>
                    </div>
                    <div class="card-body">
                        <div class="mb-3">
                            <asp:Label runat="server" AssociatedControlID="txtCedula" CssClass="form-label">Cédula</asp:Label>
                            <asp:TextBox ID="txtCedula" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCedula"
                                CssClass="text-danger" ErrorMessage="La cédula es obligatoria." />
                            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtCedula"
                                CssClass="text-danger" ErrorMessage="Ingrese una cédula válida."
                                ValidationExpression="^\d{8,12}$" />
                        </div>

                        <div class="mb-3">
                            <asp:Label runat="server" AssociatedControlID="txtNombre" CssClass="form-label">Nombre</asp:Label>
                            <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNombre"
                                CssClass="text-danger" ErrorMessage="El nombre es obligatorio." />
                        </div>

                        <div class="mb-3">
                            <asp:Label runat="server" AssociatedControlID="txtApellido" CssClass="form-label">Apellido</asp:Label>
                            <asp:TextBox ID="txtApellido" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtApellido"
                                CssClass="text-danger" ErrorMessage="El apellido es obligatorio." />
                        </div>

                        <div class="mb-3">
                            <asp:Label runat="server" AssociatedControlID="txtDireccion" CssClass="form-label">Dirección</asp:Label>
                            <asp:TextBox ID="txtDireccion" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDireccion"
                                CssClass="text-danger" ErrorMessage="La dirección es obligatoria." />
                        </div>

                        <div class="row mb-3">
                            <div class="col-md-6">
                                <asp:Label runat="server" AssociatedControlID="txtTelFijo" CssClass="form-label">Teléfono Fijo</asp:Label>
                                <asp:TextBox ID="txtTelFijo" runat="server" CssClass="form-control" />
                                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtTelFijo"
                                    CssClass="text-danger" ErrorMessage="Ingrese un teléfono válido."
                                    ValidationExpression="^\d{7,10}$" />
                            </div>
                            <div class="col-md-6">
                                <asp:Label runat="server" AssociatedControlID="txtCelular" CssClass="form-label">Celular</asp:Label>
                                <asp:TextBox ID="txtCelular" runat="server" CssClass="form-control" />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCelular"
                                    CssClass="text-danger" ErrorMessage="El celular es obligatorio." />
                                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtCelular"
                                    CssClass="text-danger" ErrorMessage="Ingrese un celular válido."
                                    ValidationExpression="^\d{10}$" />
                            </div>
                        </div>

                        <div class="mb-3">
                            <asp:Label runat="server" AssociatedControlID="txtCorreo" CssClass="form-label">Correo Electrónico</asp:Label>
                            <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control" TextMode="Email" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCorreo"
                                CssClass="text-danger" ErrorMessage="El correo es obligatorio." />
                            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtCorreo"
                                CssClass="text-danger" ErrorMessage="Ingrese un correo válido."
                                ValidationExpression="^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$" />
                        </div>

                        <div class="row mb-3">
                            <div class="col-md-6">
                                <asp:Label runat="server" AssociatedControlID="txtEdad" CssClass="form-label">Edad</asp:Label>
                                <asp:TextBox ID="txtEdad" runat="server" CssClass="form-control" TextMode="Number" />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEdad"
                                    CssClass="text-danger" ErrorMessage="La edad es obligatoria." />
                                <asp:RangeValidator runat="server" ControlToValidate="txtEdad"
                                    CssClass="text-danger" ErrorMessage="La edad debe estar entre 18 y 65 años."
                                    MinimumValue="18" MaximumValue="65" Type="Integer" />
                            </div>
                            <div class="col-md-6">
                                <asp:Label runat="server" AssociatedControlID="ddlSexo" CssClass="form-label">Sexo</asp:Label>
                                <asp:DropDownList ID="ddlSexo" runat="server" CssClass="form-select">
                                    <asp:ListItem Value="">Seleccione...</asp:ListItem>
                                    <asp:ListItem Value="M">Masculino</asp:ListItem>
                                    <asp:ListItem Value="F">Femenino</asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlSexo"
                                    CssClass="text-danger" ErrorMessage="El sexo es obligatorio." />
                            </div>
                        </div>

                        <div class="d-grid gap-2">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar Vendedor" 
                                CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
                            <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar Formulario" 
                                CssClass="btn btn-secondary" OnClick="btnLimpiar_Click" CausesValidation="false" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-md-6">
                <div class="card">
                    <div class="card-header">
                        <h3 class="card-title">Lista de Vendedores</h3>
                    </div>
                    <div class="card-body">
                        <asp:GridView ID="gvVendedores" runat="server" CssClass="table table-striped table-bordered"
                            AutoGenerateColumns="False" DataKeyNames="VendedorID"
                            OnRowCommand="gvVendedores_RowCommand">
                            <Columns>
                                <asp:BoundField DataField="Cedula" HeaderText="Cédula" />
                                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                                <asp:BoundField DataField="Apellido" HeaderText="Apellido" />
                                <asp:BoundField DataField="Celular" HeaderText="Celular" />
                                <asp:TemplateField HeaderText="Acciones">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnEditar" runat="server" CssClass="btn btn-warning btn-sm"
                                            CommandName="EditarVendedor" CommandArgument='<%# Container.DataItemIndex %>'>
                                            <i class="fas fa-edit"></i> Editar
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="btnEliminar" runat="server" CssClass="btn btn-danger btn-sm"
                                            CommandName="EliminarVendedor" CommandArgument='<%# Container.DataItemIndex %>'
                                            OnClientClick="return confirm('¿Está seguro de eliminar este vendedor?');">
                                            <i class="fas fa-trash"></i> Eliminar
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>