
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Разрешаем серверу отдавать файлы сайта из wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

bool[] booked = { false, true, false, false, false, true };

// Объект для защиты от одновременного бронирования
var bookingLock = new object();

app.MapGet("/api/seats", () =>
{
    var seats = new List<Seat>();

    lock (bookingLock)
    {
        for (int i = 0; i < booked.Length; i++)
        {
            seats.Add(new Seat(i + 1, booked[i]));
        }
    }

    return seats;
});

// Бронирование места
app.MapPost("/api/seats/{number:int}/book", IResult (int number) =>
{
    if (number < 1 || number > booked.Length)
    {
        return Results.NotFound();
    }

    int index = number - 1;

    lock (bookingLock)
    {
        if (booked[index])
        {
            return Results.Conflict();
        }

        booked[index] = true;
    }

    return Results.NoContent();
});

app.Run();

// Модель данных одного места
record Seat(int Number, bool IsBooked);
