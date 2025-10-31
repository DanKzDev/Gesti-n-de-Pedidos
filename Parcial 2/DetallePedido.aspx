<%@ Page Title="Detalle de Pedido" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DetallePedido.aspx.cs" Inherits="Parcial_2.DetallePedido" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h2 class="mb-4">Detalle del Pedido <asp:Label ID="lblNumeroPedido" runat="server" /></h2>

        <div class="row">
            <div class="col-md-6">
                <div class="card mb-4">
                    <div class="card-header">
                        <h5 class="card-title">Información del Cliente</h5>
                    </div>
                    <div class="card-body">
                        <div class="mb-2">
                            <strong>Nombre:</strong>
                            <asp:Label ID="lblClienteNombre" runat="server" />
                        </div>
                        <div class="mb-2">
                            <strong>Cédula:</strong>
                            <asp:Label ID="lblClienteCedula" runat="server" />
                        </div>
                        <div class="mb-2">
                            <strong>Dirección:</strong>
                            <asp:Label ID="lblClienteDireccion" runat="server" />
                        </div>
                        <div class="mb-2">
                            <strong>Teléfono:</strong>
                            <asp:Label ID="lblClienteTelefono" runat="server" />
                        </div>
                        <div class="mb-2">
                            <strong>Email:</strong>
                            <asp:Label ID="lblClienteEmail" runat="server" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-md-6">
                <div class="card mb-4">
                    <div class="card-header">
                        <h5 class="card-title">Información del Pedido</h5>
                    </div>
                    <div class="card-body">
                        <div class="mb-2">
                            <strong>Fecha del Pedido:</strong>
                            <asp:Label ID="lblFechaPedido" runat="server" />
                        </div>
                        <div class="mb-2">
                            <strong>Estado:</strong>
                            <asp:Label ID="lblEstadoPedido" runat="server" CssClass="badge" />
                        </div>
                        <div class="mb-2">
                            <strong>Vendedor:</strong>
                            <asp:Label ID="lblVendedor" runat="server" />
                        </div>
                        <div class="mb-2">
                            <strong>Método de Envío:</strong>
                            <asp:Label ID="lblMetodoEnvio" runat="server" />
                        </div>
                        <div class="mb-2">
                            <strong>Fecha Estimada de Entrega:</strong>
                            <asp:Label ID="lblFechaEntrega" runat="server" />
                        </div>
                    </div>
                </div>

                <div class="card mb-4">
                    <div class="card-header">
                        <h5 class="card-title">Información de Pago</h5>
                    </div>
                    <div class="card-body">
                        <div class="mb-2">
                            <strong>Método de Pago:</strong>
                            <asp:Label ID="lblMetodoPago" runat="server" />
                        </div>
                        <div class="mb-2">
                            <strong>Estado del Pago:</strong>
                            <asp:Label ID="lblEstadoPago" runat="server" CssClass="badge" />
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="card mb-4">
            <div class="card-header">
                <h5 class="card-title">Productos</h5>
            </div>
            <div class="card-body">
                <asp:GridView ID="gvDetallesPedido" runat="server" CssClass="table table-striped table-bordered"
                    AutoGenerateColumns="False">
                    <Columns>
                        <asp:BoundField DataField="Codigo" HeaderText="Código" />
                        <asp:BoundField DataField="Nombre" HeaderText="Producto" />
                        <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" />
                        <asp:BoundField DataField="PrecioUnitario" HeaderText="Precio Unit." DataFormatString="{0:C}" />
                        <asp:BoundField DataField="Subtotal" HeaderText="Subtotal" DataFormatString="{0:C}" />
                    </Columns>
                </asp:GridView>

                <div class="row mt-4">
                    <div class="col-md-6 ml-auto">
                        <table class="table table-clear">
                            <tbody>
                                <tr>
                                    <td class="left"><strong>Subtotal</strong></td>
                                    <td class="right"><asp:Label ID="lblSubtotal" runat="server" /></td>
                                </tr>
                                <tr>
                                    <td class="left"><strong>IVA (19%)</strong></td>
                                    <td class="right"><asp:Label ID="lblIVA" runat="server" /></td>
                                </tr>
                                <tr>
                                    <td class="left"><strong>Costo de Envío</strong></td>
                                    <td class="right"><asp:Label ID="lblCostoEnvio" runat="server" /></td>
                                </tr>
                                <tr>
                                    <td class="left"><strong>Total</strong></td>
                                    <td class="right"><strong><asp:Label ID="lblTotal" runat="server" /></strong></td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>

        <div class="card mb-4">
            <div class="card-header">
                <h5 class="card-title">Actualizar Estado del Pedido</h5>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-6">
                        <asp:DropDownList ID="ddlEstadoPedido" runat="server" CssClass="form-select">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-6">
                        <asp:Button ID="btnActualizarEstado" runat="server" Text="Actualizar Estado" 
                            CssClass="btn btn-primary" OnClick="btnActualizarEstado_Click" />
                    </div>
                </div>
            </div>
        </div>

        <div class="row mb-4">
            <div class="col-12">
                <div class="text-center">
                    <asp:Button ID="btnImprimir" runat="server" Text="Imprimir Factura" 
                        CssClass="btn btn-secondary" OnClick="btnImprimir_Click" />
                    <asp:Button ID="btnVolver" runat="server" Text="Volver a Pedidos" 
                        CssClass="btn btn-primary" OnClick="btnVolver_Click" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>