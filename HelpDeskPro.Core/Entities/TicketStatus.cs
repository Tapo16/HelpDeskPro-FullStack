using System;
using System.Collections.Generic;
using System.Text;

namespace HelpDeskPro.Core.Entities
{
    public class TicketStatus
    {
        // Primary Key
        public int StatusId { get; set; }

        // Status Information
        public string StatusName { get; set; } = string.Empty;

        public string? Description { get; set; }

        // Navigation Property
        public ICollection<Ticket> Tickets { get; set; }
            = new List<Ticket>();
    }
}
