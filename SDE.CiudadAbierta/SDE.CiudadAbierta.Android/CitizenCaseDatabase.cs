using System;
using System.Collections.Generic;
using Android.Content;
using Android.Database.Sqlite;
using SDE.CiudadAbierta;

namespace SDE.CiudadAbierta.Droid
{
    public sealed class CitizenCaseDatabase : SQLiteOpenHelper, ICitizenCaseRepository
    {
        public const string FileName = "ciudad-abierta.db3";
        public const string TableName = "ReportesCiudadanos";

        public CitizenCaseDatabase(Context context)
            : base(context.ApplicationContext, FileName, null, 2) { }

        public override void OnCreate(SQLiteDatabase db)
        {
            db.ExecSQL(@"CREATE TABLE ReportesCiudadanos (
                Id TEXT NOT NULL PRIMARY KEY,
                Categoria TEXT NOT NULL,
                Ubicacion TEXT NOT NULL,
                Descripcion TEXT NOT NULL,
                FechaRegistro TEXT NOT NULL,
                Latitud REAL,
                Longitud REAL
            )");
            CreatePhotosTable(db);
        }

        static void CreatePhotosTable(SQLiteDatabase db)
        {
            db.ExecSQL(@"CREATE TABLE IF NOT EXISTS ReporteFotos (
                ReporteId TEXT NOT NULL,
                Ruta TEXT NOT NULL,
                Orden INTEGER NOT NULL,
                PRIMARY KEY (ReporteId, Orden),
                FOREIGN KEY (ReporteId) REFERENCES ReportesCiudadanos(Id)
            )");
        }

        public override void OnUpgrade(SQLiteDatabase db, int oldVersion, int newVersion)
        {
            // Additive migration: keep every existing report and add its optional photos.
            if (oldVersion < 2)
            {
                db.ExecSQL("ALTER TABLE ReportesCiudadanos ADD COLUMN Latitud REAL");
                db.ExecSQL("ALTER TABLE ReportesCiudadanos ADD COLUMN Longitud REAL");
                CreatePhotosTable(db);
            }
        }

        static ContentValues Values(CitizenCase item)
        {
            var values = new ContentValues();
            values.Put("Id", item.Id);
            values.Put("Categoria", item.Category);
            values.Put("Ubicacion", item.Address);
            values.Put("Descripcion", item.Description);
            values.Put("FechaRegistro", item.Created);
            if (item.HasLocation)
            {
                values.Put("Latitud", item.Latitude.Value);
                values.Put("Longitud", item.Longitude.Value);
            }
            return values;
        }

        public void Initialize(IEnumerable<CitizenCase> existingCases)
        {
            var db = WritableDatabase;
            db.BeginTransaction();
            try
            {
                using (var values = Values(new CitizenCase {
                    Id = "SDE-DEMO001", Category = "Alumbrado público",
                    Address = "Los Mina · calle Central",
                    Description = "Luminaria con funcionamiento intermitente.",
                    Created = "15/12/2026 09:00"
                }))
                    db.InsertWithOnConflict(TableName, null, values, Conflict.Ignore);

                // Legacy reports are newest first; preserve that order when using rowid DESC.
                var legacy = new List<CitizenCase>(existingCases);
                legacy.Reverse();
                foreach (var item in legacy)
                    using (var values = Values(item))
                        db.InsertWithOnConflict(TableName, null, values, Conflict.Ignore);
                db.SetTransactionSuccessful();
            }
            finally { db.EndTransaction(); }
        }

        public List<CitizenCase> Read(string search)
        {
            var items = new List<CitizenCase>();
            var sql = "SELECT Id, Categoria, Ubicacion, Descripcion, FechaRegistro, Latitud, Longitud FROM ReportesCiudadanos";
            string[] args = null;
            if (!string.IsNullOrWhiteSpace(search))
            {
                // Bind parameters and escape LIKE wildcards: user text stays data, never SQL.
                var pattern = "%" + search.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
                sql += " WHERE Id LIKE ? ESCAPE '\\' OR Ubicacion LIKE ? ESCAPE '\\'";
                args = new[] { pattern, pattern };
            }
            sql += " ORDER BY rowid DESC";
            using (var cursor = ReadableDatabase.RawQuery(sql, args))
                while (cursor.MoveToNext())
                    items.Add(new CitizenCase {
                        Id = cursor.GetString(0), Category = cursor.GetString(1),
                        Address = cursor.GetString(2), Description = cursor.GetString(3),
                        Created = cursor.GetString(4),
                        Latitude = cursor.IsNull(5) ? (double?)null : cursor.GetDouble(5),
                        Longitude = cursor.IsNull(6) ? (double?)null : cursor.GetDouble(6)
                    });
            var byId = new Dictionary<string, CitizenCase>();
            foreach (var item in items) byId[item.Id] = item;
            using (var photos = ReadableDatabase.RawQuery(
                "SELECT ReporteId, Ruta FROM ReporteFotos ORDER BY Orden", null))
                while (photos.MoveToNext())
                    if (byId.TryGetValue(photos.GetString(0), out var item))
                        item.PhotoPaths.Add(photos.GetString(1));
            return items;
        }

        public void Insert(CitizenCase item)
        {
            var db = WritableDatabase;
            db.BeginTransaction();
            try
            {
                using (var values = Values(item))
                    db.InsertOrThrow(TableName, null, values);
                if (item.PhotoPaths != null)
                    for (int i = 0; i < item.PhotoPaths.Count; i++)
                        using (var photo = new ContentValues())
                        {
                            photo.Put("ReporteId", item.Id);
                            photo.Put("Ruta", item.PhotoPaths[i]);
                            photo.Put("Orden", i);
                            db.InsertOrThrow("ReporteFotos", null, photo);
                        }
                db.SetTransactionSuccessful();
            }
            finally { db.EndTransaction(); }
        }
    }
}

