using System.Security.Claims;
using System.Data;
using ConectaInventory.Data;
using ConectaInventory.Models;
using ConectaInventory.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace ConectaInventory.Controllers;
[Authorize(Roles=RolNombre.Administrador),AutoValidateAntiforgeryToken]
public class DashboardController(ConectaInventoryContext db):Controller {
 int Actor=>int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
 public static readonly string[] Destinos=["Stock","Prestamos","Mantenimiento","Usuarios","Auditoria"];
 async Task<DashboardViewModel> Datos(){
 var c=await db.ConfiguracionesDashboard.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==1)??new();
 var hoy=DateOnly.FromDateTime(DateTime.Today); var desde=hoy.AddDays(1-c.DiasPeriodo);
 var inicio=desde.ToDateTime(TimeOnly.MinValue); var fin=hoy.AddDays(1).ToDateTime(TimeOnly.MinValue);
 var m=new DashboardViewModel{Config=c,Desde=desde,Hasta=hoy};
 var estados=await db.Equipos.GroupBy(x=>x.Estado).Select(g=>new {Estado=g.Key,N=g.Count()}).ToListAsync();
 m.Inventario=estados.Select(x=>new IndicadorDashboard(x.Estado.ToString(),x.N)).ToList();
 var entregas=db.Entregas.Where(x=>x.FechaEntrega>=inicio&&x.FechaEntrega<fin);
 m.Entregas.Add(new("Entregas del periodo",await entregas.CountAsync()));
 m.Entregas.Add(new("Prestamos activos",await db.Prestamos.CountAsync(x=>x.Estado==EstadoPrestamo.Activo&&x.FechaDevolucionPrevista>=hoy)));
 m.Entregas.Add(new("Prestamos vencidos",await db.Prestamos.CountAsync(x=>x.Estado==EstadoPrestamo.Vencido||(x.Estado==EstadoPrestamo.Activo&&x.FechaDevolucionPrevista<hoy))));
 m.Entregas.Add(new("Prestamos devueltos",await db.Prestamos.CountAsync(x=>x.Estado==EstadoPrestamo.Devuelto)));
 var rot=await db.DetallesPrestamo.Where(x=>x.Prestamo.Entrega!=null&&x.Prestamo.Entrega.FechaEntrega>=inicio&&x.Prestamo.Entrega.FechaEntrega<fin).GroupBy(x=>x.Equipo.Categoria.Nombre).Select(g=>new {Nombre=g.Key,N=g.Count()}).ToListAsync();
 m.Rotacion=rot.Select(x=>new IndicadorDashboard(x.Nombre,x.N)).OrderByDescending(x=>x.Cantidad).ToList();
 var limite=hoy.AddDays(c.DiasAlerta);
 m.Alertas=await db.Prestamos.Where(x=>x.Estado==EstadoPrestamo.Activo&&x.FechaDevolucionPrevista>=hoy&&x.FechaDevolucionPrevista<=limite).OrderBy(x=>x.FechaDevolucionPrevista).Select(x=>new AlertaDashboard(x.Id,x.FechaDevolucionPrevista)).ToListAsync();
 m.Accesos=await db.AccesosDashboard.Where(x=>x.UsuarioId==Actor).Select(x=>x.Destino).ToListAsync();return m;
 }
 public async Task<IActionResult> Index()=>View(await Datos());
 [HttpPost] public async Task<IActionResult> Parametros(int diasPeriodo,int diasAlerta){
 if(!ModelState.IsValid||diasPeriodo<1||diasPeriodo>365||diasAlerta<1||diasAlerta>90)return BadRequest("Parametros invalidos.");
 await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
 var c=await db.ConfiguracionesDashboard.FindAsync(1);if(c==null){c=new(){Id=1};db.ConfiguracionesDashboard.Add(c);}c.DiasPeriodo=diasPeriodo;c.DiasAlerta=diasAlerta;await db.SaveChangesAsync();await tx.CommitAsync();TempData["Ok"]="Parametros guardados.";return RedirectToAction(nameof(Index));
 }
 [HttpPost] public async Task<IActionResult> Accesos(string[] destinos){
 if(!ModelState.IsValid||destinos.Any(x=>!Destinos.Contains(x)))return BadRequest("Destino no permitido.");
 await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
 var prev=await db.AccesosDashboard.Where(x=>x.UsuarioId==Actor).ToListAsync();
 db.AccesosDashboard.RemoveRange(prev.Where(x=>!destinos.Contains(x.Destino)));
 foreach(var d in destinos.Distinct().Where(d=>!prev.Any(x=>x.Destino==d)))db.AccesosDashboard.Add(new(){UsuarioId=Actor,Destino=d});
 await db.SaveChangesAsync();await tx.CommitAsync();TempData["Ok"]="Accesos guardados.";return RedirectToAction(nameof(Index));
 }
 public async Task<IActionResult> Excel()=>File(DashboardExport.Excel(await Datos()),"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet","ConectaInventory.xlsx");
 public async Task<IActionResult> Pdf()=>File(DashboardExport.Pdf(await Datos()),"application/pdf","ConectaInventory.pdf");
}
