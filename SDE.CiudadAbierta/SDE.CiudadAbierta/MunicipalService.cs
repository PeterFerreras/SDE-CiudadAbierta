using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
namespace SDE.CiudadAbierta {
 [DataContract] public class CitizenCase {
 [DataMember] public string Id { get; set; }
 [DataMember] public string Category { get; set; }
 [DataMember] public string Address { get; set; }
 [DataMember] public string Description { get; set; }
 [DataMember] public string Created { get; set; }
 [DataMember] public double? Latitude { get; set; }
 [DataMember] public double? Longitude { get; set; }
 public bool HasLocation => Latitude.HasValue && Longitude.HasValue;
 public string CoordinatesText => HasLocation ? string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:F6}, {1:F6}", Latitude.Value, Longitude.Value) : "Sin coordenadas GPS";
 [DataMember] public List<string> PhotoPaths { get; set; } = new List<string>();
 public string CoverPhoto => PhotoPaths != null && PhotoPaths.Count > 0 ? PhotoPaths[0] : null;
 public bool HasPhotos => PhotoPaths != null && PhotoPaths.Count > 0;
 public string PhotoCountText => (PhotoPaths?.Count ?? 0) + " foto(s)";
 public string StatusText => "Registrado";
 }
 [DataContract] public class DemoState {
 [DataMember] public List<CitizenCase> Cases { get; set; } = new List<CitizenCase>();
 [DataMember] public List<string> Paid { get; set; } = new List<string>();
 }
 public sealed class MunicipalService {
 public static MunicipalService Current { get; } = new MunicipalService();
 readonly string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "municipal-demo.json");
 public DemoState State { get; private set; } = new DemoState();
 public string LoadWarning { get; private set; }
 ICitizenCaseRepository database;
 public bool IsDatabaseConnected { get { return database != null; } }
 public void ConnectDatabase(ICitizenCaseRepository repository) {
 try {
 repository.Initialize(State.Cases);
 var records = repository.Read(null);
 database = repository;
 State.Cases = records;
 } catch(Exception) {
 LoadWarning = "No se pudo abrir SQLite. Los reportes de esta sesión usan el almacenamiento anterior.";
 }
 }
 public List<CitizenCase> GetCases(string search = null) {
 if(database != null) return database.Read(search);
 var query = (search ?? "").Trim();
 return State.Cases.Where(c => query.Length == 0 || (c.Id+" "+c.Address).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
 }
 MunicipalService() {
 try { if(File.Exists(path)) using(var s=File.OpenRead(path)) State=(DemoState)new DataContractJsonSerializer(typeof(DemoState)).ReadObject(s); }
 catch(Exception) { LoadWarning="No se pudo leer la información local. Se inició una sesión de demostración."; }
 if(State == null) State = new DemoState();
 if(State.Cases == null) State.Cases = new List<CitizenCase>();
 if(State.Paid == null) State.Paid = new List<string>();
 }
 void Save() {
 var temp=path+".tmp";
 using(var s=File.Create(temp)) new DataContractJsonSerializer(typeof(DemoState)).WriteObject(s,State);
 File.Copy(temp,path,true); File.Delete(temp);
 }
 public CitizenCase Create(string category,string address,string description, IEnumerable<string> photoPaths = null, double? latitude = null, double? longitude = null) {
 var item=new CitizenCase { Id="SDE-"+Guid.NewGuid().ToString("N").Substring(0,8).ToUpperInvariant(), Category=category, Address=address, Description=description, Created=DateTime.Now.ToString("dd/MM/yyyy HH:mm"), PhotoPaths=photoPaths == null ? new List<string>() : new List<string>(photoPaths), Latitude=latitude, Longitude=longitude };
 if(database != null) {
 database.Insert(item);
 State.Cases.Insert(0,item);
 } else {
 State.Cases.Insert(0,item);
 try { Save(); } catch { State.Cases.Remove(item); throw; }
 }
 return item;
 }
 public void Pay(string id) {
 if(State.Paid.Contains(id)) return;
 State.Paid.Add(id); try { Save(); } catch { State.Paid.Remove(id); throw; }
 }
 }
}


