namespace CinemaLab5.Booking;

public interface ISeatBookingService
{
    Task<IReadOnlyList<Seat>> GetSeatsAsync();
    Task<BookingResult> BookSeatAsync(int number);
}

