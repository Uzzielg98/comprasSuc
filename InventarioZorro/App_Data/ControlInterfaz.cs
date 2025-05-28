using System;
using System.Windows.Forms;

class ControlInterfaz
{
    #region Variables Globales
    public static string NombreApp { get; set; }
    public static string Almacen { get; set; }
    public static string UsuarioLog { get; set; }
    public static string UsuarioNombre { get; set; }
    public static string UsuarioNomCto { get; set; }
    public static string UsuarioPuesto { get; set; }
    public static string UsuarioDepAcc { get; set; }
    public static string UsuarioIP { get; set; }
    public static string UsuarioPC { get; set; }
    public static string UsuarioClave { get; set; }
    #endregion

    #region Menu
    public static bool MovInventarioXPza { get; set; }
    #endregion

    public ControlInterfaz()
    {
        //NombreApp = "Inventarios Zorro";
        NombreApp = cls_Mensaje.Titulo;
        Almacen = getData.RecuperarAlmacenCompar();
        MovInventarioXPza = true;
    }

    public static bool TxtValidaNumDecimal_KeyPress(object sender, KeyEventArgs e)
    {
        bool ret = false;
        if (sender is TextBox)
        {
            TextBox control = (TextBox)sender;

            if (e.KeyValue == 8 || e.KeyValue == 37 || e.KeyValue == 39)
            {
                ret = true;
            }

            bool IsDec = false;

            for (int i = 0; i < control.Text.Length; i++)
            {
                if (control.Text.ToString()[i] == '.')
                    IsDec = true;
            }

            if ((e.KeyValue >= 48 && e.KeyValue <= 57) || (e.KeyValue >= 96 && e.KeyValue <= 105))
                ret = true;
            else if (e.KeyValue == 190 || e.KeyValue == 110)
                ret = (IsDec) ? false : true;
        }
        else if (sender is PerTextBox)
        {
            PerTextBox control = (PerTextBox)sender;

            string textoCapturado = control.Texts.Trim();

            if (e.KeyValue == 110)
            {
                if (textoCapturado.Trim().Length == 0)
                {
                    return false;
                }
                else
                {
                    if (textoCapturado.Contains("."))
                        return false;
                }
            }
            else
            {
                string[] textoCapturado_split = textoCapturado.Split('.');

                if (textoCapturado_split.Length == 2 && (e.KeyValue != 8 && e.KeyValue != 37 && e.KeyValue != 39))
                {
                    if (textoCapturado_split[1].Length >= 2)
                        return false;
                }
            }

            if (e.KeyValue == 8 || e.KeyValue == 37 || e.KeyValue == 39)
            {
                ret = true;
            }

            bool IsDec = false;

            for (int i = 0; i < control.Texts.Length; i++)
            {
                if (control.Texts.ToString()[i] == '.')
                    IsDec = true;
            }

            if ((e.KeyValue >= 48 && e.KeyValue <= 57) || (e.KeyValue >= 96 && e.KeyValue <= 105))
                ret = true;
            else if (e.KeyValue == 190 || e.KeyValue == 110)
                ret = (IsDec) ? false : true;
        }
        return ret;
    }

    public static bool TxtValidaNumEntero_KeyPerss(object sender, KeyEventArgs e)
    {
        if (e.KeyValue == 8 || e.KeyValue == 37 || e.KeyValue == 39)
            return true;
        else if ((e.KeyValue >= 48 && e.KeyValue <= 57) || (e.KeyValue >= 96 && e.KeyValue <= 105))
            return true;
        else
            return false;
    }

    public static void DisenoNumero_Leave(object sender, EventArgs e)
    {
        if (sender is TextBox)
            ((TextBox)sender).Text = ValidarNumeroFormat(((TextBox)sender).Text);
        else if (sender is PerTextBox)
            ((PerTextBox)sender).Texts = ValidarNumeroFormat(((PerTextBox)sender).Texts);
    }

    public static void TxtValidaCtrlVNoLetra_KeyUp(object sender, KeyEventArgs e)
    {
        if (sender is TextBox)
        {
            TextBox control = (TextBox)sender;
            double i = 0;
            if (!double.TryParse(control.Text.Replace("-", ""), out i))
            {
                if (!control.Text.Equals("-") && !control.Text.Equals("."))
                    control.Text = "";
            }
            else
            {
                if (control.Text.Contains("."))
                {
                    if (control.Text.Split('.')[1].Length > 2)
                    {
                        control.Text = control.Text.Split('.')[0] + "." + control.Text.Split('.')[1].Substring(0, 2);
                    }
                }
            }
        }
        else if (sender is PerTextBox)
        {
            PerTextBox control = (PerTextBox)sender;
            double i = 0;
            if (!double.TryParse(control.Texts.Replace("-", ""), out i))
            {
                if (!control.Texts.Equals("-") && !control.Texts.Equals("."))
                    control.Texts = "";
            }
            else
            {
                if (control.Texts.Contains("."))
                {
                    if (control.Texts.Split('.')[1].Length > 2)
                    {
                        control.Texts = control.Texts.Split('.')[0] + "." + control.Texts.Split('.')[1].Substring(0, 2);
                    }
                }
            }
        }
    }

    public static String ValidarNumeroFormat(Object numero)
    {
        Double i = 0.0;
        return Double.TryParse(numero.ToString(), out i) ? string.Format("{0:###,###,###,##0.00}", Double.Parse(numero.ToString())) : "";
    }
}

