using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentResourcePortal.Models;

namespace StudentResourcePortal.Data;

/// <summary>
/// Database context for the application. Extends IdentityDbContext to support custom ApplicationUser.
/// Configures tables, relationships, and seeds categories, resources, roles, and default admin.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        // Suppress pending changes warnings due to dynamic seed password hashing salt generation
        optionsBuilder.ConfigureWarnings(warnings => 
            warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
    }

    public DbSet<ResourceCategory> ResourceCategories { get; set; } = null!;
    public DbSet<StudentResource> StudentResources { get; set; } = null!;
    public DbSet<SavedResource> SavedResources { get; set; } = null!;
    public DbSet<StudyTask> StudyTasks { get; set; } = null!;
    public DbSet<SupportRequest> SupportRequests { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure StudentResource - ResourceCategory (One-to-Many)
        modelBuilder.Entity<StudentResource>()
            .HasOne(r => r.Category)
            .WithMany(c => c.Resources)
            .HasForeignKey(r => r.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure SavedResource junction table
        modelBuilder.Entity<SavedResource>()
            .HasOne(sr => sr.User)
            .WithMany(u => u.SavedResources)
            .HasForeignKey(sr => sr.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SavedResource>()
            .HasOne(sr => sr.Resource)
            .WithMany(r => r.SavedResources)
            .HasForeignKey(sr => sr.ResourceId)
            .OnDelete(DeleteBehavior.Cascade);

        // Prevent duplicate bookmarks for the same user-resource combination
        modelBuilder.Entity<SavedResource>()
            .HasIndex(sr => new { sr.UserId, sr.ResourceId })
            .IsUnique();

        // Configure StudyTask - ApplicationUser (One-to-Many)
        modelBuilder.Entity<StudyTask>()
            .HasOne(t => t.User)
            .WithMany(u => u.StudyTasks)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // 1. Seed Categories (7 Categories required)
        modelBuilder.Entity<ResourceCategory>().HasData(
            new ResourceCategory { Id = 1, Name = "Programming" },
            new ResourceCategory { Id = 2, Name = "Database" },
            new ResourceCategory { Id = 3, Name = "Web Development" },
            new ResourceCategory { Id = 4, Name = "Project Management" },
            new ResourceCategory { Id = 5, Name = "Academic Writing" },
            new ResourceCategory { Id = 6, Name = "Career Support" },
            new ResourceCategory { Id = 7, Name = "Student Wellbeing" }
        );

        // 2. Seed Resources (12 Resources required with realistic info)
        modelBuilder.Entity<StudentResource>().HasData(
            new StudentResource
            {
                Id = 1,
                Title = "C# Programming Essentials Handbook",
                Description = "A comprehensive handbook covering basic C# syntax, data types, object-oriented concepts, and basic exception handling strategies for first-year IT students.",
                CategoryId = 1,
                ResourceType = "Notes",
                FileUrl = "https://learn.microsoft.com/en-us/dotnet/csharp/",
                ImageUrl = "https://images.unsplash.com/photo-1515879218367-8466d910aaa4?w=500&auto=format&fit=crop&q=60",
                Author = "Dr. Elizabeth Vance",
                DateUploaded = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                IsFeatured = true,
                AccessibilityNote = "Screen reader friendly, verified contrasting colors, alt-text tags on tables, available as an auditory text file."
            },
            new StudentResource
            {
                Id = 2,
                Title = "Object-Oriented Programming (OOP) Interactive Tutorial",
                Description = "Step-by-step guide outlining encapsulation, inheritance, polymorphism, and abstraction with real-world examples and interactive practice snippets.",
                CategoryId = 1,
                ResourceType = "Tutorial",
                FileUrl = "https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/tutorials/oop",
                ImageUrl = "https://images.unsplash.com/photo-1607799279861-4dd421887fb3?w=500&auto=format&fit=crop&q=60",
                Author = "Prof. Alan Turing",
                DateUploaded = new DateTime(2026, 2, 20, 0, 0, 0, DateTimeKind.Utc),
                IsFeatured = false,
                AccessibilityNote = "Accessible text code snippets, high-contrast block highlighting, keyboard-navigable index tabs."
            },
            new StudentResource
            {
                Id = 3,
                Title = "Database Normalization & Design Checklist",
                Description = "A complete step-by-step walkthrough checklist to ensure your relational database design is in Third Normal Form (3NF) and fully optimized for primary keys.",
                CategoryId = 2,
                ResourceType = "Checklist",
                FileUrl = "https://learn.microsoft.com/en-us/sql/relational-databases/databases/database-design",
                ImageUrl = "https://images.unsplash.com/photo-1544383835-bda2bc66a55d?w=500&auto=format&fit=crop&q=60",
                Author = "Dr. Edgar F. Codd",
                DateUploaded = new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Utc),
                IsFeatured = true,
                AccessibilityNote = "Accessible checkboxes, high-contrast, downloadable as printable screen-reader tagged PDF."
            },
            new StudentResource
            {
                Id = 4,
                Title = "SQL Queries & Command Reference Sheet",
                Description = "Quick reference guide containing common SQL queries like SELECT, JOINs, GROUP BY, subqueries, and relational set operations.",
                CategoryId = 2,
                ResourceType = "Notes",
                FileUrl = "https://www.w3schools.com/sql/",
                ImageUrl = "https://images.unsplash.com/photo-1544383835-bda2bc66a55d?w=500&auto=format&fit=crop&q=60",
                Author = "Database Education Dept",
                DateUploaded = new DateTime(2026, 2, 12, 0, 0, 0, DateTimeKind.Utc),
                IsFeatured = false,
                AccessibilityNote = "All SQL table illustrations are described fully in text. Custom print-friendly CSS stylesheet included."
            },
            new StudentResource
            {
                Id = 5,
                Title = "Designing Responsive Grid Layouts with Tailwind CSS",
                Description = "Video tutorial showing how to build highly responsive, mobile-first layouts using Tailwind CSS grid layouts, breakpoints, flexbox, and custom configurations.",
                CategoryId = 3,
                ResourceType = "Video",
                FileUrl = "https://tailwindcss.com",
                ImageUrl = "https://images.unsplash.com/photo-1507238691740-187a5b1d37b8?w=500&auto=format&fit=crop&q=60",
                Author = "Jane Doe (Web Architect)",
                DateUploaded = new DateTime(2026, 3, 5, 0, 0, 0, DateTimeKind.Utc),
                IsFeatured = true,
                AccessibilityNote = "Fully captioned video, downloadable transcription file, high contrast color coding."
            },
            new StudentResource
            {
                Id = 6,
                Title = "Understanding ASP.NET Core MVC Architecture Flow",
                Description = "Lecture recording exploring request routing, controller logic, Model binders, and Razor views rendering. Highly recommended for assignment preparation.",
                CategoryId = 3,
                ResourceType = "Video",
                FileUrl = "https://learn.microsoft.com/en-us/aspnet/core/mvc/overview",
                ImageUrl = "https://images.unsplash.com/photo-1531403009284-440f080d1e12?w=500&auto=format&fit=crop&q=60",
                Author = "ITEC Academic Team",
                DateUploaded = new DateTime(2026, 3, 10, 0, 0, 0, DateTimeKind.Utc),
                IsFeatured = false,
                AccessibilityNote = "Fully captioned video, includes screen description overlays, accessible slide deck available."
            },
            new StudentResource
            {
                Id = 7,
                Title = "Agile Scrum Planning & Burndown Template",
                Description = "A clean template for backlog grooming, sprint velocity calculation, task estimations, and automated Burndown charts for student team projects.",
                CategoryId = 4,
                ResourceType = "Template",
                FileUrl = "https://www.scrum.org",
                ImageUrl = "https://images.unsplash.com/photo-1531403009284-440f080d1e12?w=500&auto=format&fit=crop&q=60",
                Author = "Scrum Alliance Global",
                DateUploaded = new DateTime(2026, 1, 28, 0, 0, 0, DateTimeKind.Utc),
                IsFeatured = false,
                AccessibilityNote = "Spreadsheet templates structured with proper accessibility tags and sequential tab orders."
            },
            new StudentResource
            {
                Id = 8,
                Title = "University Essay Structure & APA 7 Referencing Guide",
                Description = "In-depth guide detailing scholarly writing principles, introduction-body-conclusion flow, formatting, and proper referencing rules for international students.",
                CategoryId = 5,
                ResourceType = "Notes",
                FileUrl = "https://apastyle.apa.org",
                ImageUrl = "https://images.unsplash.com/photo-1456513080510-7bf3a84b82f8?w=500&auto=format&fit=crop&q=60",
                Author = "Academic Support Services",
                DateUploaded = new DateTime(2026, 2, 2, 0, 0, 0, DateTimeKind.Utc),
                IsFeatured = true,
                AccessibilityNote = "Large print friendly font, dyslexia-friendly alternative stylesheet available, tested with NVDA screen reader."
            },
            new StudentResource
            {
                Id = 9,
                Title = "Professional Resume & Cover Letter Starter Kits",
                Description = "Optimized, simple Word documents and layouts designed to pass Applicant Tracking Systems (ATS) for graduate roles and internship entries.",
                CategoryId = 6,
                ResourceType = "Template",
                FileUrl = "https://www.seek.com.au",
                ImageUrl = "https://images.unsplash.com/photo-1586281380349-632531db7ed4?w=500&auto=format&fit=crop&q=60",
                Author = "Career Mentorship Service",
                DateUploaded = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                IsFeatured = false,
                AccessibilityNote = "No complex table layouts or floating graphics. Structured using simple clean H1, H2 headers for easy reading."
            },
            new StudentResource
            {
                Id = 10,
                Title = "Behavioral & Tech Interview Practice Checklist",
                Description = "A list of sample questions, structural frameworks (like the STAR method), and personal tips to practice before job interviews.",
                CategoryId = 6,
                ResourceType = "Checklist",
                FileUrl = "https://leetcode.com",
                ImageUrl = "https://images.unsplash.com/photo-1586281380349-632531db7ed4?w=500&auto=format&fit=crop&q=60",
                Author = "HR Advising Network",
                DateUploaded = new DateTime(2026, 3, 14, 0, 0, 0, DateTimeKind.Utc),
                IsFeatured = false,
                AccessibilityNote = "Simple language support, numbered list configuration, optimized reading contrast ratios."
            },
            new StudentResource
            {
                Id = 11,
                Title = "Managing Stress, Exam Anxiety & Mindfulness Exercises",
                Description = "Self-care workbook loaded with relaxing mindfulness exercises, mental wellness strategies, and hotlines for students facing crisis.",
                CategoryId = 7,
                ResourceType = "Notes",
                FileUrl = "https://www.headspace.com",
                ImageUrl = "https://images.unsplash.com/photo-1506126613408-eca07ce68773?w=500&auto=format&fit=crop&q=60",
                Author = "Wellbeing Counselling Center",
                DateUploaded = new DateTime(2026, 1, 20, 0, 0, 0, DateTimeKind.Utc),
                IsFeatured = true,
                AccessibilityNote = "Features calming low-intensity high contrast color palette, includes download option for narrated relaxing audio guides."
            },
            new StudentResource
            {
                Id = 12,
                Title = "Balanced Study, Life & Part-Time Work Schedule Planner",
                Description = "A customizable weekly schedule tracker to help international students allocate balanced hours for lectures, study, wellness, sleep, and part-time shifts.",
                CategoryId = 7,
                ResourceType = "Template",
                FileUrl = "https://calendar.google.com",
                ImageUrl = "https://images.unsplash.com/photo-1506126613408-eca07ce68773?w=500&auto=format&fit=crop&q=60",
                Author = "Student Wellbeing Advisor",
                DateUploaded = new DateTime(2026, 2, 28, 0, 0, 0, DateTimeKind.Utc),
                IsFeatured = false,
                AccessibilityNote = "Highly structured tab-ordered matrix, fully scalable without loss of readability."
            }
        );

        // 3. Seed Roles (Admin and Student roles)
        var adminRoleId = "c3b53f65-274e-4b68-b771-4828114cccd7";
        var studentRoleId = "d5e23654-20fa-40f4-b152-32a2202685ba";

        modelBuilder.Entity<IdentityRole>().HasData(
            new IdentityRole { Id = adminRoleId, Name = "Admin", NormalizedName = "ADMIN" },
            new IdentityRole { Id = studentRoleId, Name = "Student", NormalizedName = "STUDENT" }
        );

        // 4. Seed default Admin User (Email: admin@studentportal.com, Password: Admin@12345)
        var adminUserId = "96362327-0cfc-4cc3-9a3d-c5a452ef38bb";
        var adminUser = new ApplicationUser
        {
            Id = adminUserId,
            UserName = "admin@studentportal.com",
            NormalizedUserName = "ADMIN@STUDENTPORTAL.COM",
            Email = "admin@studentportal.com",
            NormalizedEmail = "ADMIN@STUDENTPORTAL.COM",
            EmailConfirmed = true,
            FullName = "System Administrator",
            StudentId = "ADMIN001",
            SecurityStamp = "78b0ebc9-6330-4e31-82d8-6b8032dae6e7",
            ConcurrencyStamp = "a417643b-312c-4ea3-8cb0-35ba75704bb4"
        };

        // Secure password hashing
        var hasher = new PasswordHasher<ApplicationUser>();
        adminUser.PasswordHash = hasher.HashPassword(adminUser, "Admin@12345");

        modelBuilder.Entity<ApplicationUser>().HasData(adminUser);

        // 5. Link Admin User to Admin Role in AspNetUserRoles join table
        modelBuilder.Entity<IdentityUserRole<string>>().HasData(
            new IdentityUserRole<string> { UserId = adminUserId, RoleId = adminRoleId }
        );
    }
}
