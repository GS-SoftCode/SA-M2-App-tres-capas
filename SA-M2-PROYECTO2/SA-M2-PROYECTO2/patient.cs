using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.SqlClient;
using System.Web.Configuration;
using Microsoft.ApplicationBlocks.Data;
using System.Threading;

namespace SA_M2_PROYECTO2
{
    public class patient
    {
        // Propiedades privadas
        string ced_paciente;
        string nom_paciente;
        string email_paciente;
        string tel_paciente;
        int edad_paciente;
        double peso_paciente;
        string dir_paciente;
        string nat_paciente;
        string sexo_paciente;
        DateTime fecha_nac_paciente;
        string grupo_sang_paciente;
        string med_hyst_paciente;

        // Getters y Setters públicos
        public string Ced_Paciente { get => ced_paciente; set => ced_paciente = value; }
        public string Nom_Paciente { get => nom_paciente; set => nom_paciente = value; }
        public string Email_Paciente { get => email_paciente; set => email_paciente = value; }
        public string Tel_Paciente { get => tel_paciente; set => tel_paciente = value; }
        public int Edad_Paciente { get => edad_paciente; set => edad_paciente = value; }
        public double Peso_Paciente { get => peso_paciente; set => peso_paciente = value; }
        public string Dir_Paciente { get => dir_paciente; set => dir_paciente = value; }
        public string Nat_Paciente { get => nat_paciente; set => nat_paciente = value; }
        public string Sexo_Paciente { get => sexo_paciente; set => sexo_paciente = value; }
        public DateTime Fecha_Nac_Paciente { get => fecha_nac_paciente; set => fecha_nac_paciente = value; }
        public string Grupo_Sang_Paciente { get => grupo_sang_paciente; set => grupo_sang_paciente = value; }
        public string Med_Hyst_Paciente { get => med_hyst_paciente; set => med_hyst_paciente = value; }

        // Constructor
        public patient(string auxced, string auxnom, string auxemail, string auxtelf,
                       int auxedad, double auxpeso, string auxdir, string auxnat,
                       string auxsexo, DateTime auxfecha, string auxgrupo, string auxmedhyst)
        {
            Ced_Paciente = auxced;
            Nom_Paciente = auxnom;
            Email_Paciente = auxemail;
            Tel_Paciente = auxtelf;
            Edad_Paciente = auxedad;
            Peso_Paciente = auxpeso;
            Dir_Paciente = auxdir;
            Nat_Paciente = auxnat;
            Sexo_Paciente = auxsexo;
            Fecha_Nac_Paciente = auxfecha;
            Grupo_Sang_Paciente = auxgrupo;
            Med_Hyst_Paciente = auxmedhyst;
        }

        // Método para guardar paciente en BD
        public void Save_Patient()
        {
            // Obtener connection string y validarla
            var connSetting = WebConfigurationManager.ConnectionStrings["patient_db_connection"];
            if (connSetting == null || string.IsNullOrWhiteSpace(connSetting.ConnectionString))
            {
                throw new InvalidOperationException("Connection string 'patient_db' no encontrada en Web.config.");
            }

            string connString = connSetting.ConnectionString;

            // Preparar parámetros (12)
            SqlParameter[] Parametros = new SqlParameter[12];

            Parametros[0] = new SqlParameter("@ced", SqlDbType.VarChar, 50) { Value = (object)Ced_Paciente ?? DBNull.Value };
            Parametros[1] = new SqlParameter("@nom", SqlDbType.VarChar, 100) { Value = (object)Nom_Paciente ?? DBNull.Value };
            Parametros[2] = new SqlParameter("@email", SqlDbType.VarChar, 100) { Value = (object)Email_Paciente ?? DBNull.Value };
            Parametros[3] = new SqlParameter("@tel", SqlDbType.VarChar, 50) { Value = (object)Tel_Paciente ?? DBNull.Value };
            Parametros[4] = new SqlParameter("@edad", SqlDbType.Int) { Value = Edad_Paciente };
            Parametros[5] = new SqlParameter("@peso", SqlDbType.Float) { Value = Peso_Paciente };
            Parametros[6] = new SqlParameter("@dir", SqlDbType.VarChar, 200) { Value = (object)Dir_Paciente ?? DBNull.Value };
            Parametros[7] = new SqlParameter("@nat", SqlDbType.VarChar, 50) { Value = (object)Nat_Paciente ?? DBNull.Value };
            Parametros[8] = new SqlParameter("@sex", SqlDbType.VarChar, 10) { Value = (object)Sexo_Paciente ?? DBNull.Value };
            Parametros[9] = new SqlParameter("@fechnac", SqlDbType.DateTime) { Value = Fecha_Nac_Paciente == DateTime.MinValue ? (object)DBNull.Value : Fecha_Nac_Paciente };
            Parametros[10] = new SqlParameter("@grupsang", SqlDbType.VarChar, 10) { Value = (object)Grupo_Sang_Paciente ?? DBNull.Value };
            Parametros[11] = new SqlParameter("@medhyst", SqlDbType.VarChar, 4000) { Value = (object)Med_Hyst_Paciente ?? DBNull.Value };

            // Ejecutar el stored procedure usando la connection string validada
            SqlHelper.ExecuteNonQuery(connString, CommandType.StoredProcedure, "Save_Patient", Parametros);
        }
    }
}