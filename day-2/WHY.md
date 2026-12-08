# WHY: Rich Model over Anemic Model

## What the anemic model looked like

```csharp
public class Quote
{
    public string Author { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
}
```

Public setters. No validation. Anyone anywhere in the codebase could write
`quote.Author = ""` and save it to the database without a single check firing.

## What the rich model gives you

Validation lives in one place — `Quote.Create(author, text, now)`. Every path
that creates a quote goes through this factory. It is physically impossible to
create a Quote with a blank author or a 5000-character text. The compiler
enforces it: there is no public constructor and no public setters.

The soft-delete flag (`IsDeleted`) means deleted quotes stay in the database.
Audit logs, analytics, and collection references all remain consistent. A hard
delete would leave orphan references in Collections.

## The specific bug the anemic model would have shipped

An import job reads quotes from an external CSV file and saves them directly:

```csharp
// anemic version — bypasses the endpoint
var quote = new Quote { Author = "", Text = row.Text };
await repo.AddAsync(quote, ct);
```

The endpoint validates author length. The import job does not. Blank authors
get written to the database silently. The API then returns them to clients who
display an empty author field.

With the rich model this is impossible:

```csharp
var result = Quote.Create("", row.Text, clock.UtcNow);
// result.IsSuccess == false — the object cannot be created
```

The validation is not in the endpoint. It is in the entity itself. Every caller
gets the same guarantee regardless of which code path they use.
