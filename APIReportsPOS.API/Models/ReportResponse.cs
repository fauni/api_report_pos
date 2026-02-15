using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace APIReportsPOS.API.Models
{
    public class ReportResponse
    {
        /// <summary>
        /// Indica si la operación fue exitosa
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Mensaje descriptivo del resultado
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Nombre del archivo generado
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// Tamaño del archivo en bytes
        /// </summary>
        public long FileSize { get; set; }

        /// <summary>
        /// Fecha y hora de generación
        /// </summary>
        public DateTime GeneratedAt { get; set; }

        /// <summary>
        /// URL de descarga del archivo (si aplica)
        /// </summary>
        public string DownloadUrl { get; set; }

        /// <summary>
        /// Detalles del error (si hubo alguno)
        /// </summary>
        public string ErrorDetails { get; set; }

        /// <summary>
        /// Constructor por defecto
        /// </summary>
        public ReportResponse()
        {
            GeneratedAt = DateTime.Now;
        }

        /// <summary>
        /// Constructor para respuesta exitosa
        /// </summary>
        public static ReportResponse CreateSuccess(string fileName, long fileSize)
        {
            return new ReportResponse
            {
                Success = true,
                Message = "Reporte generado exitosamente",
                FileName = fileName,
                FileSize = fileSize,
                GeneratedAt = DateTime.Now
            };
        }

        /// <summary>
        /// Constructor para respuesta de error
        /// </summary>
        public static ReportResponse CreateError(string message, string errorDetails = null)
        {
            return new ReportResponse
            {
                Success = false,
                Message = message,
                ErrorDetails = errorDetails,
                GeneratedAt = DateTime.Now
            };
        }
    }
}