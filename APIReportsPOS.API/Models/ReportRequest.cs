using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace APIReportsPOS.API.Models
{
    public class ReportRequest
    {
        /// <summary>
        /// Ruta completa del archivo .rpt
        /// Ejemplo: "C:\\Reports\\SalesReport.rpt"
        /// </summary>
        public string ReportPath { get; set; }

        /// <summary>
        /// Diccionario de parámetros para el reporte
        /// Key: Nombre del parámetro en el reporte
        /// Value: Valor del parámetro
        /// </summary>
        public Dictionary<string, object> Parameters { get; set; }

        /// <summary>
        /// Cadena de conexión a la base de datos (opcional)
        /// Si no se proporciona, se usa la conexión embebida en el .rpt
        /// </summary>
        public string ConnectionString { get; set; }

        /// <summary>
        /// Nombre del archivo PDF de salida (opcional)
        /// Si no se proporciona, se usa el nombre del .rpt
        /// </summary>
        public string OutputFileName { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        public ReportRequest()
        {
            Parameters = new Dictionary<string, object>();
        }
    }
}