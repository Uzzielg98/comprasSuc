using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComprasPlaza.Modals
{
    public class VW_ClaveValor
    {
        public VW_ClaveValor(string _Clave,string _Valor)
        {
            Clave = _Clave;
            Valor = _Valor;
        }

        public string Clave { get; set; }
        public string Valor { get; set; }
    }
}
