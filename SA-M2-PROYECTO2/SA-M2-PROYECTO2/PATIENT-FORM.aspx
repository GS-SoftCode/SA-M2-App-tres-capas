<%@ Page Title="Ingreso de Pacientes" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PATIENT-FORM.aspx.cs" Inherits="SA_M2_PROYECTO2.WebForm1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Estilos embebidos -->
    <style>
        .container-flex {
            display: flex;
            justify-content: center;
            align-items: stretch;
            gap: 30px;
            margin-top: 40px;
        }

        .form-container {
            flex: 1;
            background: #fff;
            padding: 30px;
            border-radius: 12px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.1);
            display: flex;
            flex-direction: column;
        }

        .form-container h2 {
            text-align: center;
            color: #e67e22;
            margin-bottom: 25px;
            font-size: 1.8rem;
        }

        /* Layout de dos columnas dentro del formulario */
        .form-columns {
            display: flex;
            gap: 20px;
        }

        .form-column {
            flex: 1;
        }

        .form-table {
            width: 100%;
            border-collapse: collapse;
        }

        .form-table td {
            padding: 12px;
            font-size: 1rem;
            color: #333;
        }

        .input-field {
            width: 100%;
            padding: 10px;
            border: 1px solid #e67e22;
            border-radius: 6px;
            font-size: 1rem;
            transition: all 0.3s ease;
        }

        .input-field:focus {
            border-color: #d35400;
            box-shadow: 0 0 6px rgba(230,126,34,0.4);
            outline: none;
        }

        .btn-submit {
            background: #e67e22;
            color: #fff;
            padding: 12px;
            border: none;
            border-radius: 6px;
            font-size: 1rem;
            cursor: pointer;
            transition: background 0.3s ease;
            margin-top: 20px;
            width: 100%;
        }

        .btn-submit:hover {
            background: #d35400;
        }

        .image-container {
            flex: 1;
            display: flex;
            justify-content: center;
            align-items: center;
        }

        .image-container img {
            max-width: 100%;
            height: 100%;
            object-fit: cover;
            border-radius: 12px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.1);
        }
    </style>

    <!-- Contenedor flex con formulario + imagen -->
    <div class="container-flex">
        <!-- Formulario -->
        <div class="form-container">
            <h2>INGRESO DE PACIENTES</h2>

            <!-- Dos columnas -->
            <div class="form-columns">
                <!-- Columna izquierda: datos generales -->
                <div class="form-column">
                    <table class="form-table">
                        <tr><td>CÉDULA:</td><td><asp:TextBox ID="TextBox1" runat="server" CssClass="input-field"></asp:TextBox></td></tr>
                        <tr><td>NOMBRE:</td><td><asp:TextBox ID="TextBox2" runat="server" CssClass="input-field"></asp:TextBox></td></tr>
                        <tr><td>CORREO:</td><td><asp:TextBox ID="TextBox3" runat="server" CssClass="input-field"></asp:TextBox></td></tr>
                        <tr><td>TELÉFONO:</td><td><asp:TextBox ID="TextBoxTelefono" runat="server" CssClass="input-field"></asp:TextBox></td></tr>
                        <tr><td>EDAD:</td><td><asp:TextBox ID="TextBoxEdad" runat="server" CssClass="input-field"></asp:TextBox></td></tr>
                        <tr><td>PESO (kg):</td><td><asp:TextBox ID="TextBoxPeso" runat="server" CssClass="input-field"></asp:TextBox></td></tr>
                        <tr><td>DIRECCIÓN:</td><td><asp:TextBox ID="TextBox4" runat="server" CssClass="input-field"></asp:TextBox></td></tr>
                        <tr><td>NACIONALIDAD:</td><td><asp:TextBox ID="TextBox5" runat="server" CssClass="input-field"></asp:TextBox></td></tr>
                        <tr><td>SEXO:</td>
                            <td>
                                <asp:DropDownList ID="DropDownSexo" runat="server" CssClass="input-field">
                                    <asp:ListItem Text="Masculino" Value="M"></asp:ListItem>
                                    <asp:ListItem Text="Femenino" Value="F"></asp:ListItem>
                                    <asp:ListItem Text="Otro" Value="O"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr><td>FECHA DE NACIMIENTO:</td><td><asp:TextBox ID="TextBox6" runat="server" CssClass="input-field" TextMode="Date"></asp:TextBox></td></tr>
                    </table>
                </div>

                <!-- Columna derecha: datos clínicos -->
                <div class="form-column">
                    <table class="form-table">
                        <tr>
                            <td>GRUPO SANGUÍNEO:</td>
                            <td>
                                <asp:DropDownList ID="DropDownGrupo" runat="server" CssClass="input-field">
                                    <asp:ListItem Text="A+" Value="A+"></asp:ListItem>
                                    <asp:ListItem Text="A-" Value="A-"></asp:ListItem>
                                    <asp:ListItem Text="B+" Value="B+"></asp:ListItem>
                                    <asp:ListItem Text="B-" Value="B-"></asp:ListItem>
                                    <asp:ListItem Text="O+" Value="O+"></asp:ListItem>
                                    <asp:ListItem Text="O-" Value="O-"></asp:ListItem>
                                    <asp:ListItem Text="AB+" Value="AB+"></asp:ListItem>
                                    <asp:ListItem Text="AB-" Value="AB-"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>ANTECEDENTES MÉDICOS:</td>
                            <td><asp:TextBox ID="TextBox7" runat="server" CssClass="input-field" TextMode="MultiLine" Rows="6"></asp:TextBox></td>
                        </tr>
                    </table>
                </div>
            </div>

            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn-submit" OnClick="btnGuardar_Click" />
        </div>

        <!-- Imagen -->
        <div class="image-container">
            <img src="https://tse4.mm.bing.net/th/id/OIP.gW4JG3n6MK4g_Vc-OmG7IwHaJ4?rs=1&pid=ImgDetMain&o=7&rm=3" alt="Imagen de salud" />
        </div>
    </div>

</asp:Content>
