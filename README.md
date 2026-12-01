# 💰 Billetera Cripto — Sistema de Gestión de Criptomonedas

Aplicación web desarrollada como **proyecto final de Programación III de la Tecnicatura Universitaria en Programación (UTN)**.

El sistema permite gestionar clientes, registrar operaciones de compra y venta de criptomonedas, administrar saldos en pesos argentinos y consultar la cartera y el patrimonio de cada cliente, utilizando cotizaciones obtenidas desde una API externa.

---

## 📋 Descripción del proyecto

Billetera Cripto es una aplicación web que permite administrar las operaciones de una billetera de criptomonedas de distintos clientes.

El proyecto cuenta con un backend desarrollado en **ASP.NET Core Web API**, un frontend desarrollado con **Vue 3** y una base de datos **SQL Server**, utilizando Entity Framework Core para el acceso y la persistencia de los datos.

La aplicación integra la API de **CriptoYa** para obtener cotizaciones de criptomonedas en pesos argentinos (ARS), permitiendo calcular el importe de las operaciones y la valoración actual de las tenencias.

---

## ✨ Funcionalidades

### 👥 Gestión de clientes

- Registrar clientes con nombre y email.
- Validación de los datos ingresados.
- Consultar el listado de clientes.
- Consultar un cliente por ID.
- Editar los datos de un cliente.
- Eliminar clientes.
- Consultar el saldo disponible en pesos argentinos.
- Cargar saldo a un cliente.

### 💱 Gestión de transacciones

- Registrar operaciones de compra y venta.
- Seleccionar el cliente asociado a la operación.
- Seleccionar la criptomoneda.
- Ingresar la cantidad.
- Registrar fecha y hora de la operación.
- Calcular el importe de la transacción según la cotización.
- Consultar el historial de transacciones.
- Filtrar las transacciones por cliente.
- Consultar el detalle de una operación.
- Editar y eliminar transacciones.
- Validaciones de saldo disponible y cantidad de criptomonedas.

### 🪙 Criptomonedas

El sistema permite operar con las siguientes criptomonedas:

- Bitcoin (BTC)
- Ethereum (ETH)
- Tether (USDT)

### 📊 Gestión de cartera

- Consultar las tenencias de criptomonedas de cada cliente.
- Calcular las cantidades netas a partir de compras y ventas.
- Obtener la valoración actual de cada criptomoneda en ARS.
- Consultar el valor total de la cartera.
- Visualizar el saldo disponible.
- Calcular el patrimonio total del cliente.
- Visualizar la distribución de las criptomonedas mediante un gráfico.

### 🎨 Interfaz de usuario

- Navegación entre las diferentes vistas.
- Formularios de creación y edición.
- Listados y tablas de datos.
- Modales de confirmación.
- Mensajes de éxito y error.
- Diseño adaptable a diferentes tamaños de pantalla.

---

## 🛠 Tecnologías utilizadas

### Backend

| Tecnología | Uso |
|---|---|
| C# | Lenguaje de programación |
| .NET 8 | Plataforma de desarrollo |
| ASP.NET Core Web API | Desarrollo de la API REST |
| Entity Framework Core | ORM y acceso a datos |
| DTOs | Transferencia de datos |
| Inyección de dependencias | Organización y desacoplamiento de servicios |

### Frontend

| Tecnología | Uso |
|---|---|
| Vue 3 | Framework de interfaz de usuario |
| JavaScript | Lógica del frontend |
| HTML5 | Estructura |
| CSS3 | Estilos y diseño |
| Vite | Herramienta de desarrollo y compilación |
| Pinia | Gestión de estado |
| Vue Router | Navegación |
| Axios | Comunicación HTTP |
| Chart.js / Vue-Chartjs | Gráficos de cartera |

### Base de datos

- Microsoft SQL Server
- Entity Framework Core
- Migraciones

### APIs externas

- [CriptoYa API](https://criptoya.com/api)

### Herramientas de desarrollo

- Visual Studio
- Visual Studio Code
- SQL Server Management Studio (SSMS)
- Swagger / OpenAPI
- Postman
- Git
- GitHub

---

## 🏗 Arquitectura del proyecto

El proyecto se encuentra dividido en dos aplicaciones independientes: backend y frontend.

```text
BilleteraCripto/
│
├── backend/
│   ├── BilleteraCriptoProg3/
│   │   ├── Controllers/
│   │   ├── DTOs/
│   │   ├── Data/
│   │   ├── Entities/
│   │   ├── Mappings/
│   │   ├── Models/
│   │   ├── Services/
│   │   └── Program.cs
│   │
│   └── BilleteraCriptoProg3.Tests/
│
└── frontend/
    ├── src/
    │   ├── components/
    │   ├── views/
    │   ├── stores/
    │   ├── services/
    │   ├── router/
    │   └── assets/
    │
    └── package.json
```

### Backend

El backend está organizado por responsabilidades:

- **Controllers:** reciben las solicitudes HTTP, invocan los servicios y devuelven respuestas.
- **Services:** contienen la lógica de negocio y el procesamiento de las operaciones.
- **Interfaces:** definen los contratos de los servicios.
- **Entities:** representan las entidades persistidas en la base de datos.
- **DTOs:** permiten transferir datos entre las distintas capas y controlar la información que recibe o devuelve la API.
- **Data:** contiene el contexto de Entity Framework Core y la configuración de acceso a la base de datos.
- **Mappings:** centralizan la conversión entre entidades y DTOs.
- **Models:** contienen modelos utilizados para representar respuestas de servicios externos, como las cotizaciones de CriptoYa.
- **Tests:** contiene las pruebas automatizadas del backend.

### Frontend

El frontend está organizado utilizando componentes y vistas de Vue 3:

- **Components:** elementos reutilizables de la interfaz.
- **Views:** pantallas principales de la aplicación.
- **Stores:** manejo del estado mediante Pinia.
- **Services:** comunicación con el backend mediante Axios.
- **Router:** configuración de rutas y navegación.
- **Assets:** recursos utilizados por la interfaz.

---

## 🔄 Funcionamiento de la aplicación

La comunicación entre el frontend y el backend se realiza mediante solicitudes HTTP a la API REST.

```text
┌──────────────────────────┐
│       FRONTEND          │
│        Vue 3            │
│                        │
│ Views · Components     │
│ Pinia · Axios          │
└────────────┬─────────────┘
             │
             │ HTTP / JSON
             ▼
┌──────────────────────────┐
│        BACKEND          │
│  ASP.NET Core Web API   │
│                        │
│ Controllers             │
│ Services                │
│ DTOs · Mappings         │
└───────┬─────────┬────────┘
        │         │
        ▼         ▼
┌────────────┐  ┌────────────────┐
│ SQL Server │  │   CriptoYa    │
│            │  │   API externa  │
│ EF Core    │  │  Cotizaciones │
└────────────┘  └────────────────┘
```

El frontend envía las solicitudes al backend, que procesa la lógica de negocio, interactúa con la base de datos cuando es necesario y consulta la API externa para obtener cotizaciones.

Las respuestas son devueltas al frontend para actualizar la interfaz.

---

## 💵 Lógica de negocio

### Compras

Al registrar una compra, el sistema obtiene la cotización de la criptomoneda, calcula el importe en pesos argentinos y verifica que el cliente tenga saldo suficiente.

Si la operación es válida:

- Se descuenta el importe correspondiente del saldo disponible.
- Se registra la transacción.
- Se actualizan las tenencias del cliente a partir de sus operaciones.

### Ventas

Al registrar una venta, el sistema verifica que el cliente posea la cantidad de criptomonedas necesaria.

Si la operación es válida:

- Se calcula el importe de la venta según la cotización.
- Se acredita el dinero correspondiente al saldo del cliente.
- Se registra la transacción.

### Cartera

La cantidad de cada criptomoneda se calcula a partir de las compras y ventas realizadas por el cliente.

**Cantidad neta:**

Cantidad comprada − Cantidad vendida

**Valor actual de cada criptomoneda:**

Cantidad neta × Cotización actual

**Valor total de cartera:**

Suma de los valores actuales de las criptomonedas.

**Patrimonio total:**

Saldo disponible en ARS + Valor total de cartera.

---

## 🌐 API REST — Endpoints

La API permite gestionar clientes y transacciones mediante métodos HTTP.

### Clientes — `/api/Cliente`

| Método | Endpoint | Descripción |
|---|---|---|
| GET | `/api/Cliente` | Obtener todos los clientes |
| GET | `/api/Cliente/{id}` | Obtener un cliente por ID |
| POST | `/api/Cliente` | Crear un cliente |
| PUT | `/api/Cliente/{id}` | Actualizar un cliente |
| DELETE | `/api/Cliente/{id}` | Eliminar un cliente |
| POST | `/api/Cliente/{id}/saldo` | Cargar saldo al cliente |
| GET | `/api/Cliente/{id}/cartera` | Consultar cartera y patrimonio |

### Transacciones — `/api/Transaccion`

| Método | Endpoint | Descripción |
|---|---|---|
| GET | `/api/Transaccion` | Obtener transacciones |
| GET | `/api/Transaccion/{id}` | Obtener una transacción por ID |
| POST | `/api/Transaccion` | Crear una compra o venta |
| PUT | `/api/Transaccion/{id}` | Actualizar una transacción |
| DELETE | `/api/Transaccion/{id}` | Eliminar una transacción |

Los endpoints pueden ser consultados y probados mediante Swagger.

---

## 🪙 Integración con CriptoYa

El sistema utiliza la API de CriptoYa para obtener cotizaciones de criptomonedas en pesos argentinos.

Se realizan solicitudes HTTP al servicio externo utilizando `HttpClient` y operaciones asíncronas.

Formato de consulta utilizado:

```text
https://criptoya.com/api/{cripto}/ars/1
```

Ejemplos:

```text
https://criptoya.com/api/btc/ars/1
https://criptoya.com/api/eth/ars/1
https://criptoya.com/api/usdt/ars/1
```

La respuesta contiene información de cotizaciones de diferentes exchanges, que es procesada por el backend para obtener los valores utilizados en las operaciones y la cartera.

---

## 🧪 Pruebas

El backend cuenta con un proyecto de pruebas desarrollado con **xUnit**.

Se realizaron pruebas para verificar distintos comportamientos y validaciones del sistema.

Resultado de la última ejecución:

| Resultado | Cantidad |
|---|---:|
| Tests correctos | 20 |
| Tests fallidos | 0 |
| Tests omitidos | 0 |

Para ejecutar las pruebas:

```bash
dotnet test BilleteraCriptoProg3.sln
```

---

## 📖 Documentación de la API

El backend incorpora Swagger, que permite visualizar la documentación de los endpoints y realizar solicitudes de prueba.

Una vez ejecutado el backend, se puede acceder desde:

```text
http://localhost:5225/swagger/index.html
```

---

## ▶️ Instalación y ejecución

### Requisitos previos

Antes de ejecutar el proyecto, es necesario contar con:

- .NET 8 SDK
- Node.js y npm
- SQL Server
- Git

### 1. Clonar el repositorio

```bash
git clone https://github.com/GastonRossoEsp/BilleteraCripto.git
```

### 2. Configurar la base de datos

Configurar la cadena de conexión a SQL Server en el archivo `appsettings.json` del backend, utilizando la instancia de SQL Server correspondiente.

Luego, desde la carpeta del backend, ejecutar las migraciones:

```bash
dotnet ef database update
```

### 3. Ejecutar el backend

Desde la carpeta del proyecto backend:

```bash
dotnet restore
dotnet run
```

La API se ejecutará en la dirección configurada. En el entorno de desarrollo utilizado, la dirección es:

```text
http://localhost:5225
```

Swagger estará disponible en:

```text
http://localhost:5225/swagger/index.html
```

### 4. Ejecutar el frontend

Desde la carpeta frontend:

```bash
npm install
```

Luego iniciar el servidor de desarrollo:

```bash
npm run dev
```

Vite mostrará la dirección local donde se encuentra disponible la aplicación, normalmente:

```text
http://localhost:5173
```

---

## 📷 Capturas de pantalla

<!-- Agregar imágenes del sistema en esta sección -->

*Página de inicio*

*Gestión de clientes*

*Gestión de transacciones*

*Estado de cartera*

---

## 🧠 Aprendizajes

Durante el desarrollo del proyecto trabajé con:

- Desarrollo de APIs REST utilizando ASP.NET Core.
- Programación orientada a objetos con C#.
- Arquitectura por capas y separación de responsabilidades.
- Inyección de dependencias.
- Interfaces y servicios.
- DTOs y mapeo de datos.
- Entity Framework Core y migraciones.
- Diseño y gestión de bases de datos relacionales con SQL Server.
- Desarrollo de interfaces con Vue 3.
- Componentes reutilizables y comunicación entre componentes.
- Gestión de estado con Pinia.
- Navegación con Vue Router.
- Comunicación entre frontend y backend utilizando Axios.
- Consumo de APIs externas.
- Validaciones y manejo de errores.
- Pruebas automatizadas con xUnit.
- Documentación y pruebas de endpoints con Swagger.
- Control de versiones con Git y GitHub.

---

## 📌 Estado del proyecto

**Finalizado — Proyecto académico de Programación III.**

El sistema cuenta con las funcionalidades principales de gestión de clientes, transacciones de criptomonedas, saldos, cotizaciones externas y consulta de cartera, junto con una interfaz web integrada con el backend y persistencia en SQL Server.

---

## 👨‍💻 Autor

**Gastón Rafael Rosso Tonini**

📧 Email: [gastonrossotonini@gmail.com](mailto:gastonrossotonini@gmail.com)

💼 LinkedIn: [Gastón Rosso](www.linkedin.com/in/gaston-rosso-tonini/)

💻 GitHub: [GastonRossoEsp](https://github.com/GastonRossoEsp)

---

Proyecto desarrollado con fines académicos para la **Tecnicatura Universitaria en Programación — UTN**.
