# 📊 ServiceTracker

Aplicación web desarrollada con **ASP.NET Core MVC y .NET 8** que permite gestionar, organizar y analizar facturas de servicios de forma centralizada.

## 🚀 Descripción

ServiceTracker es una plataforma pensada para registrar facturas de distintos servicios (luz, internet, agua, plataformas de streaming, etc.), permitiendo llevar un control de los gastos y consultar su evolución histórica.

El objetivo es ofrecer una herramienta sencilla para administrar servicios, registrar pagos y mantener toda la información organizada en un solo lugar.

## 🧩 Funcionalidades principales

### 👤 Usuarios
- Registro y autenticación mediante ASP.NET Core Identity.
- Gestión de facturas propias.
- Edición y eliminación de facturas.
- Subida de facturas y comprobantes de pago.
- Control de acceso según roles.

### 🧾 Facturas
- Asociación de facturas a servicios específicos.
- Registro de importes y períodos.
- Seguimiento del estado de pago.
- Adjuntar comprobantes de pago.
- Historial de facturas.

### 🛠️ Administración
- Gestión de servicios disponibles.
- Administración de usuarios.
- Control de acceso mediante roles.

### 📈 Analytics (en desarrollo)
- Evolución de gastos por período.
- Comparación de gastos entre servicios.
- Visualización de estadísticas mediante gráficos.

## 🏗️ Arquitectura

El proyecto sigue una arquitectura en capas para separar responsabilidades y facilitar el mantenimiento.

```text
ServiceTracker/
│
├── ServiceTracker.Web/             → Presentación (ASP.NET Core MVC)
├── ServiceTracker.Application/     → Lógica de aplicación
├── ServiceTracker.Domain/          → Entidades y reglas del dominio
├── ServiceTracker.Infrastructure/ → Acceso a datos e infraestructura
├── ServiceTracker.Contracts/       → DTOs y contratos
│
├── docker-compose.yml              → Entorno de SQL Server
├── .env.example                    → Plantilla de variables de entorno
└── README.md
```

## 🔐 Autenticación y autorización

Se utiliza **ASP.NET Core Identity** para gestionar:

- Registro e inicio de sesión.
- Administración de usuarios.
- Almacenamiento seguro de contraseñas mediante Identity.
- Autorización basada en roles.

Roles implementados:
- `Admin`
- `Client`

## 🗄️ Base de datos

- Microsoft SQL Server 2022.
- Entity Framework Core 8.
- Enfoque Code First.
- Migraciones de Entity Framework Core.
- ASP.NET Core Identity para persistencia de usuarios y roles.

SQL Server se ejecuta mediante Docker para mantener un entorno de desarrollo consistente entre Linux y Windows.

## 📦 Tecnologías utilizadas

- C# 
- .NET 8
- ASP.NET Core MVC
- ASP.NET Core Identity
- Entity Framework Core 8
- SQL Server 2022
- Docker y Docker Compose
- HTML, CSS y JavaScript
- Bootstrap

## ⚙️ Instalación y configuración

### Requisitos previos

Antes de comenzar, es necesario tener instalado:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) en Windows, o Docker Engine y Docker Compose en Linux.
- Git

### 1. Clonar el repositorio

```bash
git clone https://github.com/tu-usuario/service-tracker.git
cd service-tracker
```

### 2. Configurar las variables de entorno

Crear el archivo `.env` a partir de la plantilla:

```bash
cp .env.example .env
```

Editar `.env` y establecer una contraseña segura para SQL Server:

```env
MSSQL_SA_PASSWORD=TuContraseñaSegura
```

Este archivo contiene información sensible y no debe subirse al repositorio.

### 3. Iniciar SQL Server con Docker

Desde la raíz del proyecto:

```bash
docker compose up -d
```

Esto inicia un contenedor de SQL Server 2022 y crea un volumen persistente para almacenar los datos de la base de datos.

Para comprobar su estado:

```bash
docker compose ps
```

Para consultar los registros del contenedor:

```bash
docker compose logs -f sqlserver
```

### 4. Configurar la cadena de conexión

La aplicación utiliza **User Secrets** para almacenar las cadenas de conexión fuera del repositorio.

Desde la raíz del proyecto, ejecutar:

```bash
dotnet user-secrets set "ConnectionStrings:ConexionSQL" "Server=localhost,1433;Database=ServiceTrackerDb;User Id=sa;Password=TuContraseñaSegura;TrustServerCertificate=True;" --project ServiceTracker.Web
```

Reemplazar `TuContraseñaSegura` por la misma contraseña configurada en `.env`.

No subir User Secrets ni cadenas de conexión con credenciales reales a Git.

### 5. Configurar la lectura automática de facturas (opcional)

La carga de una factura tiene tres pasos: subir el PDF, esperar la lectura y revisar los datos. La aplicación extrae el texto del PDF y se lo envía a la API de Gemini, que devuelve el monto y el vencimiento. El usuario los puede corregir antes de guardar.

Crear una clave en [Google AI Studio](https://aistudio.google.com/apikey) y guardarla en User Secrets:

```bash
dotnet user-secrets set "Gemini:ApiKey" "TuClaveDeGemini" --project ServiceTracker.Web
```

Sin la clave, la aplicación funciona igual y los datos se cargan a mano. El modelo se puede cambiar en `Gemini:Model`, dentro de `appsettings.json`. Si está saturado, la aplicación reintenta y luego usa `Gemini:FallbackModel`. Los errores de Gemini quedan en el registro de la aplicación.

**Privacidad:** el texto completo de la factura se envía a Google. En el plan gratuito de Gemini, Google puede usar ese contenido para mejorar sus productos; en el plan pago, no. Los PDF escaneados como imagen no tienen texto y todavía no se pueden leer.

### 6. Restaurar dependencias

```bash
dotnet restore
```

### 7. Aplicar migraciones

Desde la raíz del repositorio:

```bash
dotnet ef database update --project ServiceTracker.Infrastructure --startup-project ServiceTracker.Web
```

Este comando aplica las migraciones existentes y crea o actualiza la estructura de la base de datos.

Si no está instalada la herramienta Entity Framework Core CLI:

```bash
dotnet tool install --global dotnet-ef --version 8.0.27
```

### 8. Ejecutar la aplicación

```bash
dotnet run --project ServiceTracker.Web
```

La aplicación estará disponible en la dirección local indicada por ASP.NET Core al iniciar el proyecto.

## 🐳 Comandos útiles de Docker

Detener los contenedores sin eliminar los datos:

```bash
docker compose stop
```

Volver a iniciarlos:

```bash
docker compose start
```

Detener y eliminar los contenedores, conservando el volumen:

```bash
docker compose down
```

**Importante:** no utilizar `docker compose down -v` si se quieren conservar los datos de la base de datos.

## 🔒 Seguridad y archivos locales

Los siguientes archivos y directorios no deben versionarse:

- `.env`: contiene credenciales locales.
- User Secrets: contiene configuraciones privadas.
- `wwwroot/uploads/`: almacena facturas, comprobantes e imágenes cargadas por los usuarios.
- Archivos locales de bases de datos y backups.

La plantilla `.env.example` sí se incluye en el repositorio para facilitar la configuración inicial.

## 🚧 Próximas funcionalidades

- Lectura de facturas escaneadas mediante OCR.
- Extracción del consumo de cada factura.
- Panel de estadísticas y análisis de gastos.
- Gráficos interactivos con Chart.js.
- Mejoras en la administración de servicios y usuarios.
