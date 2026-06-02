using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentResourcePortal.Migrations
{
    /// <inheritdoc />
    public partial class InitialSqliteCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    StudentId = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ResourceCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResourceCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SupportRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    StudentId = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    SupportCategory = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Message = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    PreferredContactMethod = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupportRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    LoginProvider = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudyTasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    UnitName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    DueDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Priority = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudyTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudyTasks_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentResources",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false),
                    ResourceType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    FileUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Author = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    DateUploaded = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IsFeatured = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessibilityNote = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentResources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentResources_ResourceCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "ResourceCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SavedResources",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    ResourceId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavedResources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SavedResources_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SavedResources_StudentResources_ResourceId",
                        column: x => x.ResourceId,
                        principalTable: "StudentResources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "c3b53f65-274e-4b68-b771-4828114cccd7", "daeba2ec-206b-463e-835e-76bba07bf7e0", "Admin", "ADMIN" },
                    { "d5e23654-20fa-40f4-b152-32a2202685ba", "d8fbd4cf-a87d-4686-b66e-f57a72e9679d", "Student", "STUDENT" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FullName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "StudentId", "TwoFactorEnabled", "UserName" },
                values: new object[] { "96362327-0cfc-4cc3-9a3d-c5a452ef38bb", 0, "a417643b-312c-4ea3-8cb0-35ba75704bb4", "admin@studentportal.com", true, "System Administrator", false, null, "ADMIN@STUDENTPORTAL.COM", "ADMIN@STUDENTPORTAL.COM", "AQAAAAIAAYagAAAAEMFeoVIlmXRVn+IHBS3J9Cak2j5TWPxww+BZZv0mRPPqRLEBH4iZCW2I0IHSQberLg==", null, false, "78b0ebc9-6330-4e31-82d8-6b8032dae6e7", "ADMIN001", false, "admin@studentportal.com" });

            migrationBuilder.InsertData(
                table: "ResourceCategories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Programming" },
                    { 2, "Database" },
                    { 3, "Web Development" },
                    { 4, "Project Management" },
                    { 5, "Academic Writing" },
                    { 6, "Career Support" },
                    { 7, "Student Wellbeing" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "c3b53f65-274e-4b68-b771-4828114cccd7", "96362327-0cfc-4cc3-9a3d-c5a452ef38bb" });

            migrationBuilder.InsertData(
                table: "StudentResources",
                columns: new[] { "Id", "AccessibilityNote", "Author", "CategoryId", "DateUploaded", "Description", "FileUrl", "ImageUrl", "IsFeatured", "ResourceType", "Title" },
                values: new object[,]
                {
                    { 1, "Screen reader friendly, verified contrasting colors, alt-text tags on tables, available as an auditory text file.", "Dr. Elizabeth Vance", 1, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "A comprehensive handbook covering basic C# syntax, data types, object-oriented concepts, and basic exception handling strategies for first-year IT students.", "https://learn.microsoft.com/en-us/dotnet/csharp/", "https://images.unsplash.com/photo-1515879218367-8466d910aaa4?w=500&auto=format&fit=crop&q=60", true, "Notes", "C# Programming Essentials Handbook" },
                    { 2, "Accessible text code snippets, high-contrast block highlighting, keyboard-navigable index tabs.", "Prof. Alan Turing", 1, new DateTime(2026, 2, 20, 0, 0, 0, 0, DateTimeKind.Utc), "Step-by-step guide outlining encapsulation, inheritance, polymorphism, and abstraction with real-world examples and interactive practice snippets.", "https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/tutorials/oop", "https://images.unsplash.com/photo-1607799279861-4dd421887fb3?w=500&auto=format&fit=crop&q=60", false, "Tutorial", "Object-Oriented Programming (OOP) Interactive Tutorial" },
                    { 3, "Accessible checkboxes, high-contrast, downloadable as printable screen-reader tagged PDF.", "Dr. Edgar F. Codd", 2, new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc), "A complete step-by-step walkthrough checklist to ensure your relational database design is in Third Normal Form (3NF) and fully optimized for primary keys.", "https://learn.microsoft.com/en-us/sql/relational-databases/databases/database-design", "https://images.unsplash.com/photo-1544383835-bda2bc66a55d?w=500&auto=format&fit=crop&q=60", true, "Checklist", "Database Normalization & Design Checklist" },
                    { 4, "All SQL table illustrations are described fully in text. Custom print-friendly CSS stylesheet included.", "Database Education Dept", 2, new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), "Quick reference guide containing common SQL queries like SELECT, JOINs, GROUP BY, subqueries, and relational set operations.", "https://www.w3schools.com/sql/", "https://images.unsplash.com/photo-1544383835-bda2bc66a55d?w=500&auto=format&fit=crop&q=60", false, "Notes", "SQL Queries & Command Reference Sheet" },
                    { 5, "Fully captioned video, downloadable transcription file, high contrast color coding.", "Jane Doe (Web Architect)", 3, new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Video tutorial showing how to build highly responsive, mobile-first layouts using Tailwind CSS grid layouts, breakpoints, flexbox, and custom configurations.", "https://tailwindcss.com", "https://images.unsplash.com/photo-1507238691740-187a5b1d37b8?w=500&auto=format&fit=crop&q=60", true, "Video", "Designing Responsive Grid Layouts with Tailwind CSS" },
                    { 6, "Fully captioned video, includes screen description overlays, accessible slide deck available.", "ITEC Academic Team", 3, new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), "Lecture recording exploring request routing, controller logic, Model binders, and Razor views rendering. Highly recommended for assignment preparation.", "https://learn.microsoft.com/en-us/aspnet/core/mvc/overview", "https://images.unsplash.com/photo-1531403009284-440f080d1e12?w=500&auto=format&fit=crop&q=60", false, "Video", "Understanding ASP.NET Core MVC Architecture Flow" },
                    { 7, "Spreadsheet templates structured with proper accessibility tags and sequential tab orders.", "Scrum Alliance Global", 4, new DateTime(2026, 1, 28, 0, 0, 0, 0, DateTimeKind.Utc), "A clean template for backlog grooming, sprint velocity calculation, task estimations, and automated Burndown charts for student team projects.", "https://www.scrum.org", "https://images.unsplash.com/photo-1531403009284-440f080d1e12?w=500&auto=format&fit=crop&q=60", false, "Template", "Agile Scrum Planning & Burndown Template" },
                    { 8, "Large print friendly font, dyslexia-friendly alternative stylesheet available, tested with NVDA screen reader.", "Academic Support Services", 5, new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Utc), "In-depth guide detailing scholarly writing principles, introduction-body-conclusion flow, formatting, and proper referencing rules for international students.", "https://apastyle.apa.org", "https://images.unsplash.com/photo-1456513080510-7bf3a84b82f8?w=500&auto=format&fit=crop&q=60", true, "Notes", "University Essay Structure & APA 7 Referencing Guide" },
                    { 9, "No complex table layouts or floating graphics. Structured using simple clean H1, H2 headers for easy reading.", "Career Mentorship Service", 6, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Optimized, simple Word documents and layouts designed to pass Applicant Tracking Systems (ATS) for graduate roles and internship entries.", "https://www.seek.com.au", "https://images.unsplash.com/photo-1586281380349-632531db7ed4?w=500&auto=format&fit=crop&q=60", false, "Template", "Professional Resume & Cover Letter Starter Kits" },
                    { 10, "Simple language support, numbered list configuration, optimized reading contrast ratios.", "HR Advising Network", 6, new DateTime(2026, 3, 14, 0, 0, 0, 0, DateTimeKind.Utc), "A list of sample questions, structural frameworks (like the STAR method), and personal tips to practice before job interviews.", "https://leetcode.com", "https://images.unsplash.com/photo-1586281380349-632531db7ed4?w=500&auto=format&fit=crop&q=60", false, "Checklist", "Behavioral & Tech Interview Practice Checklist" },
                    { 11, "Features calming low-intensity high contrast color palette, includes download option for narrated relaxing audio guides.", "Wellbeing Counselling Center", 7, new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Utc), "Self-care workbook loaded with relaxing mindfulness exercises, mental wellness strategies, and hotlines for students facing crisis.", "https://www.headspace.com", "https://images.unsplash.com/photo-1506126613408-eca07ce68773?w=500&auto=format&fit=crop&q=60", true, "Notes", "Managing Stress, Exam Anxiety & Mindfulness Exercises" },
                    { 12, "Highly structured tab-ordered matrix, fully scalable without loss of readability.", "Student Wellbeing Advisor", 7, new DateTime(2026, 2, 28, 0, 0, 0, 0, DateTimeKind.Utc), "A customizable weekly schedule tracker to help international students allocate balanced hours for lectures, study, wellness, sleep, and part-time shifts.", "https://calendar.google.com", "https://images.unsplash.com/photo-1506126613408-eca07ce68773?w=500&auto=format&fit=crop&q=60", false, "Template", "Balanced Study, Life & Part-Time Work Schedule Planner" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SavedResources_ResourceId",
                table: "SavedResources",
                column: "ResourceId");

            migrationBuilder.CreateIndex(
                name: "IX_SavedResources_UserId_ResourceId",
                table: "SavedResources",
                columns: new[] { "UserId", "ResourceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentResources_CategoryId",
                table: "StudentResources",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_StudyTasks_UserId",
                table: "StudyTasks",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "SavedResources");

            migrationBuilder.DropTable(
                name: "StudyTasks");

            migrationBuilder.DropTable(
                name: "SupportRequests");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "StudentResources");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "ResourceCategories");
        }
    }
}
