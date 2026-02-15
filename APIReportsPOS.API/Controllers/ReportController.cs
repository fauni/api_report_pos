using APIReportsPOS.API.Models;
using APIReportsPOS.API.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;

namespace APIReportsPOS.API.Controllers
{
    /// <summary>
    /// Controlador para la generación de reportes Crystal Reports en formato PDF
    /// </summary>
    [RoutePrefix("api/reports")]
    public class ReportController : ApiController
    {
        private readonly ReportService _reportService;

        /// <summary>
        /// Constructor
        /// </summary>
        public ReportController()
        {
            _reportService = new ReportService();
        }

        /// <summary>
        /// Genera un PDF desde un archivo Crystal Reports (.rpt)
        /// </summary>
        /// <param name="reportPath">Ruta completa del archivo .rpt</param>
        /// <returns>Archivo PDF</returns>
        [HttpGet]
        [Route("generate")]
        public HttpResponseMessage GeneratePDF(string reportPath)
        {
            try
            {
                if (string.IsNullOrEmpty(reportPath))
                {
                    return Request.CreateErrorResponse(
                        HttpStatusCode.BadRequest,
                        "Debe proporcionar la ruta del reporte"
                    );
                }

                var request = new ReportRequest { ReportPath = reportPath };

                using (Stream pdfStream = _reportService.GeneratePDF(request))
                {
                    byte[] pdfBytes;
                    using (MemoryStream ms = new MemoryStream())
                    {
                        pdfStream.CopyTo(ms);
                        pdfBytes = ms.ToArray();
                    }

                    var result = new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new ByteArrayContent(pdfBytes)
                    };
                    result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                    result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                    {
                        FileName = Path.GetFileNameWithoutExtension(reportPath) + ".pdf"
                    };

                    return result;
                }
            }
            catch (FileNotFoundException ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
            catch (ArgumentException ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex.Message);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(
                    HttpStatusCode.InternalServerError,
                    $"Error al generar el PDF: {ex.Message}"
                );
            }
        }

        /// <summary>
        /// Genera un PDF con parámetros y configuración de base de datos
        /// </summary>
        [HttpPost]
        [Route("generate-with-params")]
        public HttpResponseMessage GeneratePDFWithParameters([FromBody] ReportRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.ReportPath))
                {
                    return Request.CreateErrorResponse(
                        HttpStatusCode.BadRequest,
                        "Debe proporcionar la ruta del reporte"
                    );
                }

                using (Stream pdfStream = _reportService.GeneratePDF(request))
                {
                    byte[] pdfBytes;
                    using (MemoryStream ms = new MemoryStream())
                    {
                        pdfStream.CopyTo(ms);
                        pdfBytes = ms.ToArray();
                    }

                    var result = new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new ByteArrayContent(pdfBytes)
                    };
                    result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");

                    string fileName = !string.IsNullOrEmpty(request.OutputFileName)
                        ? request.OutputFileName
                        : Path.GetFileNameWithoutExtension(request.ReportPath) + ".pdf";

                    result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                    {
                        FileName = fileName
                    };

                    return result;
                }
            }
            catch (FileNotFoundException ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
            catch (ArgumentException ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex.Message);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(
                    HttpStatusCode.InternalServerError,
                    $"Error al generar el PDF: {ex.Message}"
                );
            }
        }

        /// <summary>
        /// Genera y visualiza un PDF con parámetros (vista previa sin descargar)
        /// </summary>
        [HttpPost]
        [Route("view-with-params")]
        public HttpResponseMessage ViewPDFWithParameters([FromBody] ReportRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.ReportPath))
                {
                    return Request.CreateErrorResponse(
                        HttpStatusCode.BadRequest,
                        "Debe proporcionar la ruta del reporte"
                    );
                }

                using (Stream pdfStream = _reportService.GeneratePDF(request))
                {
                    byte[] pdfBytes;
                    using (MemoryStream ms = new MemoryStream())
                    {
                        pdfStream.CopyTo(ms);
                        pdfBytes = ms.ToArray();
                    }

                    var result = new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new ByteArrayContent(pdfBytes)
                    };
                    result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");

                    string fileName = !string.IsNullOrEmpty(request.OutputFileName)
                        ? request.OutputFileName
                        : Path.GetFileNameWithoutExtension(request.ReportPath) + ".pdf";

                    result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("inline")
                    {
                        FileName = fileName
                    };

                    return result;
                }
            }
            catch (FileNotFoundException ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
            catch (ArgumentException ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex.Message);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(
                    HttpStatusCode.InternalServerError,
                    $"Error al generar el PDF: {ex.Message}"
                );
            }
        }

        /// <summary>
        /// Genera y visualiza un PDF en el navegador (sin descargar)
        /// </summary>
        /// <param name="reportPath">Ruta completa del archivo .rpt</param>
        /// <returns>Archivo PDF para visualización inline</returns>
        [HttpGet]
        [Route("view")]
        public HttpResponseMessage ViewPDF(string reportPath)
        {
            try
            {
                if (string.IsNullOrEmpty(reportPath))
                {
                    return Request.CreateErrorResponse(
                        HttpStatusCode.BadRequest,
                        "Debe proporcionar la ruta del reporte"
                    );
                }

                var request = new ReportRequest { ReportPath = reportPath };

                using (Stream pdfStream = _reportService.GeneratePDF(request))
                {
                    byte[] pdfBytes;
                    using (MemoryStream ms = new MemoryStream())
                    {
                        pdfStream.CopyTo(ms);
                        pdfBytes = ms.ToArray();
                    }

                    var result = new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new ByteArrayContent(pdfBytes)
                    };
                    result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                    result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("inline")
                    {
                        FileName = Path.GetFileNameWithoutExtension(reportPath) + ".pdf"
                    };

                    return result;
                }
            }
            catch (FileNotFoundException ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
            catch (ArgumentException ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex.Message);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(
                    HttpStatusCode.InternalServerError,
                    $"Error al generar el PDF: {ex.Message}"
                );
            }
        }

        /// <summary>
        /// Valida si un archivo .rpt es válido y accesible
        /// </summary>
        /// <param name="reportPath">Ruta del archivo .rpt</param>
        /// <returns>Resultado de la validación</returns>
        /// <example>
        /// GET /api/reports/validate?reportPath=C:\Reports\Sales.rpt
        /// </example>
        [HttpGet]
        [Route("validate")]
        public IHttpActionResult ValidateReport(string reportPath)
        {
            try
            {
                if (string.IsNullOrEmpty(reportPath))
                {
                    return BadRequest("Debe proporcionar la ruta del reporte");
                }

                bool isValid = _reportService.ValidateReport(reportPath);

                return Ok(new
                {
                    valid = isValid,
                    reportPath = reportPath,
                    message = isValid ? "El reporte es válido" : "El reporte no es válido o no es accesible"
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// Obtiene los parámetros definidos en un reporte
        /// </summary>
        [HttpGet]
        [Route("parameters")]
        public IHttpActionResult GetReportParameters(string reportPath)
        {
            try
            {
                if (string.IsNullOrEmpty(reportPath))
                {
                    return BadRequest("Debe proporcionar la ruta del reporte");
                }

                string[] parameters = _reportService.GetReportParameters(reportPath);

                return Ok(new
                {
                    reportPath = reportPath,
                    parameterCount = parameters.Length,
                    parameters = parameters
                });
            }
            catch (FileNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// Prueba la conexión a la base de datos
        /// </summary>
        /// <param name="connectionString">Cadena de conexión a probar</param>
        /// <returns>Resultado de la prueba de conexión</returns>
        [HttpGet]
        [Route("test-connection")]
        public IHttpActionResult TestConnection(string connectionString)
        {
            try
            {
                if (string.IsNullOrEmpty(connectionString))
                {
                    return BadRequest("Debe proporcionar la cadena de conexión");
                }

                var result = Helpers.DatabaseHelpers.DatabaseHelper.TestConnectionWithDetails(connectionString);

                return Ok(new
                {
                    success = result.Success,
                    connectionString = MaskConnectionString(connectionString),
                    message = result.Success ? "Conexión exitosa" : result.ErrorMessage
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    success = false,
                    connectionString = MaskConnectionString(connectionString),
                    message = $"Error: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Obtiene información de conexión embebida en el reporte
        /// </summary>
        /// <param name="reportPath">Ruta del archivo .rpt</param>
        /// <returns>Información de conexión del reporte</returns>
        [HttpGet]
        [Route("connection-info")]
        public IHttpActionResult GetReportConnectionInfo(string reportPath)
        {
            try
            {
                if (string.IsNullOrEmpty(reportPath))
                {
                    return BadRequest("Debe proporcionar la ruta del reporte");
                }

                var connectionInfo = _reportService.GetReportConnectionInfo(reportPath);

                return Ok(connectionInfo);
            }
            catch (FileNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// Oculta la contraseña en la cadena de conexión para mostrarla de forma segura
        /// </summary>
        private string MaskConnectionString(string connectionString)
        {
            try
            {
                var builder = new System.Data.SqlClient.SqlConnectionStringBuilder(connectionString);
                if (!string.IsNullOrEmpty(builder.Password))
                {
                    builder.Password = "****";
                }
                return builder.ToString();
            }
            catch
            {
                return "***cadena de conexión inválida***";
            }
        }

        /// <summary>
        /// Carga (reemplaza) el archivo .rpt de un tipo de documento SAP B1
        /// El mapeo ObjectType → archivo .rpt se configura en Web.config con claves "ReportMap:{objectType}"
        /// </summary>
        /// <param name="objectType">ObjectType de SAP B1 (ej: 17=Orden de Venta, 23=Cotización, 15=Entrega)</param>
        /// <returns>Resultado de la carga</returns>
        [HttpPost]
        [Route("upload/{objectType:int}")]
        public async System.Threading.Tasks.Task<IHttpActionResult> UploadReport(int objectType)
        {
            try
            {
                if (!Request.Content.IsMimeMultipartContent())
                {
                    return BadRequest("Se requiere enviar el archivo como multipart/form-data");
                }

                var provider = new MultipartMemoryStreamProvider();
                await Request.Content.ReadAsMultipartAsync(provider);

                var file = provider.Contents.FirstOrDefault();
                if (file == null)
                {
                    return BadRequest("No se envió ningún archivo");
                }

                string fileName = file.Headers.ContentDisposition?.FileName?.Trim('"') ?? string.Empty;
                if (!fileName.EndsWith(".rpt", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest("El archivo debe tener extensión .rpt");
                }

                using (Stream fileStream = await file.ReadAsStreamAsync())
                {
                    var result = _reportService.UploadReportByDocType(objectType, fileStream);
                    return Ok(result);
                }
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// Endpoint de salud para verificar que la API está funcionando
        /// </summary>
        /// <returns>Estado de la API</returns>
        /// <example>
        /// GET /api/reports/health
        /// </example>
        [HttpGet]
        [Route("health")]
        public IHttpActionResult HealthCheck()
        {
            return Ok(new
            {
                status = "healthy",
                service = "APIReportsPOS",
                timestamp = DateTime.Now,
                version = "1.0.0"
            });
        }
    }
}
