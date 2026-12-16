using System;
using System.Linq;
using Xamarin.Forms;
namespace SDE.CiudadAbierta {
 public partial class ModulePage : ContentPage {
 readonly MunicipalService service=MunicipalService.Current;
 readonly string module;
 public ModulePage(string name) {
 InitializeComponent(); module=name; Title=name; Heading.Text=name;
 Intro.Text="Información ilustrativa para la entrega académica.";
 if(service.LoadWarning!=null) Body.Children.Add(new Label { Text=service.LoadWarning });
 switch(name) {
 case "Servicios": Services(); break;
 case "Rutas": Routes(); break;
 case "Reportar": Report(); break;
 case "Incidencias": Cases(); break;
 case "Pagos": Payments(); break;
 case "Transparencia": Transparency(); break;
 }
 }
 void Card(string title,string text) {
 Body.Children.Add(new Frame { Content=new StackLayout { Spacing=10, Children={new Label {Text=title,FontSize=19,FontAttributes=FontAttributes.Bold},new Label {Text=text,TextColor=Color.FromHex("#587080")} } } });
 }
 Button Action(string title,EventHandler clicked) { var b=new Button {Text=title}; b.Clicked+=clicked; Body.Children.Add(b); return b; }
 Picker Pick(string title,params string[] items) { var p=new Picker { Title=title }; foreach(var s in items) p.Items.Add(s); Body.Children.Add(p); return p; }
 void Services() {
 Intro.Text="Consulta los requisitos y registra una solicitud de prueba.";
 Card("Limpieza y retiro de residuos","Solicitud gratuita · 2 a 3 días hábiles (simulado). Indica dirección y tipo de residuos.");
 Card("Uso de espacios públicos","Requiere identificación, ubicación, fecha y descripción de la actividad. Revisión en 5 días (simulado).");
 Card("Planeamiento urbano","Orientación sobre permisos de obra. Requiere identificación y datos del inmueble; tarifas sujetas a evaluación.");
 Action("Solicitar un servicio",async(s,e)=>await Navigation.PushAsync(new ModulePage("Reportar")));
 }
 void Report() {
 Intro.Text="Describe la situación. Recibirás un código local para consultar su seguimiento.";
 var category=Pick("Tipo de solicitud","Residuos acumulados","Alumbrado público","Vía deteriorada","Retiro de residuos","Uso de espacios públicos","Planeamiento urbano");
 var address=new Entry {Placeholder="Sector, calle y referencia",MaxLength=180}; Body.Children.Add(new Label {Text="Ubicación"}); Body.Children.Add(address);
 var description=new Editor {Placeholder="Describe el problema o servicio requerido",HeightRequest=120,MaxLength=1000}; Body.Children.Add(new Label {Text="Descripción"}); Body.Children.Add(description);
 var consent=new Switch(); Body.Children.Add(new Label {Text="Acepto guardar estos datos en este dispositivo para la demostración."}); Body.Children.Add(consent);
 Action("Registrar reporte simulado",async(s,e)=>{
 if(category.SelectedIndex<0 || string.IsNullOrWhiteSpace(address.Text) || address.Text.Trim().Length<5 || string.IsNullOrWhiteSpace(description.Text) || description.Text.Trim().Length<10 || !consent.IsToggled) { await DisplayAlert("Revisa el formulario","Selecciona un tipo, indica una ubicación (mínimo 5 caracteres), describe la situación (mínimo 10) y acepta el guardado local.","Entendido"); return; }
 try {
 var item=service.Create(category.SelectedItem.ToString(),address.Text.Trim(),description.Text.Trim());
 await DisplayAlert("Reporte registrado",item.Id+"\nGuardado localmente. No fue enviado al ayuntamiento.","Ver seguimiento");
 await Navigation.PushAsync(new ModulePage("Incidencias")); Navigation.RemovePage(this);
 } catch(Exception) { await DisplayAlert("No se pudo guardar","Inténtalo nuevamente. El reporte no se registró.","Cerrar"); }
 });
 }
 void Cases() {
 Intro.Text=service.IsDatabaseConnected ? "Registros consultados desde SQLite, la base de datos local de la aplicación." : "Reportes locales. La conexión SQLite no está disponible.";
 if(service.IsDatabaseConnected) Card("Base de datos conectada", "SQLite · ciudad-abierta.db3\nTabla: ReportesCiudadanos\nLos datos se conservan al cerrar la aplicación.");
 var count = new Label { FontAttributes=FontAttributes.Bold, TextColor=Color.FromHex("#007E80") }; Body.Children.Add(count);
 var search=new SearchBar {Placeholder="Buscar por código o sector"}; Body.Children.Add(search);
 var results=new StackLayout {Spacing=14}; Body.Children.Add(results);
 Action rebuild=()=>{
 results.Children.Clear();
 var q=(search.Text??"").Trim();
 System.Collections.Generic.List<CitizenCase> data;
 try {
 data=service.GetCases(q);
 count.Text=data.Count+" registro(s) en la consulta";
 } catch(Exception) {
 count.Text="No se pudo consultar la base de datos.";
 results.Children.Add(new Label {Text="Pulsa Actualizar registros para volver a intentarlo."});
 return;
 }
 foreach(var c in data) {
 var demo=c.Id=="SDE-DEMO001";
 var stack=new StackLayout {Spacing=10};
 stack.Children.Add(new Label {Text=c.Id,FontAttributes=FontAttributes.Bold,FontSize=19});
 stack.Children.Add(new Label {Text=c.Category+"\n"+c.Address+"\n"+c.Description});
 stack.Children.Add(new Label {Text="Registro: "+c.Created,FontSize=12});
 stack.Children.Add(new Label {Text=demo?"● Recibido\n│ Validación completada\n● Brigada asignada · En atención\n○ Resolución pendiente":"● Recibido · Guardado en el dispositivo\n○ Validación pendiente\n○ Asignación pendiente\n○ Resolución pendiente",TextColor=Color.FromHex("#007E80")});
 results.Children.Add(new Frame {Content=stack});
 }
 if(results.Children.Count==0) results.Children.Add(new Label {Text="No hay incidencias con ese código o sector."});
 }; search.TextChanged+=(s,e)=>rebuild(); Action("Actualizar registros",(s,e)=>rebuild()); Body.Children.Remove(results); Body.Children.Add(results); rebuild();
 }
 void Routes() {
 Intro.Text="Recorrido de recolección ilustrativo. Sin GPS ni conexión con vehículos reales.";
 var sector=Pick("Selecciona un sector","Los Mina","Alma Rosa","Villa Duarte"); sector.SelectedIndex=0;
 var info=new Label(); Body.Children.Add(info);
 var progress=new ProgressBar {ProgressColor=Color.FromHex("#007E80"),HeightRequest=10}; Body.Children.Add(progress);
 var stops=new Label {FontSize=18}; Body.Children.Add(new Frame {Content=stops});
 var updated=new Label {FontSize=12}; Body.Children.Add(updated);
 int step=1;
 Action render=()=>{ info.Text="Ruta "+(sector.SelectedIndex+1)+" · "+sector.SelectedItem+"\nLunes, miércoles y viernes · 07:00–11:00 (demo)\nCamión DEMO-0"+(sector.SelectedIndex+1)+" · "+(step*25)+"% del recorrido"; progress.Progress=step/4.0; stops.Text=string.Join("\n\n",Enumerable.Range(1,4).Select(i=>(i<=step?"●  ":"○  ")+new[]{"Salida del depósito","Avenida principal","Parque del sector","Fin del recorrido"}[i-1])); updated.Text="Actualización simulada: "+DateTime.Now.ToString("HH:mm:ss"); };
 sector.SelectedIndexChanged+=(s,e)=>{step=1;render();};
 Action("Avanzar simulación",async(s,e)=>{if(step<4) step++; else await DisplayAlert("Recorrido finalizado","Selecciona otro sector o reinicia la demostración.","Cerrar");render();});
 Action("Reiniciar recorrido",(s,e)=>{step=1;render();}); render();
 }
 void Payments() {
 Intro.Text="Cuenta de prueba · Valores en RD$. No introduzcas datos bancarios.";
 foreach(var bill in new[]{new[]{ "DEMO-101","Aseo urbano · Diciembre","350.00"},new[]{"DEMO-102","Uso de espacio público","500.00"}}) {
 var id=bill[0]; var paid=service.State.Paid.Contains(id);
 Card(bill[1],id+" · RD$ "+bill[2]+"\n"+(paid?"Pagado en demostración":"Pendiente · Cuenta ilustrativa"));
 var paymentStatus = (Label)((StackLayout)((Frame)Body.Children[Body.Children.Count-1]).Content).Children[1];
 var b=Action(paid?"Ver comprobante "+id:"Simular pago "+id,async(s,e)=>{
 if(!service.State.Paid.Contains(id)) {
 if(!await DisplayAlert("Confirmar simulación","Registrar RD$ "+bill[2]+" en la cuenta de prueba. No se cobrará dinero.","Simular","Cancelar"))return;
 try { service.Pay(id); paymentStatus.Text=id+" · RD$ "+bill[2]+"\nPagado en demostración"; ((Button)s).Text="Ver comprobante "+id; } catch(Exception) { await DisplayAlert("Error de guardado","No se registró el pago. Inténtalo nuevamente.","Cerrar");return; }
 }
 await DisplayAlert("Comprobante de demostración","REC-"+id+"\nConcepto: "+bill[1]+"\nMonto: RD$ "+bill[2]+"\nEstado: pago simulado registrado\nSin validez fiscal. Guardado en este dispositivo.","Cerrar");
 });
 }
 }
 void Transparency() {
 Intro.Text="Ejercicio académico. Estas cifras y documentos no representan información oficial.";
 Card("Presupuesto ilustrativo · 2026","RD$ 120 millones programados\nRD$ 78 millones ejecutados · 65%");
 Body.Children.Add(new ProgressBar {Progress=.65,ProgressColor=Color.FromHex("#007E80")});
 Card("Distribución de ejemplo","Limpieza urbana · 45%\nInfraestructura · 30%\nServicios comunitarios · 15%\nAdministración · 10%");
 Card("Indicadores de ejemplo","240 reportes recibidos\n168 resueltos · 70%\nTiempo medio de atención: 3 días");
 foreach(var title in new[]{"Ejecución presupuestaria","Compras y contrataciones","Rendición de cuentas"}) {
 Action("Consultar: "+title,async(s,e)=>await DisplayAlert(title,"Documento ilustrativo\nPeríodo: 2026\nEste prototipo muestra la organización de la información pública. Para la versión productiva se integrarán documentos oficiales verificables.","Cerrar"));
 }
 }
 }
}




