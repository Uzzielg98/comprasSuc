using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComprasPlaza.Modals
{
    public class VM_Evidencias
    {
        public VM_Evidencias(string Nombre, string Archivo64)
        {
            this.Nombre = Nombre;
            this.Archivo64 = Archivo64;
        }
        public string Nombre { get; set; }
        public string Archivo64 { get; set; }
    }
}
