### What did Claude get right?

Claude successfully refactored the discount logic using the Strategy Design Pattern. It separated discount rules into individual classes and reduced the responsibility of the OrderService. This makes the code easier to maintain and allows new discount rules to be added with less modification to existing code.

### What bug or design issue would you have caught?

I did not identify a definite bug in Claude's implementation during my review. However, I would carefully verify the discount calculations, dependency injection configuration, and edge cases to ensure the existing order functionality remains unchanged.

### What time-consuming work did Copilot save?

Copilot saved time by generating test methods from simple comments. Instead of writing the entire test structure manually, I could focus more on understanding the test conditions, expected results, and assertions.

### Where was Copilot subtly wrong?

Copilot generated test cases based on my comments, which saved time. However, two generated test assertions expected the error message "Quantity must be positive", while the actual application returned "Order item at position 1 must have a positive quantity." This caused two tests to fail even though the application's validation logic was correct. I reviewed the service implementation, identified the mismatch, and corrected the assertions. This taught me to verify AI-generated tests against the actual application behavior instead of blindly trusting them.

### At 2 AM debugging production, which tool would you reach for first, and why?

I would reach for Claude Code first because it can investigate multiple files, trace application logic, and help identify the root cause of an issue. However, I would verify its findings using logs, tests, and debugging rather than blindly accepting its suggestions.

