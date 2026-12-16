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
            : base(context.ApplicationContext, FileName, null, 1) { }

        public override void OnCreate(SQLiteDatabase db)
        {
            db.ExecSQL(@"CREATE TABLE ReportesCiudadanos (
                Id TEXT NOT NULL PRIMARY KEY,
                Categoria TEXT NOT NULL,
                Ubicacion TEXT NOT NULL,
                Descripcion TEXT NOT NULL,
                FechaRegistro TEXT NOT NULL
            )");
        }

        public override void OnUpgrade(SQLiteDatabase db, int oldVersion, int newVersion)
        {
            // Version 1 is the initial schema. Future versions must migrate without dropping data.
            throw new NotSupportedException("No existe una migración para esta versión de la base de datos.");
        }

        static ContentValues Values(CitizenCase item)
        {
            var values = new ContentValues();
            values.Put("Id", item.Id);
            values.Put("Categoria", item.Category);
            values.Put("Ubicacion", item.Address);
            values.Put("Descripcion", item.Description);
            values.Put("FechaRegistro", item.Created);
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
            var sql = "SELECT Id, Categoria, Ubicacion, Descripcion, FechaRegistro FROM ReportesCiudadanos";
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
                        Created = cursor.GetString(4)
                    });
            return items;
        }

        public void Insert(CitizenCase item)
        {
            using (var values = Values(item))
                WritableDatabase.InsertOrThrow(TableName, null, values);
        }
    }
}

