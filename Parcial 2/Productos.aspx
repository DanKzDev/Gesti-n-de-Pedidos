<%@ Page Title="Gestión de Productos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Productos.aspx.cs" Inherits="Parcial_2.Productos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h2 class="mb-4">Gestión de Productos</h2>
        
        <div class="row">
            <div class="col-md-6">
                <div class="card">
                    <div class="card-header">
                        <h3 class="card-title">Registro de Producto</h3>
                    </div>
                    <div class="card-body">
                        <div class="mb-3">
                            <asp:Label runat="server" AssociatedControlID="txtCodigo" CssClass="form-label">Código</asp:Label>
                            <asp:TextBox ID="txtCodigo" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCodigo"
                                CssClass="text-danger" ErrorMessage="El código es obligatorio." />
                        </div>

                        <div class="mb-3">
                            <asp:Label runat="server" AssociatedControlID="txtNombre" CssClass="form-label">Nombre</asp:Label>
                            <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNombre"
                                CssClass="text-danger" ErrorMessage="El nombre es obligatorio." />
                        </div>

                        <div class="mb-3">
                            <asp:Label runat="server" AssociatedControlID="txtDescripcion" CssClass="form-label">Descripción</asp:Label>
                            <asp:TextBox ID="txtDescripcion" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                        </div>

                        <div class="row mb-3">
                            <div class="col-md-6">
                                <asp:Label runat="server" AssociatedControlID="txtPrecio" CssClass="form-label">Precio</asp:Label>
                                <asp:TextBox ID="txtPrecio" runat="server" CssClass="form-control" TextMode="Number" Step="0.01" />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPrecio"
                                    CssClass="text-danger" ErrorMessage="El precio es obligatorio." />
                                <asp:CompareValidator runat="server" ControlToValidate="txtPrecio"
                                    CssClass="text-danger" ErrorMessage="El precio debe ser mayor que 0."
                                    Operator="GreaterThan" Type="Double" ValueToCompare="0" />
                            </div>
                            <div class="col-md-6">
                                <asp:Label runat="server" AssociatedControlID="txtStock" CssClass="form-label">Stock</asp:Label>
                                <asp:TextBox ID="txtStock" runat="server" CssClass="form-control" TextMode="Number" />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtStock"
                                    CssClass="text-danger" ErrorMessage="El stock es obligatorio." />
                                <asp:CompareValidator runat="server" ControlToValidate="txtStock"
                                    CssClass="text-danger" ErrorMessage="El stock debe ser mayor o igual a 0."
                                    Operator="GreaterThanEqual" Type="Integer" ValueToCompare="0" />
                            </div>
                        </div>

                        <div class="mb-3">
                            <asp:Label runat="server" AssociatedControlID="txtStockMinimo" CssClass="form-label">Stock Mínimo</asp:Label>
                            <asp:TextBox ID="txtStockMinimo" runat="server" CssClass="form-control" TextMode="Number" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtStockMinimo"
                                CssClass="text-danger" ErrorMessage="El stock mínimo es obligatorio." />
                            <asp:CompareValidator runat="server" ControlToValidate="txtStockMinimo"
                                CssClass="text-danger" ErrorMessage="El stock mínimo debe ser mayor o igual a 0."
                                Operator="GreaterThanEqual" Type="Integer" ValueToCompare="0" />
                        </div>

                        <div class="d-grid gap-2">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar Producto" 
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
                        <h3 class="card-title">Lista de Productos</h3>
                        <div class="input-group mt-3">
                            <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" placeholder="Buscar producto..." />
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-outline-primary" 
                                OnClick="btnBuscar_Click" CausesValidation="false" />
                        </div>
                    </div>
                    <div class="card-body">
                        <asp:GridView ID="gvProductos" runat="server" CssClass="table table-striped table-bordered"
                            AutoGenerateColumns="False" DataKeyNames="ProductoID"
                            OnRowCommand="gvProductos_RowCommand">
                            <Columns>
                                <asp:BoundField DataField="Codigo" HeaderText="Código" />
                                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                                <asp:BoundField DataField="Precio" HeaderText="Precio" DataFormatString="{0:C}" />
                                <asp:BoundField DataField="Stock" HeaderText="Stock" />
                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <%# Convert.ToInt32(Eval("Stock")) <= Convert.ToInt32(Eval("StockMinimo")) ? 
                                            "<span class='badge bg-danger'>Stock Bajo</span>" : 
                                            "<span class='badge bg-success'>Disponible</span>" %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Acciones">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnEditar" runat="server" CssClass="btn btn-warning btn-sm"
                                            CommandName="EditarProducto" CommandArgument='<%# Container.DataItemIndex %>'>
                                            <i class="fas fa-edit"></i> Editar
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="btnEliminar" runat="server" CssClass="btn btn-danger btn-sm"
                                            CommandName="EliminarProducto" CommandArgument='<%# Container.DataItemIndex %>'
                                            OnClientClick="return confirm('¿Está seguro de eliminar este producto?');">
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