using CinemaLab3.Booking;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<ISeatBookingService, InMemorySeatBookingService>();

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/seats", (ISeatBookingService booking) => booking.GetSeats());

app.MapPost("/api/seats/{number:int}/book", IResult (int number, ISeatBookingService booking) =>
{
    return booking.BookSeat(number) switch
    {
        BookingResult.Booked => Results.NoContent(),
        BookingResult.AlreadyBooked => Results.Conflict(),
        BookingResult.NotFound => Results.NotFound(),
        _ => throw new InvalidOperationException("Unknown booking result.")
    };
});

app.Run();
