# 📊 Service Tracker

Aplicación web desarrollada con .NET 8 MVC que permite a los usuarios gestionar, organizar y analizar sus facturas de servicios de forma centralizada.

## 🚀 Descripción

Service Tracker es una plataforma pensada para registrar facturas de distintos servicios (luz, internet, agua, etc.), permitiendo:

- Subir y gestionar facturas
- Asociarlas a servicios específicos
- Marcar facturas como pagadas
- Adjuntar comprobantes de pago
- Visualizar estadísticas y evolución de gastos

El objetivo principal es ofrecer una herramienta simple pero potente para el seguimiento de gastos mensuales y análisis histórico.

---

## 🧩 Funcionalidades principales

### 👤 Usuarios
- Registro y autenticación segura
- Gestión de facturas propias
- Edición y eliminación de facturas
- Subida de archivos (facturas y comprobantes)

### 🧾 Facturas
- Asociación a un servicio
- Extracción automática de monto (en desarrollo)
- Estado de pago
- Historial completo

### 🛠️ Administrador
- Gestión de servicios disponibles
- Control general de la plataforma

### 📈 Analytics (en desarrollo)
- Evolución de gastos por período (3, 6, 12 meses)
- Comparación entre servicios
- Visualización mediante gráficos

---

## 🏗️ Arquitectura

El proyecto sigue una arquitectura en capas:
Solution
│
├── Web → UI (ASP.NET MVC)
├── Application → Lógica de negocio
├── Domain → Entidades del dominio
├── Infrastructure → Acceso a datos + Identity + EF Core
├── Contracts → DTOs


---

## 🔐 Autenticación y autorización

Se utiliza ASP.NET Core Identity para:

- Gestión de usuarios
- Login / Registro
- Roles:
  - Admin
  - Usuario
  - Cliente

---

## 🗄️ Base de datos

- SQL Server
- Entity Framework Core (Code First)
- Migraciones automáticas

---

## 📦 Tecnologías utilizadas

- .NET 8
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- Identity Framework
- (Próximamente) OCR para lectura de facturas
- (Próximamente) Chart.js para visualización de datos

---

## ⚙️ Instalación

```bash
git clone https://github.com/tu-usuario/service-tracker.git
cd service-tracker
dotnet restore
dotnet build
```
