using System.ComponentModel.DataAnnotations;
namespace ConectaInventory.Models;
public class ConfiguracionDashboard {
 public int Id {get;set;}
 [Range(1,365)] public int DiasPeriodo {get;set;}=30;
 [Range(1,90)] public int DiasAlerta {get;set;}=7;
}
public class AccesoDashboard {
 public int Id {get;set;}
 public int UsuarioId {get;set;}
 [MaxLength(40)] public string Destino {get;set;}="";
}
