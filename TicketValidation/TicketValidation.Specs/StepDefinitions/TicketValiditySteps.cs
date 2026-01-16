using System;
using System.Globalization;
using TechTalk.SpecFlow;
using TicketValidation.Specs.Support;
using Xunit;

namespace TicketValidation.Specs.StepDefinitions;

[Binding]
public class TicketValiditySteps
{
    private readonly TicketContext _context;

    public TicketValiditySteps(TicketContext context)
    {
        _context = context;
    }

    [Given("the ticketing system knows about the \"(.*)\" event")]
    public void GivenTheTicketingSystemKnowsAboutTheEvent(string eventName)
    {
        _context.EventName = eventName;
        _context.Validator.EventName = eventName;
    }

    [Given("I purchased a ticket on (.*)")]
    public void GivenIPurchasedATicketOn(string purchaseDate)
    {
        var date = DateTime.Parse(purchaseDate, CultureInfo.InvariantCulture);
        _context.Ticket = new Ticket(date);
    }

    [Given("the ticket is valid for (.*) days")]
    public void GivenTheTicketIsValidForDays(int validityDays)
    {
        EnsureTicket();
        _context.Ticket = _context.Ticket! with { ValidityPeriod = TimeSpan.FromDays(validityDays) };
    }

    [Given("the ticket has been cancelled")]
    public void GivenTheTicketHasBeenCancelled()
    {
        EnsureTicket();
        _context.Ticket = _context.Ticket! with { IsCancelled = true };
    }

    [When("I attempt to enter on (.*)")]
    public void WhenIAttemptToEnterOn(string entryDate)
    {
        EnsureTicket();
        var date = DateTime.Parse(entryDate, CultureInfo.InvariantCulture);
        _context.Result = _context.Validator.Validate(_context.Ticket!, date);
    }

    [Then("the ticket should be (valid|invalid)")]
    public void ThenTheTicketShouldBeStatus(string status)
    {
        EnsureResult();
        var expected = status.Equals("valid", StringComparison.OrdinalIgnoreCase);
        Assert.Equal(expected, _context.Result!.IsValid);
    }

    [Then("I should see the message \"(.*)\"")]
    public void ThenIShouldSeeTheMessage(string message)
    {
        EnsureResult();
        Assert.Equal(message, _context.Result!.Message);
    }

    private void EnsureTicket()
    {
        if (_context.Ticket is null)
        {
            throw new InvalidOperationException("No ticket has been created yet. Make sure the Given steps ran.");
        }
    }

    private void EnsureResult()
    {
        if (_context.Result is null)
        {
            throw new InvalidOperationException("No validation has been performed yet. Run the When step first.");
        }
    }
}
