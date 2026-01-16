# Ticket validation SpecFlow sample

This sample shows a behaviour-driven development (BDD) scenario for checking event ticket validity using [SpecFlow](https://specflow.org/).

## Project structure

- `TicketValidation.sln` – solution file that groups the specification project.
- `TicketValidation.Specs` – SpecFlow project containing the feature file, step definitions, and supporting domain code.
  - `Features/TicketValidity.feature` – the Gherkin specification that drives the behaviour.
  - `StepDefinitions/TicketValiditySteps.cs` – the glue code that binds Gherkin steps to C# methods.
  - `Support` – lightweight domain classes used by the step definitions.

## Running the specifications

1. Ensure the [.NET 8.0 SDK](https://dotnet.microsoft.com/download) is installed.
2. Restore packages and execute the SpecFlow scenarios with xUnit:

   ```bash
   dotnet test TicketValidation/TicketValidation.sln
   ```

The scenarios cover both the date-based validity window and a cancellation case to illustrate how different business rules can be exercised through BDD.
