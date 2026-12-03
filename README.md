# ConectaInventory

Sistema de gestión de inventario y activos tecnológicos para la Fundación Comunitaria de Apoyo Tecnológico ConectaRed.

**Universidad Distrital Francisco José de Caldas**  
Análisis de Sistemas – Grupo 301.

## Objetivo del proyecto

Centralizar la administración de activos tecnológicos, controlar los préstamos, gestionar el mantenimiento de equipos, administrar usuarios y facilitar la toma de decisiones mediante indicadores y reportes.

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

Última actualización: 02 de diciembre de 2026.

| Sprint | Módulo | Estado |
|---|---|---|
| Sprint 01 | Gestión de Inventario y Activos | Implementado |
| Sprint 02 | Control de Préstamos y Solicitudes | Implementado |
| Sprint 03 | Mantenimiento y Soporte Técnico | Implementado |
| Sprint 04 | Gestión de Usuarios y Permisos | Implementado con pruebas funcionales |
| Sprint 05 | Dashboard y Reportes | Implementado con pruebas funcionales |

La integración definitiva en master y las pruebas completas de regresión se encuentran pendientes de verificación.

## Funcionalidades del sistema

### Módulo 01 – Gestión de Inventario y Activos

- Recepción de donaciones por lotes.
- Registro individual de equipos mediante el proceso de alta.
- Generación e identificación mediante códigos QR.
- Consulta de inventario y disponibilidad.
- Reubicación de equipos.
- Gestión de solicitudes y procesos de baja.

### Módulo 02 – Control de Préstamos y Solicitudes

- Registro de solicitudes por categoría y cantidad.
- Evaluación administrativa de solicitudes.
- Aprobación, rechazo y propuesta de ajustes.
- Reserva de equipos por categoría.
- Registro de entregas completas.
- Gestión de actas de entrega.
- Registro de devoluciones e inspección de equipos.
- Remisión de equipos dañados a mantenimiento.
- Consulta del historial de préstamos.

### Módulo 03 – Mantenimiento y Soporte Técnico

- Registro de reportes de falla.
- Consulta de remisiones provenientes de devoluciones.
- Asignación y reasignación de técnicos.
- Actualización del estado de mantenimiento.
- Registro de repuestos y costos.
- Consulta del historial de intervenciones.
- Administración de perfiles técnicos.
- Consulta de alertas preventivas.

La declaración de un equipo como irreparable no implica su baja definitiva automática.

### Módulo 04 – Gestión de Usuarios y Permisos

- Registro de usuarios.
- Administración de roles.
- Actualización de perfiles personales.
- Cambio de contraseña.
- Control de acceso según el rol.
- Suspensión y reactivación de cuentas.
- Invalidación de sesiones mediante versionado.
- Registro y consulta de eventos de auditoría.

### Módulo 05 – Dashboard y Reportes

- Visualización de indicadores de inventario.
- Consulta de entregas realizadas durante el periodo seleccionado.
- Visualización de préstamos activos, vencidos y devueltos.
- Gráficas de disponibilidad por estado.
- Consulta de rotación de equipos por categoría.
- Identificación de préstamos próximos a vencer.
- Exportación de reportes en PDF y Excel.
- Configuración de parámetros generales.
- Personalización de accesos directos por usuario.

El acceso al dashboard está restringido al administrador.

## Roles del sistema

| Rol | Responsabilidad general |
|---|---|
| Administrador | Administración, supervisión, evaluación de solicitudes y consulta de reportes |
| Bodeguero | Recepción de donaciones, operaciones de inventario, entregas y devoluciones |
| SoporteTecnico | Diagnóstico, mantenimiento y soporte técnico |
| Beneficiario | Registro de solicitudes y consulta de sus préstamos |

## Arquitectura del sistema

El proyecto utiliza el patrón Modelo-Vista-Controlador (MVC), separando la lógica de negocio, la presentación y el acceso a los datos.

Directorios principales:

- Controllers/: controladores de la aplicación.
- Models/: entidades y modelos del sistema.
- Views/: interfaces desarrolladas con Razor.
- Data/: contexto y configuración de la base de datos.
- Services/: servicios y lógica de negocio.
- Migrations/: migraciones de Entity Framework Core.
- wwwroot/: recursos estáticos.
- Documentacion/: documentación técnica y pruebas funcionales.

## Base de datos

Motor: SQL Server LocalDB.

Base de datos configurada para las pruebas de integración:

`ConectaInventoryDB_Final`

Cadena de conexión:

`Server=(localdb)\mssqllocaldb;Database=ConectaInventoryDB_Final;Trusted_Connection=True;MultipleActiveResultSets=true`

### Migraciones aplicadas en el entorno de pruebas

| Identificador | Migración |
|---|---|
| 20261126035106 | Sprint01Inicial | Aplicada
| 20261126042706 | Sprint02Prestamos | Aplicada
| 20261126050506 | Sprint03Mantenimiento | Pendiente de conciliacion
| 20261202190059 | Sprint04UsuariosPermisos | Aplicada, incluye componentes del Sprint 03
| 20261202225324 | Sprint05DashboardReportes | Aplicada

La migración independiente Sprint03Mantenimiento pertenece a la rama feature/sprint03-mantenimiento. 
En el entorno local integrado, los componentes del Sprint 03 se incorporaron mediante la migración Sprint04UsuariosPermisos.

El módulo de Mantenimiento y Soporte Técnico se encuentra implementado y cuenta con pruebas funcionales de integración. 
Sin embargo, queda pendiente conciliar el historial de migraciones antes de realizar la integración definitiva en master.

## Instalación y ejecución local

### Requisitos

- Visual Studio compatible con .NET 10.
- SDK de .NET 10.
- SQL Server LocalDB.
- Herramientas de Entity Framework Core.
- Git.

### Procedimiento

1. Clonar o descargar el repositorio.
2. Abrir la solución en Visual Studio.
3. Restaurar las dependencias NuGet.
4. Revisar appsettings.json y appsettings.Development.json.
5. Compilar la solución.
6. Abrir la Consola del Administrador de paquetes NuGet.
7. Consultar las migraciones disponibles:

    Get-Migration -Context ConectaInventoryContext

8. Verificar la base de datos de destino y la compatibilidad de las migraciones.
9. Una vez verificada la compatibilidad, aplicar las migraciones:

    Update-Database -Context ConectaInventoryContext

10. Ejecutar la aplicación en el entorno Development mediante F5.

No aplicar migraciones sobre bases existentes sin revisar su historial y realizar una copia de respaldo.

## Decisiones de implementación del Sprint 05

- Dashboard de acceso exclusivo para administradores.
- Periodo de consulta predeterminado de 30 días.
- Anticipación predeterminada de alertas de 7 días.
- Periodo configurable entre 1 y 365 días.
- Anticipación configurable entre 1 y 90 días.
- Parámetros generales de alcance global.
- Accesos directos personalizados por usuario.
- Rotación calculada mediante las unidades entregadas por categoría durante el periodo seleccionado.
- Inventario y estados de préstamos correspondientes al estado actual del sistema.
- Entregas y rotación correspondientes al periodo configurado.
- Exportaciones sin paquetes adicionales.

## Pruebas funcionales

Durante el desarrollo se realizaron pruebas funcionales de los diferentes módulos.

### Resultados observados del Sprint 05

- Visualización del dashboard sin registros.
- Actualización de indicadores después del alta de equipos.
- Actualización de indicadores después de registrar un préstamo.
- Visualización de equipos disponibles, prestados y en mantenimiento.
- Consulta de rotación por categoría.
- Visualización de préstamos próximos a vencer.
- Modificación de parámetros generales.
- Configuración de accesos directos.
- Restricción de acceso para el rol Beneficiario.
- Integración funcional con inventario, préstamos y mantenimiento.

Los resultados detallados y las verificaciones pendientes se encuentran en la documentación de cada sprint.

## Documentación complementaria

- [Pruebas del Sprint 04](Documentacion/Pruebas-Sprint04.md)
- [Pruebas del Sprint 05](Documentacion/Pruebas-Sprint05.md)

## Seguridad

- Autenticación y autorización mediante roles.
- Protección de contraseñas mediante hash.
- Verificación del estado de las cuentas.
- Invalidación de sesiones cuando corresponde.
- Registro de eventos de auditoría.
- Restricción de funcionalidades según los permisos asignados.

Las cuentas y los registros utilizados durante las pruebas corresponden al entorno de demostración.

No publicar contraseñas reales, información personal, bases de datos ni documentos institucionales confidenciales.

## Limitaciones y verificaciones pendientes

- Conciliar las migraciones de los sprints 03 y 04.
- Verificar la integración definitiva de las ramas en master.
- Completar las pruebas de regresión de los cinco módulos.
- Completar las pruebas complementarias de seguridad y validación de parámetros.
- Verificar exhaustivamente la correspondencia entre los reportes exportados y los registros del sistema.
- Validar la generación de alertas preventivas con datos de mantenimiento.
- Las exportaciones de Excel contienen valores de texto.
- Las consultas del dashboard se realizan por separado y no constituyen una única captura transaccional de los datos.

## Contexto académico

Proyecto desarrollado en el marco de la asignatura Análisis de Sistemas de la Universidad Distrital Francisco José de Caldas.

El desarrollo se organizó en cinco sprints, siguiendo una implementación incremental de los módulos del sistema.