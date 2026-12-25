using CinemaLab5.Booking;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<ISeatBookingService, MySqlSeatBookingService>();

var app = builder.Build();
app.MapGet("/api/seats", (ISeatBookingService booking) => booking.GetSeatsAsync());

app.MapPost("/api/seats/{number:int}/book", async Task<IResult> (int number, ISeatBookingService booking) =>
{
    return (await booking.BookSeatAsync(number)) switch
    {
        BookingResult.Booked => Results.NoContent(),
        BookingResult.AlreadyBooked => Results.Conflict(),
        BookingResult.NotFound => Results.NotFound(),
        _ => throw new InvalidOperationException("Unknown booking result.")
    };
});

app.Run();

