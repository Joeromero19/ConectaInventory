using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using System.Data;
using ConectaInventory.Data;
using ConectaInventory.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
namespace ConectaInventory.Controllers;
[Authorize, AutoValidateAntiforgeryToken]
public class UsuariosController(ConectaInventoryContext db, IPasswordHasher<Usuario> hasher):Controller {
 int Actor => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
 void Evento(string accion,int id,string detalle="")=>db.EventosAuditoria.Add(new EventoAuditoria{ActorId=Actor,UsuarioId=id,Accion=accion,Detalle=detalle});
 IActionResult Error(string mensaje,string destino="Index"){TempData["Error"]=mensaje;return RedirectToAction(destino);}
 IActionResult Ok(string mensaje,string destino="Index"){TempData["Ok"]=mensaje;return RedirectToAction(destino);}
 bool Datos(string? nombre,string? correo,string? telefono)=>!string.IsNullOrWhiteSpace(nombre)&&nombre.Length<=100&&(string.IsNullOrWhiteSpace(correo)||(correo.Length<=150&&new EmailAddressAttribute().IsValid(correo)))&&(telefono?.Length??0)<=30;
 bool Clave(string? clave)=>clave!=null&&clave.Length>=8&&clave.Length<=128;
 async Task Vincular(Usuario u){
  if(u.Rol==RolUsuario.Beneficiario&&!await db.Beneficiarios.AnyAsync(b=>b.UsuarioId==u.Id))db.Beneficiarios.Add(new Beneficiario{UsuarioId=u.Id});
  if(u.Rol==RolUsuario.SoporteTecnico&&!await db.PerfilesTecnicos.AnyAsync(p=>p.UsuarioId==u.Id))db.PerfilesTecnicos.Add(new PerfilTecnico{UsuarioId=u.Id});
 }
 [Authorize(Roles=RolNombre.Administrador)] public async Task<IActionResult> Index()=>View(await db.Usuarios.AsNoTracking().OrderBy(u=>u.NombreUsuario).ToListAsync());
 [HttpPost,Authorize(Roles=RolNombre.Administrador)] public async Task<IActionResult> Crear(string login,string nombre,string clave,RolUsuario rol,string? correo,string? telefono){
  if(!ModelState.IsValid||string.IsNullOrWhiteSpace(login)||login.Length>50||!Datos(nombre,correo,telefono)||!Clave(clave)||!Enum.IsDefined(rol))return Error("Datos inválidos. La clave debe tener entre 8 y 128 caracteres.");
  login=login.Trim();
  await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
  if(await db.Usuarios.AnyAsync(u=>u.NombreUsuario==login))return Error("El usuario ya existe.");
  var u=new Usuario{NombreUsuario=login,NombreCompleto=nombre.Trim(),Rol=rol,Correo=correo?.Trim(),Telefono=telefono?.Trim()};
  u.PasswordHash=hasher.HashPassword(u,clave);db.Usuarios.Add(u);await db.SaveChangesAsync();await Vincular(u);Evento("Registro de usuario",u.Id,rol.ToString());await db.SaveChangesAsync();await tx.CommitAsync();return Ok("Usuario registrado.");
 }
 [HttpPost,Authorize(Roles=RolNombre.Administrador)] public async Task<IActionResult> CambiarRol(int id,RolUsuario rol){
  if(!ModelState.IsValid||!Enum.IsDefined(rol))return Error("Rol inválido.");
  await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
  var u=await db.Usuarios.FindAsync(id);if(u==null)return NotFound();if(u.Rol==rol)return Error("El rol no cambió.");
  if(u.Rol==RolUsuario.Administrador&&!u.Suspendido&&!await db.Usuarios.AnyAsync(x=>x.Id!=id&&x.Rol==RolUsuario.Administrador&&!x.Suspendido))return Error("No se puede modificar al último administrador activo.");
  if(u.Rol==RolUsuario.SoporteTecnico&&await db.Mantenimientos.AnyAsync(m=>m.TecnicoId==id&&m.Abierto))return Error("Reasigne primero los mantenimientos abiertos.");
  var anterior=u.Rol;u.Rol=rol;u.VersionSesion++;await Vincular(u);Evento("Cambio de rol",id,$"{anterior} → {rol}");await db.SaveChangesAsync();await tx.CommitAsync();return Ok("Rol actualizado.");
 }
 [HttpPost,Authorize(Roles=RolNombre.Administrador)] public async Task<IActionResult> Estado(int id,bool suspendido){
  if(!ModelState.IsValid)return BadRequest();await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
  var u=await db.Usuarios.FindAsync(id);if(u==null)return NotFound();if(u.Suspendido==suspendido)return Error("La cuenta ya tiene ese estado.");
  if(suspendido&&u.Rol==RolUsuario.Administrador&&!await db.Usuarios.AnyAsync(x=>x.Id!=id&&x.Rol==RolUsuario.Administrador&&!x.Suspendido))return Error("No se puede suspender al último administrador activo.");
  u.Suspendido=suspendido;u.VersionSesion++;Evento(suspendido?"Suspensión de cuenta":"Activación de cuenta",id);await db.SaveChangesAsync();await tx.CommitAsync();return Ok("Estado actualizado.");
 }
 public async Task<IActionResult> Perfil()=>View(await db.Usuarios.AsNoTracking().SingleAsync(u=>u.Id==Actor));
 [HttpPost] public async Task<IActionResult> Actualizar(string nombre,string? correo,string? telefono){
  if(!ModelState.IsValid||!Datos(nombre,correo,telefono))return Error("Datos inválidos.","Perfil");var u=await db.Usuarios.FindAsync(Actor);if(u==null)return NotFound();u.NombreCompleto=nombre.Trim();u.Correo=correo?.Trim();u.Telefono=telefono?.Trim();Evento("Actualización de perfil",u.Id);await db.SaveChangesAsync();return Ok("Perfil actualizado. El nombre de sesión se refrescará al volver a ingresar.","Perfil");
 }
 [HttpPost] public async Task<IActionResult> CambiarClave(string actual,string nueva,string confirmar){
  var u=await db.Usuarios.FindAsync(Actor);if(u==null)return NotFound();if(!ModelState.IsValid||!Clave(nueva)||nueva!=confirmar||string.IsNullOrEmpty(actual)||hasher.VerifyHashedPassword(u,u.PasswordHash,actual)==PasswordVerificationResult.Failed)return Error("Verifique la clave actual y la confirmación. Mínimo 8 caracteres.","Perfil");
  u.PasswordHash=hasher.HashPassword(u,nueva);u.VersionSesion++;Evento("Cambio de credencial",u.Id);await db.SaveChangesAsync();await HttpContext.SignOutAsync();return RedirectToAction("Login","Account");
 }
 [Authorize(Roles=RolNombre.Administrador)] public async Task<IActionResult> Auditoria(int? usuarioId,string? accion,DateTime? desde,DateTime? hasta){
  var q=db.EventosAuditoria.AsNoTracking().AsQueryable();if(usuarioId.HasValue)q=q.Where(e=>e.UsuarioId==usuarioId||e.ActorId==usuarioId);if(!string.IsNullOrWhiteSpace(accion))q=q.Where(e=>e.Accion.Contains(accion));if(desde.HasValue)q=q.Where(e=>e.Fecha>=desde.Value.Date);if(hasta.HasValue&&hasta.Value.Date<DateTime.MaxValue.Date)q=q.Where(e=>e.Fecha<hasta.Value.Date.AddDays(1));return View(await q.OrderByDescending(e=>e.Id).Take(500).ToListAsync());
 }
}
