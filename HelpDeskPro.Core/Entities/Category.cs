using System;
using System.Collections.Generic;
using System.Text;

namespace HelpDeskPro.Core.Entities
{
    public class Category
    {
        // Primary Key
        public int CategoryId { get; set; }

        // Category Information
        public string CategoryName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation Property
        public ICollection<Ticket> Tickets { get; set; }
            = new List<Ticket>();
    }
}
