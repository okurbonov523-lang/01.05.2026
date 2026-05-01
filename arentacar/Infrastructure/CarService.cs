using Domain;

namespace Infrastructure;

// Infrastructure/Services/CarService.cs
using Dapper;
using Domain.Models;
using Npgsql;

namespace Infrastructure.Services;

public class CarService
{
    const string connectionString = "Host=localhost;Database=postgres;Username=postgres;Password=sherowv77;Timezone=UTC";

    public async Task<List<Cars>> GetAllAsync()
    {
        using var connection = new NpgsqlConnection(connectionString);
        var result = await connection.QueryAsync<Car>("SELECT * FROM cars");
        return result.ToList();
    }

    public async Task<Cars?> GetByIdAsync(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        return await connection.QuerySingleOrDefaultAsync<Car>("SELECT * FROM cars WHERE CarId = @CarId", new { CarId = id });
    }

    public async Task AddAsync(Cars car)
    {
        using var connection = new NpgsqlConnection(connectionString);
        await connection.ExecuteAsync("INSERT INTO cars (Model, Manufacturer, Year, PricePerDay) VALUES (@Model, @Manufacturer, @Year, @PricePerDay)", car);
    }

    public async Task UpdateAsync(Car car)
    {
        using var connection = new NpgsqlConnection(connectionString);
        await connection.ExecuteAsync("UPDATE cars SET Model = @Model, Manufacturer = @Manufacturer, Year = @Year, PricePerDay = @PricePerDay WHERE CarId = @CarId", car);
    }

    public async Task DeleteAsync(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        await connection.ExecuteAsync("DELETE FROM cars WHERE CarId = @CarId", new { CarId = id });
    }
}
