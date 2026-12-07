I want to create a deliberately bad-quality `OrderController.cs` file for an ASP.NET Core 10 Minimal API project using Entity Framework Core.

I am learning how to work with old and messy code, so I need one Minimal API `POST /api/orders` endpoint with different coding mistakes that is difficult to understand. Keep the requested filename `OrderController.cs`, but implement it as a Minimal API route handler: do not use `ControllerBase`, MVC attributes, or MVC controller registration.

Please include the following things:
1. The endpoint handler should be around 300 lines.
2. Put all order-related functionality inside a single `POST /api/orders` handler registered with `MapPost`.
3. Write database operations, validation, business logic, and API responses in the same method.
4. Include empty catch blocks that do nothing when an error occurs.
5. Use normal synchronous database methods instead of async EF Core methods.
6. Return object instead of creating proper response models.
7. Do not include any unit tests or integration tests.
8. Add some small bugs, like an off-by-one error and a possible null reference error.
9. Repeat some code and use confusing variable names.


Make the code look like an old project where the developer wrote everything in a hurry and never properly maintained it.

**Important:**
- Generate only the bad `OrderController.cs` code.
- Don't fix any mistakes.
- Don't refactor the code.
- Don't explain anything.
- Keep it compatible with ASP.NET Core 10 Minimal APIs.
- Save the file with the name `OrderController.cs`.

I will use this file to practice finding bugs and refactoring legacy code.