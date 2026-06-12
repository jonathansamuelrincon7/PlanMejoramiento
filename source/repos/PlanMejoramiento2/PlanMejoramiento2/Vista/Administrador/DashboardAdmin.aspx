<%@ Page Title="Dashboard Administrador" Language="C#" MasterPageFile="~/Vista/SiteMaster.Master" AutoEventWireup="true" CodeBehind="DashboardAdmin.aspx.cs" Inherits="PlanMejoramiento2.Vista.Administrador.DashboardAdmin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid mt-3">
        
        <div class="row mb-4">
            <div class="col-12">
                <div class="p-4 bg-white rounded shadow-sm border-start border-4 border-success">
                    <h2 class="fw-bold text-dark mb-1">Panel de Control General</h2>
                    <p class="text-muted mb-0">Bienvenido al sistema de gestión de Planes de Mejoramiento. Aquí tienes un resumen del estado del centro de formación.</p>
                </div>
            </div>
        </div>

        <div class="row g-3 mb-4">
            
            <div class="col-md-4">
                <div class="card shadow-sm h-100 border-0 bg-primary text-white">
                    <div class="card-body d-flex align-items-center justify-content-between p-4">
                        <div>
                            <h6 class="text-uppercase fw-semibold opacity-75 small mb-1">Fichas de Formación</h6>
                            <h2 class="display-5 fw-bold mb-0">
                                <asp:Label ID="lblTotalFichas" runat="server" Text="0"></asp:Label>
                            </h2>
                        </div>
                        <div class="bg-white bg-opacity-25 rounded-circle p-3">
                            <i class="bi bi-collection-fill" style="font-size: 2rem;"></i>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-md-4">
                <div class="card shadow-sm h-100 border-0 bg-success text-white">
                    <div class="card-body d-flex align-items-center justify-content-between p-4">
                        <div>
                            <h6 class="text-uppercase fw-semibold opacity-75 small mb-1">Instructores Activos</h6>
                            <h2 class="display-5 fw-bold mb-0">
                                <asp:Label ID="lblTotalInstructores" runat="server" Text="0"></asp:Label>
                            </h2>
                        </div>
                        <div class="bg-white bg-opacity-25 rounded-circle p-3">
                            <i class="bi bi-person-badge-fill" style="font-size: 2rem;"></i>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-md-4">
                <div class="card shadow-sm h-100 border-0 bg-dark text-white">
                    <div class="card-body d-flex align-items-center justify-content-between p-4">
                        <div>
                            <h6 class="text-uppercase fw-semibold opacity-75 small mb-1">Aprendices Registrados</h6>
                            <h2 class="display-5 fw-bold mb-0">
                                <asp:Label ID="lblTotalAprendices" runat="server" Text="0"></asp:Label>
                            </h2>
                        </div>
                        <div class="bg-white bg-opacity-25 rounded-circle p-3">
                            <i class="bi bi-people-fill" style="font-size: 2rem;"></i>
                        </div>
                    </div>
                </div>
            </div>

        </div>

        <div class="row">
            <div class="col-12">
                <div class="card shadow-sm">
                    <div class="card-header bg-light border-bottom-0 p-3">
                        <h5 class="mb-0 fw-semibold text-secondary"><i class="bi bi-lightning-charge-fill text-warning me-2"></i>Acciones Administrativas Rápidas</h5>
                    </div>
                    <div class="card-body bg-white p-4">
                        <div class="row g-3 text-center">
                            <div class="col-6 col-sm-3 col-md-2">
                                <a href="/Vista/Administrador/CargaMasivaAprendices.aspx" class="text-decoration-none text-dark d-block p-3 rounded hover-bg">
                                    <i class="bi bi-file-earmark-excel text-success display-6 d-block mb-2"></i>
                                    <span class="small fw-semibold">Cargar Excel</span>
                                </a>
                            </div>
                            <div class="col-6 col-sm-3 col-md-2">
                                <a href="/Vista/Administrador/Fichas.aspx" class="text-decoration-none text-dark d-block p-3 rounded hover-bg">
                                    <i class="bi bi-plus-circle-fill text-primary display-6 d-block mb-2"></i>
                                    <span class="small fw-semibold">Nueva Ficha</span>
                                </a>
                            </div>
                            <div class="col-6 col-sm-3 col-md-2">
                                <a href="/Vista/Administrador/AsignacionInstructorFicha.aspx" class="text-decoration-none text-dark d-block p-3 rounded hover-bg">
                                    <i class="bi bi-link-45deg text-info display-6 d-block mb-2"></i>
                                    <span class="small fw-semibold">Asignar Instructor</span>
                                </a>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

    </div>

    <style>
        .hover-bg { transition: background 0.2s; border: 1px solid #eee; }
        .hover-bg:hover { background-color: #f8f9fa; box-shadow: 0 2px 5px rgba(0,0,0,0.05); }
    </style>
</asp:Content>