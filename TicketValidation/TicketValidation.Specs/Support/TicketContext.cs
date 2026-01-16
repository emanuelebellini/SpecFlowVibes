namespace TicketValidation.Specs.Support;

public class TicketContext
{
    public string EventName { get; set; } = string.Empty;
    public Ticket? Ticket { get; set; }
    public TicketValidationResult? Result { get; set; }
    public TicketValidator Validator { get; } = new();
}
