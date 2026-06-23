namespace Helpdesk.Models
{
    public enum UserRole
    {
        Client,
        SupportAgent
    }

    public enum TicketStatus
    {
        New,
        InProgress,
        Resolved,
        Closed
    }
    public enum TicketPriority
    { 
        Low,
        Medium, 
        High
    }


}
