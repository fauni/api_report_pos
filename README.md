# APIReportsPOS

API REST para la generación de reportes Crystal Reports en formato PDF.

## Requisitos

- .NET Framework 4.8
- IIS 7.0 o superior
- SAP Crystal Reports Runtime 13.0.x para .NET
- SQL Server (para reportes con conexión a base de datos)

## Configuracion

### Web.config

```xml
<appSettings>
    <!-- Ruta base donde se encuentran los archivos .rpt -->
    <add key="ReportsBasePath" value="D:\Reports\" />

    <!-- Cadena de conexion por defecto a la base de datos -->
    <add key="DefaultConnectionString" value="Server=10.0.0.184;Database=DESARROLLO;User Id=sa;Password=B1Admin;" />
</appSettings>
```

### Notas de configuracion

- **ReportsBasePath**: Permite usar solo el nombre del archivo en lugar de la ruta completa
- **DefaultConnectionString**: Se usa automaticamente si no se envia una conexion en el request

---

## Endpoints

### Resumen

| Endpoint | Metodo | Descripcion |
|----------|--------|-------------|
| `/api/reports/health` | GET | Verifica el estado de la API |
| `/api/reports/generate` | GET | Genera y descarga un PDF |
| `/api/reports/generate-with-params` | POST | Genera y descarga un PDF con parametros |
| `/api/reports/view` | GET | Genera y visualiza un PDF en el navegador |
| `/api/reports/view-with-params` | POST | Genera y visualiza un PDF con parametros |
| `/api/reports/validate` | GET | Valida si un archivo .rpt es valido |
| `/api/reports/parameters` | GET | Obtiene los parametros de un reporte |
| `/api/reports/connection-info` | GET | Obtiene info de conexion del reporte |
| `/api/reports/test-connection` | GET | Prueba una conexion a base de datos |

---

## Detalle de Endpoints

### 1. Health Check

Verifica que la API esta funcionando correctamente.

**Request:**
```
GET /api/reports/health
```

**Response:**
```json
{
    "status": "healthy",
    "service": "APIReportsPOS",
    "timestamp": "2026-01-25T10:30:00",
    "version": "1.0.0"
}
```

---

### 2. Generar PDF (GET)

Genera un PDF desde un archivo Crystal Reports y lo descarga.

**Request:**
```
GET /api/reports/generate?reportPath=orden_venta.rpt
```

**Parametros:**
| Parametro | Tipo | Requerido | Descripcion |
|-----------|------|-----------|-------------|
| reportPath | string | Si | Nombre o ruta del archivo .rpt |

**Response:**
- Content-Type: `application/pdf`
- Content-Disposition: `attachment; filename="orden_venta.pdf"`

---

### 3. Generar PDF con Parametros (POST)

Genera un PDF con parametros y configuracion de base de datos.

**Request:**
```
POST /api/reports/generate-with-params
Content-Type: application/json
```

**Body:**
```json
{
    "ReportPath": "orden_venta.rpt",
    "Parameters": {
        "DocKey@": "1",
        "ObjectId@": "17"
    },
    "ConnectionString": "Server=10.0.0.184;Database=DESARROLLO;User Id=sa;Password=B1Admin;",
    "OutputFileName": "OrdenVenta_001.pdf"
}
```

**Campos del Body:**
| Campo | Tipo | Requerido | Descripcion |
|-------|------|-----------|-------------|
| ReportPath | string | Si | Nombre o ruta del archivo .rpt |
| Parameters | object | No | Diccionario de parametros del reporte |
| ConnectionString | string | No | Cadena de conexion (usa default si no se envia) |
| OutputFileName | string | No | Nombre del archivo PDF de salida |

**Response:**
- Content-Type: `application/pdf`
- Content-Disposition: `attachment; filename="OrdenVenta_001.pdf"`

**Ejemplo minimo (usa configuracion por defecto):**
```json
{
    "ReportPath": "orden_venta.rpt",
    "Parameters": {
        "DocKey@": "1",
        "ObjectId@": "17"
    }
}
```

---

### 4. Visualizar PDF (GET)

Genera un PDF y lo muestra en el navegador sin descargar.

**Request:**
```
GET /api/reports/view?reportPath=orden_venta.rpt
```

**Parametros:**
| Parametro | Tipo | Requerido | Descripcion |
|-----------|------|-----------|-------------|
| reportPath | string | Si | Nombre o ruta del archivo .rpt |

**Response:**
- Content-Type: `application/pdf`
- Content-Disposition: `inline; filename="orden_venta.pdf"`

---

### 5. Visualizar PDF con Parametros (POST)

Genera un PDF con parametros y lo muestra en el navegador.

**Request:**
```
POST /api/reports/view-with-params
Content-Type: application/json
```

**Body:**
```json
{
    "ReportPath": "orden_venta.rpt",
    "Parameters": {
        "DocKey@": "1",
        "ObjectId@": "17"
    }
}
```

**Response:**
- Content-Type: `application/pdf`
- Content-Disposition: `inline; filename="orden_venta.pdf"`

---

### 6. Validar Reporte

Verifica si un archivo .rpt es valido y accesible.

**Request:**
```
GET /api/reports/validate?reportPath=orden_venta.rpt
```

**Response exitosa:**
```json
{
    "valid": true,
    "reportPath": "orden_venta.rpt",
    "message": "El reporte es valido"
}
```

**Response fallida:**
```json
{
    "valid": false,
    "reportPath": "reporte_inexistente.rpt",
    "message": "El reporte no es valido o no es accesible"
}
```

---

### 7. Obtener Parametros del Reporte

Obtiene la lista de parametros definidos en un reporte.

**Request:**
```
GET /api/reports/parameters?reportPath=orden_venta.rpt
```

**Response:**
```json
{
    "reportPath": "orden_venta.rpt",
    "parameterCount": 2,
    "parameters": [
        "DocKey@",
        "ObjectId@"
    ]
}
```

---

### 8. Informacion de Conexion del Reporte

Obtiene la informacion de conexion embebida en el reporte.

**Request:**
```
GET /api/reports/connection-info?reportPath=orden_venta.rpt
```

**Response:**
```json
{
    "reportPath": "orden_venta.rpt",
    "reportName": "",
    "tables": [
        {
            "tableName": "Comando",
            "serverName": "SERVIDOR-SQL",
            "databaseName": "DESARROLLO",
            "userId": "usuario",
            "integratedSecurity": false,
            "logonProperties": "Provider=SQLNCLI11, ..."
        }
    ],
    "subreports": [],
    "hasSubreports": false
}
```

---

### 9. Probar Conexion a Base de Datos

Prueba si una cadena de conexion es valida.

**Request:**
```
GET /api/reports/test-connection?connectionString=Server=10.0.0.184;Database=DESARROLLO;User Id=sa;Password=B1Admin;
```

**Response exitosa:**
```json
{
    "success": true,
    "connectionString": "Data Source=10.0.0.184;Initial Catalog=DESARROLLO;User ID=sa;Password=****",
    "message": "Conexion exitosa"
}
```

**Response fallida:**
```json
{
    "success": false,
    "connectionString": "Data Source=10.0.0.184;Initial Catalog=DESARROLLO;User ID=sa;Password=****",
    "message": "SQL Error (18456): Login failed for user 'sa'."
}
```

---

## Codigos de Error

| Codigo | Descripcion |
|--------|-------------|
| 200 | OK - Operacion exitosa |
| 400 | Bad Request - Parametros invalidos o faltantes |
| 404 | Not Found - Archivo no encontrado |
| 500 | Internal Server Error - Error del servidor |

**Ejemplo de error:**
```json
{
    "message": "Error al generar el PDF: El archivo no existe: D:\\Reports\\reporte.rpt"
}
```

---

## Instalacion en IIS

### 1. Requisitos del servidor

- Windows Server 2016 o superior
- IIS instalado con ASP.NET 4.8
- SAP Crystal Reports Runtime 13.0.x (x64)

### 2. Publicar la aplicacion

1. En Visual Studio: Clic derecho en el proyecto -> Publicar
2. Seleccionar "Carpeta" como destino
3. Publicar en una carpeta local

### 3. Configurar IIS

1. Copiar los archivos publicados a `C:\inetpub\wwwroot\APIReportsPOS`
2. Abrir IIS Manager
3. Crear nuevo sitio web apuntando a la carpeta
4. Configurar el Application Pool:
   - Version .NET CLR: v4.0
   - Modo de canalizacion: Integrado

### 4. Configurar permisos

```cmd
icacls "D:\Reports" /grant "IIS_IUSRS:(OI)(CI)R"
icacls "D:\Reports" /grant "IUSR:(OI)(CI)R"
```

### 5. Verificar instalacion

```
GET http://localhost:8080/api/reports/health
```

---

## Solucion de Problemas

| Problema | Solucion |
|----------|----------|
| HTTP 500 | Revisar Event Viewer -> Registros de Windows -> Aplicacion |
| Crystal Reports no carga | Instalar Crystal Reports Runtime x64 |
| No se encuentra el reporte | Verificar permisos en la carpeta de reportes |
| Error de conexion SQL | Verificar firewall y credenciales |
| Parametros de conexion incorrectos | Usar endpoint `/connection-info` para verificar la configuracion del reporte |

---

## Ejemplos de Uso

### cURL

**Generar PDF:**
```bash
curl -X POST http://localhost:8080/api/reports/generate-with-params \
  -H "Content-Type: application/json" \
  -d '{"ReportPath":"orden_venta.rpt","Parameters":{"DocKey@":"1","ObjectId@":"17"}}' \
  --output reporte.pdf
```

**Verificar salud:**
```bash
curl http://localhost:8080/api/reports/health
```

### JavaScript (Fetch)

```javascript
// Generar y descargar PDF
async function generatePDF() {
    const response = await fetch('/api/reports/generate-with-params', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({
            ReportPath: 'orden_venta.rpt',
            Parameters: {
                'DocKey@': '1',
                'ObjectId@': '17'
            }
        })
    });

    const blob = await response.blob();
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = 'reporte.pdf';
    a.click();
}
```

### C# (HttpClient)

```csharp
using var client = new HttpClient();
var request = new {
    ReportPath = "orden_venta.rpt",
    Parameters = new Dictionary<string, string> {
        { "DocKey@", "1" },
        { "ObjectId@", "17" }
    }
};

var response = await client.PostAsJsonAsync(
    "http://localhost:8080/api/reports/generate-with-params",
    request
);

var pdfBytes = await response.Content.ReadAsByteArrayAsync();
File.WriteAllBytes("reporte.pdf", pdfBytes);
```

---

## Licencia

Proyecto desarrollado por NovaNexa - 2026
