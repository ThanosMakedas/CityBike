using CityBike.Core;
using Moq;
using Xunit;

namespace CityBike.Tests;

public class BookingServiceTests
{
    private readonly Mock<IBikeRepository> _bikes = new();
    private readonly Mock<IUnlockClient> _unlockClient = new();
    private readonly BookingService _service;

    public BookingServiceTests()
    {
        _service = new BookingService(_bikes.Object, _unlockClient.Object);
    }

    [Fact]
    public void Book_ValidBike_UnlocksBikeExactlyOnce()
    {
        _bikes.Setup(b => b.GetById(1)).Returns(new Bike(1, "Available", 82));
        _unlockClient.Setup(u => u.Unlock(1)).Returns(true);

        BookingResult result = _service.Book(1);

        Assert.Equal(BookingResult.Unlocked, result);
        _unlockClient.Verify(u => u.Unlock(1), Times.Once());
    }

    [Fact]
    public void Book_UnknownBike_ReturnsBikeNotFoundAndDoesNotUnlock()
    {
        _bikes.Setup(b => b.GetById(99)).Returns((Bike?)null);

        BookingResult result = _service.Book(99);

        Assert.Equal(BookingResult.BikeNotFound, result);
        _unlockClient.Verify(u => u.Unlock(It.IsAny<int>()), Times.Never());
    }

    [Fact]
    public void Book_BookedBike_ReturnsBikeNotAvailableAndDoesNotUnlock()
    {
        _bikes.Setup(b => b.GetById(2)).Returns(new Bike(2, "Booked", 64));

        BookingResult result = _service.Book(2);

        Assert.Equal(BookingResult.BikeNotAvailable, result);
        _unlockClient.Verify(u => u.Unlock(It.IsAny<int>()), Times.Never());
    }

    [Fact]
    public void Book_LowBattery_ReturnsBatteryTooLowAndDoesNotUnlock()
    {
        _bikes.Setup(b => b.GetById(3)).Returns(new Bike(3, "Available", 9));

        BookingResult result = _service.Book(3);

        Assert.Equal(BookingResult.BatteryTooLow, result);
        _unlockClient.Verify(u => u.Unlock(It.IsAny<int>()), Times.Never());
    }

    [Fact]
    public void Book_BatteryExactlyAtLimit_UnlocksBike()
    {
        _bikes.Setup(b => b.GetById(3)).Returns(new Bike(3, "Available", 10));
        _unlockClient.Setup(u => u.Unlock(3)).Returns(true);

        BookingResult result = _service.Book(3);

        Assert.Equal(BookingResult.Unlocked, result);
    }

    [Fact]
    public void Book_UnlockFails_ReturnsUnlockFailed()
    {
        _bikes.Setup(b => b.GetById(1)).Returns(new Bike(1, "Available", 82));
        _unlockClient.Setup(u => u.Unlock(1)).Returns(false);

        BookingResult result = _service.Book(1);

        Assert.Equal(BookingResult.UnlockFailed, result);
    }

    // Steg 5
    // B5 blev rött. Med <= räknas 10 procent som för lite batteri. B5 testar exakt
    // 10 procent, så bara det testet märkte ändringen.

    // Kontrollfrågor
    //
    // 1. Vilka rader i ditt första test styr vad ett beroende svarar, och vilken rad
    // kontrollerar att något anropades?
    // Svar: De två raderna med Setup styr vad beroendena svarar. Raden med Verify
    // kontrollerar att Unlock anropades en gång.
    //
    // 2. Varför verifierar du att Unlock aldrig anropades i B2 till B4, och inte bara
    // att resultatet blev rätt?
    // Svar: Resultatet kan vara rätt fast koden ändå låser upp en cykel. Det vore ett
    // allvarligt fel, och det syns bara med Verify.
    //
    // 3. Skulle du mocka PriceCalculator i ett test av en klass som använder den? Motivera.
    // Svar: Nej. PriceCalculator är en enkel klass utan beroenden, den är snabb och ger
    // alltid samma svar. Man mockar bara beroenden som databasen eller styrenheten.
}
