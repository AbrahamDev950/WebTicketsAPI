# AtiendiTicketsAPI

API REST para la gestión de tickets de soporte al cliente, desarrollada con **ASP.NET Core 10**, **Entity Framework Core** y **SQL Server**.

El proyecto permite realizar operaciones CRUD sobre tickets de soporte, validar los datos recibidos, gestionar la persistencia mediante Entity Framework Core y consultar la documentación interactiva mediante Swagger.

---

## Demo en línea

<badge color="success">API desplegada y funcional</badge>

**Swagger UI:** [Probar AtiendiTicketsAPI](https://atiendi-tickets-api-abraham.azurewebsites.net/swagger/index.html)

La API está desplegada en **Microsoft Azure**, utilizando Azure App Service y Azure SQL.

Puedes acceder a la documentación interactiva y probar directamente las operaciones disponibles:

- Consultar todos los tickets.
- Consultar un ticket por su identificador.
- Crear nuevos tickets.
- Actualizar tickets existentes.
- Eliminar tickets.

> **Nota:** Esta es una API de demostración pública. Utiliza únicamente información de prueba; evita introducir datos personales o confidenciales.

---
## Capturas de pantalla

### Swagger UI
![Swagger UI](docs/screenshots/Swagger.png)

### GET: Obtener todos los tickets (200 OK)
![GET todos los tickets](docs/screenshots/GetAll200.png)

### POST: Crear un ticket (201 Created)
![POST crear ticket](docs/screenshots/Post201.png)

### PUT: Actualizar un ticket (200 OK)
![PUT actualizar ticket](docs/screenshots/put200.png)

### DELETE: Eliminar un ticket (204 No Content)
![DELETE eliminar ticket](docs/screenshots/Delete204.png)
---

## Características principales

- **Gestión de tickets:** Crear, consultar, actualizar y eliminar tickets.
- **API REST:** Implementación de endpoints mediante métodos HTTP.
- **Validación de datos:** Validación de campos obligatorios, prioridades y estados.
- **Entity Framework Core:** Acceso a datos mediante `ApplicationDbContext`.
- **SQL Server:** Integración con bases de datos relacionales.
- **Azure SQL:** Base de datos utilizada en el despliegue en la nube.
- **Migraciones:** Aplicación automática de migraciones pendientes al iniciar la aplicación.
- **Operaciones asíncronas:** Uso de métodos asíncronos para las operaciones con la base de datos.
- **Swagger / OpenAPI:** Documentación interactiva de los endpoints.
- **Pruebas automatizadas:** Pruebas unitarias con MSTest y Entity Framework Core InMemory.
- **Docker:** Configuración para construir y ejecutar la API en contenedores.

---

## Tecnologías utilizadas

| Tecnología | Propósito |
| :--- | :--- |
| **C#** | Lenguaje de programación |
| **.NET 10** | Plataforma de desarrollo |
| **ASP.NET Core Web API** | Desarrollo de la API REST |
| **Entity Framework Core 10** | ORM y acceso a datos |
| **Microsoft SQL Server** | Base de datos relacional |
| **Azure SQL** | Base de datos en la nube |
| **Swagger / OpenAPI** | Documentación de la API |
| **Docker** | Contenedorización |
| **MSTest** | Pruebas automatizadas |
| **EF Core InMemory** | Base de datos aislada para pruebas |

---

## Estructura del proyecto

```text
WebTicketsAPI/
│
├── AtiendiTicketsAPI/
│   ├── Controllers/
│   │   └── TicketController.cs
│   ├── Datos/
│   │   └── ApplicationDbContext.cs
│   ├── Entidades/
│   │   └── Ticket.cs
│   ├── Enum/
│   │   ├── Estado.cs
│   │   └── Prioridad.cs
│   ├── Migrations/
│   ├── Program.cs
│   ├── Dockerfile
│   └── AtiendiTicketsAPI.csproj
│
├── AtiendiTicketsTests/
│   ├── Controllers/
│   │   └── TicketControllerTests.cs
│   └── AtiendiTicketsTests.csproj
│
└── AtiendiTicketsAPI.sln
```

---

## Modelo de datos

La entidad Ticket representa un ticket de soporte y contiene las siguientes propiedades:

| Propiedad | Tipo | Descripción |
| :--- | :--- | :--- |
| Id | Guid | Identificador único del ticket |
| Cliente | string | Nombre del cliente |
| Asunto | string | Asunto del ticket |
| Descripcion | string | Descripción del problema |
| Prioridad | Enum | Nivel de prioridad |
| Estado | Enum | Estado actual del ticket |
| FechaCreacion | DateTime | Fecha de creación en UTC |

---

## Endpoints de la API

Ruta base: /api/tickets

| Método HTTP | Endpoint | Descripción |
| :--- | :--- | :--- |
| GET | /api/tickets | Obtener todos los tickets |
| GET | /api/tickets/{id} | Obtener un ticket por su identificador |
| POST | /api/tickets | Crear un nuevo ticket |
| PUT | /api/tickets/{id} | Actualizar un ticket existente |
| DELETE | /api/tickets/{id} | Eliminar un ticket |

### Ejemplo: Crear un ticket

POST /api/tickets

Cuerpo de la solicitud:

```json
{
  "cliente": "Juan Pérez",
  "asunto": "Problema de inicio de sesión",
  "descripcion": "No puedo acceder a mi cuenta",
  "prioridad": "Alta",
  "estado": "Abierto"
}
```

Respuesta exitosa: 201 Created.

El identificador y la fecha de creación son generados automáticamente por la aplicación.

### Códigos de respuesta HTTP

| Código | Descripción |
| :--- | :--- |
| 200 OK | Solicitud procesada correctamente |
| 201 Created | Recurso creado correctamente |
| 204 No Content | Recurso eliminado correctamente |
| 400 Bad Request | Datos de solicitud inválidos |
| 404 Not Found | El ticket solicitado no existe |

---

## Instalación y ejecución local

### Requisitos previos

- SDK de .NET 10.
- Microsoft SQL Server o acceso a una instancia de Azure SQL.
- Git.

### 1. Clonar el repositorio

```bash
git clone https://github.com/AbrahamDev950/WebTicketsAPI.git
cd WebTicketsAPI
```

### 2. Configurar la conexión a la base de datos

La API utiliza la cadena de conexión DefaultConnection.

Para configurar una conexión local mediante .NET User Secrets:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "TU_CADENA_DE_CONEXION" --project AtiendiTicketsAPI/AtiendiTicketsAPI.csproj
```

Sustituye el valor de ejemplo por tu propia cadena de conexión de SQL Server.

---



### 3. Ejecutar la API

```bash
dotnet run --project AtiendiTicketsAPI/AtiendiTicketsAPI.csproj
```

Al iniciar, la aplicación aplica las migraciones pendientes de Entity Framework Core.

### 4. Acceder a Swagger

Una vez iniciada la aplicación, abre en tu navegador:

```text
http://localhost:<puerto>/swagger
```

Utiliza la dirección y el puerto que indique la aplicación al ejecutarse.

---

## Ejecución con Docker

El repositorio incluye un Dockerfile para construir y ejecutar la API dentro de un contenedor.

Construir la imagen:

```bash
docker build -t atiendi-tickets-api ./AtiendiTicketsAPI
```

Ejecutar el contenedor:

```bash
docker run -d \
  --name atiendi-tickets-api \
  -p 8080:8080 \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -e ASPNETCORE_URLS=http://+:8080 \
  -e ConnectionStrings__DefaultConnection="TU_CADENA_DE_CONEXION" \
  atiendi-tickets-api
```

La instancia de SQL Server debe ser accesible desde el contenedor.

Swagger estará disponible en:

```text
http://localhost:8080/swagger
```

---

## Pruebas automatizadas

El proyecto incluye pruebas automatizadas para el controlador TicketController, utilizando:

- MSTest.
- Entity Framework Core InMemory.

Cada prueba utiliza una base de datos en memoria independiente, evitando dependencias de las bases de datos de desarrollo o producción.

Para ejecutar las pruebas:

```bash
dotnet test AtiendiTicketsAPI.sln
```

Estado actual: 9 pruebas exitosas.

Las pruebas actuales verifican la consulta de tickets, creación de registros, validación de datos y validación del estado inicial.

---

## Despliegue

La API fue desplegada utilizando Azure App Service, con Azure SQL como servicio de base de datos.

La aplicación utiliza configuración mediante variables de entorno para establecer la conexión con la base de datos.

---

## Autor

Abraham

Estudiante de Ingeniería en Desarrollo de Software | Desarrollador Backend .NET

- GitHub: AbrahamDev950

Proyecto desarrollado como parte de mi portafolio de desarrollo de software, enfocado en la construcción de API REST, integración con bases de datos, pruebas automatizadas y despliegue en la nube.