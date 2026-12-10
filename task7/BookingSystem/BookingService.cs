namespace BookingSystem;

public enum BookingStatus
{
    Confirmed,
    PaymentFailed
}

public sealed record BookingRequest(
    int EventId,
    string CustomerEmail,
    int SeatsCount,
    decimal PricePerSeat);

public sealed record Booking(
    Guid Id,
    int EventId,
    string CustomerEmail,
    int SeatsCount,
    decimal TotalAmount,
    DateTimeOffset CreatedAt,
    BookingStatus Status);

public interface IEventRepository
{
    bool Exists(int eventId);
    int GetAvailableSeats(int eventId);
    void ReserveSeats(int eventId, int seatsCount);
    void ReleaseSeats(int eventId, int seatsCount);
}

public interface IBookingRepository
{
    void Save(Booking booking);
}

public interface IPaymentService
{
    bool Charge(string customerEmail, decimal amount);
}

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}

public interface IBookingIdGenerator
{
    Guid Create();
}

public sealed class BookingService
{
    private readonly IEventRepository _repoSobytiy;
    private readonly IBookingRepository _repoBronirovaniy;
    private readonly IPaymentService _servisOplaty;
    private readonly IClock _chasy;
    private readonly IBookingIdGenerator _generatorId;

    public BookingService(
        IEventRepository eventRepository,
        IBookingRepository bookingRepository,
        IPaymentService paymentService,
        IClock clock,
        IBookingIdGenerator idGenerator)
    {
        _repoSobytiy = eventRepository ?? throw new ArgumentNullException(nameof(eventRepository));
        _repoBronirovaniy = bookingRepository ?? throw new ArgumentNullException(nameof(bookingRepository));
        _servisOplaty = paymentService ?? throw new ArgumentNullException(nameof(paymentService));
        _chasy = clock ?? throw new ArgumentNullException(nameof(clock));
        _generatorId = idGenerator ?? throw new ArgumentNullException(nameof(idGenerator));
    }

    public Booking CreateBooking(BookingRequest request)
    {
        ProveritZapros(request);

        if (!_repoSobytiy.Exists(request.EventId))
            throw new InvalidOperationException($"Meropriyatie #{request.EventId} ne sushchestvuet");

        int svobodnoMest = _repoSobytiy.GetAvailableSeats(request.EventId);
        if (svobodnoMest < request.SeatsCount)
            throw new InvalidOperationException(
                $"Nedostatochno mest dlya meropriyatiya #{request.EventId}: svobodno {svobodnoMest}, nuzhno {request.SeatsCount}");

        decimal itogoSumma = request.SeatsCount * request.PricePerSeat;
        Guid nomerBroni = _generatorId.Create();
        DateTimeOffset vremyaSozdaniya = _chasy.UtcNow;

        _repoSobytiy.ReserveSeats(request.EventId, request.SeatsCount);

        bool oplataProshla;
        try
        {
            oplataProshla = _servisOplaty.Charge(request.CustomerEmail, itogoSumma);
        }
        catch
        {
            _repoSobytiy.ReleaseSeats(request.EventId, request.SeatsCount);
            throw;
        }

        if (!oplataProshla)
        {
            _repoSobytiy.ReleaseSeats(request.EventId, request.SeatsCount);

            var neudachnayaBron = new Booking(
                nomerBroni,
                request.EventId,
                request.CustomerEmail,
                request.SeatsCount,
                itogoSumma,
                vremyaSozdaniya,
                BookingStatus.PaymentFailed);

            _repoBronirovaniy.Save(neudachnayaBron);
            return neudachnayaBron;
        }

        var podtverzhdennayaBron = new Booking(
            nomerBroni,
            request.EventId,
            request.CustomerEmail,
            request.SeatsCount,
            itogoSumma,
            vremyaSozdaniya,
            BookingStatus.Confirmed);

        _repoBronirovaniy.Save(podtverzhdennayaBron);
        return podtverzhdennayaBron;
    }

    private static void ProveritZapros(BookingRequest zapros)
    {
        ArgumentNullException.ThrowIfNull(zapros);

        if (zapros.EventId <= 0)
            throw new ArgumentOutOfRangeException(nameof(zapros.EventId), "Id meropriyatiya dolzhen byt bolshe nulya");

        if (string.IsNullOrWhiteSpace(zapros.CustomerEmail) || !zapros.CustomerEmail.Contains('@'))
            throw new ArgumentException("Email klienta dolzhen byt ne pustym i soderzhat @", nameof(zapros.CustomerEmail));

        if (zapros.SeatsCount < 1 || zapros.SeatsCount > 10)
            throw new ArgumentOutOfRangeException(nameof(zapros.SeatsCount), "Kolichestvo mest dolzhno byt ot 1 do 10");

        if (zapros.PricePerSeat <= 0)
            throw new ArgumentOutOfRangeException(nameof(zapros.PricePerSeat), "Cena mesta dolzhna byt bolshe nulya");
    }
}
