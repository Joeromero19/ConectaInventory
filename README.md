
# ConectaInventory

Sistema de gestión de inventario y activos tecnológicos para
la Fundación Comunitaria de Apoyo Tecnológico ConectaRed.

Universidad Distrital Francisco José de Caldas.
Análisis de Sistemas – Grupo 301.

## Tecnologías utilizadas

- ASP.NET Core MVC (.NET 10).
- Entity Framework Core 10.
- SQL Server LocalDB.
- Razor.
- Bootstrap.
- C#.
- Visual Studio.
- Git y GitHub.

## Estado del desarrollo

Actualización: 02 de diciembre de 2026.

| Sprint | Módulo | Estado |
|---|---|---|
| Sprint 01 | Gestión de Inventario y Activos | Implementado |
| Sprint 02 | Control de Préstamos y Solicitudes | Implementado |
| Sprint 03 | Mantenimiento y Soporte Técnico | Implementado |
| Sprint 04 | Gestión de Usuarios y Permisos | Implementado y probado funcionalmente |
| Sprint 05 | Dashboard y Reportes | Pendiente de desarrollo |

La integración definitiva en master y las pruebas de regresión
completas se encuentran pendientes.

## Sprint 04 – Gestión de Usuarios y Permisos

Rama: feature/sprint04-usuarios.

Commit de implementación: 4c60f16a.

### Funcionalidades

- Registro de usuarios.
- Administración de roles.
- Actualización de perfiles personales.
- Cambio de contraseña.
- Control de acceso según el rol.
- Suspensión y reactivación de cuentas.
- Invalidación de sesiones mediante versionado.
- Registro y consulta de eventos de auditoría.

### Roles del sistema

| Rol | Responsabilidad general |
|---|---|
| Administrador | Administración y supervisión del sistema |
| Bodeguero | Operaciones de inventario, entregas y devoluciones |
| SoporteTecnico | Diagnóstico, mantenimiento y soporte |
| Beneficiario | Solicitudes y consulta de sus préstamos |

### Arquitectura

Se conserva la arquitectura MVC utilizada en los sprints
anteriores.

Componentes principales del Sprint 04:

- Controllers/UsuariosController.cs
- Controllers/AccountController.cs
- Models/Usuario.cs
- Models/EventoAuditoria.cs
- Data/ConectaInventoryContext.cs
- Views/Usuarios/
- Program.cs

La autenticación y autorización se integran con el control
de roles y el estado de las cuentas.

### Base de datos

Base de datos local configurada:

ConectaInventoryDB_Final

Cadena de conexión:

Server=(localdb)\mssqllocaldb;Database=ConectaInventoryDB_Final;Trusted_Connection=True;MultipleActiveResultSets=true

Migración generada:

20261202190059_Sprint04UsuariosPermisos

La migración incorpora cambios de usuarios y auditoría,
además de componentes recuperados del módulo de mantenimiento.

Antes de aplicar las migraciones sobre una base existente,
se debe revisar el historial y verificar su compatibilidad
con la migración independiente del Sprint 03.

### Instalación local

1. Abrir la solución en Visual Studio.
2. Restaurar las dependencias NuGet.
3. Revisar appsettings.json y appsettings.Development.json.
4. Compilar la solución.
5. Abrir la Consola del Administrador de paquetes NuGet.
6. Consultar las migraciones disponibles:

```powershell
Get-Migration -Context ConectaInventoryContext
```

7. Verificar la base de datos de destino y el historial
   antes de ejecutar Update-Database.
8. Ejecutar la aplicación en Development mediante F5.

No aplicar migraciones sobre bases existentes sin verificar
su compatibilidad y realizar una copia de respaldo.

### Pruebas funcionales

Se ejecutaron ocho escenarios principales con resultados
satisfactorios.

Consultar:

[Resultados de pruebas Sprint 04](Documentacion/Pruebas-Sprint04.md)

### Seguridad

- Control de acceso mediante roles.
- Verificación del estado de las cuentas.
- Invalidación de sesiones cuando corresponde.
- Registro de eventos de auditoría.
- Protección de credenciales mediante hash.

No publicar contraseñas reales, bases de datos, información
personal ni documentos institucionales confidenciales.

### Limitaciones y pendientes

- Verificar la compatibilidad entre las migraciones de los
  sprints 03 y 04 antes de integrar las ramas.
- Ejecutar las pruebas complementarias de seguridad.
- Ejecutar las pruebas de regresión de los módulos anteriores.
- Completar el Sprint 05.
- Verificar la integración definitiva en master.

---

## Documentación histórica

A continuación se conserva la documentación técnica original
del Sprint 02, incluyendo sus instrucciones de instalación,
decisiones de implementación y limitaciones.

---

