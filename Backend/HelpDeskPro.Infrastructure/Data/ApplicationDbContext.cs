
using HelpDeskPro.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskPro.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Database Tables
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Priority> Priorities { get; set; }
        public DbSet<TicketStatus> TicketStatuses { get; set; }
        public DbSet<TicketComment> TicketComments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =====================================
            // 1. PRIMARY KEYS
            // =====================================

            modelBuilder.Entity<User>()
                .HasKey(u => u.UserId);

            modelBuilder.Entity<Role>()
                .HasKey(r => r.RoleId);

            modelBuilder.Entity<Ticket>()
                .HasKey(t => t.TicketId);

            modelBuilder.Entity<Category>()
                .HasKey(c => c.CategoryId);

            modelBuilder.Entity<Priority>()
                .HasKey(p => p.PriorityId);

            modelBuilder.Entity<TicketStatus>()
                .HasKey(s => s.StatusId);

            modelBuilder.Entity<TicketComment>()
                .HasKey(tc => tc.CommentId);


            // =====================================
            // 2. ROLE - USER (ONE-TO-MANY)
            // =====================================

            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);


            // =====================================
            // 3. USER - CREATED TICKETS
            // =====================================

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Creator)
                .WithMany(u => u.CreatedTickets)
                .HasForeignKey(t => t.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);


            // =====================================
            // 4. USER - ASSIGNED TICKETS
            // =====================================

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Assignee)
                .WithMany(u => u.AssignedTickets)
                .HasForeignKey(t => t.AssignedTo)
                .OnDelete(DeleteBehavior.Restrict);


            // =====================================
            // 5. CATEGORY - TICKETS
            // =====================================

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Category)
                .WithMany(c => c.Tickets)
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);


            // =====================================
            // 6. PRIORITY - TICKETS
            // =====================================

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Priority)
                .WithMany(p => p.Tickets)
                .HasForeignKey(t => t.PriorityId)
                .OnDelete(DeleteBehavior.Restrict);


            // =====================================
            // 7. STATUS - TICKETS
            // =====================================

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Status)
                .WithMany(s => s.Tickets)
                .HasForeignKey(t => t.StatusId)
                .OnDelete(DeleteBehavior.Restrict);


            // =====================================
            // 8. TICKET - TICKET COMMENTS
            // =====================================

            modelBuilder.Entity<TicketComment>()
                .HasOne(tc => tc.Ticket)
                .WithMany(t => t.Comments)
                .HasForeignKey(tc => tc.TicketId)
                .OnDelete(DeleteBehavior.Cascade);


            // =====================================
            // 9. USER - TICKET COMMENTS
            // =====================================

            modelBuilder.Entity<TicketComment>()
                .HasOne(tc => tc.User)
                .WithMany(u => u.Comments)
                .HasForeignKey(tc => tc.UserId)
                .OnDelete(DeleteBehavior.Restrict);



            // =====================================
            // 10. SEED INITIAL MASTER DATA
            // =====================================

            // Roles
            modelBuilder.Entity<Role>().HasData(
                new Role
                {
                    RoleId = 1,
                    RoleName = "Admin",
                    Description = "System Administrator"
                },
                new Role
                {
                    RoleId = 2,
                    RoleName = "Support Agent",
                    Description = "Handles and resolves support tickets"
                },
                new Role
                {
                    RoleId = 3,
                    RoleName = "Employee",
                    Description = "Creates and tracks support tickets"
                }
            );

            // Categories
            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    CategoryId = 1,
                    CategoryName = "Hardware",
                    Description = "Hardware-related issues",
                    IsActive = true
                },
                new Category
                {
                    CategoryId = 2,
                    CategoryName = "Software",
                    Description = "Software-related issues",
                    IsActive = true
                },
                new Category
                {
                    CategoryId = 3,
                    CategoryName = "Network",
                    Description = "Network and connectivity issues",
                    IsActive = true
                },
                new Category
                {
                    CategoryId = 4,
                    CategoryName = "Access & Accounts",
                    Description = "Login and account access issues",
                    IsActive = true
                },
                new Category
                {
                    CategoryId = 5,
                    CategoryName = "Other",
                    Description = "Other technical issues",
                    IsActive = true
                }
            );

            // Priorities
            modelBuilder.Entity<Priority>().HasData(
                new Priority
                {
                    PriorityId = 1,
                    PriorityName = "Low",
                    Description = "Low priority issue"
                },
                new Priority
                {
                    PriorityId = 2,
                    PriorityName = "Medium",
                    Description = "Medium priority issue"
                },
                new Priority
                {
                    PriorityId = 3,
                    PriorityName = "High",
                    Description = "High priority issue"
                },
                new Priority
                {
                    PriorityId = 4,
                    PriorityName = "Critical",
                    Description = "Critical issue requiring immediate attention"
                }
            );

            // Ticket Statuses
            modelBuilder.Entity<TicketStatus>().HasData(
                new TicketStatus
                {
                    StatusId = 1,
                    StatusName = "Open",
                    Description = "Newly created ticket"
                },
                new TicketStatus
                {
                    StatusId = 2,
                    StatusName = "In Progress",
                    Description = "Ticket is being handled"
                },
                new TicketStatus
                {
                    StatusId = 3,
                    StatusName = "Waiting for User",
                    Description = "Waiting for additional user information"
                },
                new TicketStatus
                {
                    StatusId = 4,
                    StatusName = "Resolved",
                    Description = "Issue has been resolved"
                },
                new TicketStatus
                {
                    StatusId = 5,
                    StatusName = "Closed",
                    Description = "Ticket has been closed"
                }
            );


        }
    }
}
