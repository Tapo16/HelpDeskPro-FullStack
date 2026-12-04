using System;
using System.Collections.Generic;
using System.Text;

namespace HelpDeskPro.Core.Entities
{
    public class Ticket
    {
        // Primary Key
        public int TicketId { get; set; }

        // Ticket Information
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        // Foreign Keys
        public int CreatedBy { get; set; }

        public int? AssignedTo { get; set; }

        public int CategoryId { get; set; }

        public int PriorityId { get; set; }

        public int StatusId { get; set; }

        // Date Information
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties

        // User who created the ticket
        public User Creator { get; set; } = null!;

        // Support agent assigned to the ticket
        public User? Assignee { get; set; }

        // Ticket category
        public Category Category { get; set; } = null!;

        // Ticket priority
        public Priority Priority { get; set; } = null!;

        // Current ticket status
        public TicketStatus Status { get; set; } = null!;

        // Ticket comments
        public ICollection<TicketComment> Comments { get; set; }
            = new List<TicketComment>();
    }
}
