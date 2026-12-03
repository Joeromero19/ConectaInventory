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

Actualización: diciembre de 2026.

| Sprint | Módulo | Estado |
|---|---|---|
| Sprint 01 | Gestión de Inventario y Activos | Implementado e integrado |
| Sprint 02 | Control de Préstamos y Solicitudes | Implementado e integrado |
| Sprint 03 | Mantenimiento y Soporte Técnico | Implementado e integrado |
| Sprint 04 | Gestión de Usuarios y Permisos | Implementado, probado e integrado localmente |
| Sprint 05 | Dashboard y Reportes | Implementado en rama independiente, pendiente de integración |

La integración local de los primeros cuatro sprints se
validó mediante compilación, ejecución de migraciones y
pruebas funcionales básicas.

La publicación definitiva en master y las pruebas de
regresión completas se encuentran pendientes.

## Sprint 04 – Gestión de Usuarios y Permisos

Rama original: feature/sprint04-usuarios.

Commit de implementación: 4c60f16a.

Rama de integración: integration/sprint04.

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

Base de datos local de integración:

ConectaInventoryDB_Integracion

Cadena de conexión:

```text
Server=(localdb)\mssqllocaldb;Database=ConectaInventoryDB_Integracion;Trusted_Connection=True;MultipleActiveResultSets=true
```

La base de datos ConectaInventoryDB_Final se conserva
como respaldo de los registros y evidencias de las
pruebas funcionales anteriores.

### Historial de migraciones

| Identificador | Sprint | Aplicada en integración |
|---|---|---|
| 20261126035106_Sprint01Inicial | Sprint 01 | Sí |
| 20261126042706_Sprint02Prestamos | Sprint 02 | Sí |
| 20261126053529_Sprint03Mantenimiento | Sprint 03 | Sí |
| 20261202190059_Sprint04UsuariosPermisos | Sprint 04 | Sí |

Durante la integración se identificó que la migración
original del Sprint 04 incluía operaciones correspondientes
al módulo de mantenimiento.

Se corrigió esta duplicación, conservando la migración
independiente del Sprint 03 y limitando la migración
del Sprint 04 a sus propios componentes.

La migración del Sprint 04 incorpora:

- Correo.
- Teléfono.
- Estado de suspensión.
- Versionado de sesión.
- Tabla EventosAuditoria.

Las cuatro migraciones se ejecutaron correctamente sobre
una base de datos nueva, sin errores ni duplicación de tablas.

También se verificó la compatibilidad entre el modelo
actual y el ModelSnapshot mediante una migración temporal
sin operaciones, retirada después de la comprobación.

### Instalación local

1. Abrir la solución en Visual Studio.
2. Restaurar las dependencias NuGet.
3. Revisar appsettings.json y appsettings.Development.json.
4. Verificar que la conexión apunte a una base compatible.
5. Compilar la solución.
6. Abrir la Consola del Administrador de paquetes NuGet.
7. Consultar las migraciones disponibles:

```powershell
Get-Migration -Context ConectaInventoryContext
```

8. Aplicar las migraciones sobre la base de integración:

```powershell
Update-Database -Context ConectaInventoryContext -Connection "Server=(localdb)\mssqllocaldb;Database=ConectaInventoryDB_Integracion;Trusted_Connection=True;MultipleActiveResultSets=true"
```

9. Verificar el historial de migraciones.
10. Ejecutar la aplicación en Development mediante F5.

El inicializador DbInitializer aplica automáticamente
las migraciones pendientes y crea los catálogos básicos.

Los usuarios de demostración se generan únicamente
en el entorno de desarrollo.

No iniciar la aplicación ni aplicar migraciones sobre
bases existentes sin verificar previamente su compatibilidad
y realizar una copia de respaldo.

### Pruebas funcionales

Durante el desarrollo original del Sprint 04 se ejecutaron
ocho escenarios principales con resultados satisfactorios.

Consultar:

[Resultados de pruebas Sprint 04](Documentacion/Pruebas-Sprint04.md)

### Pruebas de integración

Se realizaron las siguientes comprobaciones sobre
ConectaInventoryDB_Integracion:

| Comprobación | Resultado |
|---|---|
| Compilación de la solución | Correcta |
| Compatibilidad del modelo y ModelSnapshot | Correcta |
| Ejecución de las cuatro migraciones | Correcta |
| Inicio de sesión como administrador | Correcto |
| Acceso a Inventario y Stock | Correcto |
| Acceso a Préstamos y Solicitudes | Correcto |
| Acceso a Mantenimiento y perfiles técnicos | Correcto |
| Acceso a Gestión de Usuarios | Correcto |
| Acceso a Auditoría de Usuarios | Correcto |

Estas comprobaciones corresponden a una validación
funcional básica de la integración y no sustituyen
las pruebas completas de regresión.

### Seguridad

- Control de acceso mediante roles.
- Verificación del estado de las cuentas.
- Invalidación de sesiones cuando corresponde.
- Registro de eventos de auditoría.
- Protección de credenciales mediante hash.

No publicar contraseñas reales, bases de datos, información
personal ni documentos institucionales confidenciales.

Las credenciales de demostración deben sustituirse antes
de cualquier despliegue en producción.

### Limitaciones y pendientes

- Ejecutar las pruebas complementarias de seguridad.
- Ejecutar las pruebas completas de regresión.
- Revisar la advertencia de compilación CS9113 correspondiente
  al parámetro hasher no utilizado en MantenimientoController.
- Integrar el Sprint 05.
- Validar las cinco migraciones del sistema completo.
- Publicar las ramas correspondientes en GitHub.
- Verificar la integración definitiva en master.

La compatibilidad de migraciones se verificó sobre una
base nueva. No se garantiza la actualización directa de
bases antiguas que tengan historiales de migración diferentes.

---

## Documentación histórica

La documentación técnica de los sprints anteriores
se conserva en la carpeta Documentacion.

- [Documentación Sprint 02](Documentacion/README-Sprint02.md)
- [Resultados de pruebas Sprint 03](Documentacion/Pruebas-Sprint03.md)
- [Resultados de pruebas Sprint 04](Documentacion/Pruebas-Sprint04.md)

---