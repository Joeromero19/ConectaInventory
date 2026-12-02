
# Plan y resultados de verificación – Sprint 04

Universidad Distrital Francisco José de Caldas.
Análisis de Sistemas – Grupo 301.
Proyecto ConectaInventory.
Módulo 04: Gestión de Usuarios y Permisos.

## Estado de las pruebas

- Fecha de ejecución: 02/12/2026.
- Entorno: Visual Studio, Development.
- Base de datos configurada: ConectaInventoryDB_Final.
- Compilación: exitosa.
- Ejecución de la aplicación: exitosa.
- Commit de implementación: 4c60f16a.

## Preparación

- Ejecutar la aplicación desde Visual Studio.
- Iniciar sesión con una cuenta de administrador.
- Utilizar cuentas y datos ficticios.
- Verificar el acceso al módulo Usuarios.
- No utilizar credenciales ni información personal real.

## Datos de prueba

- Usuario: tecnico_prueba04.
- Identificador: 6.
- Nombre inicial: Carlos Martinez.
- Rol inicial: SoporteTecnico.
- Nombre actualizado: Carlos Martínez López.
- Correo actualizado: carlos04@example.com.

Las contraseñas utilizadas durante las pruebas no se incluyen
en el repositorio.

## Resultados funcionales

| Caso | Procedimiento | Resultado obtenido | Estado |
|---|---|---|---|
| P-0401 | Registrar un usuario desde la cuenta administradora | Usuario registrado correctamente | Aprobado |
| P-0402 | Cambiar el rol de SoporteTecnico a Bodeguero | Rol actualizado correctamente | Aprobado |
| P-0403 | Modificar los datos del perfil personal | Nombre y datos de contacto actualizados | Aprobado |
| P-0404 | Cambiar contraseña e iniciar sesión nuevamente | Nueva contraseña aceptada y anterior rechazada | Aprobado |
| P-0405 | Intentar acceder a una operación administrativa desde una cuenta técnica | Acceso denegado | Aprobado |
| P-0406 | Suspender un usuario e intentar iniciar sesión | Usuario suspendido y acceso bloqueado | Aprobado |
| P-0407 | Reactivar el usuario suspendido | Estado activo y acceso recuperado | Aprobado |
| P-0408 | Consultar el registro de auditoría | Eventos de seguridad y operaciones registrados | Aprobado |

## Evidencias

Las capturas de pantalla se encuentran en el documento académico
de evidencias del Sprint 04.

Las pruebas de acceso restringido y bloqueo o recuperación del
inicio de sesión incluyen verificaciones funcionales confirmadas
durante la ejecución, aunque no todas cuentan con captura individual.

## Auditoría

Se verificó la visualización de eventos relacionados con:

- Inicio y cierre de sesión.
- Actualización del perfil.
- Cambio de contraseña.
- Accesos rechazados.
- Suspensión de usuarios.
- Reactivación de usuarios.

La interfaz permite consultar eventos por usuario, acción
e intervalo de fechas.

## Pruebas complementarias pendientes

| Caso | Procedimiento | Resultado esperado |
|---|---|---|
| CP-S04-09 | Registrar un nombre de usuario duplicado | Registro rechazado |
| CP-S04-10 | Registrar datos obligatorios incompletos | Validación de campos |
| CP-S04-11 | Cambiar el rol de un usuario con sesión activa | Invalidación o actualización segura de la sesión |
| CP-S04-12 | Suspender un usuario con sesión activa | Invalidación de la sesión |
| CP-S04-13 | Aplicar diferentes filtros de auditoría | Resultados coherentes con los filtros |
| CP-S04-14 | Intentar modificar usuarios sin permisos administrativos | Operación denegada |
| CP-S04-15 | Ejecutar pruebas de regresión de los módulos anteriores | Funcionalidades conservadas |

## Conclusión

Los ocho escenarios funcionales principales ejecutados durante
el Sprint 04 obtuvieron resultados satisfactorios.

Se comprobó el funcionamiento de la gestión de usuarios,
actualización de perfiles, cambio de credenciales, control
de acceso, suspensión, reactivación y consulta de auditoría.

Las pruebas complementarias y de regresión integral quedan
pendientes de ejecución.
