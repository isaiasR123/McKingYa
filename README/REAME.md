
## 📄 README.md

```markdown
# 🍔 McKingYa - API de Gestión de Pedidos de Comida Rápida

API REST desarrollada en **.NET 10.0** con **C#**, **MySQL** y **Dapper**, que permite gestionar cadenas de comida rápida, productos, combos, clientes y pedidos. Incluye **Swagger** para documentación y prueba de endpoints.

---

## 📋 Estructura del Proyecto

```
McKingYa/
├── McKingYa.Api/              # API Web - Endpoints y configuración
├── McKingYa.Persistencia/     # Capa de acceso a datos
│   ├── Conexion/              # Gestión de conexión a MySQL
│   ├── Interfaces/            # Contratos de repositorios
│   ├── Modelos/               # Entidades del dominio
│   └── Repositorios/          # Lógica de acceso a datos con Dapper
├── McKingYa.Servicios/        # Capa de servicios (reservada)
└── scripts/                   # Scripts de base de datos
    ├── 01_ddl.sql             # Estructura de tablas
    ├── 02_procedimientos.sql  # Procedimientos almacenados
    └── 03_datos_pruebas.sql   # Datos de prueba
```

---

## 🗄️ Base de Datos

### Tecnología
- **MySQL**

### Ejecutar los scripts
Desde la terminal, ubicados en la carpeta `scripts/`:

```bash
# 1. Crear estructura de la base de datos
mysql -u tu_usuario -p < 01_ddl.sql

# 2. Crear procedimientos almacenados
mysql -u tu_usuario -p < 02_procedimientos.sql

# 3. Cargar datos de prueba
mysql -u tu_usuario -p < 03_datos_pruebas.sql
```

### Diagrama de tablas principales
- `CADENAS` → Cadenas de comida rápida
- `CATEGORIAS` → Categorías de productos por cadena
- `PRODUCTOS` → Productos individuales
- `COMBOS` → Combos con múltiples productos
- `COMBO_PRODUCTOS` → Relación combo-productos
- `CLIENTES` → Datos de clientes
- `PEDIDOS` → Cabecera de pedidos
- `PEDIDO_LINEAS` → Líneas detalladas de cada pedido

---

## ⚙️ Configuración

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=mckingya_db;Uid=tu_usuario;Pwd=tu_contraseña;"
  }
}
```

> ⚠️ Reemplazá `tu_usuario` y `tu_contraseña` por tus credenciales de MySQL.

---

## 🚀 Ejecutar el Proyecto

### Requisitos previos
- .NET 10.0 SDK
- Servidor MySQL
- Git

### Pasos
```bash
# Restaurar dependencias
dotnet restore

# Compilar el proyecto
dotnet build

# Ejecutar la API
cd McKingYa.Api
dotnet run
```

### Acceder a Swagger
Una vez en ejecución, abrí en tu navegador:
```
http://localhost:5209/swagger
```

---

## 📡 Endpoints Disponibles

### Cadenas
| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/cadenas` | Obtener todas las cadenas |
| GET | `/cadenas/activas` | Obtener solo cadenas activas |
| GET | `/cadenas/{id}` | Obtener una cadena por ID |
| POST | `/cadenas` | Crear una nueva cadena |
| PUT | `/cadenas/{id}` | Modificar una cadena existente |

### Catálogo
| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/cadenas/{idCadena}/catalogo` | Ver catálogo de una cadena |
| GET | `/cadenas/{idCadena}/catalogo/buscar?texto=` | Buscar productos/combos en el catálogo |

### Categorías, Productos y Combos
| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/cadenas/{idCadena}/categorias` | Crear categoría |
| POST | `/cadenas/{idCadena}/productos` | Crear producto |
| PUT | `/productos/{id}` | Modificar producto |
| POST | `/cadenas/{idCadena}/combos` | Crear combo |
| PUT | `/combos/{id}` | Modificar combo |

### Clientes y Pedidos
| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/clientes/{id}` | Obtener datos de un cliente |
| GET | `/pedidos?clienteId=` | Listar pedidos de un cliente |
| POST | `/pedidos` | Registrar un nuevo pedido |

---

## 🛠️ Tecnologías Utilizadas

- **.NET 10.0** — Framework de desarrollo
- **ASP.NET Core Web API** — Servicio REST
- **MySQL** — Motor de base de datos
- **Dapper** — ORM para acceso a datos
- **Swagger / Swashbuckle** — Documentación y prueba de API
- **C#** — Lenguaje de programación

---

## 📌 Notas
- Los pedidos se registran con transacciones para garantizar la integridad de los datos
- Los precios de los ítems se guardan al momento del pedido (histórico)
- Solo se muestran productos y combos disponibles por defecto en el catálogo





