<%@ Page Language="C#" MasterPageFile="~/Vista/SiteAdmin.Master"
AutoEventWireup="true"
CodeBehind="DashboardAprendiz.aspx.cs"
Inherits="PlanMejoramiento2.Vista.Aprendiz.DashboardAprendiz" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="container-fluid">

    <h2 class="mb-4">Panel del Aprendiz</h2>

    <div class="row">

        <div class="col-md-3">
            <div class="card shadow">
                <div class="card-body text-center">
                    <h5>Mis Planes</h5>
                    <asp:Label ID="lblPlanes"
                        runat="server"
                        Text="0"
                        CssClass="display-5 fw-bold">
                    </asp:Label>
                </div>
            </div>
        </div>

        <div class="col-md-3">
            <div class="card shadow">
                <div class="card-body text-center">
                    <h5>Actividades</h5>
                    <asp:Label ID="lblActividades"
                        runat="server"
                        Text="0"
                        CssClass="display-5 fw-bold">
                    </asp:Label>
                </div>
            </div>
        </div>

        <div class="col-md-3">
            <div class="card shadow">
                <div class="card-body text-center">
                    <h5>Evidencias</h5>
                    <asp:Label ID="lblEvidencias"
                        runat="server"
                        Text="0"
                        CssClass="display-5 fw-bold">
                    </asp:Label>
                </div>
            </div>
        </div>

        <div class="col-md-3">
            <div class="card shadow">
                <div class="card-body text-center">
                    <h5>Estado Académico</h5>
                    <asp:Label ID="lblEstado"
                        runat="server"
                        Text="En Formación"
                        CssClass="fw-bold">
                    </asp:Label>
                </div>
            </div>
        </div>

    </div>

</div>

</asp:Content>