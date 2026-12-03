using System.IO.Compression;
using System.Text;
using System.Xml.Linq;
using ConectaInventory.ViewModels;
namespace ConectaInventory.Controllers;
internal static class DashboardExport {
 static IEnumerable<(string,string)> Filas(DashboardViewModel m){
 yield return ("ConectaInventory - reporte ejecutivo","");yield return ("Periodo de entregas y rotacion",$"{m.Desde:yyyy-MM-dd} a {m.Hasta:yyyy-MM-dd}");yield return ("Inventario actual - total",m.Inventario.Sum(x=>x.Cantidad).ToString());
 foreach(var x in m.Inventario)yield return ("Inventario: "+x.Nombre,x.Cantidad.ToString());
 foreach(var x in m.Entregas)yield return (x.Nombre,x.Cantidad.ToString());
 if(m.Rotacion.Count==0)yield return ("Rotacion","Sin datos");foreach(var x in m.Rotacion)yield return ("Rotacion: "+x.Nombre,x.Cantidad.ToString());
 yield return ("Alertas",m.Alertas.Count.ToString());foreach(var x in m.Alertas)yield return ($"PRE-{x.Id:D6}",x.Vence.ToString("yyyy-MM-dd"));
 }
 public static byte[] Excel(DashboardViewModel m){
 using var ms=new MemoryStream();using(var z=new ZipArchive(ms,ZipArchiveMode.Create,true)){
 void Add(string path,string content){using var w=new StreamWriter(z.CreateEntry(path).Open(),new UTF8Encoding(false));w.Write(content);}
 Add("[Content_Types].xml","<Types xmlns='http://schemas.openxmlformats.org/package/2006/content-types'><Default Extension='rels' ContentType='application/vnd.openxmlformats-package.relationships+xml'/><Default Extension='xml' ContentType='application/xml'/><Override PartName='/xl/workbook.xml' ContentType='application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml'/><Override PartName='/xl/worksheets/sheet1.xml' ContentType='application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml'/></Types>");
 Add("_rels/.rels","<Relationships xmlns='http://schemas.openxmlformats.org/package/2006/relationships'><Relationship Id='rId1' Type='http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument' Target='xl/workbook.xml'/></Relationships>");
 Add("xl/workbook.xml","<workbook xmlns='http://schemas.openxmlformats.org/spreadsheetml/2006/main' xmlns:r='http://schemas.openxmlformats.org/officeDocument/2006/relationships'><sheets><sheet name='Reporte' sheetId='1' r:id='rId1'/></sheets></workbook>");
 Add("xl/_rels/workbook.xml.rels","<Relationships xmlns='http://schemas.openxmlformats.org/package/2006/relationships'><Relationship Id='rId1' Type='http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet' Target='worksheets/sheet1.xml'/></Relationships>");
 XNamespace n="http://schemas.openxmlformats.org/spreadsheetml/2006/main";
 XElement Cell(string s)=>new(n+"c",new XAttribute("t","inlineStr"),new XElement(n+"is",new XElement(n+"t",s)));
 Add("xl/worksheets/sheet1.xml",new XElement(n+"worksheet",new XElement(n+"sheetData",Filas(m).Select(x=>new XElement(n+"row",Cell(x.Item1),Cell(x.Item2))))).ToString());
 }return ms.ToArray();}
 public static byte[] Pdf(DashboardViewModel m){
 // PDF 1.4, Helvetica, paginas de 42 lineas; sin dependencias externas.
 string Esc(string s)=>new string(s.Select(c=>c>=32&&c<=255?c:'?').ToArray()).Replace("\\","\\\\").Replace("(","\\(").Replace(")","\\)");
 var lines=Filas(m).SelectMany(x=>{var s=x.Item1+"  "+x.Item2;return Enumerable.Range(0,(s.Length+79)/80).Select(i=>s.Substring(i*80,Math.Min(80,s.Length-i*80)));}).Chunk(42).ToArray();
 var objs=new List<string>{"<< /Type /Catalog /Pages 2 0 R >>","<< /Type /Pages /Count "+lines.Length+" /Kids ["+string.Join(" ",Enumerable.Range(0,lines.Length).Select(i=>$"{4+i*2} 0 R"))+"] >>","<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>"};
 foreach(var page in lines){int id=objs.Count+1;var stream="BT /F1 10 Tf 45 790 Td 17 TL "+string.Join(" T* ",page.Select(x=>"("+Esc(x)+") Tj"))+" ET";objs.Add($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 3 0 R >> >> /Contents {id+1} 0 R >>");objs.Add($"<< /Length {Encoding.Latin1.GetByteCount(stream)} >>\nstream\n{stream}\nendstream");}
 using var ms=new MemoryStream();void W(string s)=>ms.Write(Encoding.Latin1.GetBytes(s));W("%PDF-1.4\n");var offsets=new List<long>{0};for(int i=0;i<objs.Count;i++){offsets.Add(ms.Position);W($"{i+1} 0 obj\n{objs[i]}\nendobj\n");}var start=ms.Position;W($"xref\n0 {offsets.Count}\n0000000000 65535 f \n");foreach(var o in offsets.Skip(1))W($"{o:D10} 00000 n \n");W($"trailer\n<< /Size {offsets.Count} /Root 1 0 R >>\nstartxref\n{start}\n%%EOF\n");return ms.ToArray();
 }
}
