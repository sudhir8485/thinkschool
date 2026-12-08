using QuotesApi.Services;

namespace Tests.Domain;

public class ClockTests
{
    [Fact]
    public void QuoteFactory_uses_clock_time_not_system_time()
    {
        var frozen = new DateTimeOffset(2026, 1, 1, 10, 0, 0, TimeSpan.Zero);
        var quote = new QuoteFactory(new FakeClock(frozen)).Create("Marcus Aurelius", "You have power over your mind.");

        Assert.Equal(frozen, quote.CreatedAt);
    }
}
