using System.ComponentModel.DataAnnotations;
namespace ConectaInventory.Models;
public class EventoAuditoria {
 public int Id {get;set;}
 public DateTime Fecha {get;set;} = DateTime.UtcNow;
 public int? ActorId {get;set;}
 public int? UsuarioId {get;set;}
 [Required, StringLength(80)] public string Accion {get;set;} = "";
 [StringLength(250)] public string Detalle {get;set;} = "";
}
