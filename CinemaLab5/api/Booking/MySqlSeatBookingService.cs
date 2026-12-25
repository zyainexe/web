using MySql.Data.MySqlClient;

namespace CinemaLab5.Booking;

public sealed class MySqlSeatBookingService(IConfiguration configuration) : ISeatBookingService
{
    private readonly string connectionString = configuration.GetConnectionString("Cinema")
        ?? throw new InvalidOperationException("Missing Cinema connection string.");

    public async Task<IReadOnlyList<Seat>> GetSeatsAsync()
    {
        using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        using var query = new MySqlCommand("SELECT number, is_booked FROM seats ORDER BY number", connection);
        using var reader = await query.ExecuteReaderAsync();
        var seats = new List<Seat>();
        while (await reader.ReadAsync())
            seats.Add(new Seat(reader.GetInt32(0), reader.GetBoolean(1)));
        return seats;
    }

    public async Task<BookingResult> BookSeatAsync(int number)
    {
        using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        // Only one concurrent request can change a free seat to booked.
        using var command = new MySqlCommand(
            "UPDATE seats SET is_booked = TRUE WHERE number = @number AND is_booked = FALSE", connection);
        command.Parameters.AddWithValue("@number", number);
        if (await command.ExecuteNonQueryAsync() == 1)
            return BookingResult.Booked;

        command.CommandText = "SELECT 1 FROM seats WHERE number = @number";
        return await command.ExecuteScalarAsync() is null
            ? BookingResult.NotFound
            : BookingResult.AlreadyBooked;
    }
}
