<%@ Page Language="C#" MasterPageFile="~/Vista/SiteAdmin.Master"
AutoEventWireup="true"
CodeBehind="Programas.aspx.cs"
Inherits="PlanMejoramiento2.Vista.Administrador.Programas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="container-fluid">

    <h2 class="mb-4">Gestión de Programas</h2>

    <div class="card shadow p-4 mb-4">

        <div class="row">

            <div class="col-md-2">
                <label>Código</label>
                <asp:TextBox ID="txtCodigo" runat="server"
                    CssClass="form-control"></asp:TextBox>
            </div>

            <div class="col-md-4">
                <label>Nombre</label>
                <asp:TextBox ID="txtNombre" runat="server"
                    CssClass="form-control"></asp:TextBox>
            </div>

            <div class="col-md-2">
                <label>Versión</label>
                <asp:TextBox ID="txtVersion" runat="server"
                    CssClass="form-control"></asp:TextBox>
            </div>

            <div class="col-md-2">
                <label>Nivel</label>
                <asp:TextBox ID="txtNivel" runat="server"
                    CssClass="form-control"></asp:TextBox>
            </div>

            <div class="col-md-2">
                <label>Duración</label>
                <asp:TextBox ID="txtDuracion" runat="server"
                    CssClass="form-control"></asp:TextBox>
            </div>

        </div>

        <div class="row mt-3">

            <div class="col-md-3">
                <label>Estado</label>

                <asp:DropDownList ID="ddlEstado"
                    runat="server"
                    CssClass="form-select">

                    <asp:ListItem>Activo</asp:ListItem>
                    <asp:ListItem>Inactivo</asp:ListItem>

                </asp:DropDownList>
            </div>

        </div>

        <div class="mt-4">

            <asp:Button ID="btnGuardar"
                runat="server"
                Text="Guardar"
                CssClass="btn btn-success" />

            <asp:Button ID="btnModificar"
                runat="server"
                Text="Modificar"
                CssClass="btn btn-warning" />

            <asp:Button ID="btnEliminar"
                runat="server"
                Text="Eliminar"
                CssClass="btn btn-danger" />

            <asp:Button ID="btnLimpiar"
                runat="server"
                Text="Limpiar"
                CssClass="btn btn-secondary" />

        </div>

    </div>

    <div class="card shadow p-3">

        <asp:GridView ID="gvProgramas"
            runat="server"
            CssClass="table table-bordered table-hover"
            AutoGenerateColumns="False">

            <Columns>

                <asp:BoundField DataField="Id"
                    HeaderText="ID" />

                <asp:BoundField DataField="CodigoPrograma"
                    HeaderText="Código" />

                <asp:BoundField DataField="NombrePrograma"
                    HeaderText="Nombre" />

                <asp:BoundField DataField="Version"
                    HeaderText="Versión" />

                <asp:BoundField DataField="NivelFormacion"
                    HeaderText="Nivel" />

                <asp:BoundField DataField="Duracion"
                    HeaderText="Duración" />

                <asp:BoundField DataField="Estado"
                    HeaderText="Estado" />

            </Columns>

        </asp:GridView>

    </div>

</div>

</asp:Content>