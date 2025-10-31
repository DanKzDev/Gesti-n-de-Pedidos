<%@ Page Title="Factura" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Factura.aspx.cs" Inherits="Parcial_2.Factura" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <div class="card">
            <div class="card-body">
                <div class="row mb-4">
                    <div class="col-sm-6">
                        <h6 class="mb-3">De:</h6>
                        <div>
                            <strong>PROTEGEMOS TU SALUD</strong>
                        </div>
                        <div>NIT: 900.123.456-7</div>
                        <div>Dirección: Calle Principal #123</div>
                        <div>Email: info@protegemostusalud.com</div>
                        <div>Teléfono: (601) 123-4567</div>
                    </div>

                    <div class="col-sm-6">
                        <h6 class="mb-3">Para:</h6>
                        <div>
                            <strong>
                                <asp:Label ID="lblClienteNombre" runat="server" />
                            </strong>
                        </div>
                        <div>CC: <asp:Label ID="lblClienteCedula" runat="server" /></div>
                        <div>
                            <asp:Label ID="lblClienteDireccion" runat="server" />
                        </div>
                        <div>Email: <asp:Label ID="lblClienteEmail" runat="server" /></div>
                        <div>Tel: <asp:Label ID="lblClienteTelefono" runat="server" /></div>
                    </div>
                </div>

                <div class="row mb-4">
                    <div class="col-sm-6">
                        <h6 class="mb-3">Detalles del Pedido:</h6>
                        <div>No. Factura: <strong><asp:Label ID="lblNumeroFactura" runat="server" /></strong></div>
                        <div>Fecha: <asp:Label ID="lblFechaPedido" runat="server" /></div>
                        <div>Estado: <asp:Label ID="lblEstadoPedido" runat="server" /></div>
                        <div>Vendedor: <asp:Label ID="lblVendedor" runat="server" /></div>
                    </div>

                    <div class="col-sm-6">
                        <h6 class="mb-3">Envío y Pago:</h6>
                        <div>Método de Envío: <asp:Label ID="lblMetodoEnvio" runat="server" /></div>
                        <div>Fecha Est. Entrega: <asp:Label ID="lblFechaEntrega" runat="server" /></div>
                        <div>Método de Pago: <asp:Label ID="lblMetodoPago" runat="server" /></div>
                    </div>
                </div>

                <div class="table-responsive-sm">
                    <asp:GridView ID="gvDetallesFactura" runat="server" CssClass="table table-striped table-bordered"
                        AutoGenerateColumns="False">
                        <Columns>
                            <asp:BoundField DataField="Codigo" HeaderText="Código" />
                            <asp:BoundField DataField="Nombre" HeaderText="Producto" />
                            <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" />
                            <asp:BoundField DataField="PrecioUnitario" HeaderText="Precio Unit." DataFormatString="{0:C}" />
                            <asp:BoundField DataField="Subtotal" HeaderText="Subtotal" DataFormatString="{0:C}" />
                        </Columns>
                    </asp:GridView>
                </div>

                <div class="row">
                    <div class="col-lg-4 col-sm-5 ml-auto">
                        <table class="table table-clear">
                            <tbody>
                                <tr>
                                    <td class="left">
                                        <strong>Subtotal</strong>
                                    </td>
                                    <td class="right">
                                        <asp:Label ID="lblSubtotal" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="left">
                                        <strong>IVA (19%)</strong>
                                    </td>
                                    <td class="right">
                                        <asp:Label ID="lblIVA" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="left">
                                        <strong>Envío</strong>
                                    </td>
                                    <td class="right">
                                        <asp:Label ID="lblCostoEnvio" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="left">
                                        <strong>Total</strong>
                                    </td>
                                    <td class="right">
                                        <strong>
                                            <asp:Label ID="lblTotal" runat="server" />
                                        </strong>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>

                <div class="row mt-4">
                    <div class="col-12">
                        <div class="text-center">
                            <asp:Button ID="btnImprimir" runat="server" Text="Imprimir Factura" 
                                CssClass="btn btn-primary" OnClientClick="window.print(); return false;" />
                            <asp:Button ID="btnVolver" runat="server" Text="Volver a Pedidos" 
                                CssClass="btn btn-secondary" OnClick="btnVolver_Click" />
                        </div>
                    </div>
                </div>

                <div class="row mt-4">
                    <div class="col-12">
                        <div class="text-center">
                            <small>Gracias por su compra</small>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>