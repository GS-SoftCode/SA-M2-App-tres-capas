using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SA_M2_PROYECTO2
{
    public partial class WebForm1 : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            patient ingreso = new patient(
                TextBox1.Text,
                TextBox2.Text,
                TextBox3.Text, 
                TextBoxTelefono.Text,
                int.Parse(TextBoxEdad.Text),
                double.Parse(TextBoxPeso.Text),
                TextBox4.Text,
                TextBox5.Text,
                DropDownSexo.SelectedValue,
                DateTime.Parse(TextBox6.Text),
                DropDownGrupo.SelectedValue,
                TextBox7.Text
            );

            ingreso.Save_Patient();

            TextBox1.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBoxTelefono.Text = "";
            TextBoxEdad.Text = "";
            TextBoxPeso.Text = "";
            TextBox4.Text = "";
            TextBox5.Text = "";
            DropDownSexo.SelectedIndex = 0;
            TextBox6.Text = "";
            DropDownGrupo.SelectedIndex = 0;
            TextBox7.Text = "";
        }
    }
}