# Sistema Hospital API

API REST desarrollada con ASP.NET Core y Entity Framework Core para la gestión de pacientes, doctores, especialidades, citas médicas e historias clínicas.

Este proyecto fue desarrollado con el objetivo de fortalecer conocimientos en desarrollo backend utilizando C#, aplicando arquitectura por capas, buenas prácticas de programación y una base de datos relacional en SQL Server.

---

# Tabla de contenidos

- Descripción general
- Tecnologías utilizadas
- Arquitectura del proyecto
- Estructura del proyecto
- Modelo de base de datos
- Requisitos previos
- Instalación y configuración
- Funcionalidades principales
- Endpoints principales
- Documentación Swagger
- Mejoras futuras
- Autor

---

# Descripción general

Sistema Hospital API es una aplicación backend que permite administrar información relacionada con un entorno hospitalario.

El sistema permite gestionar pacientes, doctores, especialidades, citas médicas e historias clínicas mediante una API REST.

Cada entidad cuenta con operaciones CRUD (Create, Read, Update, Delete), implementadas mediante controladores independientes y una capa de servicios encargada de manejar la lógica de negocio.

La API utiliza Swagger para documentar y probar los endpoints disponibles.

---

# Tecnologías utilizadas

- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- LINQ
- Swagger
- Git
- GitHub

---

# Arquitectura del proyecto

El proyecto está organizado utilizando una arquitectura por capas con el objetivo de separar responsabilidades, mejorar la mantenibilidad y facilitar futuras ampliaciones.

## Controllers

Los controladores reciben las solicitudes HTTP realizadas por los clientes y retornan las respuestas correspondientes.

Su responsabilidad principal es manejar la comunicación entre el cliente y la aplicación, sin contener lógica de negocio.

## Services

Contienen la lógica de negocio de la aplicación.

Se encargan de validar información, procesar operaciones y comunicarse con la base de datos mediante Entity Framework Core.

## DTOs (Data Transfer Objects)

Los DTOs definen la estructura de los datos que se reciben y envían mediante la API.

Permiten evitar la exposición directa de las entidades de la base de datos y controlar la información que se maneja en cada operación.

## Models

Representan las entidades principales del sistema y su relación con las tablas de la base de datos.

## Data

Contiene la configuración del acceso a datos mediante Entity Framework Core y el contexto principal de la aplicación (DbContext).

## Migrations

Contienen el historial de cambios realizados sobre el modelo de base de datos utilizando Entity Framework Core.

---

# Estructura del proyecto

```
Sistema_Hospital

├── Controllers
│
├── Services
│
├── DTOs
│
├── Models
│
├── Data
│
├── Migrations
│
├── Program.cs
│
└── appsettings.json
```

---

# Modelo de base de datos

El sistema utiliza SQL Server como motor de base de datos.

Principales entidades:

- Paciente
- Doctor
- Especialidad
- Cita
- Historia Clínica

Relaciones implementadas:

- Doctor - Cita (1:N)

Un doctor puede tener múltiples citas médicas.

- Paciente - Cita (1:N)

Un paciente puede tener múltiples citas médicas.

- Doctor - Especialidad (N:N)

Un doctor puede tener varias especialidades y una especialidad puede pertenecer a varios doctores.

- Cita - Historia Clínica (1:1)

Cada cita completada puede tener una única historia clínica asociada.

---

# Requisitos previos

Antes de ejecutar el proyecto es necesario contar con:

- .NET SDK instalado.
- SQL Server instalado o una instancia disponible.
- Visual Studio 2022 o Visual Studio Code.

---

# Instalación y configuración

## 1. Clonar el repositorio

```bash
git clone https://github.com/JesusEspitia2002/Sistema-Hospital-API.git
```

## 2. Entrar al directorio del proyecto

```bash
cd Sistema-Hospital-API
```

## 3. Configurar la conexión a la base de datos

Modificar el archivo:

```
appsettings.json
```

con la cadena de conexión correspondiente a la instancia local de SQL Server.

Ejemplo:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=SERVIDOR;Database=SistemaHospitalDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

## 4. Aplicar migraciones

Ejecutar:

```bash
dotnet ef database update
```

Esto creará la estructura de base de datos según las migraciones existentes.

## 5. Ejecutar la aplicación

```bash
dotnet run
```

La API estará disponible en la dirección indicada por la consola.

---

# Funcionalidades principales

## Gestión de pacientes

- Crear pacientes.
- Consultar pacientes.
- Actualizar información.
- Eliminar registros.

## Gestión de doctores

- Crear doctores.
- Consultar doctores.
- Actualizar información.
- Asociar especialidades.

## Gestión de especialidades

- Crear especialidades.
- Consultar especialidades.
- Actualizar información.

## Gestión de citas médicas

- Crear citas.
- Consultar citas.
- Actualizar estado de citas.
- Relacionar pacientes y doctores.

## Historias clínicas

- Crear historias clínicas asociadas a citas completadas.
- Consultar historias clínicas.
- Validar relación uno a uno con las citas.

---

# Endpoints principales

## Pacientes

```
GET     /api/Paciente

GET     /api/Paciente/{id}

POST    /api/Paciente

PUT     /api/Paciente/{id}

DELETE  /api/Paciente/{id}
```

## Doctores

```
GET     /api/Doctor

GET     /api/Doctor/{id}

POST    /api/Doctor

PUT     /api/Doctor/{id}

DELETE  /api/Doctor/{id}
```

## Especialidades

```
GET     /api/Especialidad

POST    /api/Especialidad

PUT     /api/Especialidad/{id}

DELETE  /api/Especialidad/{id}
```

## Citas

```
GET     /api/Citas

POST    /api/Citas

PUT     /api/Citas/{id}

DELETE  /api/Citas/{id}
```

## Historias clínicas

```
GET     /api/MedicalRecord

GET     /api/MedicalRecord/cita/{citaId}

POST    /api/MedicalRecord
```

---

# Documentación Swagger

La API incluye documentación interactiva mediante Swagger.

Swagger permite:

- Visualizar los endpoints disponibles.
- Probar solicitudes HTTP.
- Revisar modelos de respuesta.
- Validar el comportamiento de la API.

Acceso:

```
https://localhost:xxxx/swagger
```

---

# Mejoras futuras

Algunas mejoras planeadas para futuras versiones:

- Implementación de autenticación con JWT.
- Control de usuarios y roles.
- Manejo global de excepciones.
- Logging de operaciones.
- Implementación de Docker.
- Despliegue en servicios cloud.
- Pruebas unitarias.

---

# Lo que aprendí durante el desarrollo

Durante la construcción de este proyecto reforcé conocimientos en:

- Desarrollo de APIs REST con ASP.NET Core.
- Arquitectura por capas.
- Entity Framework Core.
- Relaciones entre entidades.
- DTOs y separación de responsabilidades.
- Inyección de dependencias.
- Manejo de bases de datos relacionales.
- Uso de Git y GitHub para control de versiones.

---

# Autor

Jesús Espitia

Estudiante de Ingeniería de Sistemas.

Enfocado en desarrollo Backend con .NET.

GitHub:

https://github.com/JesusEspitia2002
