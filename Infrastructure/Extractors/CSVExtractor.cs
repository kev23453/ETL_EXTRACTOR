using Application.Interfaces;
using CsvHelper;
using System.Globalization;
using Microsoft.Data.SqlClient;

public class CsvExtractor : IExtractor
{
    private readonly string _connectionString;

    public CsvExtractor(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("DefaultConnection");
    }

    public async Task ExtractAsync()
    {
        var path = Path.Combine(Directory.GetCurrentDirectory(), "data.csv");

        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        var records = csv.GetRecords<dynamic>().ToList();

        Console.WriteLine($"CSV: {records.Count} registros leidos");

        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        foreach (var r in records)
        {
            var cmd = new SqlCommand(@"
                INSERT INTO Staging_Encuestas (Nombre, Edad)
                VALUES (@Nombre, @Edad)", conn);

            cmd.Parameters.AddWithValue("@Nombre", r.Nombre);
            cmd.Parameters.AddWithValue("@Edad", r.Edad);

            await cmd.ExecuteNonQueryAsync();
        }

        Console.WriteLine("CSV: datos insertados en staging");
    }
}