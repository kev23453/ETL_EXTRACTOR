using Application.Interfaces;
using Microsoft.Data.SqlClient;

namespace Infrastructure.Extractors
{
    public class DatabaseExtractor : IExtractor
    {
        private readonly string _connectionString;

        public DatabaseExtractor(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public async Task ExtractAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            // 1. Leer datos de la tabla fuente
            var selectCmd = new SqlCommand("SELECT Id, Nombre, Precio FROM Productos", conn);
            var reader = await selectCmd.ExecuteReaderAsync();

            var productos = new List<(int Id, string Nombre, decimal Precio)>();

            while (await reader.ReadAsync())
            {
                productos.Add((
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetDecimal(2)
                ));
            }

            await reader.CloseAsync();

            Console.WriteLine($"DB: {productos.Count} registros extraídos");

            // 2. Insertar en tabla staging
            foreach (var p in productos)
            {
                var insertCmd = new SqlCommand(@"
                    INSERT INTO Staging_Productos (Id, Nombre, Precio)
                    VALUES (@Id, @Nombre, @Precio)", conn);

                insertCmd.Parameters.AddWithValue("@Id", p.Id);
                insertCmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                insertCmd.Parameters.AddWithValue("@Precio", p.Precio);

                await insertCmd.ExecuteNonQueryAsync();
            }

            Console.WriteLine("DB: datos insertados en staging correctamente");
        }
    }
}