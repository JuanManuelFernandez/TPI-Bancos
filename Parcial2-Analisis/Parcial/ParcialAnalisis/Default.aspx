<%@ Page Title="" Language="C#" MasterPageFile="~/Master.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="ParcialAnalisis.Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="text-center mb-4">
        <h1>Bancos</h1>
    </div>    
    <div class="text-center mb-4">
        <h3>El monto invertido es de: $850.000</h3>
    </div>

    <div class="d-flex flex-column align-items-center">
        <div class="d-flex justify-content-center gap-5 mb-4">
            <!--Provincia-->
            <div>
                <div class="d-flex align-items-center justify-content-center">
                    <div class="text-center mb-4">
                        <h4>Provincia</h4>
                        <div class="mb-4">
                            <asp:Label ID="Label1" runat="server" Text="Primer plazo fijo anual" CssClass="text-primary"></asp:Label>
                            <asp:TextBox ID="TxtNac1" runat="server" CssClass="form-control form-control-lg"></asp:TextBox>
                        </div>
                        <div class="mb-4">
                            <asp:Label ID="Label2" runat="server" Text="Segundo plazo fijo anual" CssClass="text-primary"></asp:Label>
                            <asp:TextBox ID="TxtNac2" runat="server" CssClass="form-control form-control-lg"></asp:TextBox>
                        </div>
                        <div>
                            <asp:Label ID="Label3" runat="server" Text="Tercer plazo fijo anual" CssClass="text-primary"></asp:Label>
                            <asp:TextBox ID="TxtNac3" runat="server" CssClass="form-control form-control-lg"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
            <!--Nación-->
            <div>
                <div class="d-flex align-items-center justify-content-center">
                    <div class="text-center mb-4">
                        <h4>Nación</h4>
                        <div class="mb-4">
                            <asp:Label ID="Label4" runat="server" Text="Primer plazo fijo anual" CssClass="text-primary"></asp:Label>
                            <asp:TextBox ID="TxtProv1" runat="server" CssClass="form-control form-control-lg"></asp:TextBox>
                        </div>
                        <div class="mb-4">
                            <asp:Label ID="Label6" runat="server" Text="Segundo plazo fijo anual" CssClass="text-primary"></asp:Label>
                            <asp:TextBox ID="TxtProv2" runat="server" CssClass="form-control form-control-lg"></asp:TextBox>
                        </div>
                        <div>
                            <asp:Label ID="Label8" runat="server" Text="Tercer plazo fijo anual" CssClass="text-primary"></asp:Label>
                            <asp:TextBox ID="TxtProv3" runat="server" CssClass="form-control form-control-lg"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
            <!--Hipotecario -->
            <div>
                <div class="d-flex align-items-center justify-content-center">
                    <div class="text-center mb-4">
                        <h4>Hipotecario</h4>
                        <div class="mb-4">
                            <asp:Label ID="Label10" runat="server" Text="Primer plazo fijo anual" CssClass="text-primary"></asp:Label>
                            <asp:TextBox ID="TxtHip1" runat="server" CssClass="form-control form-control-lg"></asp:TextBox>
                        </div>
                        <div class="mb-4">
                            <asp:Label ID="Label12" runat="server" Text="Segundo plazo fijo anual" CssClass="text-primary"></asp:Label>
                            <asp:TextBox ID="TxtHip2" runat="server" CssClass="form-control form-control-lg"></asp:TextBox>
                        </div>
                        <div>
                            <asp:Label ID="Label14" runat="server" Text="Tercer plazo fijo anual" CssClass="text-primary"></asp:Label>
                            <asp:TextBox ID="TxtHip3" runat="server" CssClass="form-control form-control-lg"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <!--Botón Cargar-->
        <div class="text-center mt-3">
            <asp:Button ID="BtnCargar" runat="server" Text="Cargar" CssClass="btn btn-primary btn-lg" OnClick="Btn_Cargar"/>
        </div>

        <div>
            <asp:Label ID="LblResultados" runat="server" Text="Label" Visible="false"></asp:Label>
        </div>

        <div class="mt-3">
            <asp:Label ID="LblMasConveniente" runat="server" Text="Label" Visible="false" CssClass="text-success"></asp:Label>
        </div>
    </div>

</asp:Content>
