using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace APIReportsPOS.API.Helpers
{
    public class DatabaseHelpers
    {
        /// <summary>
        /// Clase auxiliar para operaciones de base de datos con Crystal Reports
        /// </summary>
        public static class DatabaseHelper
        {
            /// <summary>
            /// Configura la conexión a la base de datos del reporte
            /// </summary>
            /// <param name="reportDocument">Documento del reporte</param>
            /// <param name="connectionString">Cadena de conexión</param>
            public static void SetDatabaseLogon(ReportDocument reportDocument, string connectionString)
            {
                if (reportDocument == null)
                    throw new ArgumentNullException(nameof(reportDocument));

                if (string.IsNullOrEmpty(connectionString))
                    throw new ArgumentException("La cadena de conexión no puede estar vacía");

                try
                {
                    // Parsear connection string
                    var builder = new SqlConnectionStringBuilder(connectionString);

                    // Crear ConnectionInfo con los nuevos datos
                    var connectionInfo = new ConnectionInfo
                    {
                        ServerName = builder.DataSource,
                        DatabaseName = builder.InitialCatalog,
                        UserID = builder.UserID,
                        Password = builder.Password,
                        IntegratedSecurity = builder.IntegratedSecurity
                    };

                    // Aplicar a todas las tablas del reporte
                    ApplyConnectionToTables(reportDocument.Database.Tables, connectionInfo, builder.DataSource, builder.InitialCatalog);

                    // Aplicar también a subreportes si existen
                    foreach (ReportDocument subreport in reportDocument.Subreports)
                    {
                        ApplyConnectionToTables(subreport.Database.Tables, connectionInfo, builder.DataSource, builder.InitialCatalog);
                    }

                    // Método alternativo: usar SetDatabaseLogon del documento
                    reportDocument.SetDatabaseLogon(builder.UserID, builder.Password, builder.DataSource, builder.InitialCatalog);
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error al configurar la conexión a la base de datos: {ex.Message}", ex);
                }
            }

            /// <summary>
            /// Aplica la conexión a una colección de tablas
            /// </summary>
            private static void ApplyConnectionToTables(Tables tables, ConnectionInfo connectionInfo, string serverName, string databaseName)
            {
                foreach (Table table in tables)
                {
                    try
                    {
                        // Obtener información de logon actual
                        TableLogOnInfo logOnInfo = table.LogOnInfo;

                        // Copiar la información de conexión
                        logOnInfo.ConnectionInfo.ServerName = connectionInfo.ServerName;
                        logOnInfo.ConnectionInfo.DatabaseName = connectionInfo.DatabaseName;
                        logOnInfo.ConnectionInfo.UserID = connectionInfo.UserID;
                        logOnInfo.ConnectionInfo.Password = connectionInfo.Password;
                        logOnInfo.ConnectionInfo.IntegratedSecurity = connectionInfo.IntegratedSecurity;

                        // Aplicar el logon
                        table.ApplyLogOnInfo(logOnInfo);

                        // Intentar cambiar la ubicación solo si es una tabla (no un Command)
                        // Los Commands de Crystal Reports no tienen Location editable de la misma forma
                        if (!string.IsNullOrEmpty(table.Location) && !table.Name.Equals("Comando", StringComparison.OrdinalIgnoreCase))
                        {
                            table.Location = $"{serverName}.{databaseName}.dbo.{table.Name}";
                        }
                    }
                    catch
                    {
                        // Si falla en una tabla específica, continuar con las demás
                        // Algunos tipos de tablas (Commands) pueden no soportar Location
                    }
                }
            }

            /// <summary>
            /// Configura la conexión con parámetros individuales
            /// </summary>
            /// <param name="reportDocument">Documento del reporte</param>
            /// <param name="serverName">Nombre del servidor</param>
            /// <param name="databaseName">Nombre de la base de datos</param>
            /// <param name="userId">Usuario</param>
            /// <param name="password">Contraseña</param>
            /// <param name="integratedSecurity">Usar autenticación integrada de Windows</param>
            public static void SetDatabaseLogon(
                ReportDocument reportDocument,
                string serverName,
                string databaseName,
                string userId = null,
                string password = null,
                bool integratedSecurity = false)
            {
                if (reportDocument == null)
                    throw new ArgumentNullException(nameof(reportDocument));

                try
                {
                    foreach (Table table in reportDocument.Database.Tables)
                    {
                        TableLogOnInfo logOnInfo = table.LogOnInfo;
                        logOnInfo.ConnectionInfo.ServerName = serverName;
                        logOnInfo.ConnectionInfo.DatabaseName = databaseName;

                        if (integratedSecurity)
                        {
                            logOnInfo.ConnectionInfo.IntegratedSecurity = true;
                        }
                        else
                        {
                            logOnInfo.ConnectionInfo.UserID = userId;
                            logOnInfo.ConnectionInfo.Password = password;
                            logOnInfo.ConnectionInfo.IntegratedSecurity = false;
                        }

                        table.ApplyLogOnInfo(logOnInfo);

                        // Cambiar la ubicación de la tabla para que use el nuevo servidor
                        string newLocation = $"{serverName}.{databaseName}.dbo.{table.Name}";
                        table.Location = newLocation;
                    }

                    // Aplicar también a subreportes
                    foreach (ReportDocument subreport in reportDocument.Subreports)
                    {
                        foreach (Table table in subreport.Database.Tables)
                        {
                            TableLogOnInfo logOnInfo = table.LogOnInfo;
                            logOnInfo.ConnectionInfo.ServerName = serverName;
                            logOnInfo.ConnectionInfo.DatabaseName = databaseName;

                            if (integratedSecurity)
                            {
                                logOnInfo.ConnectionInfo.IntegratedSecurity = true;
                            }
                            else
                            {
                                logOnInfo.ConnectionInfo.UserID = userId;
                                logOnInfo.ConnectionInfo.Password = password;
                                logOnInfo.ConnectionInfo.IntegratedSecurity = false;
                            }

                            table.ApplyLogOnInfo(logOnInfo);

                            // Cambiar ubicación en subreportes
                            string newLocation = $"{serverName}.{databaseName}.dbo.{table.Name}";
                            table.Location = newLocation;
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error al configurar la conexión a la base de datos: {ex.Message}", ex);
                }
            }

            /// <summary>
            /// Verifica la conectividad con la base de datos
            /// </summary>
            /// <param name="connectionString">Cadena de conexión a verificar</param>
            /// <returns>True si la conexión es exitosa</returns>
            public static bool TestConnection(string connectionString)
            {
                try
                {
                    using (var connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        return true;
                    }
                }
                catch
                {
                    return false;
                }
            }

            /// <summary>
            /// Verifica la conectividad con la base de datos y retorna detalles del error
            /// </summary>
            /// <param name="connectionString">Cadena de conexión a verificar</param>
            /// <returns>Tupla con resultado y mensaje de error</returns>
            public static (bool Success, string ErrorMessage) TestConnectionWithDetails(string connectionString)
            {
                try
                {
                    using (var connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        return (true, null);
                    }
                }
                catch (SqlException ex)
                {
                    return (false, $"SQL Error ({ex.Number}): {ex.Message}");
                }
                catch (Exception ex)
                {
                    return (false, $"Error: {ex.Message}");
                }
            }

            /// <summary>
            /// Obtiene información sobre la conexión actual del reporte
            /// </summary>
            /// <param name="reportDocument">Documento del reporte</param>
            /// <returns>Información de conexión</returns>
            public static string GetConnectionInfo(ReportDocument reportDocument)
            {
                if (reportDocument == null || reportDocument.Database.Tables.Count == 0)
                    return "No hay información de conexión disponible";

                var firstTable = reportDocument.Database.Tables[0];
                var connInfo = firstTable.LogOnInfo.ConnectionInfo;

                return $"Servidor: {connInfo.ServerName}, Base de datos: {connInfo.DatabaseName}, Usuario: {connInfo.UserID}";
            }

            /// <summary>
            /// Limpia las credenciales de conexión
            /// </summary>
            /// <param name="reportDocument">Documento del reporte</param>
            public static void ClearDatabaseLogon(ReportDocument reportDocument)
            {
                if (reportDocument == null)
                    return;

                foreach (Table table in reportDocument.Database.Tables)
                {
                    TableLogOnInfo logOnInfo = table.LogOnInfo;
                    logOnInfo.ConnectionInfo.UserID = string.Empty;
                    logOnInfo.ConnectionInfo.Password = string.Empty;
                    table.ApplyLogOnInfo(logOnInfo);
                }
            }
        }
    }
}