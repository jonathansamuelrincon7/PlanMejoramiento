<%@ Page Language="C#" MasterPageFile="~/Vista/SiteMaster.Master"
AutoEventWireup="true"
CodeBehind="DashboardInstructor.aspx.cs"
Inherits="PlanMejoramiento2.Vista.Instructor.DashboardInstructor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="container-fluid">

    <h2 class="mb-4">Panel del Instructor</h2>

    <div class="row">

        <div class="col-md-4">
            <div class="card shadow">
                <div class="card-body text-center">
                    <h5>Planes Internos</h5>
                    <asp:Label ID="lblPlanesInternos"
                        runat="server"
                        Text="0"
                        CssClass="display-4 fw-bold">
                    </asp:Label>
                </div>
            </div>
        </div>

        <div class="col-md-4">
            <div class="card shadow">
                <div class="card-body text-center">
                    <h5>Planes Comité</h5>
                    <asp:Label ID="lblPlanesComite"
                        runat="server"
                        Text="0"
                        CssClass="display-4 fw-bold">
                    </asp:Label>
                </div>
            </div>
        </div>

        <div class="col-md-4">
            <div class="card shadow">
                <div class="card-body text-center">
                    <h5>Aprendices Pendientes</h5>
                    <asp:Label ID="lblPendientes"
                        runat="server"
                        Text="0"
                        CssClass="display-4 fw-bold">
                    </asp:Label>
                </div>
            </div>
        </div>

    </div>

</div>

</asp:Content>