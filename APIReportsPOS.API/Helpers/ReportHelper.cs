using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace APIReportsPOS.API.Helpers
{
    /// <summary>
    /// Clase auxiliar para operaciones con reportes Crystal Reports
    /// </summary>
    public static class ReportHelper
    {
        /// <summary>
        /// Establece los parámetros de un reporte
        /// </summary>
        /// <param name="reportDocument">Documento del reporte</param>
        /// <param name="parameters">Diccionario de parámetros</param>
        public static void SetReportParameters(ReportDocument reportDocument, Dictionary<string, object> parameters)
        {
            if (reportDocument == null)
                throw new ArgumentNullException(nameof(reportDocument));

            if (parameters == null || parameters.Count == 0)
                return;

            foreach (var param in parameters)
            {
                try
                {
                    // Verificar si el parámetro existe en el reporte
                    if (reportDocument.ParameterFields[param.Key] != null)
                    {
                        reportDocument.SetParameterValue(param.Key, param.Value);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error al establecer el parámetro '{param.Key}': {ex.Message}", ex);
                }
            }
        }

        /// <summary>
        /// Obtiene el nombre del archivo PDF basado en el .rpt
        /// </summary>
        /// <param name="reportPath">Ruta del archivo .rpt</param>
        /// <param name="customName">Nombre personalizado (opcional)</param>
        /// <returns>Nombre del archivo PDF</returns>
        public static string GetPDFFileName(string reportPath, string customName = null)
        {
            if (!string.IsNullOrEmpty(customName))
            {
                return customName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)
                    ? customName
                    : $"{customName}.pdf";
            }

            string fileName = System.IO.Path.GetFileNameWithoutExtension(reportPath);
            return $"{fileName}.pdf";
        }

        /// <summary>
        /// Valida el tipo de dato de un parámetro
        /// </summary>
        /// <param name="value">Valor a validar</param>
        /// <param name="expectedType">Tipo esperado</param>
        /// <returns>Objeto convertido al tipo correcto</returns>
        public static object ConvertParameterValue(object value, Type expectedType)
        {
            if (value == null)
                return null;

            try
            {
                if (expectedType == typeof(DateTime) && value is string dateString)
                {
                    return DateTime.Parse(dateString);
                }
                else if (expectedType == typeof(int) && value is string intString)
                {
                    return int.Parse(intString);
                }
                else if (expectedType == typeof(decimal) && value is string decimalString)
                {
                    return decimal.Parse(decimalString);
                }
                else if (expectedType == typeof(bool) && value is string boolString)
                {
                    return bool.Parse(boolString);
                }

                return Convert.ChangeType(value, expectedType);
            }
            catch (Exception ex)
            {
                throw new Exception($"No se pudo convertir el valor '{value}' al tipo {expectedType.Name}: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Verifica si un reporte tiene parámetros requeridos
        /// </summary>
        /// <param name="reportDocument">Documento del reporte</param>
        /// <returns>True si tiene parámetros requeridos</returns>
        public static bool HasRequiredParameters(ReportDocument reportDocument)
        {
            if (reportDocument == null)
                return false;

            foreach (ParameterField param in reportDocument.ParameterFields)
            {
                // Los parámetros incorporados comienzan con "?"
                if (!param.Name.StartsWith("?") && param.EnableNullValue == false)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Obtiene una lista de parámetros requeridos de un reporte
        /// </summary>
        /// <param name="reportDocument">Documento del reporte</param>
        /// <returns>Lista de nombres de parámetros requeridos</returns>
        public static List<string> GetRequiredParameters(ReportDocument reportDocument)
        {
            var requiredParams = new List<string>();

            if (reportDocument == null)
                return requiredParams;

            foreach (ParameterField param in reportDocument.ParameterFields)
            {
                // Los parámetros incorporados comienzan con "?"
                if (!param.Name.StartsWith("?") && param.EnableNullValue == false)
                {
                    requiredParams.Add(param.Name);
                }
            }

            return requiredParams;
        }

        /// <summary>
        /// Valida que todos los parámetros requeridos estén presentes
        /// </summary>
        /// <param name="reportDocument">Documento del reporte</param>
        /// <param name="providedParameters">Parámetros proporcionados</param>
        /// <returns>Lista de parámetros faltantes</returns>
        public static List<string> ValidateRequiredParameters(
            ReportDocument reportDocument,
            Dictionary<string, object> providedParameters)
        {
            var missingParams = new List<string>();
            var requiredParams = GetRequiredParameters(reportDocument);

            foreach (var requiredParam in requiredParams)
            {
                if (providedParameters == null ||
                    !providedParameters.ContainsKey(requiredParam) ||
                    providedParameters[requiredParam] == null)
                {
                    missingParams.Add(requiredParam);
                }
            }

            return missingParams;
        }
    }
}