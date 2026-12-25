namespace CinemaLab3.Booking;

public interface ISeatBookingService
{
    IReadOnlyList<Seat> GetSeats();
    BookingResult BookSeat(int number);
}
