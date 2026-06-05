using System;

namespace TicketManagementSystem
{
    class Ticket
    {
        public string Type { get; }
        public string Description { get; }

        public Ticket(string type, string description)
        {
            Type = type;
            Description = description;
        }
    }

    abstract class TicketHandler
    {
        private TicketHandler _nextHandler;

        public TicketHandler SetNext(TicketHandler handler)
        {
            _nextHandler = handler;
            return handler;
        }

        public virtual void HandleRequest(Ticket ticket)
        {
            if (_nextHandler != null)
            {
                _nextHandler.HandleRequest(ticket);
            }
            else
            {
                Console.WriteLine($"[Error] Denied: {ticket.Description}");
            }
        }
    }

    class TechnicalHandler : TicketHandler
    {
        public override void HandleRequest(Ticket ticket)
        {
            if (ticket.Type.Equals("Technical", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"[Tech] Done: {ticket.Description}");
            }
            else
            {
                base.HandleRequest(ticket);
            }
        }
    }

    class BillingHandler : TicketHandler
    {
        public override void HandleRequest(Ticket ticket)
        {
            if (ticket.Type.Equals("Billing", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"[Billing] Done: {ticket.Description}");
            }
            else
            {
                base.HandleRequest(ticket);
            }
        }
    }

    class Program
    {
        static void Main()
        {
            TicketHandler technical = new TechnicalHandler();
            TicketHandler billing = new BillingHandler();

            technical.SetNext(billing);

            Ticket[] tickets = new Ticket[]
            {
                new Ticket("Technical", "App crash"),
                new Ticket("Billing", "Refund error"),
                new Ticket("General", "Password reset")
            };

            foreach (var ticket in tickets)
            {
                technical.HandleRequest(ticket);
            }

            Console.ReadLine();
        }
    }
}