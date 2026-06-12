<%@ Page Language="C#" MasterPageFile="~/Vista/SiteAdmin.Master"
AutoEventWireup="true"
CodeBehind="Fichas.aspx.cs"
Inherits="PlanMejoramiento2.Vista.Administrador.Fichas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="container-fluid">

    <h2 class="mb-4">Gestión de Fichas</h2>

    <div class="card shadow p-4 mb-4">

        <div class="row">

            <div class="col-md-3">
                <label class="form-label">Código Ficha</label>
                <asp:TextBox ID="txtCodigoFicha" runat="server"
                    CssClass="form-control"></asp:TextBox>
            </div>

            <div class="col-md-4">
                <label class="form-label">Programa</label>
                <asp:DropDownList ID="ddlPrograma"
                    runat="server"
                    CssClass="form-select">
                </asp:DropDownList>
            </div>

            <div class="col-md-2">
                <label class="form-label">Jornada</label>
                <asp:DropDownList ID="ddlJornada"
                    runat="server"
                    CssClass="form-select">

                    <asp:ListItem>Diurna</asp:ListItem>
                    <asp:ListItem>Nocturna</asp:ListItem>
                    <asp:ListItem>Mixta</asp:ListItem>

                </asp:DropDownList>
            </div>

            <div class="col-md-3">
                <label class="form-label">Estado</label>
                <asp:DropDownList ID="ddlEstado"
                    runat="server"
                    CssClass="form-select">

                    <asp:ListItem>Activa</asp:ListItem>
                    <asp:ListItem>Finalizada</asp:ListItem>
                    <asp:ListItem>Cancelada</asp:ListItem>

                </asp:DropDownList>
            </div>

        </div>

        <div class="row mt-3">

            <div class="col-md-3">
                <label class="form-label">Fecha Inicio</label>
                <asp:TextBox ID="txtFechaInicio"
                    runat="server"
                    TextMode="Date"
                    CssClass="form-control">
                </asp:TextBox>
            </div>

            <div class="col-md-3">
                <label class="form-label">Fecha Finalización</label>
                <asp:TextBox ID="txtFechaFinal"
                    runat="server"
                    TextMode="Date"
                    CssClass="form-control">
                </asp:TextBox>
            </div>

            <div class="col-md-6">
                <label class="form-label">Descripción</label>
                <asp:TextBox ID="txtDescripcion"
                    runat="server"
                    CssClass="form-control"
                    TextMode="MultiLine"
                    Rows="2">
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

        <h5 class="mb-3">Listado de Fichas</h5>

        <asp:GridView ID="gvFichas"
            runat="server"
            CssClass="table table-bordered table-hover"
            AutoGenerateColumns="False">

            <Columns>

                <asp:BoundField DataField="Id"
                    HeaderText="ID" />

                <asp:BoundField DataField="NumeroFicha"
                    HeaderText="Código Ficha" />

                <asp:BoundField DataField="Programa"
                    HeaderText="Programa" />

                <asp:BoundField DataField="Jornada"
                    HeaderText="Jornada" />

                <asp:BoundField DataField="FechaIngreso"
                    HeaderText="Fecha Inicio" />

                <asp:BoundField DataField="FechaFinal"
                    HeaderText="Fecha Finalización" />

                <asp:BoundField DataField="Estado"
                    HeaderText="Estado" />

            </Columns>

        </asp:GridView>

    </div>

</div>

</asp:Content>