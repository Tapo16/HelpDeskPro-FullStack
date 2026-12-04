using System;
using System.Collections.Generic;
using System.Text;

namespace HelpDeskPro.Core.Entities
{
    public class User
    {
        // Primary Key
        public int UserId { get; set; }

        // User Information
        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Key
        public int RoleId { get; set; }

        // Navigation Property
        public Role Role { get; set; } = null!;

        // Tickets created by this user
        public ICollection<Ticket> CreatedTickets { get; set; }
            = new List<Ticket>();

        // Tickets assigned to this user
        public ICollection<Ticket> AssignedTickets { get; set; }
            = new List<Ticket>();

        // Comments written by this user
        public ICollection<TicketComment> Comments { get; set; }
            = new List<TicketComment>();
    }
}
