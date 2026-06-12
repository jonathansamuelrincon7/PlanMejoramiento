<%@ Page Language="C#" MasterPageFile="~/Vista/SiteAdmin.Master"
AutoEventWireup="true"
CodeBehind="MisPlanes.aspx.cs"
Inherits="PlanMejoramiento2.Vista.Aprendiz.MisPlanes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="container-fluid">

    <h2 class="mb-4">Mis Planes de Mejoramiento</h2>

    <div class="card shadow p-3">

        <asp:GridView ID="gvMisPlanes"
            runat="server"
            CssClass="table table-bordered table-hover"
            AutoGenerateColumns="False">

            <Columns>

                <asp:BoundField DataField="Id"
                    HeaderText="ID" />

                <asp:BoundField DataField="TipoPlan"
                    HeaderText="Tipo Plan" />

                <asp:BoundField DataField="FechaAsignacion"
                    HeaderText="Fecha Asignación" />

                <asp:BoundField DataField="FechaLimite"
                    HeaderText="Fecha Límite" />

                <asp:BoundField DataField="Observaciones"
                    HeaderText="Observaciones" />

                <asp:BoundField DataField="EstadoPlan"
                    HeaderText="Estado" />

            </Columns>

        </asp:GridView>

    </div>

</div>

</asp:Content>