using System;

namespace TicketValidation.Specs.Support;

public record Ticket(DateTime PurchaseDate)
{
    public TimeSpan ValidityPeriod { get; init; } = TimeSpan.FromDays(1);
    public bool IsCancelled { get; init; }
}

public record TicketValidationResult(bool IsValid, string Message);

public class TicketValidator
{
    public string EventName { get; set; } = string.Empty;

    public TicketValidationResult Validate(Ticket ticket, DateTime entryDate)
    {
        if (ticket is null)
        {
            throw new ArgumentNullException(nameof(ticket));
        }

        if (ticket.IsCancelled)
        {
            return new TicketValidationResult(false, "Ticket was cancelled.");
        }

        if (entryDate < ticket.PurchaseDate)
        {
            return new TicketValidationResult(false, "Ticket cannot be used before purchase.");
        }

        var expiryDate = ticket.PurchaseDate.Add(ticket.ValidityPeriod);
        if (entryDate > expiryDate)
        {
            return new TicketValidationResult(false, $"Ticket expired on {expiryDate:yyyy-MM-dd}.");
        }

        var eventSuffix = string.IsNullOrWhiteSpace(EventName)
            ? string.Empty
            : $" to {EventName}";

        return new TicketValidationResult(true, $"Ticket is valid for entry{eventSuffix}.");
    }
}
