# Sistema de Gestión de Declaraciones y Gestiones de Tráfico

## 📌 Introducción

Este proyecto corresponde a una **aplicación web desarrollada en ASP.NET Web Forms** cuyo objetivo es **gestionar declaraciones y gestiones operativas del área de tráfico**, permitiendo un control claro entre usuarios operativos y usuarios administradores.

El sistema está diseñado para reflejar un **flujo real de trabajo**, donde:

- El **usuario de tráfico** registra declaraciones y gestiones asociadas.
- Las declaraciones se crean automáticamente en **estado Pendiente**.
- Un **usuario administrador** revisa las declaraciones y decide cuándo pasarlas a **estado Finalizado**, protegiendo así el historial de información.

La solución se divide en **dos proyectos dentro de la misma solución**, separando responsabilidades y mejorando la seguridad y organización del sistema.

---

## 🧩 Funcionalidades principales

### 👤 Usuario de Tráfico
- Crear declaraciones desde cero.
- Registrar gestiones asociadas a una declaración.
- Visualizar listados de declaraciones y gestiones.
- Editar información operativa (sin modificar el estado).
- No puede finalizar ni eliminar declaraciones finalizadas.

### 👨‍💼 Usuario Administrador
- Visualizar declaraciones pendientes.
- Cambiar el estado de una declaración a **Finalizado**.
- Consultar historial de declaraciones finalizadas.
- Visualizar las gestiones asociadas a cada declaración.

---

## 🏗️ Arquitectura del sistema

- Aplicación web basada en **ASP.NET Web Forms**
- Separación por proyectos:
  - **Proyecto Usuario (Tráfico)**
  - **Proyecto Administrador**
- Base de datos centralizada en **SQL Server**
- Acceso a datos mediante **ADO.NET**
- Arquitectura en capas simples:
  - Presentación (Web Forms)
  - Lógica de negocio básica (CodeBehind)
  - Persistencia de datos (SQL Server)

---

## 🗄️ Base de Datos

El sistema utiliza una base de datos relacional con las siguientes entidades principales:

- **Declaracion**
- **Gestion**

Relación:
- Una **Declaración** puede tener **muchas Gestiones**.
- Eliminación en cascada configurada para mantener integridad referencial.
- Campo `estado` controlado exclusivamente por el administrador.

---

## 🛠️ Herramientas y Tecnologías Utilizadas

- **Lenguaje:** C#
- **Framework:** ASP.NET Web Forms (.NET Framework)
- **Base de Datos:** Microsoft SQL Server
- **Acceso a datos:** ADO.NET (SqlConnection, SqlCommand)
- **Frontend:** HTML, CSS, Bootstrap
- **IDE:** Visual Studio
- **Control de versiones:** Git / GitHub

---

## 🔐 Consideraciones de Seguridad y Control

- El estado de las declaraciones no es editable por el usuario de tráfico.
- No se permite borrar declaraciones finalizadas.
- Separación de roles mediante proyectos distintos.
- Protección del historial de información.

---

## 🚀 Estado del Proyecto

✔ Funcional  
✔ Flujo completo de usuario y administrador  
✔ Preparado para demostración académica  
✔ Escalable para futuras mejoras (roles, autenticación, reportes)

---

## 📚 Contexto Académico

Este proyecto fue desarrollado como parte de un proyecto académico, aplicando conceptos de:
- Arquitectura de aplicaciones web
- Diseño de base de datos

---

