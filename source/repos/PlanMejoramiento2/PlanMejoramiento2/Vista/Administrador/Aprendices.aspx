<%@ Page Language="C#" MasterPageFile="~/Vista/SiteAdmin.Master"
AutoEventWireup="true"
CodeBehind="Aprendices.aspx.cs"
Inherits="PlanMejoramiento2.Vista.Administrador.Aprendices" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="container-fluid">

    <h2 class="mb-4">Gestión de Aprendices</h2>

    <div class="card shadow p-4 mb-4">

        <div class="row">

            <div class="col-md-3">
                <label>Tipo Documento</label>
                <asp:DropDownList ID="ddlTipoDocumento" runat="server" CssClass="form-select">
                    <asp:ListItem>CC</asp:ListItem>
                    <asp:ListItem>TI</asp:ListItem>
                    <asp:ListItem>CE</asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="col-md-3">
                <label>Número Documento</label>
                <asp:TextBox ID="txtDocumento" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

            <div class="col-md-3">
                <label>Nombres</label>
                <asp:TextBox ID="txtNombres" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

            <div class="col-md-3">
                <label>Apellidos</label>
                <asp:TextBox ID="txtApellidos" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

        </div>

        <div class="row mt-3">

            <div class="col-md-4">
                <label>Correo</label>
                <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" CssClass="form-control"></asp:TextBox>
            </div>

            <div class="col-md-3">
                <label>Teléfono</label>
                <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

            <div class="col-md-3">
                <label>Ficha</label>
                <asp:DropDownList ID="ddlFicha" runat="server" CssClass="form-select"></asp:DropDownList>
            </div>

            <div class="col-md-2">
                <label>Estado</label>
                <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-select">
                    <asp:ListItem>En Formación</asp:ListItem>
                    <asp:ListItem>Aplazado</asp:ListItem>
                    <asp:ListItem>Desertado</asp:ListItem>
                    <asp:ListItem>Retiro Voluntario</asp:ListItem>
                    <asp:ListItem>Condicionado</asp:ListItem>
                    <asp:ListItem>Cancelado</asp:ListItem>
                    <asp:ListItem>Certificado</asp:ListItem>
                </asp:DropDownList>
            </div>

        </div>

        <div class="mt-4">

            <asp:Button ID="btnGuardar" runat="server"
                Text="Guardar"
                CssClass="btn btn-success me-2" />

            <asp:Button ID="btnModificar" runat="server"
                Text="Modificar"
                CssClass="btn btn-warning me-2" />

            <asp:Button ID="btnEliminar" runat="server"
                Text="Eliminar"
                CssClass="btn btn-danger me-2" />

            <asp:Button ID="btnLimpiar" runat="server"
                Text="Limpiar"
                CssClass="btn btn-secondary" />

        </div>

    </div>

    <div class="card shadow p-3">

        <h5>Listado de Aprendices</h5>

        <asp:GridView ID="gvAprendices"
            runat="server"
            CssClass="table table-bordered table-hover"
            AutoGenerateColumns="False">

            <Columns>

                <asp:BoundField DataField="Id"
                    HeaderText="ID" />

                <asp:BoundField DataField="NumeroDocumento"
                    HeaderText="Documento" />

                <asp:BoundField DataField="Nombres"
                    HeaderText="Nombres" />

                <asp:BoundField DataField="Apellidos"
                    HeaderText="Apellidos" />

                <asp:BoundField DataField="Correo"
                    HeaderText="Correo" />

                <asp:BoundField DataField="Telefono"
                    HeaderText="Teléfono" />

                <asp:BoundField DataField="Ficha"
                    HeaderText="Ficha" />

                <asp:BoundField DataField="Estado"
                    HeaderText="Estado Académico" />

            </Columns>

        </asp:GridView>

    </div>

</div>

</asp:Content>