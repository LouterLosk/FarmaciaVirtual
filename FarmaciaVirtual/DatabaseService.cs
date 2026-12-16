using SQLite;

namespace FarmaciaVirtual
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;

        public async Task InitializeAsync()
        {
            if (_database is not null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "farmacia.db");
            _database = new SQLiteAsyncConnection(dbPath);

            await _database.CreateTableAsync<Medicina>();
            await _database.CreateTableAsync<Factura>();
            await _database.CreateTableAsync<DetalleFactura>();

            await SeedDataAsync();
        }

        private async Task SeedDataAsync()
        {
            var medicinasIniciales = new List<Medicina>
            {
                new Medicina { Nombre = "Paracetamol",  Precio = 2.50m, Descripcion = "Analgésico",            Stock = 100 },
                new Medicina { Nombre = "Ibuprofeno",   Precio = 3.75m, Descripcion = "Antiinflamatorio",      Stock = 80  },
                new Medicina { Nombre = "Amoxicilina",  Precio = 8.90m, Descripcion = "Antibiótico",           Stock = 50  },
                new Medicina { Nombre = "Aspirina",     Precio = 1.85m, Descripcion = "Analgésico",            Stock = 120 },
                new Medicina { Nombre = "Omeprazol",    Precio = 5.60m, Descripcion = "Protector gástrico",    Stock = 60  },
                new Medicina { Nombre = "Loratadina",   Precio = 4.20m, Descripcion = "Antihistamínico",       Stock = 90  },
                new Medicina { Nombre = "Vitamina C",   Precio = 6.50m, Descripcion = "Suplemento vitamínico", Stock = 110 }
            };

            var existentes = await _database.Table<Medicina>().ToListAsync();
            if (existentes.Count == 0)
            {
                await _database.InsertAllAsync(medicinasIniciales);
            }
            else
            {
                var nombresExistentes = new HashSet<string>(existentes.Select(m => m.Nombre), StringComparer.OrdinalIgnoreCase);
                var faltantes = medicinasIniciales.Where(m => !nombresExistentes.Contains(m.Nombre)).ToList();
                if (faltantes.Count > 0)
                    await _database.InsertAllAsync(faltantes);
            }
        }

        public async Task<List<Medicina>> GetMedicinasAsync()
        {
            await InitializeAsync();
            return await _database.Table<Medicina>().ToListAsync();
        }

        public async Task<int> SaveFacturaAsync(Factura factura, List<Medicina> medicinas)
        {
            await InitializeAsync();
            await _database.InsertAsync(factura);

            var facturaId = factura.Id;

            foreach (var medicina in medicinas.Where(m => m.Cantidad > 0))
            {
                var detalle = new DetalleFactura
                {
                    FacturaId = facturaId,
                    MedicinaId = medicina.Id,
                    NombreMedicina = medicina.Nombre,
                    Precio = medicina.Precio,
                    Cantidad = medicina.Cantidad,
                    Subtotal = medicina.Subtotal
                };
                await _database.InsertAsync(detalle);
            }
            return facturaId;
        }

        public async Task<List<DetalleFactura>> GetDetalleFacturaAsync(int facturaId)
        {
            await InitializeAsync();
            return await _database.Table<DetalleFactura>()
                .Where(d => d.FacturaId == facturaId)
                .ToListAsync();
        }
    }
}