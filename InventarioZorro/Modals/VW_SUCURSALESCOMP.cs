using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComprasPlaza.Modals
{
    public class VW_SUCURSALESCOMP
    {
        public VW_SUCURSALESCOMP(string _NombreSucursal, string _DireccionSucursal, string _CPSucursal, string _TelefonoSucursal, string _CiudadSucursal)
        {
            NombreSucursal = _NombreSucursal;
            DireccionSucursal = _DireccionSucursal;
            CPSucursal = _CPSucursal;
            TelefonoSucursal = _TelefonoSucursal;
            CiudadSucursal = _CiudadSucursal;
        }

        public String NombreSucursal { get; set; }

        public String DireccionSucursal { get; set; }

        public String CPSucursal { get; set; }

        public String TelefonoSucursal { get; set; }

        public String CiudadSucursal { get; set; }
    }
}
