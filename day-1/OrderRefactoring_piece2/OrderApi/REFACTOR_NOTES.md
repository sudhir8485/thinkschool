# Refactor Notes

I went through the legacy `OrderController.cs` file before making any
changes. Although the file name says "Controller", the legacy version is
an ASP.NET Core Minimal API route handler registered with `MapPost`.
Most order-related work is handled inside one large handler method.
There are also repeated parts and mistakes that could cause problems
when the API runs.

I have listed the issues I noticed below, along with what I think should
be changed.

## Problems I Found

### 1. The POST handler is too long

The method mapped to `POST /api/orders` handles almost everything, from
checking the request to saving data in the database. It is difficult to
follow all the steps in one place. I think it would be better to move
the work into smaller services.

### 2. Too much work is handled by the endpoint handler

The Minimal API handler is doing database work, checking input,
calculating prices and preparing responses. These things should not all
be handled in the same place. I plan to move order rules into a service
and database operations into a repository.

### 3. The database context is created inside the handler

The handler creates the database context by itself instead of getting
it from the application. This makes the data access difficult to
replace in tests. I would provide the context through dependency
injection to a repository.

### 4. Empty catch blocks hide errors

There are four catch blocks that do not contain anything. If something
goes wrong, the error is simply ignored. This will make it difficult to
find the actual problem. I will remove unnecessary catches and handle
expected errors explicitly; unexpected errors should be logged by the
application's exception handler.

### 5. The method returns object

The return type is `object`, so it is not clear what the API response
will contain. I would create a response model with clearly defined
properties.

### 6. Request data is checked manually

The code uses `JsonElement` and checks each property one by one. This
makes the validation code longer. Using a request model with proper
validation would make this part easier to manage.

### 7. There may be a null reference problem with the address

The code directly accesses the address and ZIP code using
`GetProperty()`. If the address or ZIP code is missing, an exception can
occur. These values should be checked before accessing them.

### 8. The for loop has an indexing mistake

The condition is `j <= lineItems.Count`. Since list indexes start at
zero, the loop can try to access an index that is outside the list. I
would change the condition to `j < lineItems.Count` or use a `foreach`
loop.

### 9. Database operations are synchronous

Methods like `ToList()`, `Count()` and `SaveChanges()` are used instead
of their async versions. This can block the request while waiting for
the database. I plan to use methods like `ToListAsync()` and
`SaveChangesAsync()`.

### 10. The POST handler is not actually async

The handler is not marked with `async`, and there is no use of `await`.
All database operations are currently synchronous. I will make the
service and repository operations asynchronous and pass cancellation
tokens through them.

### 11. The tax variable is also used for discounts

The `tax` variable is used to store coupon discounts as well as tax
amounts. This makes the calculation confusing. I would use a separate
variable for the discount.

### 12. Coupon logic is inside the endpoint handler

The coupon codes `SAVE10` and `SAVE20` are checked directly inside the
POST handler. If more coupon codes are added later, this section will
become harder to manage. It would be better to keep this logic in a
separate service.

### 13. New items are not added when an existing order is updated

When an existing order is found, its total is increased, but the new
items are not added to the order lines. This can create a difference
between the order total and its actual items. Both should be updated
properly.

### 14. The saved total and returned total may be different

The existing-order section updates the total in a different way from the
new-order section. The response may show a total that does not match the
value saved in the database. The calculation should be handled
consistently.

### 15. The grandTotal value is changed after saving

Later in the code, `grandTotal` is reduced by 5 for items with a
quantity greater than 10. But the order has already been saved by that
point. This means the response can show a different amount from the
database.

### 16. Tax and shipping calculations are mixed with other endpoint logic

The POST handler itself decides the tax and shipping amounts. These
calculations would be easier to understand and test if they were handled
separately in the order service.

### 17. All customer orders are loaded just to count them

The code uses `ToList()` to get all orders for a customer, but it only
needs the number of orders. There is no need to load every record.
`CountAsync()` can be used instead.

### 18. Database entities are included in the response

The recent orders are returned directly from the database. It is better
to return only the information that the API actually needs. I would
create a response model for this.

### 19. The code always checks order ID 1

There is a hard-coded `Find(1)` in the handler. This means the same
order is checked every time, even when a different order is being
created. This code should be removed or updated to use the correct order
ID.

### 20. SaveChanges is called more than once

The code saves the order first and then saves the order items
separately. If the second save fails, the order may be saved without all
its items. I would save related changes together and use a transaction
where needed.

### 21. Some variable names are confusing

Names like `x`, `j`, `ll`, `old` and `one` do not explain what the
variables are used for. Using names that describe their purpose would
make the code easier to read.

### 22. Some code is repeated

There are several places where similar validation checks and error
responses are written again. This makes the method longer than
necessary. I would try to reuse common validation and error-handling
logic.

### 23. All model classes are in the endpoint file

The `LooseLine`, `OrderRow`, `OrderLineRow` and `OldOrderDbContext`
classes are all written inside the file that maps the endpoint. Keeping
everything in one file makes the project difficult to organize. I would
move these classes into separate files.

### 24. There are no tests

There were no unit or integration tests for the legacy handler when I
started the refactor. That made it difficult to check whether order
creation, calculations and validation worked correctly. I added tests
for these behaviors as part of the refactor.

------------------------------------------------------------------------

## My Plan

I don't want to change everything at once. I will work on it step by
step:

1.  Create separate request and response models.
2.  Fix the address validation and other input-related problems.
3.  Correct the loop indexing mistake.
4.  Move order calculations and coupon logic into a service.
5.  Set up dependency injection for the database context.
6.  Change the database calls to async methods.
7.  Improve error handling so that errors are not silently ignored.
8.  Add unit tests and integration tests to check the changes.

## Final Observations

One thing I noticed is that the handler is using an InMemory
database. This is useful for testing, but it does not behave exactly
like a real relational database.

I also noticed that the empty catch blocks can hide important errors.
For example, the indexing mistake in the loop can cause an exception,
but the code does not report it properly.