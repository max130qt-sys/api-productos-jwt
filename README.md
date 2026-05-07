# 🚀 API Gestión de Productos PRO

API REST profesional desarrollada en ASP.NET Core con autenticación JWT, roles de usuario y administración completa de productos.

---

# 📌 Descripción

Este proyecto es una API REST creada con ASP.NET Core y SQL Server LocalDB que permite gestionar productos mediante autenticación segura con JWT.

La aplicación implementa:

- 🔐 Autenticación JWT
- 👤 Roles de usuario
- 📦 CRUD de productos
- 🔎 Filtros y paginación
- 🛡 Seguridad por roles
- 📄 Swagger UI
- 🧱 Arquitectura por capas
- ⚠ Manejo global de errores
- 🗂 Repository Pattern
- 📑 DTOs

---

# 🛠 Tecnologías utilizadas

- ASP.NET Core 8
- C#
- SQL Server LocalDB
- ADO.NET
- Swagger / OpenAPI
- JWT Authentication

---

# 👥 Roles del sistema

## 👤 Usuario

Puede:

- 📌 Ver productos
- 🔍 Buscar productos
- 🔎 Filtrar productos

No puede:

- ❌ Registrar productos
- ❌ Editar productos
- ❌ Eliminar productos
- ❌ Gestionar usuarios

---

## 👑 Admin

Puede:

- ✅ Registrar productos
- ✅ Actualizar productos
- ✅ Eliminar productos
- ✅ Gestionar usuarios
- ✅ Ver todos los productos

---

# 🔐 Seguridad

La API utiliza autenticación JWT.

Todos los endpoints de productos requieren login.

Los endpoints protegidos muestran errores personalizados:

## 🔒 No autenticado

```json
{
  "exito": false,
  "mensaje": "Acceso denegado",
  "errores": [
    "Debes iniciar sesión para acceder"
  ]
}
```

## ⛔ Sin permisos

```json
{
  "exito": false,
  "mensaje": "Sin permisos",
  "errores": [
    "No tienes permisos para esta acción"
  ]
}
```

---

# 📦 Funcionalidades principales

## 🔐 Autenticación

- Login
- Registro de usuarios
- Registro de administradores

---

## 📦 Productos

- Listar productos
- Obtener producto por ID
- Registrar productos
- Actualizar productos
- Eliminar productos
- Filtrar productos
- Paginación

---

## 👤 Usuarios

- Listar usuarios
- Eliminar usuarios

---

# 🗄 Base de datos

La base de datos se encuentra en:

```text
Database/ApiProductosDB.sql
```

---

# ▶ Cómo ejecutar el proyecto

## 1️⃣ Clonar repositorio

```bash
git clone TU_URL_GITHUB
```

---

## 2️⃣ Abrir solución

Abrir el proyecto en:

```text
Visual Studio Community
```

---

## 3️⃣ Ejecutar script SQL

Ejecutar el archivo:

```text
Database/ApiProductosDB.sql
```

en SQL Server.

---

## 4️⃣ Verificar conexión

La conexión utiliza:

```csharp
(localdb)\MSSQLLocalDB
```

---

## 5️⃣ Ejecutar proyecto

Presionar:

```text
F5
```

o:

```text
https
```

---

# 📄 Swagger UI

La API se prueba desde Swagger.

Al ejecutar el proyecto se abrirá:

```text
https://localhost:xxxx/swagger
```

---

# 🔑 Cómo autenticarse

## 1️⃣ Registrar usuario

Usar:

```http
POST /api/auth/register
```

---

## 2️⃣ Iniciar sesión

Usar:

```http
POST /api/auth/login
```

Ejemplo:

```json
{
  "usuario": "admin",
  "password": "1234"
}
```

---

## 3️⃣ Copiar token

La API devolverá:

```json
{
  "token": "eyJhbGciOiJIUzI1NiIs..."
}
```

---

## 4️⃣ Authorize en Swagger

Presionar:

```text
Authorize
```

y pegar:

```text
Bearer TU_TOKEN
```

---

# 📂 Arquitectura del proyecto

```text
ApiProductos/
│
├── Controllers/
├── DTOs/
├── Models/
├── Repositories/
├── Services/
├── Helpers/
├── Middlewares/
├── Database/
│   └── ApiProductosDB.sql
│
├── Program.cs
└── README.md
```

---

# 🧱 Patrones implementados

- Repository Pattern
- DTO Pattern
- Middleware Pattern
- Dependency Injection

---

# 🚀 Estado del proyecto

✅ Funcional  
✅ JWT  
✅ Roles  
✅ Swagger  
✅ Seguridad  
✅ CRUD completo  

---

# 👨‍💻 Autor

Proyecto desarrollado como práctica profesional de backend con ASP.NET Core.
