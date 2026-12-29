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

Este archivo contiene información sensible
