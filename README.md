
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
| Sprint 01 | Gestión de Inventario y Activos | Implementado e integrado |
| Sprint 02 | Control de Préstamos y Solicitudes | Implementado e integrado |
| Sprint 03 | Mantenimiento y Soporte Técnico | Implementado e integrado |
| Sprint 04 | Gestión de Usuarios y Permisos | Implementado, probado e integrado |
| Sprint 05 | Dashboard y Reportes | Implementado, probado e integrado |

Los cinco módulos se encuentran integrados en la rama `master`, con compilación exitosa, migraciones conciliadas y pruebas básicas de integración satisfactorias.

Las ramas de integración fueron publicadas correctamente en GitHub e incorporadas en `master` mediante los Pull Requests #4 y #5. La rama principal fue sincronizada localmente y recompilada con cero errores y una advertencia conocida CS9113.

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

La declaración de un equipo como irreparable no implica su baja definitiva automática. La decisión de baja corresponde al administrador mediante el proceso establecido en el Módulo 01.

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

- `Controllers/`: controladores de la aplicación.
- `Models/`: entidades y modelos del sistema.
- `Views/`: interfaces desarrolladas con Razor.
- `Data/`: contexto y configuración de la base de datos.
- `Services/`: servicios y lógica de negocio.
- `Migrations/`: migraciones de Entity Framework Core.
- `wwwroot/`: recursos estáticos.
- `Documentacion/`: documentación técnica y pruebas funcionales.

## Base de datos

Motor: SQL Server LocalDB.

Base de datos configurada para las pruebas finales de integración:

`ConectaInventoryDB_Integracion`

Cadena de conexión:

```text
Server=(localdb)\mssqllocaldb;Database=ConectaInventoryDB_Integracion;Trusted_Connection=True;MultipleActiveResultSets=true
```

La configuración se encuentra en los archivos:

- `appsettings.json`
- `appsettings.Development.json`

### Migraciones aplicadas

| Identificador | Migración | Estado |
|---|---|---|
| 20261126035106 | Sprint01Inicial | Aplicada |
| 20261126042706 | Sprint02Prestamos | Aplicada |
| 20261126053529 | Sprint03Mantenimiento | Aplicada |
| 20261202190059 | Sprint04UsuariosPermisos | Aplicada |
| 20261202225324 | Sprint05DashboardReportes | Aplicada |

Las cinco migraciones fueron verificadas mediante Entity Framework Core, obteniendo el estado `True` para cada una en la base de datos de integración.

### Conciliación del historial de migraciones

Durante la integración se identificó que la migración original del Sprint 04 incluía operaciones correspondientes al Sprint 03.

Para solucionar esta situación:

- Se conservó la migración independiente del Sprint 03.
- Se eliminaron de la migración del Sprint 04 las operaciones duplicadas correspondientes a mantenimiento.
- Se conservaron los campos Correo, Suspendido, Telefono y VersionSesion de la tabla Usuarios.
- Se conservó la creación de la tabla EventosAuditoria.
- Se mantuvo la migración del Sprint 05 con sus tablas AccesosDashboard y ConfiguracionesDashboard.
- Se verificó la compatibilidad entre el modelo de datos y el ModelSnapshot mediante migraciones temporales sin operaciones pendientes.
- Se retiraron las migraciones temporales después de la verificación.

Las primeras cuatro migraciones se aplicaron sobre una nueva base de datos de integración. Posteriormente, se aplicó la quinta migración sobre esa misma base de datos, sin errores ni duplicación de tablas.

### Conservación de evidencias anteriores

La base de datos `ConectaInventoryDB_Final` se conserva como entorno de las pruebas funcionales realizadas anteriormente.

Esta base contiene un historial de migraciones anterior a la conciliación y no debe utilizarse como destino de las migraciones corregidas sin realizar previamente un proceso específico de revisión y adaptación.

## Instalación y ejecución local

### Requisitos

- Visual Studio compatible con .NET 10.
- SDK de .NET 10.
- SQL Server LocalDB.
- Herramientas de Entity Framework Core.
- Git.

### Procedimiento

1. Clonar o descargar el repositorio.
2. Seleccionar la rama que contiene la integración de los cinco sprints.
3. Abrir la solución en Visual Studio.
4. Restaurar las dependencias NuGet.
5. Revisar `appsettings.json` y `appsettings.Development.json`.
6. Compilar la solución.
7. Abrir la Consola del Administrador de paquetes NuGet.
8. Consultar las migraciones disponibles:

```powershell
Get-Migration -Context ConectaInventoryContext
```

9. Verificar la base de datos de destino.
10. Aplicar las migraciones:

```powershell
Update-Database -Context ConectaInventoryContext -Connection "Server=(localdb)\mssqllocaldb;Database=ConectaInventoryDB_Integracion;Trusted_Connection=True;MultipleActiveResultSets=true"
```

11. Verificar el estado de las migraciones:

```powershell
Get-Migration -Context ConectaInventoryContext -Connection "Server=(localdb)\mssqllocaldb;Database=ConectaInventoryDB_Integracion;Trusted_Connection=True;MultipleActiveResultSets=true"
```

12. Ejecutar la aplicación en el entorno Development mediante F5.

El inicializador de la base de datos aplica las migraciones pendientes durante el inicio de la aplicación y registra los datos iniciales necesarios. Las cuentas de demostración se generan en el entorno de desarrollo.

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

Las pruebas funcionales originales se realizaron en la base de datos `ConectaInventoryDB_Final`.

- Visualización del dashboard sin registros.
- Actualización de indicadores después del alta de equipos.
- Actualización de indicadores después de registrar un préstamo.
- Visualización de equipos disponibles, prestados y en mantenimiento.
- Consulta de rotación por categoría.
- Visualización de préstamos próximos a vencer.
- Modificación y persistencia de parámetros generales.
- Configuración de accesos directos.
- Generación de reportes PDF y Excel.
- Restricción de acceso para el rol Beneficiario.
- Integración funcional con inventario, préstamos y mantenimiento.

### Pruebas técnicas de integración final

Entorno: `ConectaInventoryDB_Integracion`.

Rama: `integration/sprint05`.

| Verificación | Resultado |
|---|---|
| Restauración de dependencias | Satisfactoria |
| Recompilación de la solución | Satisfactoria |
| Errores de compilación | 0 |
| Advertencias de compilación | 1 |
| Compatibilidad del ModelSnapshot | Satisfactoria |
| Conciliación de migraciones | Satisfactoria |
| Migraciones aplicadas | 5 de 5 |
| Cadenas de conexión | Verificadas |

La advertencia CS9113 corresponde al parámetro hasher no utilizado en MantenimientoController.cs. Esta advertencia no impidió la compilación ni la ejecución de las pruebas realizadas.

### Pruebas funcionales de integración final

| Identificador | Verificación | Resultado |
|---|---|---|
| PI-01 | Inicio de sesión como administrador | Satisfactorio |
| PI-02 | Acceso al inventario y Stock | Satisfactorio |
| PI-03 | Acceso a préstamos y solicitudes | Satisfactorio |
| PI-04 | Acceso a reportes de mantenimiento y perfiles técnicos | Satisfactorio |
| PI-05 | Acceso a gestión de usuarios y auditoría | Satisfactorio |
| PI-06 | Visualización de indicadores y gráficas del dashboard | Satisfactorio |
| PI-07 | Exportación de reportes PDF y Excel | Satisfactorio |

Resultado: 7 de 7 comprobaciones básicas de integración satisfactorias.

Estas comprobaciones permitieron verificar el funcionamiento conjunto de los cinco módulos sobre una misma base de datos con el historial de migraciones conciliado.

Las pruebas finales de integración complementan las pruebas funcionales realizadas anteriormente y no constituyen una regresión exhaustiva de todos los casos de uso.

## Documentación complementaria

- [Documentación del Sprint 02](Documentacion/README-Sprint02.md)
- [Pruebas del Sprint 03](Documentacion/Pruebas-Sprint03.md)
- [Pruebas del Sprint 04](Documentacion/Pruebas-Sprint04.md)
- [Pruebas del Sprint 05](Documentacion/Pruebas-Sprint05.md)

## Control de versiones e integración

Ramas correspondientes al desarrollo y la integración:

| Rama | Propósito |
|---|---|
| master | Rama principal del proyecto |
| feature/sprint03-mantenimiento | Desarrollo del Sprint 03 |
| feature/sprint04-usuarios | Desarrollo del Sprint 04 |
| feature/sprint05-dashboard | Desarrollo del Sprint 05 |
| integration/sprint04 | Integración de los primeros cuatro sprints |
| integration/sprint05 | Integración de los cinco sprints |

La integración local se realizó de manera incremental, conservando las funcionalidades implementadas y corrigiendo los conflictos entre ramas.

La publicación e integración en master finalizaron satisfactoriamente mediante los Pull Requests #4 y #5. El commit de integración final corresponde a 421104c6.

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

- Publicar las ramas de integración en GitHub.
- Completar la incorporación definitiva de los cinco sprints en master.
- Completar las pruebas de regresión de los cinco módulos.
- Completar las pruebas complementarias de seguridad y validación de parámetros.
- Verificar exhaustivamente la correspondencia entre los reportes exportados y los registros del sistema.
- Validar la generación de alertas preventivas con datos de mantenimiento.
- Revisar la advertencia CS9113 correspondiente al parámetro hasher no utilizado.
- Las exportaciones de Excel contienen valores de texto.
- Las consultas del dashboard se realizan por separado y no constituyen una única captura transaccional de los datos.

## Contexto académico

Proyecto desarrollado en el marco de la asignatura Análisis de Sistemas de la Universidad Distrital Francisco José de Caldas.

El desarrollo se organizó en cinco sprints, siguiendo una implementación incremental de los módulos del sistema.

La integración local permitió consolidar los componentes desarrollados, establecer un historial coherente de migraciones y comprobar el funcionamiento conjunto de los cinco módulos.

El sistema constituye una solución académica orientada a la gestión centralizada de activos tecnológicos, préstamos, mantenimiento, usuarios e indicadores administrativos de la Fundación ConectaRed.
