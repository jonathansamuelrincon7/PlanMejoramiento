<%@ Page Language="C#" MasterPageFile="~/Vista/SiteAdmin.Master"
AutoEventWireup="true"
CodeBehind="Instructores.aspx.cs"
Inherits="PlanMejoramiento2.Vista.Administrador.Instructores" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="container-fluid">

    <h2 class="mb-4">Gestión de Instructores</h2>

    <div class="card shadow p-4 mb-4">

        <div class="row">

            <div class="col-md-3">
                <label>Tipo Documento</label>
                <asp:DropDownList ID="ddlTipoDocumento"
                    runat="server"
                    CssClass="form-select">

                    <asp:ListItem>CC</asp:ListItem>
                    <asp:ListItem>TI</asp:ListItem>
                    <asp:ListItem>CE</asp:ListItem>

                </asp:DropDownList>
            </div>

            <div class="col-md-3">
                <label>Número Documento</label>
                <asp:TextBox ID="txtDocumento"
                    runat="server"
                    CssClass="form-control">
                </asp:TextBox>
            </div>

            <div class="col-md-3">
                <label>Nombres</label>
                <asp:TextBox ID="txtNombres"
                    runat="server"
                    CssClass="form-control">
                </asp:TextBox>
            </div>

            <div class="col-md-3">
                <label>Apellidos</label>
                <asp:TextBox ID="txtApellidos"
                    runat="server"
                    CssClass="form-control">
                </asp:TextBox>
            </div>

        </div>

        <div class="row mt-3">

            <div class="col-md-4">
                <label>Correo</label>
                <asp:TextBox ID="txtCorreo"
                    runat="server"
                    TextMode="Email"
                    CssClass="form-control">
                </asp:TextBox>
            </div>

            <div class="col-md-3">
                <label>Teléfono</label>
                <asp:TextBox ID="txtTelefono"
                    runat="server"
                    CssClass="form-control">
                </asp:TextBox>
            </div>

            <div class="col-md-5">
                <label>Especialidad</label>
                <asp:TextBox ID="txtEspecialidad"
                    runat="server"
                    CssClass="form-control">
                </asp:TextBox>
            </div>

        </div>

        <div class="mt-4">

            <asp:Button ID="btnGuardar"
                runat="server"
                Text="Guardar"
                CssClass="btn btn-success me-2" />

            <asp:Button ID="btnModificar"
                runat="server"
                Text="Modificar"
                CssClass="btn btn-warning me-2" />

            <asp:Button ID="btnEliminar"
                runat="server"
                Text="Eliminar"
                CssClass="btn btn-danger me-2" />

            <asp:Button ID="btnLimpiar"
                runat="server"
                Text="Limpiar"
                CssClass="btn btn-secondary" />

        </div>

    </div>

    <div class="card shadow p-3">

        <h5>Listado de Instructores</h5>

        <asp:GridView ID="gvInstructores"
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

                <asp:BoundField DataField="Especialidad"
                    HeaderText="Especialidad" />

            </Columns>

        </asp:GridView>

    </div>

</div>

</asp:Content>