# Codexy 📄

**Codexy** es un sistema de control y verificación de inventarios diseñado para ambientes de formación del SENA.  
Su objetivo es reemplazar el actual proceso manual en papel, digitalizando el registro, seguimiento y validación de ítems dentro de zonas de formación.

---

## 📌 Descripción General

El sistema permite llevar el control de inventarios en cada jornada de formación (Mañana, Tarde, Noche), registrando la entrada y salida de los ítems por parte de los aprendices, con supervisión por instructores y personal de seguridad.

---

## 🛠️ Tecnologías Utilizadas

- **Backend:** ASP.NET Core 9
- **ORM:** Entity Framework Core
- **Base de Datos:** SQL Server
- **Frontend Web:** Angular + TailwindCSS
- **Frontend Móvil:** React
- **Control de Estilos:** TailwindCSS
- **Otras Librerías:** Por definir según necesidades específicas

---

## 🚀 Cómo Ejecutar el Proyecto

### 1. Requisitos Previos

- .NET 9 SDK
- Node.js & Angular CLI
- SQL Server
- Visual Studio / VS Code

### 2. Clonar el repositorio

```bash
git clone https://github.com/FelipeTop69/Codexy_Project.git
cd Codexy_Project
```

### 3. Aplicar migraciones e inicializar la base de datos

Package Manager Console (Apuntando a Entity)
```bash
Update-Database -StartupProject Web
```

CLI
```bash
dotnet ef database update --project Entity --startup-project Web
```

### 4. Ejecutar el backend

```bash
cd Web
dotnet run
```

### 5. Ejecutar frontend web (Angular)

```bash
npm install
ng serve
```

---

## ⚙️ Migraciones

Las migraciones de Entity Framework están ubicadas en:

```
Entity/Migrations/
```

### Para crear una nueva migración:

Package Manager Console (Apuntando a Entity)
```bash
Add-Migration NombreMigracion -StartupProject Web
```

CLI
```bash
dotnet ef migrations add NombreMigracion --project Entity --startup-project Web
```

---

## 🔐 Configuración de Secretos (User Secrets)

### Este proyecto usa User Secrets de .NET para manejar configuraciones sensibles en entorno de desarrollo, como cadenas de conexión, claves JWT, y otras credenciales.

Inicializar los Secretos de Usuario (Apuntando a Web)
```bash
    dotnet user-secrets init
```

Agregar secretos (Apuntando a Web)
```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=CodexyDb;Trusted_Connection=True;"
```
---

Formato Json (Ruta: C:\Users\TU_USUARIO\AppData\Roaming\Microsoft\UserSecrets)
```json
{
  "Jwt:Key": "",
  "Jwt:Issuer": "",
  "Jwt:Audience": "",
  "ConnectionStrings:DefaultConnection": "Server=;Database=;Trusted_Connection=True;TrustServerCertificate=True;",
  "SeedDataPath": ""
}
```
---

## 📲 Aplicativo Móvil

La app móvil será desarrollada en **React**, orientada a usuarios operativos (aprendices) y supervisores (guardas).  
Más detalles serán añadidos en la carpeta `/`.

---

## 📄 Licencia

Este proyecto está licenciado bajo la [Licencia MIT](https://opensource.org/licenses/MIT), en tanto se trata de un proyecto académico-formativo en el contexto del SENA.  

---

## 👥 Autores y Contribuyentes

Proyecto desarrollado como parte del proceso formativo del SENA.

> Juan Manuel Gutiérrez Fierro

> Isabella Carrera Cabrera

> Ruben Felipe Tovar Aviles

---

## 📚 Documentación

Diagramas, especificaciones funcionales y técnicas se encuentran en la carpeta `/`.

---