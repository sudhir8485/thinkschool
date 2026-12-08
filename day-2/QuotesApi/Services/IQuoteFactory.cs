using QuotesApi.Models;

namespace QuotesApi.Services;

public interface IQuoteFactory
{
    Quote Create(string author, string text);
}

public sealed class QuoteFactory(IClock clock) : IQuoteFactory
{
    public Quote Create(string author, string text) =>
        new() { Author = author, Text = text, CreatedAt = clock.UtcNow };
}
