using BookingSystem;

namespace BookingSystem.Tests;

[TestClass]
public sealed class BookingServiceTests
{
    private FakeEventRepository _feikSobytiya = null!;
    private FakeBookingRepository _feikBroni = null!;
    private FakePaymentService _feikOplata = null!;
    private FakeClock _feikChasy = null!;
    private FakeBookingIdGenerator _feikId = null!;
    private BookingService _servis = null!;

    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void Podgotovka()
    {
        _feikSobytiya = new FakeEventRepository
        {
            SobytieSushchestvuet = true,
            SvobodnykhMest = 20
        };
        _feikBroni = new FakeBookingRepository();
        _feikOplata = new FakePaymentService { RezultatOplaty = true };
        _feikChasy = new FakeClock { UtcNow = new DateTimeOffset(2026, 12, 18, 10, 30, 0, TimeSpan.Zero) };
        _feikId = new FakeBookingIdGenerator { SleduyushchiyId = Guid.Parse("11111111-1111-1111-1111-111111111111") };

        _servis = new BookingService(
            _feikSobytiya,
            _feikBroni,
            _feikOplata,
            _feikChasy,
            _feikId);
    }

    [TestMethod]
    public void CreateBooking_ValidRequestAndPaymentSucceeds_CreatesConfirmedBooking()
    {
        const string nazvanie = "Uspeshnoe bronirovanie";
        TestContext.WriteLine($"[TEST] {nazvanie}");

        var zapros = new BookingRequest(1, "user@example.com", 3, 1500m);

        var rezultat = _servis.CreateBooking(zapros);

        Assert.AreEqual(_feikId.SleduyushchiyId, rezultat.Id);
        Assert.AreEqual(1, rezultat.EventId);
        Assert.AreEqual("user@example.com", rezultat.CustomerEmail);
        Assert.AreEqual(3, rezultat.SeatsCount);
        Assert.AreEqual(4500m, rezultat.TotalAmount);
        Assert.AreEqual(_feikChasy.UtcNow, rezultat.CreatedAt);
        Assert.AreEqual(BookingStatus.Confirmed, rezultat.Status);

        Assert.AreEqual(1, _feikSobytiya.VyzovovRezerva);
        Assert.AreEqual(3, _feikSobytiya.PosledniyReserv);
        Assert.AreEqual(0, _feikSobytiya.VyzovovOsvobozhdeniya);

        Assert.AreEqual(1, _feikOplata.VyzovovSpisaniya);
        Assert.AreEqual(4500m, _feikOplata.PoslednyayaSumma);
        Assert.AreEqual("user@example.com", _feikOplata.PosledniyEmail);

        Assert.AreEqual(1, _feikBroni.SokhranennyeBroni.Count);
        Assert.AreEqual(rezultat, _feikBroni.SokhranennyeBroni[0]);

        TestContext.WriteLine(
            $"[RESULT] {nazvanie}: OK | Id={rezultat.Id}, Status={rezultat.Status}, " +
            $"Seats={rezultat.SeatsCount}, Total={rezultat.TotalAmount}, Reserved={_feikSobytiya.VyzovovRezerva}, " +
            $"Charged={_feikOplata.PoslednyayaSumma}, Saved={_feikBroni.SokhranennyeBroni.Count}");
    }

    [TestMethod]
    public void CreateBooking_PaymentFails_ReleasesReservedSeats()
    {
        const string nazvanie = "Otkaz oplaty";
        TestContext.WriteLine($"[TEST] {nazvanie}");

        _feikOplata.RezultatOplaty = false;
        var zapros = new BookingRequest(1, "user@example.com", 2, 1000m);

        var rezultat = _servis.CreateBooking(zapros);

        Assert.AreEqual(BookingStatus.PaymentFailed, rezultat.Status);
        Assert.AreEqual(2000m, rezultat.TotalAmount);
        Assert.AreEqual(1, _feikSobytiya.VyzovovRezerva);
        Assert.AreEqual(1, _feikSobytiya.VyzovovOsvobozhdeniya);
        Assert.AreEqual(2, _feikSobytiya.PosledniyOsvobozhdennyyReserv);
        Assert.AreEqual(1, _feikBroni.SokhranennyeBroni.Count);
        Assert.AreEqual(BookingStatus.PaymentFailed, _feikBroni.SokhranennyeBroni[0].Status);

        TestContext.WriteLine(
            $"[RESULT] {nazvanie}: OK | Status={rezultat.Status}, Total={rezultat.TotalAmount}, " +
            $"Reserved={_feikSobytiya.VyzovovRezerva}, Released={_feikSobytiya.VyzovovOsvobozhdeniya}, " +
            $"Saved={_feikBroni.SokhranennyeBroni.Count}");
    }

    [TestMethod]
    public void CreateBooking_PaymentThrowsException_ReleasesSeatsAndDoesNotSave()
    {
        const string nazvanie = "Isklyuchenie platezhnogo servisa";
        TestContext.WriteLine($"[TEST] {nazvanie}");

        _feikOplata.IsklyuchenieDlyaVybrosa = new InvalidOperationException("Upal shlyuz oplaty");
        var zapros = new BookingRequest(1, "user@example.com", 2, 1000m);

        var oshibka = Assert.Throws<InvalidOperationException>(() => _servis.CreateBooking(zapros));
        Assert.AreEqual("Upal shlyuz oplaty", oshibka.Message);

        Assert.AreEqual(1, _feikSobytiya.VyzovovRezerva);
        Assert.AreEqual(1, _feikSobytiya.VyzovovOsvobozhdeniya);
        Assert.AreEqual(2, _feikSobytiya.PosledniyOsvobozhdennyyReserv);
        Assert.AreEqual(0, _feikBroni.SokhranennyeBroni.Count);

        TestContext.WriteLine(
            $"[RESULT] {nazvanie}: OK | Ex={oshibka.GetType().Name}, Reserved={_feikSobytiya.VyzovovRezerva}, " +
            $"Released={_feikSobytiya.VyzovovOsvobozhdeniya}, Saved={_feikBroni.SokhranennyeBroni.Count}");
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(11)]
    [DataRow(100)]
    public void CreateBooking_InvalidSeatsCount_ThrowsArgumentOutOfRangeWithoutSideEffects(int kolichestvoMest)
    {
        string nazvanie = $"Validaciya SeatsCount={kolichestvoMest}";
        TestContext.WriteLine($"[TEST] {nazvanie}");

        var zapros = new BookingRequest(1, "user@example.com", kolichestvoMest, 500m);

        Assert.Throws<ArgumentOutOfRangeException>(() => _servis.CreateBooking(zapros));
        ProveritBezPobochnykhEffektov();

        TestContext.WriteLine($"[RESULT] {nazvanie}: OK | Ex=ArgumentOutOfRangeException, SideEffects=0");
    }

    [TestMethod]
    public void CreateBooking_EventDoesNotExist_ThrowsInvalidOperationWithoutSideEffects()
    {
        const string nazvanie = "Proverka dostupnosti: meropriyatie ne sushchestvuet";
        TestContext.WriteLine($"[TEST] {nazvanie}");

        _feikSobytiya.SobytieSushchestvuet = false;
        var zapros = new BookingRequest(99, "user@example.com", 2, 500m);

        Assert.Throws<InvalidOperationException>(() => _servis.CreateBooking(zapros));
        ProveritBezPobochnykhEffektov();

        TestContext.WriteLine($"[RESULT] {nazvanie}: OK | Ex=InvalidOperationException, SideEffects=0");
    }

    [TestMethod]
    public void CreateBooking_NotEnoughSeats_ThrowsInvalidOperationWithoutSideEffects()
    {
        const string nazvanie = "Proverka dostupnosti: malo mest";
        TestContext.WriteLine($"[TEST] {nazvanie}");

        _feikSobytiya.SvobodnykhMest = 1;
        var zapros = new BookingRequest(1, "user@example.com", 3, 500m);

        Assert.Throws<InvalidOperationException>(() => _servis.CreateBooking(zapros));
        ProveritBezPobochnykhEffektov();

        TestContext.WriteLine($"[RESULT] {nazvanie}: OK | Ex=InvalidOperationException, SideEffects=0");
    }

    [TestMethod]
    [DataRow(1, 100, 100)]
    [DataRow(2, 500, 1000)]
    [DataRow(3, 1250, 3750)]
    public void CreateBooking_CalculatesTotalAmountExpected(int kolichestvoMest, int cenaZaMesto, int ozhidaemyyItog)
    {
        string nazvanie = $"Raschet summy ({kolichestvoMest}x{cenaZaMesto})";
        TestContext.WriteLine($"[TEST] {nazvanie}");

        var zapros = new BookingRequest(1, "user@example.com", kolichestvoMest, cenaZaMesto);

        var rezultat = _servis.CreateBooking(zapros);

        Assert.AreEqual(ozhidaemyyItog, rezultat.TotalAmount);

        TestContext.WriteLine(
            $"[RESULT] {nazvanie}: OK | Total={rezultat.TotalAmount} (expected {ozhidaemyyItog})");
    }

    private void ProveritBezPobochnykhEffektov()
    {
        Assert.AreEqual(0, _feikSobytiya.VyzovovRezerva);
        Assert.AreEqual(0, _feikSobytiya.VyzovovOsvobozhdeniya);
        Assert.AreEqual(0, _feikOplata.VyzovovSpisaniya);
        Assert.AreEqual(0, _feikBroni.SokhranennyeBroni.Count);
    }

    private sealed class FakeEventRepository : IEventRepository
    {
        public bool SobytieSushchestvuet { get; set; }
        public int SvobodnykhMest { get; set; }
        public int VyzovovRezerva { get; private set; }
        public int VyzovovOsvobozhdeniya { get; private set; }
        public int PosledniyReserv { get; private set; }
        public int PosledniyOsvobozhdennyyReserv { get; private set; }

        public bool Exists(int eventId) => SobytieSushchestvuet;
        public int GetAvailableSeats(int eventId) => SvobodnykhMest;

        public void ReserveSeats(int eventId, int seatsCount)
        {
            VyzovovRezerva++;
            PosledniyReserv = seatsCount;
            SvobodnykhMest -= seatsCount;
        }

        public void ReleaseSeats(int eventId, int seatsCount)
        {
            VyzovovOsvobozhdeniya++;
            PosledniyOsvobozhdennyyReserv = seatsCount;
            SvobodnykhMest += seatsCount;
        }
    }

    private sealed class FakeBookingRepository : IBookingRepository
    {
        public List<Booking> SokhranennyeBroni { get; } = [];
        public void Save(Booking booking) => SokhranennyeBroni.Add(booking);
    }

    private sealed class FakePaymentService : IPaymentService
    {
        public bool RezultatOplaty { get; set; } = true;
        public Exception? IsklyuchenieDlyaVybrosa { get; set; }
        public int VyzovovSpisaniya { get; private set; }
        public decimal PoslednyayaSumma { get; private set; }
        public string? PosledniyEmail { get; private set; }

        public bool Charge(string customerEmail, decimal amount)
        {
            VyzovovSpisaniya++;
            PosledniyEmail = customerEmail;
            PoslednyayaSumma = amount;

            if (IsklyuchenieDlyaVybrosa is not null)
                throw IsklyuchenieDlyaVybrosa;

            return RezultatOplaty;
        }
    }

    private sealed class FakeClock : IClock
    {
        public DateTimeOffset UtcNow { get; set; }
    }

    private sealed class FakeBookingIdGenerator : IBookingIdGenerator
    {
        public Guid SleduyushchiyId { get; set; }
        public Guid Create() => SleduyushchiyId;
    }
}
