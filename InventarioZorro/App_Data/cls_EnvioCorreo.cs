using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Net.Mime;

internal class cls_EnvioCorreo
{
    public bool EnvioCorreo_Devolucion(string strFolio, string strFecha, string strSucursal, string strProveedor, string strRecepcion, string strTipoCorreccion, int tipo)
    {
        bool blRespuesta = false;

        string strCuerpoCorreo = "";
        string strEncabezado = "";

        if (strRecepcion.Trim() == "")
        {
            strRecepcion = "Compra por piezas";
        }

        #region Cuerpo Correo

        strCuerpoCorreo += "<html> \n";
        strCuerpoCorreo += "    <head> \n";
        strCuerpoCorreo += "        <title>Mensaje</title> \n";
        strCuerpoCorreo += "        <style>\n";
        strCuerpoCorreo += "            table, th, td {\n";
        strCuerpoCorreo += "            border: 1px solid black;\n";
        strCuerpoCorreo += "            border-collapse: collapse;\n";
        strCuerpoCorreo += "            }\n";
        strCuerpoCorreo += "        </style>\n";
        strCuerpoCorreo += "    </head> \n";
        strCuerpoCorreo += "    <body> \n";
        strCuerpoCorreo += "        <br /><br /> \n";
        strCuerpoCorreo += "        Se ha generado el siguiente registro de Devolución de Compras en Plaza. \n";
        strCuerpoCorreo += "        <br /><br /> \n";
        strCuerpoCorreo += "        <table width=\"600px\" style='font-family:Calibri;'>\n";
        strCuerpoCorreo += strLineaCorreo_2_Celdas("FECHA", strFecha);
        strCuerpoCorreo += strLineaCorreo_2_Celdas("SUCURSAL", strSucursal);
        strCuerpoCorreo += strLineaCorreo_2_Celdas("PROVEEDOR", strProveedor);
        strCuerpoCorreo += strLineaCorreo_2_Celdas("RECEPCIÓN", strRecepcion);
        strCuerpoCorreo += strLineaCorreo_2_Celdas("MOTIVO DE DEVOLUCIÓN", strTipoCorreccion);
        strCuerpoCorreo += strLineaCorreo_2_Celdas("NÚM. FOLIO", strFolio);
        strCuerpoCorreo += "        </table>\n";
        strCuerpoCorreo += "        <br /><br /> \n";
        strCuerpoCorreo += "        <br /><br /> \n";
        strCuerpoCorreo += "    </body> \n";
        strCuerpoCorreo += "</html>";

        #endregion Cuerpo Correo

        if (tipo == 1)
            strEncabezado = "Generación registro Devolución: " + strSucursal.Trim().ToUpper() + " - " + strFolio.Trim();
        else if (tipo == 2)
            strEncabezado = "Solicitud de autorización Devolución: " + strSucursal.Trim().ToUpper() + " - " + strFolio.Trim();

        string Mail_Subject = strEncabezado;
        DataTable dtCorreos_para = getData.Recupera_CorreosDestino("Solicitud Devoluciones");
        DataTable dtCorreos_cc = getData.Recupera_CorreosDestino("CC");
        DataTable dtCorreos_cco = getData.Recupera_CorreosDestino("CCO");

        try
        {
            string server = ConfigurationSettings.AppSettings["CORREO_SERVER"].ToString();
            string username = ConfigurationSettings.AppSettings["CORREO_USER"].ToString();
            string password = ConfigurationSettings.AppSettings["CORREO_PASS"].ToString();
            int puerto = 587;

            System.Net.Mail.MailMessage MyMessage_Externo = new System.Net.Mail.MailMessage();
            SmtpClient client = new SmtpClient(server);
            client.Port = puerto;
            client.Credentials = new NetworkCredential(username, password);

            MyMessage_Externo.From = new MailAddress(username, "Devoluciones Compras en Plaza");

            foreach (DataRow DR in dtCorreos_para.Rows)
            {
                MyMessage_Externo.To.Add(DR["correo"].ToString().Trim());
            }

            foreach (DataRow DR in dtCorreos_cc.Rows)
            {
                MyMessage_Externo.CC.Add(DR["correo"].ToString().Trim());
            }

            foreach (DataRow DR in dtCorreos_cco.Rows)
            {
                MyMessage_Externo.Bcc.Add(DR["correo"].ToString().Trim());
            }

            MyMessage_Externo.Subject = Mail_Subject;

            AlternateView vistaHTML = AlternateView.CreateAlternateViewFromString(strCuerpoCorreo, Encoding.UTF8, MediaTypeNames.Text.Html);

            MyMessage_Externo.AlternateViews.Add(vistaHTML);
            MyMessage_Externo.IsBodyHtml = true;

            client.EnableSsl = true;
            client.Send(MyMessage_Externo);

            MyMessage_Externo.Dispose();
            MyMessage_Externo = null;

            client = null;
        }
        catch { }


        return blRespuesta;
    }

    private string strLineaCorreo_2_Celdas(string strEntrada01, string strEntrada02)
    {
        string strSalida = "";

        strSalida += "             <tr>\n";
        strSalida += "                <td width=\"40%\" style='font-family:Calibri;'>\n";
        strSalida += "                                &nbsp;<font color=\"blue\">" + strEntrada01 + "</font>\n";
        strSalida += "                </td>\n";
        strSalida += "                <td width=\"60%\" align=\"center\" style='font-family:Calibri;'>\n";
        strSalida += "                                &nbsp;<font color=\"blACK\">" + strEntrada02 + "</font>\n";
        strSalida += "                  </td>\n";
        strSalida += "             </tr>\n";

        return strSalida;
    }

    private string strLineaCorreo_1_Celda(string strEntrada01, string strEntrada02)
    {
        string strSalida = "";

        strSalida += "             <tr>\n";
        strSalida += "                <td colspan=\"2\" width=\"10%\" style='font-family:Calibri;'>\n";
        strSalida += "                                &nbsp;<font color=\"blue\">" + strEntrada01 + "</font><br />\n";
        strSalida += "                                &nbsp;" + strEntrada02 + "\n";
        strSalida += "                </td>\n";
        strSalida += "             </tr>\n";

        return strSalida;
    }

}