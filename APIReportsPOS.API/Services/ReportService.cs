using APIReportsPOS.API.Helpers;
using APIReportsPOS.API.Models;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using static APIReportsPOS.API.Helpers.DatabaseHelpers;

namespace APIReportsPOS.API.Services
{
    /// <summary>
    /// Servicio para manejar la generación de reportes Crystal Reports
    /// </summary>
    public class ReportService
    {
        private readonly string _reportsBasePath;
        private readonly string _defaultConnectionString;

        /// <summary>
        /// Constructor
        /// </summary>
        public ReportService()
        {
            _reportsBasePath = ConfigurationManager.AppSettings["ReportsBasePath"] ?? string.Empty;
            _defaultConnectionString = ConfigurationManager.AppSettings["DefaultConnectionString"] ?? string.Empty;
        }

        /// <summary>
        /// Resuelve la ruta completa del reporte
        /// Si es una ruta relativa o solo nombre de archivo, la combina con la ruta base
        /// </summary>
        private string ResolveReportPath(string reportPath)
        {
            if (string.IsNullOrEmpty(reportPath))
                return reportPath;

            // Si ya es una ruta absoluta, devolverla tal cual
            if (Path.IsPathRooted(reportPath))
                return reportPath;

            // Combinar con la ruta base
            if (!string.IsNullOrEmpty(_reportsBasePath))
                return Path.Combine(_reportsBasePath, reportPath);

            return reportPath;
        }

        /// <summary>
        /// Genera un PDF desde un archivo Crystal Reports
        /// </summary>
        /// <param name="request">Solicitud con los datos del reporte</param>
        /// <returns>Stream con el contenido del PDF</returns>
        public Stream GeneratePDF(ReportRequest request)
        {
            ReportDocument reportDocument = null;

            try
            {
                // Validar request
                if (request == null || string.IsNullOrEmpty(request.ReportPath))
                {
                    throw new ArgumentException("La ruta del reporte es requerida");
                }

                // Resolver ruta completa del reporte
                string fullReportPath = ResolveReportPath(request.ReportPath);

                // Validar que el archivo existe
                if (!File.Exists(fullReportPath))
                {
                    throw new FileNotFoundException($"El archivo no existe: {fullReportPath}");
                }

                // Validar extensión
                if (!fullReportPath.EndsWith(".rpt", StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("El archivo debe tener extensión .rpt");
                }

                // Cargar el reporte
                reportDocument = new ReportDocument();
                reportDocument.Load(fullReportPath);

                // Configurar parámetros si existen
                if (request.Parameters != null && request.Parameters.Count > 0)
                {
                    ReportHelper.SetReportParameters(reportDocument, request.Parameters);
                }

                // Configurar conexión a base de datos
                // Prioridad: 1) ConnectionString del request, 2) DefaultConnectionString del Web.config
                string connectionString = !string.IsNullOrEmpty(request.ConnectionString)
                    ? request.ConnectionString
                    : _defaultConnectionString;

                if (!string.IsNullOrEmpty(connectionString))
                {
                    DatabaseHelper.SetDatabaseLogon(reportDocument, connectionString);
                }

                // Exportar a PDF
                Stream pdfStream = reportDocument.ExportToStream(ExportFormatType.PortableDocFormat);

                return pdfStream;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar el PDF: {ex.Message}", ex);
            }
            finally
            {
                // Limpiar recursos
                if (reportDocument != null)
                {
                    reportDocument.Close();
                    reportDocument.Dispose();
                }
            }
        }

        /// <summary>
        /// Genera un PDF y lo guarda en una ubicación específica
        /// </summary>
        /// <param name="request">Solicitud con los datos del reporte</param>
        /// <param name="outputPath">Ruta donde se guardará el PDF</param>
        /// <returns>Información del archivo generado</returns>
        public ReportResponse GeneratePDFToFile(ReportRequest request, string outputPath)
        {
            try
            {
                using (Stream pdfStream = GeneratePDF(request))
                {
                    // Crear directorio si no existe
                    string directory = Path.GetDirectoryName(outputPath);
                    if (!Directory.Exists(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }

                    // Guardar archivo
                    using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        pdfStream.CopyTo(fileStream);
                    }

                    // Obtener información del archivo
                    FileInfo fileInfo = new FileInfo(outputPath);

                    return ReportResponse.CreateSuccess(
                        Path.GetFileName(outputPath),
                        fileInfo.Length
                    );
                }
            }
            catch (Exception ex)
            {
                return ReportResponse.CreateError(
                    "Error al generar el reporte",
                    ex.Message
                );
            }
        }

        /// <summary>
        /// Carga (reemplaza) el archivo .rpt asociado a un ObjectType de SAP B1
        /// El nombre destino se obtiene de la configuración "ReportMap:{objectType}" en Web.config
        /// </summary>
        /// <param name="objectType">ObjectType de SAP B1</param>
        /// <param name="fileStream">Stream del archivo .rpt a cargar</param>
        /// <returns>Objeto con información del resultado de la carga</returns>
        public object UploadReportByDocType(int objectType, Stream fileStream)
        {
            // Buscar el archivo .rpt configurado para este ObjectType
            string reportFile = ConfigurationManager.AppSettings[$"ReportMap:{objectType}"];

            if (string.IsNullOrEmpty(reportFile))
            {
                throw new ArgumentException($"No hay un reporte configurado para el ObjectType {objectType}");
            }

            // Resolver ruta completa destino
            string fullPath = ResolveReportPath(reportFile);
            bool existed = File.Exists(fullPath);

            // Crear directorio si no existe
            string directory = Path.GetDirectoryName(fullPath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Guardar el archivo (reemplaza si ya existe)
            using (var output = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
            {
                fileStream.CopyTo(output);
            }

            FileInfo fileInfo = new FileInfo(fullPath);

            return new
            {
                success = true,
                objectType = objectType,
                reportFile = reportFile,
                fullPath = fullPath,
                replaced = existed,
                fileSize = fileInfo.Length,
                message = existed
                    ? $"El reporte '{reportFile}' fue reemplazado exitosamente"
                    : $"El reporte '{reportFile}' fue cargado exitosamente"
            };
        }

        /// <summary>
        /// Valida que un archivo .rpt sea válido y esté accesible
        /// </summary>
        /// <param name="reportPath">Ruta del archivo .rpt</param>
        /// <returns>True si es válido, False en caso contrario</returns>
        public bool ValidateReport(string reportPath)
        {
            if (string.IsNullOrEmpty(reportPath))
                return false;

            // Resolver ruta completa
            string fullPath = ResolveReportPath(reportPath);

            if (!File.Exists(fullPath))
                return false;

            if (!fullPath.EndsWith(".rpt", StringComparison.OrdinalIgnoreCase))
                return false;

            ReportDocument testReport = null;
            try
            {
                testReport = new ReportDocument();
                testReport.Load(fullPath);
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                if (testReport != null)
                {
                    testReport.Close();
                    testReport.Dispose();
                }
            }
        }

        /// <summary>
        /// Obtiene los parámetros definidos en un reporte
        /// </summary>
        /// <param name="reportPath">Ruta del archivo .rpt</param>
        /// <returns>Array de nombres de parámetros</returns>
        public string[] GetReportParameters(string reportPath)
        {
            // Resolver ruta completa
            string fullPath = ResolveReportPath(reportPath);

            // Validar que el archivo existe
            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException($"El archivo no existe: {fullPath}");
            }

            ReportDocument reportDocument = null;
            try
            {
                reportDocument = new ReportDocument();
                reportDocument.Load(fullPath);

                var parameterNames = new string[reportDocument.ParameterFields.Count];
                for (int i = 0; i < reportDocument.ParameterFields.Count; i++)
                {
                    parameterNames[i] = reportDocument.ParameterFields[i].Name;
                }

                return parameterNames;
            }
            finally
            {
                if (reportDocument != null)
                {
                    reportDocument.Close();
                    reportDocument.Dispose();
                }
            }
        }

        /// <summary>
        /// Obtiene información de conexión embebida en el reporte
        /// </summary>
        /// <param name="reportPath">Ruta del archivo .rpt</param>
        /// <returns>Objeto con información de conexión de todas las tablas</returns>
        public object GetReportConnectionInfo(string reportPath)
        {
            // Resolver ruta completa
            string fullPath = ResolveReportPath(reportPath);

            // Validar que el archivo existe
            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException($"El archivo no existe: {fullPath}");
            }

            ReportDocument reportDocument = null;
            try
            {
                reportDocument = new ReportDocument();
                reportDocument.Load(fullPath);

                var tables = new List<object>();

                foreach (Table table in reportDocument.Database.Tables)
                {
                    var connInfo = table.LogOnInfo.ConnectionInfo;
                    tables.Add(new
                    {
                        tableName = table.Name,
                        serverName = connInfo.ServerName,
                        databaseName = connInfo.DatabaseName,
                        userId = connInfo.UserID,
                        integratedSecurity = connInfo.IntegratedSecurity,
                        logonProperties = connInfo.LogonProperties?.Count > 0
                            ? string.Join(", ", connInfo.LogonProperties.Cast<NameValuePair2>().Select(p => $"{p.Name}={p.Value}"))
                            : "N/A"
                    });
                }

                var subreports = new List<object>();
                foreach (ReportDocument subreport in reportDocument.Subreports)
                {
                    var subreportTables = new List<object>();
                    foreach (Table table in subreport.Database.Tables)
                    {
                        var connInfo = table.LogOnInfo.ConnectionInfo;
                        subreportTables.Add(new
                        {
                            tableName = table.Name,
                            serverName = connInfo.ServerName,
                            databaseName = connInfo.DatabaseName,
                            userId = connInfo.UserID,
                            integratedSecurity = connInfo.IntegratedSecurity,
                            logonProperties = connInfo.LogonProperties?.Count > 0
                                ? string.Join(", ", connInfo.LogonProperties.Cast<NameValuePair2>().Select(p => $"{p.Name}={p.Value}"))
                                : "N/A"
                        });
                    }
                    subreports.Add(new
                    {
                        subreportName = subreport.Name,
                        tables = subreportTables
                    });
                }

                return new
                {
                    reportPath = reportPath,
                    reportName = reportDocument.Name,
                    tables = tables,
                    subreports = subreports,
                    hasSubreports = subreports.Count > 0
                };
            }
            finally
            {
                if (reportDocument != null)
                {
                    reportDocument.Close();
                    reportDocument.Dispose();
                }
            }
        }
    }
}