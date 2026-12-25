namespace CinemaLab4.Booking;

public sealed class InMemorySeatBookingService : ISeatBookingService
{
    private readonly bool[] _booked = { false, true, false, false, false, true };
    private readonly object _bookingLock = new();

    public IReadOnlyList<Seat> GetSeats()
    {
        lock (_bookingLock)
        {
            var seats = new List<Seat>(_booked.Length);
            for (int index = 0; index < _booked.Length; index++)
            {
                seats.Add(new Seat(index + 1, _booked[index]));
            }

            return seats;
        }
    }

    public BookingResult BookSeat(int number)
    {
        if (number < 1 || number > _booked.Length)
        {
            return BookingResult.NotFound;
        }

        int index = number - 1;
        lock (_bookingLock)
        {
            if (_booked[index])
            {
                return BookingResult.AlreadyBooked;
            }

            _booked[index] = true;
            return BookingResult.Booked;
        }
    }
}
