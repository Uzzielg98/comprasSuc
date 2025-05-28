using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NPOI.HSSF.UserModel;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using NPOI.XSSF.Model;
using NPOI.POIFS.FileSystem;
using NPOI.HPSF;
using System.IO;
using System.Diagnostics;

namespace ComprasPlaza
{
    class cls_NPOI
    {
        public static ICellStyle fnEstiloEncabezado(XSSFWorkbook workbook)
        {
            ICellStyle estilo = workbook.CreateCellStyle();

            estilo.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
            estilo.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
            estilo.WrapText = true;
            estilo.FillForegroundColor = HSSFColor.LightBlue.Index;
            estilo.FillPattern = FillPattern.SolidForeground;

            IFont fuente = workbook.CreateFont();
            fuente.FontName = "Arial";
            fuente.FontHeightInPoints = 10;
            fuente.Boldweight = short.MinValue;
            fuente.IsBold = true;
            fuente.Color = IndexedColors.White.Index;
            estilo.SetFont(fuente);

            return estilo;
        }

        public static ICellStyle fnEstiloEncabezado_green(XSSFWorkbook workbook)
        {
            ICellStyle estilo = workbook.CreateCellStyle();

            estilo.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
            estilo.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
            estilo.WrapText = true;
            estilo.FillForegroundColor = HSSFColor.Green.Index;
            estilo.FillPattern = FillPattern.SolidForeground;

            IFont fuente = workbook.CreateFont();
            fuente.FontName = "Arial";
            fuente.FontHeightInPoints = 10;
            fuente.Boldweight = short.MinValue;
            fuente.IsBold = true;
            fuente.Color = IndexedColors.White.Index;
            estilo.SetFont(fuente);

            return estilo;
        }

        public static ICellStyle fnEstiloContenidoGrid_cen(XSSFWorkbook workbook)
        {
            ICellStyle estilo = workbook.CreateCellStyle();

            estilo.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
            estilo.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
            estilo.WrapText = true;
            estilo.FillForegroundColor = HSSFColor.White.Index;
            estilo.FillPattern = FillPattern.SolidForeground;

            IFont fuente = workbook.CreateFont();
            fuente.FontName = "Arial";
            fuente.FontHeightInPoints = 10;
            fuente.Boldweight = short.MinValue;
            fuente.IsBold = false;
            fuente.Color = IndexedColors.Black.Index;
            estilo.SetFont(fuente);

            return estilo;
        }

        public static ICellStyle fnEstiloContenidoGrid_izq(XSSFWorkbook workbook)
        {
            ICellStyle estilo = workbook.CreateCellStyle();

            estilo.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Left;
            estilo.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
            estilo.WrapText = true;
            estilo.FillForegroundColor = HSSFColor.White.Index;
            estilo.FillPattern = FillPattern.SolidForeground;

            IFont fuente = workbook.CreateFont();
            fuente.FontName = "Arial";
            fuente.FontHeightInPoints = 10;
            fuente.Boldweight = short.MinValue;
            fuente.IsBold = false;
            fuente.Color = IndexedColors.Black.Index;
            estilo.SetFont(fuente);

            return estilo;
        }

        public static ICellStyle fnEstiloContenidoGrid_der(XSSFWorkbook workbook)
        {
            ICellStyle estilo = workbook.CreateCellStyle();

            estilo.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Right;
            estilo.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
            estilo.WrapText = true;
            estilo.FillForegroundColor = HSSFColor.White.Index;
            estilo.FillPattern = FillPattern.SolidForeground;

            IFont fuente = workbook.CreateFont();
            fuente.FontName = "Arial";
            fuente.FontHeightInPoints = 10;
            fuente.Boldweight = short.MinValue;
            fuente.IsBold = false;
            fuente.Color = IndexedColors.Black.Index;
            estilo.SetFont(fuente);

            return estilo;
        }

        public static ICellStyle fnEstiloContenidoGrid_numero(XSSFWorkbook workbook)
        {
            ICellStyle estilo = workbook.CreateCellStyle();

            estilo.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Right;
            estilo.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
            estilo.WrapText = true;
            estilo.FillForegroundColor = HSSFColor.White.Index;
            estilo.FillPattern = FillPattern.SolidForeground;
            estilo.DataFormat = workbook.CreateDataFormat().GetFormat("##,##0.00;[Red]-##,##0.00");

            IFont fuente = workbook.CreateFont();
            fuente.FontName = "Arial";
            fuente.FontHeightInPoints = 10;
            fuente.Boldweight = short.MinValue;
            fuente.IsBold = false;
            fuente.Color = IndexedColors.Black.Index;
            estilo.SetFont(fuente);

            return estilo;
        }

        public static ICellStyle fnEstiloContenidoGrid_pesos(XSSFWorkbook workbook)
        {
            ICellStyle estilo = workbook.CreateCellStyle();

            estilo.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Right;
            estilo.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
            estilo.WrapText = true;
            estilo.DataFormat = workbook.CreateDataFormat().GetFormat("0.00");
            estilo.FillForegroundColor = HSSFColor.White.Index;
            estilo.DataFormat = workbook.CreateDataFormat().GetFormat("$#,##0.00;-$#,##0.00");
            estilo.FillPattern = FillPattern.SolidForeground;

            IFont fuente = workbook.CreateFont();
            fuente.FontName = "Arial";
            fuente.FontHeightInPoints = 10;
            fuente.Boldweight = short.MinValue;
            fuente.IsBold = false;
            fuente.Color = IndexedColors.Black.Index;
            estilo.SetFont(fuente);

            return estilo;
        }

        public static ICellStyle fnEstiloContenidoGrid_fecha(XSSFWorkbook workbook)
        {
            ICellStyle estilo = workbook.CreateCellStyle();

            estilo.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
            estilo.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
            estilo.WrapText = true;
            estilo.FillForegroundColor = HSSFColor.White.Index;
            estilo.FillPattern = FillPattern.SolidForeground;
            estilo.DataFormat = workbook.CreateDataFormat().GetFormat("yyyy/mm/dd");

            IFont fuente = workbook.CreateFont();
            fuente.FontName = "Arial";
            fuente.FontHeightInPoints = 10;
            fuente.Boldweight = short.MinValue;
            fuente.IsBold = false;
            fuente.Color = IndexedColors.Black.Index;
            estilo.SetFont(fuente);

            return estilo;
        }

        public static ICellStyle fnEstiloContenidoGrid_hora(XSSFWorkbook workbook)
        {
            ICellStyle estilo = workbook.CreateCellStyle();

            estilo.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
            estilo.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
            estilo.WrapText = true;
            estilo.FillForegroundColor = HSSFColor.White.Index;
            estilo.FillPattern = FillPattern.SolidForeground;
            estilo.DataFormat = workbook.CreateDataFormat().GetFormat("hh:mm:ss");

            IFont fuente = workbook.CreateFont();
            fuente.FontName = "Arial";
            fuente.FontHeightInPoints = 10;
            fuente.Boldweight = short.MinValue;
            fuente.IsBold = false;
            fuente.Color = IndexedColors.Black.Index;
            estilo.SetFont(fuente);

            return estilo;
        }

    }
}
