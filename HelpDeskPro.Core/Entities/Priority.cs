using System;
using System.Collections.Generic;
using System.Text;

namespace HelpDeskPro.Core.Entities
{
    public class Priority
    {
        // Primary Key
        public int PriorityId { get; set; }

        // Priority Information
        public string PriorityName { get; set; } = string.Empty;

        public string? Description { get; set; }

        // Navigation Property
        public ICollection<Ticket> Tickets { get; set; }
            = new List<Ticket>();
    }
}