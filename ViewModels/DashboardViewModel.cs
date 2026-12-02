using ConectaInventory.Models;
namespace ConectaInventory.ViewModels;
public record IndicadorDashboard(string Nombre,int Cantidad);
public record AlertaDashboard(int Id,DateOnly Vence);
public class DashboardViewModel {
 public ConfiguracionDashboard Config {get;set;}=new();
 public DateOnly Desde {get;set;}
 public DateOnly Hasta {get;set;}
 public List<IndicadorDashboard> Inventario {get;set;}=new();
 public List<IndicadorDashboard> Rotacion {get;set;}=new();
 public List<IndicadorDashboard> Entregas {get;set;}=new();
 public List<AlertaDashboard> Alertas {get;set;}=new();
 public List<string> Accesos {get;set;}=new();
}
