# Sprint 05 — Resultados de pruebas funcionales e integración

## Información general

- Proyecto: ConectaInventory.
- Módulo 05: Dashboard y reportes.
- Fecha de ejecución: 02/12/2026.
- Entorno: Visual Studio, ASP.NET Core MVC (.NET 10), EF Core 10 y SQL Server LocalDB.
- Base de datos: ConectaInventoryDB_Final.
- Rama: feature/sprint05-dashboard.

## Compilación y migración

La compilación del proyecto finalizó correctamente, sin errores. Se presentó una advertencia CS9113 correspondiente a un parámetro no utilizado en MantenimientoController.

Se generó y aplicó correctamente la migración Sprint05DashboardReportes, incorporando las tablas AccesosDashboard y ConfiguracionesDashboard.

## Resultados de las pruebas funcionales

| Caso | Prueba | Resultado obtenido | Estado |
|---|---|---|---|
| P-0501 | Indicadores de inventario | Se visualizaron correctamente los tres equipos registrados y sus estados. | Satisfactorio |
| P-0502 | Indicadores de entregas y préstamos | Se registró una entrega y un préstamo activo. | Satisfactorio |
| P-0503 | Rotación por categoría | Se visualizó una unidad entregada de la categoría Portátil. | Satisfactorio |
| P-0504 | Disponibilidad por estado | Los indicadores y barras reflejaron los cambios del inventario. | Satisfactorio |
| P-0505 | Exportación PDF | Se generó y revisó el reporte PDF. | Satisfactorio |
| P-0506 | Exportación Excel | Se generó y revisó el reporte XLSX. | Satisfactorio |
| P-0507 | Alertas de vencimiento | El préstamo PRE-000001 apareció con anticipación de 7 y 15 días, y desapareció al configurar 3 días. | Satisfactorio |
| P-0508 | Configuración de parámetros | Se guardaron y visualizaron los cambios en el periodo de consulta y los días de anticipación. | Satisfactorio |
| P-0509 | Personalización de accesos directos | Se configuraron y utilizaron los accesos a Stock, Préstamos y Mantenimiento. | Satisfactorio |

## Pruebas complementarias

| Prueba | Resultado | Estado |
|---|---|---|
| Dashboard sin registros | Indicadores en cero y mensajes de ausencia de datos. | Satisfactorio |
| Acceso como beneficiario | El sistema denegó el acceso directo al Dashboard. | Satisfactorio |
| Integración con Inventario | Registro de un lote de tres equipos, alta individual y disponibilidad. | Satisfactorio |
| Integración con Préstamos | Solicitud SOL-000001 aprobada y materializada en el préstamo PRE-000001. | Satisfactorio |
| Integración con Mantenimiento | Registro de reporte de falla para SAM-S05-003 y actualización de indicadores. | Satisfactorio |
| Integración con Usuarios | Visualización del perfil técnico registrado durante el Sprint 04. | Satisfactorio |
| Alertas preventivas de mantenimiento | La vista cargó correctamente sin registros. | Parcial |

## Incidencias y correcciones

Durante las pruebas de integración se identificó un error al ingresar a Mantenimiento debido a la ausencia de vistas Razor.

Se recuperaron las vistas Index.cshtml, Detalle.cshtml y Alertas.cshtml correspondientes al módulo de Mantenimiento.

Posteriormente se comprobó el acceso al módulo, el registro de reportes, la visualización del detalle, la consulta de perfiles técnicos y la carga de alertas preventivas.

## Estado final del escenario de prueba

| Indicador | Cantidad |
|---|---:|
| Total de equipos | 3 |
| Equipos disponibles | 1 |
| Equipos prestados | 1 |
| Equipos en mantenimiento | 1 |
| Entregas del periodo | 1 |
| Préstamos activos | 1 |
| Préstamos vencidos | 0 |
| Préstamos devueltos | 0 |

Equipos utilizados:

- LEN-S05-001: Lenovo ThinkPad T480, disponible.
- DELL-S05-002: Dell Latitude 5400, prestado.
- SAM-S05-003: Samsung Galaxy Tab A8, en mantenimiento.

El préstamo PRE-000001 tiene vencimiento contractual el 07/12/2026.

## Decisiones de implementación

- Dashboard de acceso exclusivo para el administrador.
- Periodo inicial de consulta de 30 días, configurable entre 1 y 365 días.
- Anticipación inicial de alertas de 7 días, configurable entre 1 y 90 días.
- Las alertas incluyen el día actual y la fecha límite.
- La rotación representa unidades entregadas por categoría durante el periodo, no una tasa financiera.
- Los accesos directos se configuran por usuario mediante una lista cerrada.
- Los parámetros generales son globales.
- El inventario y los estados de préstamos reflejan la situación actual.
- Las entregas y la rotación se calculan según el periodo seleccionado.
- Las exportaciones se implementaron sin paquetes adicionales.
- El archivo Excel contiene valores de texto.
- Las consultas se realizan por separado, sin un snapshot transaccional de todo el informe.

## Verificaciones pendientes y limitaciones

- Validación exhaustiva de valores inválidos y límites de configuración.
- Comprobación individual de todas las acciones del Dashboard con cada rol no autorizado.
- Verificación de persistencia de accesos directos después de cerrar y volver a iniciar sesión.
- Pruebas específicas de los límites de fechas de las alertas.
- Generación efectiva de alertas preventivas de mantenimiento.
- Regresión exhaustiva de los módulos anteriores.
- Conciliación del historial de migraciones antes de integrar las ramas en el repositorio remoto.

## Evidencias

Las capturas de pantalla y los resultados de ejecución se encuentran organizados en el documento ConectaInventory_Evidencias_Sprint05.docx, preparado para su incorporación al informe académico.

## Conclusión

Las pruebas realizadas permitieron comprobar el funcionamiento principal del Dashboard y su integración con los cuatro módulos anteriores de ConectaInventory.

Los indicadores respondieron correctamente a los cambios del inventario, los préstamos y los reportes de mantenimiento. También se verificaron las exportaciones, la configuración de parámetros, los accesos directos y la restricción de acceso para el beneficiario.

El Sprint 05 cuenta con una implementación funcional y pruebas principales satisfactorias en el entorno local. Los escenarios complementarios no ejecutados permanecen documentados como pendientes.