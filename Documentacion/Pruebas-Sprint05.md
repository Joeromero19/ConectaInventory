
# Sprint 05 — Resultados de pruebas funcionales e integración

## Información general

- Proyecto: ConectaInventory.
- Módulo 05: Dashboard y Reportes.
- Fecha de ejecución: 02/12/2026.
- Entorno: Visual Studio, ASP.NET Core MVC (.NET 10), EF Core 10 y SQL Server LocalDB.

### Entornos de pruebas

| Etapa | Rama | Base de datos |
|---|---|---|
| Pruebas funcionales originales | feature/sprint05-dashboard | ConectaInventoryDB_Final |
| Pruebas finales de integración | integration/sprint05 | ConectaInventoryDB_Integracion |

Los resultados de las pruebas funcionales originales se conservan como evidencia del desarrollo del Sprint 05. Las pruebas finales de integración complementan estas evidencias mediante la comprobación conjunta de los cinco módulos.

## Compilación y migración inicial

La compilación del proyecto finalizó correctamente, sin errores. Se presentó una advertencia CS9113 correspondiente al parámetro hasher no utilizado en MantenimientoController.cs.

Se generó y aplicó correctamente la migración Sprint05DashboardReportes, incorporando las tablas AccesosDashboard y ConfiguracionesDashboard.

Las pruebas funcionales originales se realizaron en la base de datos ConectaInventoryDB_Final.

## Resultados de las pruebas funcionales

| Caso | Prueba | Resultado obtenido | Estado |
|---|---|---|---|
| P-0501 | Indicadores de inventario | Se visualizaron correctamente los tres equipos registrados y sus estados. | Satisfactorio |
| P-0502 | Indicadores de entregas y préstamos | Se registró una entrega y un préstamo activo. | Satisfactorio |
| P-0503 | Rotación por categoría | Se visualizó una unidad entregada de la categoría Portátil. | Satisfactorio |
| P-0504 | Disponibilidad por estado | Los indicadores y barras reflejaron los cambios del inventario. | Satisfactorio |
| P-0505 | Exportación PDF | Se comprobó la generación del reporte PDF. | Satisfactorio |
| P-0506 | Exportación Excel | Se comprobó la generación del reporte XLSX. | Satisfactorio |
| P-0507 | Alertas de vencimiento | El préstamo PRE-000001 apareció con anticipación de 7 y 15 días, y desapareció al configurar 3 días. | Satisfactorio |
| P-0508 | Configuración de parámetros | Se guardaron y visualizaron los cambios en el periodo de consulta y los días de anticipación. | Satisfactorio |
| P-0509 | Personalización de accesos directos | Se configuraron y utilizaron los accesos a Stock, Préstamos y Mantenimiento. | Satisfactorio |

Resultado: nueve casos principales satisfactorios dentro del alcance de las pruebas ejecutadas.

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

### Recuperación de vistas de mantenimiento

Durante las pruebas de integración se identificó un error al ingresar a Mantenimiento debido a la ausencia de vistas Razor.

Se recuperaron las siguientes vistas correspondientes al módulo de Mantenimiento:

- Views/Mantenimiento/Index.cshtml.
- Views/Mantenimiento/Detalle.cshtml.
- Views/Mantenimiento/Alertas.cshtml.

Posteriormente se comprobó el acceso al módulo, el registro de reportes, la visualización del detalle, la consulta de perfiles técnicos y la carga de alertas preventivas.

### Conciliación de migraciones

Durante la integración de los sprints 03, 04 y 05 se identificó que la migración original Sprint04UsuariosPermisos incluía operaciones correspondientes al módulo de Mantenimiento.

Esta situación podía generar conflictos al aplicar las migraciones independientes de los cinco sprints sobre una misma base de datos.

Para solucionar la incidencia:

- Se conservó la migración independiente Sprint03Mantenimiento.
- Se eliminaron las operaciones duplicadas de mantenimiento de la migración Sprint04UsuariosPermisos.
- Se conservaron los cuatro campos adicionales de Usuarios y la tabla EventosAuditoria.
- Se conservó la migración Sprint05DashboardReportes con sus dos tablas correspondientes.
- Se creó una nueva base de datos de integración.
- Se verificó la compatibilidad del ModelSnapshot con el modelo completo.
- Se aplicaron las cinco migraciones sin errores.

La conciliación del historial de migraciones quedó completada en el entorno local de integración.

## Estado final del escenario de prueba original

Base de datos: ConectaInventoryDB_Final.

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

La configuración final observada del Dashboard fue:

- Periodo de consulta: 60 días.
- Anticipación de alertas: 7 días.
- Accesos directos: Stock, Préstamos y Mantenimiento.

Estos registros corresponden al escenario de pruebas original y no a la nueva base de datos de integración.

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

## Integración final de los cinco sprints

### Control de versiones

La integración se realizó de manera incremental mediante las ramas:

- integration/sprint04: integración de los primeros cuatro sprints.
- integration/sprint05: integración de los cinco sprints.

Se conservaron las ramas originales de desarrollo y se resolvieron los conflictos identificados durante la combinación.

La rama integration/sprint05 contiene los componentes correspondientes a los cinco módulos de ConectaInventory.

### Base de datos de integración

Se utilizó la base de datos:

ConectaInventoryDB_Integracion

Cadena de conexión:

```text
Server=(localdb)\mssqllocaldb;Database=ConectaInventoryDB_Integracion;Trusted_Connection=True;MultipleActiveResultSets=true
```

Se verificó que los archivos appsettings.json y appsettings.Development.json utilizaran esta base de datos.

La base de datos ConectaInventoryDB_Final se conservó como entorno de las pruebas funcionales originales.

### Verificación del ModelSnapshot

Se generó temporalmente la migración VerificacionIntegracionFinal mediante el comando:

```powershell
Add-Migration VerificacionIntegracionFinal -Context ConectaInventoryContext
```

La migración generada presentó los métodos Up() y Down() vacíos, lo cual indicó que Entity Framework Core no detectó operaciones pendientes entre el modelo actual y el ModelSnapshot.

Posteriormente se eliminó la migración temporal mediante:

```powershell
Remove-Migration -Context ConectaInventoryContext
```

La eliminación y restauración del ModelSnapshot finalizaron correctamente.

### Aplicación de migraciones

Las primeras cuatro migraciones se aplicaron durante la integración del Sprint 04.

Posteriormente se aplicó la migración Sprint05DashboardReportes sobre la misma base de datos mediante:

```powershell
Update-Database -Context ConectaInventoryContext -Connection "Server=(localdb)\mssqllocaldb;Database=ConectaInventoryDB_Integracion;Trusted_Connection=True;MultipleActiveResultSets=true"
```

La ejecución finalizó correctamente y se comprobó la creación de:

- Tabla AccesosDashboard.
- Tabla ConfiguracionesDashboard.
- Índice único IX_AccesosDashboard_UsuarioId_Destino.
- Registro de la migración en __EFMigrationsHistory.

### Historial final de migraciones

Se verificó el historial mediante:

```powershell
Get-Migration -Context ConectaInventoryContext -Connection "Server=(localdb)\mssqllocaldb;Database=ConectaInventoryDB_Integracion;Trusted_Connection=True;MultipleActiveResultSets=true"
```

| Identificador | Migración | Applied |
|---|---|---|
| 20261126035106 | Sprint01Inicial | True |
| 20261126042706 | Sprint02Prestamos | True |
| 20261126053529 | Sprint03Mantenimiento | True |
| 20261202190059 | Sprint04UsuariosPermisos | True |
| 20261202225324 | Sprint05DashboardReportes | True |

Resultado: cinco de cinco migraciones aplicadas correctamente.

## Resultados técnicos de la integración final

| Verificación | Resultado |
|---|---|
| Restauración de dependencias | Satisfactoria |
| Proyectos compilados correctamente | 1 de 1 |
| Errores de compilación | 0 |
| Advertencias de compilación | 1 |
| Tiempo de recompilación | 10,492 segundos |
| Compatibilidad del ModelSnapshot | Satisfactoria |
| Eliminación de migración temporal | Satisfactoria |
| Conciliación del historial de migraciones | Satisfactoria |
| Aplicación de migraciones | 5 de 5 |
| Cadenas de conexión | Verificadas |
| Inicio de la aplicación | Satisfactorio |

La advertencia CS9113 corresponde al parámetro hasher no utilizado en MantenimientoController.cs. No impidió la compilación ni la ejecución de las pruebas.

## Pruebas funcionales de integración final

Las siguientes comprobaciones se realizaron sobre la rama integration/sprint05, utilizando la base de datos ConectaInventoryDB_Integracion.

| Caso | Verificación | Resultado obtenido | Estado |
|---|---|---|---|
| PI-01 | Autenticación | Inicio de sesión correcto como administrador. | Satisfactorio |
| PI-02 | Módulo 01 | Acceso correcto al inventario y Stock. | Satisfactorio |
| PI-03 | Módulo 02 | Acceso correcto a préstamos y solicitudes. | Satisfactorio |
| PI-04 | Módulo 03 | Acceso correcto a reportes de mantenimiento y perfiles técnicos. | Satisfactorio |
| PI-05 | Módulo 04 | Acceso correcto a gestión de usuarios y auditoría. | Satisfactorio |
| PI-06 | Módulo 05 | Visualización correcta de indicadores y gráficas del Dashboard. | Satisfactorio |
| PI-07 | Exportación de reportes | Comprobación satisfactoria de las exportaciones PDF y Excel. | Satisfactorio |

Resultado: siete de siete comprobaciones básicas de integración satisfactorias.

Estas pruebas permitieron comprobar la navegación y el funcionamiento básico conjunto de los cinco módulos sobre una misma base de datos con el historial de migraciones conciliado.

No se repitieron todos los escenarios funcionales originales ni se realizó una regresión exhaustiva.

## Resumen de resultados

| Grupo de pruebas | Ejecutadas | Satisfactorias | Parciales |
|---|---:|---:|---:|
| Pruebas funcionales principales del Sprint 05 | 9 | 9 | 0 |
| Pruebas complementarias | 7 | 6 | 1 |
| Pruebas funcionales de integración final | 7 | 7 | 0 |
| Total | 23 | 22 | 1 |

Las comprobaciones técnicas de compilación y migración se documentan por separado.

Los resultados corresponden a los escenarios ejecutados y no representan una certificación de cobertura completa del sistema.

## Verificaciones pendientes y limitaciones

- Validación exhaustiva de valores inválidos y límites de configuración.
- Comprobación individual de todas las acciones del Dashboard con cada rol no autorizado.
- Verificación de persistencia de accesos directos después de cerrar y volver a iniciar sesión.
- Pruebas específicas de los límites de fechas de las alertas.
- Pruebas con préstamos efectivamente vencidos y devueltos.
- Generación efectiva de alertas preventivas de mantenimiento.
- Verificación exhaustiva del contenido de los reportes exportados.
- Regresión exhaustiva de los cinco módulos.
- Revisión de la advertencia CS9113.

La conciliación local del historial de migraciones ya no constituye una actividad pendiente.

## Evidencias

Las evidencias del Sprint 05 comprenden:

- Capturas de pantalla de las pruebas funcionales originales.
- Resultados de compilación.
- Resultados de generación y eliminación de migraciones temporales.
- Resultados de aplicación de migraciones.
- Historial final de las cinco migraciones.
- Confirmación de las siete comprobaciones funcionales de integración.

Documento de evidencias funcionales originales referenciado para el informe académico:

ConectaInventory_Evidencias_Sprint05.docx.

Las evidencias originales corresponden a ConectaInventoryDB_Final. Los registros de consola y las comprobaciones finales corresponden a ConectaInventoryDB_Integracion.


## Conclusión

Las pruebas realizadas permitieron comprobar el funcionamiento principal del Dashboard y su integración con los cuatro módulos anteriores de ConectaInventory.

Los indicadores respondieron correctamente a los cambios del inventario, los préstamos y los reportes de mantenimiento. También se verificaron las exportaciones, la configuración de parámetros, los accesos directos y la restricción de acceso para el beneficiario.

La integración final permitió resolver los conflictos entre ramas, recuperar los componentes necesarios del módulo de Mantenimiento y establecer un historial coherente de migraciones para los cinco módulos.

Las cinco migraciones se aplicaron satisfactoriamente sobre la base de datos de integración y las siete comprobaciones funcionales finales fueron satisfactorias.

La publicación de las ramas de integración y su incorporación definitiva en master finalizaron satisfactoriamente mediante los Pull Requests #4 y #5.

La rama master fue sincronizada localmente y recompilada con cero errores, una advertencia CS9113 y un tiempo de compilación de 9,694 segundos.

El Sprint 05 cuenta con una implementación funcional, pruebas principales satisfactorias e integración definitiva con los cuatro sprints anteriores en la rama master.

Los escenarios complementarios no ejecutados y las pruebas exhaustivas de regresión permanecen documentados como pendientes.

