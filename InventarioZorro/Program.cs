using System;
using System.Windows.Forms;

namespace ComprasPlaza
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            ControlInterfaz c = new ControlInterfaz();
            Application.Run(new frm_Panel());
        }
    }
}
