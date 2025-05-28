using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComprasPlaza
{
    public class cls_Color
    {
        public ColorPersonal negro()
        {
            ColorPersonal color = new ColorPersonal();

            color.R = 0;
            color.G = 0;
            color.B = 0;

            return color;
        }

        public ColorPersonal blanco()
        {
            ColorPersonal color = new ColorPersonal();

            color.R = 255;
            color.G = 255;
            color.B = 255;

            return color;
        }

        public ColorPersonal naranja()
        {
            ColorPersonal color = new ColorPersonal();

            color.R = 255;
            color.G = 183;
            color.B = 30;

            return color;
        }

        public ColorPersonal azul()
        {
            ColorPersonal color = new ColorPersonal();

            color.R = 20;
            color.G = 161;
            color.B = 226;

            return color;
        }

        public ColorPersonal amarillo()
        {
            ColorPersonal color = new ColorPersonal();

            color.R = 246;
            color.G = 242;
            color.B = 15;

            return color;
        }

    }

    public class ColorPersonal
    {
        public int R { get; set; }
        public int G { get; set; }
        public int B { get; set; }
    }

}
