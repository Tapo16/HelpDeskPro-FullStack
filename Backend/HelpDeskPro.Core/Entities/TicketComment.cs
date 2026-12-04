using System;
using System.Collections.Generic;
using System.Text;

namespace HelpDeskPro.Core.Entities
{
    public class TicketComment
    {
        // Primary Key
        public int CommentId { get; set; }

        // Foreign Keys
        public int TicketId { get; set; }

        public int UserId { get; set; }

        // Comment Information
        public string CommentText { get; set; } = string.Empty;

        // Date Information
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties

        // Related Ticket
        public Ticket Ticket { get; set; } = null!;

        // User who wrote the comment
        public User User { get; set; } = null!;

    }
}