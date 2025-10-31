<%@ Page Title="Gestión de Pedidos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Pedidos.aspx.cs" Inherits="Parcial_2.Pedidos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h2 class="mb-4">Gestión de Pedidos</h2>

        <div class="row">
            <div class="col-md-12">
                <div class="card mb-4">
                    <div class="card-header">
                        <h3 class="card-title">Nuevo Pedido</h3>
                    </div>
                    <div class="card-body">
                        <div class="row">
                            <div class="col-md-4">
                                <div class="mb-3">
                                    <asp:Label runat="server" AssociatedControlID="ddlCliente" CssClass="form-label">Cliente</asp:Label>
                                    <asp:DropDownList ID="ddlCliente" runat="server" CssClass="form-select" AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlCliente_SelectedIndexChanged">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlCliente"
                                        CssClass="text-danger" ErrorMessage="Seleccione un cliente." />
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="mb-3">
                                    <asp:Label runat="server" AssociatedControlID="ddlVendedor" CssClass="form-label">Vendedor</asp:Label>
                                    <asp:DropDownList ID="ddlVendedor" runat="server" CssClass="form-select">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlVendedor"
                                        CssClass="text-danger" ErrorMessage="Seleccione un vendedor." />
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="mb-3">
                                    <asp:Label runat="server" AssociatedControlID="ddlMetodoEnvio" CssClass="form-label">Método de Envío</asp:Label>
                                    <asp:DropDownList ID="ddlMetodoEnvio" runat="server" CssClass="form-select" AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlMetodoEnvio_SelectedIndexChanged">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlMetodoEnvio"
                                        CssClass="text-danger" ErrorMessage="Seleccione un método de envío." />
                                </div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-md-12">
                                <h4 class="mb-3">Agregar Productos</h4>
                                <div class="row">
                                    <div class="col-md-4">
                                        <asp:DropDownList ID="ddlProducto" runat="server" CssClass="form-select" AutoPostBack="true"
                                            OnSelectedIndexChanged="ddlProducto_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtCantidad" runat="server" CssClass="form-control" TextMode="Number" placeholder="Cantidad" />
                                    </div>
                                    <div class="col-md-2">
                                        <asp:Label ID="lblPrecioUnitario" runat="server" CssClass="form-control-plaintext" />
                                    </div>
                                    <div class="col-md-2">
                                        <asp:Label ID="lblSubtotalItem" runat="server" CssClass="form-control-plaintext" />
                                    </div>
                                    <div class="col-md-2">
                                        <asp:Button ID="btnAgregarProducto" runat="server" Text="Agregar" CssClass="btn btn-primary"
                                            OnClick="btnAgregarProducto_Click" />
                                    </div>
                                </div>

                                <div class="table-responsive mt-3">
                                    <asp:GridView ID="gvDetallesPedido" runat="server" CssClass="table table-striped table-bordered"
                                        AutoGenerateColumns="False" OnRowCommand="gvDetallesPedido_RowCommand">
                                        <Columns>
                                            <asp:BoundField DataField="Codigo" HeaderText="Código" />
                                            <asp:BoundField DataField="Nombre" HeaderText="Producto" />
                                            <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" />
                                            <asp:BoundField DataField="PrecioUnitario" HeaderText="Precio Unit." DataFormatString="{0:C}" />
                                            <asp:BoundField DataField="Subtotal" HeaderText="Subtotal" DataFormatString="{0:C}" />
                                            <asp:TemplateField HeaderText="Acciones">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="btnEliminar" runat="server" CssClass="btn btn-danger btn-sm"
                                                        CommandName="EliminarItem" CommandArgument='<%# Container.DataItemIndex %>'>
                                                        <i class="fas fa-trash"></i> Eliminar
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                        <div class="row mt-4">
                            <div class="col-md-4">
                                <div class="mb-3">
                                    <asp:Label runat="server" AssociatedControlID="ddlMetodoPago" CssClass="form-label">Método de Pago</asp:Label>
                                    <asp:DropDownList ID="ddlMetodoPago" runat="server" CssClass="form-select" AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlMetodoPago_SelectedIndexChanged">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlMetodoPago"
                                        CssClass="text-danger" ErrorMessage="Seleccione un método de pago." />
                                </div>

                                <div id="datosTarjeta" runat="server" visible="false">
                                    <div class="mb-3">
                                        <asp:Label runat="server" AssociatedControlID="txtNumeroTarjeta" CssClass="form-label">Número de Tarjeta</asp:Label>
                                        <asp:TextBox ID="txtNumeroTarjeta" runat="server" CssClass="form-control" />
                                        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtNumeroTarjeta"
                                            CssClass="text-danger" ErrorMessage="Número de tarjeta inválido"
                                            ValidationExpression="^[0-9]{16}$" />
                                    </div>
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="mb-3">
                                                <asp:Label runat="server" AssociatedControlID="txtFechaVencimiento" CssClass="form-label">Fecha Vencimiento (MM/YY)</asp:Label>
                                                <asp:TextBox ID="txtFechaVencimiento" runat="server" CssClass="form-control" />
                                                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtFechaVencimiento"
                                                    CssClass="text-danger" ErrorMessage="Formato inválido (MM/YY)"
                                                    ValidationExpression="^(0[1-9]|1[0-2])\/([0-9]{2})$" />
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="mb-3">
                                                <asp:Label runat="server" AssociatedControlID="txtCVV" CssClass="form-label">CVV</asp:Label>
                                                <asp:TextBox ID="txtCVV" runat="server" CssClass="form-control" MaxLength="4" />
                                                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtCVV"
                                                    CssClass="text-danger" ErrorMessage="CVV inválido"
                                                    ValidationExpression="^[0-9]{3,4}$" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="col-md-4">
                                <div class="card">
                                    <div class="card-body">
                                        <h5 class="card-title">Resumen del Pedido</h5>
                                        <div class="d-flex justify-content-between mb-2">
                                            <span>Subtotal:</span>
                                            <asp:Label ID="lblSubtotal" runat="server" />
                                        </div>
                                        <div class="d-flex justify-content-between mb-2">
                                            <span>IVA (19%):</span>
                                            <asp:Label ID="lblIVA" runat="server" />
                                        </div>
                                        <div class="d-flex justify-content-between mb-2">
                                            <span>Costo de Envío:</span>
                                            <asp:Label ID="lblCostoEnvio" runat="server" />
                                        </div>
                                        <hr />
                                        <div class="d-flex justify-content-between">
                                            <strong>Total:</strong>
                                            <asp:Label ID="lblTotal" runat="server" CssClass="h4" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="col-md-4">
                                <div class="card">
                                    <div class="card-body">
                                        <h5 class="card-title">Fecha Estimada de Entrega</h5>
                                        <asp:Label ID="lblFechaEstimada" runat="server" CssClass="h4" />
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="row mt-4">
                            <div class="col-12">
                                <div class="d-grid gap-2">
                                    <asp:Button ID="btnFinalizarPedido" runat="server" Text="Finalizar Pedido" 
                                        CssClass="btn btn-success btn-lg" OnClick="btnFinalizarPedido_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="row">
            <div class="col-md-12">
                <div class="card">
                    <div class="card-header">
                        <h3 class="card-title">Lista de Pedidos</h3>
                        <div class="input-group mt-3">
                            <asp:TextBox ID="txtBuscarPedido" runat="server" CssClass="form-control" placeholder="Buscar pedido..." />
                            <asp:Button ID="btnBuscarPedido" runat="server" Text="Buscar" CssClass="btn btn-outline-primary" 
                                OnClick="btnBuscarPedido_Click" CausesValidation="false" />
                        </div>
                    </div>
                    <div class="card-body">
                        <asp:GridView ID="gvPedidos" runat="server" CssClass="table table-striped table-bordered"
                            AutoGenerateColumns="False" OnRowCommand="gvPedidos_RowCommand">
                            <Columns>
                                <asp:BoundField DataField="PedidoID" HeaderText="No. Pedido" />
                                <asp:BoundField DataField="FechaPedido" HeaderText="Fecha" DataFormatString="{0:d}" />
                                <asp:BoundField DataField="Cliente" HeaderText="Cliente" />
                                <asp:BoundField DataField="Total" HeaderText="Total" DataFormatString="{0:C}" />
                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <span class='badge bg-<%# GetEstadoClass(Eval("Estado").ToString()) %>'>
                                            <%# Eval("Estado") %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Acciones">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnVerDetalles" runat="server" CssClass="btn btn-info btn-sm"
                                            CommandName="VerDetalles" CommandArgument='<%# Eval("PedidoID") %>'>
                                            <i class="fas fa-eye"></i> Ver Detalles
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="btnImprimir" runat="server" CssClass="btn btn-secondary btn-sm"
                                            CommandName="ImprimirFactura" CommandArgument='<%# Eval("PedidoID") %>'>
                                            <i class="fas fa-print"></i> Imprimir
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