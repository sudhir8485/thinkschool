using QuotesApi.Models;
using QuotesApi.Repositories;

namespace QuotesApi.Extensions;

public static class EndpointExtensions
{
    public static WebApplication MapQuoteEndpoints(
        this WebApplication app)
    {
        var group = app.MapGroup("/api/quotes");

        // GET: /api/quotes?page=1&size=10
        group.MapGet("/", async (
            int? page,
            int? size,
            IQuoteRepository repo,
            CancellationToken ct) =>
        {
            int p = page ?? 1;
            int s = size ?? 10;

            var errors = new Dictionary<string, string[]>();

            if (p < 1)
                errors["page"] = ["Page must be greater than zero."];

            if (s < 1 || s > 100)
                errors["size"] = ["Size must be between 1 and 100."];

            if (errors.Count > 0)
                return Results.ValidationProblem(errors);

            var result = await repo.GetPagedAsync(p, s, ct);

            return Results.Ok(new
            {
                page = p,
                size = s,
                totalCount = result.TotalCount,
                items = result.Items
            });
        });

        // POST: /api/quotes
        group.MapPost("/", async (
            CreateQuoteRequest? request,
            IQuoteRepository repo,
            CancellationToken ct) =>
        {
            var errors = new Dictionary<string, string[]>();

            if (string.IsNullOrWhiteSpace(request?.Author))
                errors["author"] = ["Author is required."];

            if (string.IsNullOrWhiteSpace(request?.Text))
                errors["text"] = ["Quote text is required."];

            if (!string.IsNullOrWhiteSpace(request?.Author)
                && request.Author.Length > 100)
                errors["author"] = ["Author cannot exceed 100 characters."];

            if (!string.IsNullOrWhiteSpace(request?.Text)
                && request.Text.Length > 1000)
                errors["text"] = ["Quote cannot exceed 1000 characters."];

            if (errors.Count > 0)
                return Results.ValidationProblem(errors);

            var quote = new Quote
            {
                Author = request!.Author!.Trim(),
                Text = request.Text!.Trim()
            };

            var created = await repo.AddAsync(quote, ct);

            return Results.Created(
                $"/api/quotes/{created.Id}", created);
        });

        // GET: /api/quotes/{id}
        group.MapGet("/{id:int}", async (
            int id,
            IQuoteRepository repo,
            CancellationToken ct) =>
        {
            var quote = await repo.GetByIdAsync(id, ct);

            return quote is null
                ? Results.NotFound()
                : Results.Ok(quote);
        });

        // DELETE: /api/quotes/{id}
        group.MapDelete("/{id:int}", async (
            int id,
            IQuoteRepository repo,
            ICollectionRepository collectionRepo,
            CancellationToken ct) =>
        {
            if (await collectionRepo.IsQuoteInUseAsync(id, ct))
                return Results.Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Quote is in use",
                    detail: "Remove the quote from its collections before deleting it.");

            var deleted = await repo.DeleteAsync(id, ct);

            return deleted
                ? Results.NoContent()
                : Results.NotFound();
        });

        return app;
    }
}