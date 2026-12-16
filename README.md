# SDE Ciudad Abierta

Aplicación académica de servicios municipales, desarrollada con Xamarin.Forms 5, C# y XAML. Mantiene los proyectos Android e iOS existentes.

## Módulos
Servicios municipales, rutas de recolección simuladas, reportes ciudadanos, seguimiento de incidencias, pagos simulados y transparencia.

## Actividad: conexión a base de datos

En Android los reportes se almacenan en SQLite mediante SQLiteOpenHelper, sin paquetes adicionales. La pantalla **Seguimiento de incidencias** consulta la tabla, muestra el número de registros, permite buscar por código o sector y actualizar la consulta.

Base local privada: ciudad-abierta.db3.

Tabla ReportesCiudadanos:

| Columna | Tipo | Restricción |
|---|---|---|
| Id | TEXT | Clave primaria, no nulo |
| Categoria | TEXT | No nulo |
| Ubicacion | TEXT | No nulo |
| Descripcion | TEXT | No nulo |
| FechaRegistro | TEXT | No nulo |

Los reportes anteriores del archivo JSON se incorporan al abrir la base. La clave primaria evita duplicarlos. El ejemplo SDE-DEMO001 también se almacena en la tabla. Los reportes nuevos se insertan en SQLite y las búsquedas usan parámetros.

Los pagos simulados conservan su almacenamiento JSON. La implementación SQLite corresponde a Android; iOS conserva el almacenamiento anterior.

### Archivos principales
- SDE.CiudadAbierta/SDE.CiudadAbierta/ICitizenCaseRepository.cs: contrato compartido.
- SDE.CiudadAbierta/SDE.CiudadAbierta.Android/CitizenCaseDatabase.cs: creación de tabla, inserción, migración y consultas.
- SDE.CiudadAbierta/SDE.CiudadAbierta/MunicipalService.cs: acceso a datos desde la aplicación.
- SDE.CiudadAbierta/SDE.CiudadAbierta/ModulePage.xaml.cs: formulario y visualización.
- SDE.CiudadAbierta/SDE.CiudadAbierta.Android/MainActivity.cs: inicialización de la conexión antes de cargar Xamarin.Forms.

### Verificación realizada
Compilación Android x86_64: 0 errores y 0 advertencias.
APK instalado en Pixel 5 API 33.
La pantalla mostró SQLite conectado y dos registros: el reporte anterior SDE-0E52DBCA y el ejemplo almacenado.
Las capturas de pantalla se reservan para el documento de entrega y no se incluyen en el repositorio.

No se realizaron más pruebas después de esa consulta. Las evidencias de esta actividad no acreditan pruebas posteriores de inserción y reinicio.

## Compilar
Abrir SDE.CiudadAbierta.sln en Visual Studio 2022 con Xamarin.Android instalado, SDK Android API 33 y JDK 17.
Seleccionar SDE.CiudadAbierta.Android y un dispositivo compatible. Para el emulador utilizado, compilar con AndroidSupportedAbis=x86_64 y EmbedAssembliesIntoApk=true.
JDK 17 instalado en el entorno de desarrollo: C:\Program Files (x86)\Android\openjdk\jdk-17.0.8.101-hotspot.

## Alcance
Prototipo con datos municipales simulados. No envía solicitudes reales, no procesa cobros y no conecta con sistemas oficiales.
