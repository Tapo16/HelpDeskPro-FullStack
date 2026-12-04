using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HelpDeskPro.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261203021945_SeedInitialMasterData : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "RoleNmae",
            table: "Roles",
            newName: "RoleName");

        migrationBuilder.InsertData(
            table: "Categories",
            columns: new[] { "CategoryId", "CategoryName", "Description", "IsActive" },
            values: new object[,]
            {
                { 1, "Hardware", "Hardware-related issues", true },
                { 2, "Software", "Software-related issues", true },
                { 3, "Network", "Network and connectivity issues", true },
                { 4, "Access & Accounts", "Login and account access issues", true },
                { 5, "Other", "Other technical issues", true }
            });

        migrationBuilder.InsertData(
            table: "Priorities",
            columns: new[] { "PriorityId", "Description", "PriorityName" },
            values: new object[,]
            {
                { 1, "Low priority issue", "Low" },
                { 2, "Medium priority issue", "Medium" },
                { 3, "High priority issue", "High" },
                { 4, "Critical issue requiring immediate attention", "Critical" }
            });

        migrationBuilder.InsertData(
            table: "Roles",
            columns: new[] { "RoleId", "Description", "RoleName" },
            values: new object[,]
            {
                { 1, "System Administrator", "Admin" },
                { 2, "Handles and resolves support tickets", "Support Agent" },
                { 3, "Creates and tracks support tickets", "Employee" }
            });

        migrationBuilder.InsertData(
            table: "TicketStatuses",
            columns: new[] { "StatusId", "Description", "StatusName" },
            values: new object[,]
            {
                { 1, "Newly created ticket", "Open" },
                { 2, "Ticket is being handled", "In Progress" },
                { 3, "Waiting for additional user information", "Waiting for User" },
                { 4, "Issue has been resolved", "Resolved" },
                { 5, "Ticket has been closed", "Closed" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Categories",
            keyColumn: "CategoryId",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Categories",
            keyColumn: "CategoryId",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Categories",
            keyColumn: "CategoryId",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Categories",
            keyColumn: "CategoryId",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Categories",
            keyColumn: "CategoryId",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "Priorities",
            keyColumn: "PriorityId",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Priorities",
            keyColumn: "PriorityId",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Priorities",
            keyColumn: "PriorityId",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Priorities",
            keyColumn: "PriorityId",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Roles",
            keyColumn: "RoleId",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Roles",
            keyColumn: "RoleId",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Roles",
            keyColumn: "RoleId",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "TicketStatuses",
            keyColumn: "StatusId",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "TicketStatuses",
            keyColumn: "StatusId",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "TicketStatuses",
            keyColumn: "StatusId",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "TicketStatuses",
            keyColumn: "StatusId",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "TicketStatuses",
            keyColumn: "StatusId",
            keyValue: 5);

        migrationBuilder.RenameColumn(
            name: "RoleName",
            table: "Roles",
            newName: "RoleNmae");
    }
}
