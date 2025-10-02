# Voultech Orders API

API REST desarrollada en **.NET 7** para la gestión de **Órdenes de Compra** y **Productos**, como parte de un desafío técnico.  
Permite crear, consultar, actualizar y eliminar órdenes de compra, así como manejar productos asociados.

---

## Tecnologías utilizadas

- .NET 7 / C#
- Entity Framework Core + SQL Server LocalDB
- Swagger (documentación interactiva)
- xUnit (pruebas unitarias básicas)
- Inyección de dependencias (DI)
- Middleware personalizado para manejo global de excepciones

---

## Instalación y ejecución

1. **Clonar el repositorio**

```bash
git clone https://github.com/tu-usuario/voultech-orders-api.git
cd voultech-orders-api
```

2. **Configurar la base de datos**

El proyecto usa SQL Server LocalDB.
En `appsettings.json`, se ajusta la cadena de conexión si es necesario:

```json
"ConnectionStrings": {
    "Default": "Server=(localdb)\\MSSQLLocalDB;Database=VoultechOrdersDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
```

3. **Aplicar migraciones**

```bash
cd Voultech.OrdersApi
dotnet ef database update
```

4. **Ejecutar la API**

```bash
dotnet run
```

La API quedará disponible en:

- **Swagger UI:** [http://localhost:5106/swagger](http://localhost:5106/swagger)  
- **Página de inicio:** [http://localhost:5106/](http://localhost:5106/)

---

## Endpoints principales

### Productos
- `POST /productos` → Crear un producto  
- `GET /productos` → Listar productos  

### Órdenes
- `POST /ordenes` → Crear una orden con productos  
- `GET /ordenes` → Listar todas las órdenes (paginación incluida)  
- `GET /ordenes/{id}` → Obtener orden por ID  
- `PUT /ordenes/{id}` → Actualizar una orden  
- `DELETE /ordenes/{id}` → Eliminar una orden  

---

## Extras implementados

- **Swagger** para documentación interactiva  
- **Paginación** en el listado de órdenes  
- **Middleware de excepciones** (respuestas uniformes para errores) 
- **Validaciones** con DataAnnotations  
- **Inyección de dependencias** en servicios  
- **Pruebas unitarias básicas** con xUnit  
- **Algoritmo de descuentos dinámicos**:  
  - 10% si el total supera **$500**  
  - 5% adicional si la orden tiene más de **5 productos distintos**  

---
## Capturas

### Swagger

![Swagger](./Capturas/swagger.png)

### Validación de producto (BadRequest)

![BadRequest1](./Capturas/badrequest1.png)
![BadRequest2](./Capturas/badrequest2.png)

### Middleware manejando error

![Middleware1](./Capturas/middleware1.png)
![Middleware2](./Capturas/middleware2.png)

### Prueba unitaria con xUnit

![Tests](./Capturas/test.png)

---