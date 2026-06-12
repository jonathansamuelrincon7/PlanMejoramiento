<%@ Page Language="C#" MasterPageFile="~/Vista/SiteAdmin.Master"
AutoEventWireup="true"
CodeBehind="AsignacionAprendizFicha.aspx.cs"
Inherits="PlanMejoramiento2.Vista.Administrador.AsignacionAprendizFicha" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="container-fluid">

    <h2 class="mb-4">Asignación Aprendiz - Ficha</h2>

    <div class="card shadow p-4 mb-4">

        <div class="row">

            <div class="col-md-6">
                <label>Aprendiz</label>
                <asp:DropDownList ID="ddlAprendiz"
                    runat="server"
                    CssClass="form-select">
                </asp:DropDownList>
            </div>

            <div class="col-md-6">
                <label>Ficha</label>
                <asp:DropDownList ID="ddlFicha"
                    runat="server"
                    CssClass="form-select">
                </asp:DropDownList>
            </div>

        </div>

        <div class="mt-4">

            <asp:Button ID="btnAsignar"
                runat="server"
                Text="Asignar Aprendiz"
                CssClass="btn btn-success" />

        </div>

    </div>

    <div class="card shadow p-3">

        <h5>Asignaciones Registradas</h5>

        <asp:GridView ID="gvAsignaciones"
            runat="server"
            CssClass="table table-bordered table-hover"
            AutoGenerateColumns="False">

            <Columns>

                <asp:BoundField DataField="Id"
                    HeaderText="ID" />

                <asp:BoundField DataField="Aprendiz"
                    HeaderText="Aprendiz" />

                <asp:BoundField DataField="Ficha"
                    HeaderText="Ficha" />

                <asp:BoundField DataField="Estado"
                    HeaderText="Estado Académico" />

            </Columns>

        </asp:GridView>

    </div>

</div>

</asp:Content>