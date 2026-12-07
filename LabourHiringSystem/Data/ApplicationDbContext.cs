using System;
using LabourHiringSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LabourHiringSystem.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Role> Roles { get; set; } = null!;
    public DbSet<LabourProfile> LabourProfiles { get; set; } = null!;
    public DbSet<EmployerProfile> EmployerProfiles { get; set; } = null!;
    public DbSet<JobPosting> JobPostings { get; set; } = null!;
    public DbSet<JobApplication> JobApplications { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed Roles
        modelBuilder.Entity<Role>().HasData(
            new Role { RoleId = 1, RoleName = "Admin" },
            new Role { RoleId = 2, RoleName = "Employer" },
            new Role { RoleId = 3, RoleName = "Labour" }
        );

        // Entity relationships
        modelBuilder.Entity<LabourProfile>()
            .HasOne(lp => lp.User)
            .WithOne(u => u.LabourProfile)
            .HasForeignKey<LabourProfile>(lp => lp.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<EmployerProfile>()
            .HasOne(ep => ep.User)
            .WithOne(u => u.EmployerProfile)
            .HasForeignKey<EmployerProfile>(ep => ep.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<JobPosting>()
            .HasOne(jp => jp.EmployerUser)
            .WithMany(u => u.JobPostings)
            .HasForeignKey(jp => jp.EmployerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<JobApplication>()
            .HasOne(ja => ja.JobPosting)
            .WithMany(jp => jp.JobApplications)
            .HasForeignKey(ja => ja.JobPostingId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<JobApplication>()
            .HasOne(ja => ja.LabourUser)
            .WithMany(u => u.JobApplications)
            .HasForeignKey(ja => ja.LabourId)
            .OnDelete(DeleteBehavior.Restrict);

        // Initial Seed Data for testing out-of-the-box
        modelBuilder.Entity<User>().HasData(
            new User { UserId = 1, Name = "System Admin", Email = "admin@labour.com", Password = "123", RoleId = 1, Phone = "9900011122", Location = "Ahmedabad", CreatedAt = new DateTime(2026, 1, 1) },
            new User { UserId = 2, Name = "Apex Buildcon", Email = "buildcon@employer.com", Password = "123", RoleId = 2, Phone = "9876543210", Location = "Ahmedabad", CreatedAt = new DateTime(2026, 1, 2) },
            new User { UserId = 3, Name = "City Infra Solutions", Email = "cityworks@employer.com", Password = "123", RoleId = 2, Phone = "9876543211", Location = "Vadodara", CreatedAt = new DateTime(2026, 1, 3) },
            new User { UserId = 4, Name = "Ramesh Kumar", Email = "ramesh@labour.com", Password = "123", RoleId = 3, Phone = "9123456780", Location = "Ahmedabad", CreatedAt = new DateTime(2026, 1, 4) },
            new User { UserId = 5, Name = "Suresh Patel", Email = "suresh@labour.com", Password = "123", RoleId = 3, Phone = "9123456781", Location = "Vadodara", CreatedAt = new DateTime(2026, 1, 5) },
            new User { UserId = 6, Name = "Mahesh Sharma", Email = "mahesh@labour.com", Password = "123", RoleId = 3, Phone = "9123456782", Location = "Surat", CreatedAt = new DateTime(2026, 1, 6) }
        );

        modelBuilder.Entity<EmployerProfile>().HasData(
            new EmployerProfile { EmployerProfileId = 1, UserId = 2, CompanyName = "Apex Buildcon Ltd.", IndustryType = "Construction & Civil", Phone = "9876543210", Address = "101 Commercial Hub, SG Highway", City = "Ahmedabad", Description = "Leading infrastructure and commercial construction firm.", UpdatedAt = new DateTime(2026, 1, 2) },
            new EmployerProfile { EmployerProfileId = 2, UserId = 3, CompanyName = "City Infra Solutions", IndustryType = "Facility & Maintenance", Phone = "9876543211", Address = "402 Tech Park, Alkapuri", City = "Vadodara", Description = "Comprehensive industrial and facility maintenance services.", UpdatedAt = new DateTime(2026, 1, 3) }
        );

        modelBuilder.Entity<LabourProfile>().HasData(
            new LabourProfile { LabourProfileId = 1, UserId = 4, Skills = "Masonry, Painting, Tile Fixing", ExperienceYears = 5, ExpectedDailyWage = 800, City = "Ahmedabad", Phone = "9123456780", AvailabilityStatus = "Available", Bio = "Experienced mason skilled in brickwork and exterior painting.", UpdatedAt = new DateTime(2026, 1, 4) },
            new LabourProfile { LabourProfileId = 2, UserId = 5, Skills = "Electrical, Plumbing, HVAC", ExperienceYears = 7, ExpectedDailyWage = 950, City = "Vadodara", Phone = "9123456781", AvailabilityStatus = "Looking for Work", Bio = "Certified electrician and licensed plumber for residential and commercial jobs.", UpdatedAt = new DateTime(2026, 1, 5) },
            new LabourProfile { LabourProfileId = 3, UserId = 6, Skills = "Carpentry, Roofing, Shuttering", ExperienceYears = 4, ExpectedDailyWage = 850, City = "Surat", Phone = "9123456782", AvailabilityStatus = "Available", Bio = "Specialist in wooden furniture, framing, and formwork.", UpdatedAt = new DateTime(2026, 1, 6) }
        );

        modelBuilder.Entity<JobPosting>().HasData(
            new JobPosting { JobPostingId = 1, EmployerId = 2, Title = "Senior Mason & Bricklayer Needed", Category = "Masonry", Description = "Looking for 5 experienced masons for a residential tower project.", RequiredSkills = "Masonry, Concrete", RequiredExperience = 3, DailyRate = 850, Location = "Ahmedabad", Status = "Open", PostedDate = new DateTime(2026, 2, 1) },
            new JobPosting { JobPostingId = 2, EmployerId = 3, Title = "Commercial Electrician for Warehouse", Category = "Electrical", Description = "Urgent requirement for electricians to complete wiring in commercial warehouse.", RequiredSkills = "Electrical, Wiring", RequiredExperience = 5, DailyRate = 1000, Location = "Vadodara", Status = "Open", PostedDate = new DateTime(2026, 2, 3) },
            new JobPosting { JobPostingId = 3, EmployerId = 2, Title = "Building Exterior Painting Team", Category = "Painting", Description = "High-rise building exterior painting project. Safety harness experience preferred.", RequiredSkills = "Painting, Wall Preparation", RequiredExperience = 2, DailyRate = 750, Location = "Ahmedabad", Status = "Open", PostedDate = new DateTime(2026, 2, 5) },
            new JobPosting { JobPostingId = 4, EmployerId = 3, Title = "Industrial Plumber for Pipeline Work", Category = "Plumbing", Description = "Plumber needed for installation and repair of heavy industrial water lines.", RequiredSkills = "Plumbing, Pipe Fitting", RequiredExperience = 4, DailyRate = 900, Location = "Vadodara", Status = "Open", PostedDate = new DateTime(2026, 2, 7) }
        );

        modelBuilder.Entity<JobApplication>().HasData(
            new JobApplication { JobApplicationId = 1, JobPostingId = 1, LabourId = 4, ApplicationDate = new DateTime(2026, 2, 2), ExpectedDailyWage = 800, CoverNote = "Ready to start immediately. Have 5 years experience in brickwork.", Status = "Accepted", EmployerComments = "Profile verified. Report to site manager on Monday." },
            new JobApplication { JobApplicationId = 2, JobPostingId = 3, LabourId = 4, ApplicationDate = new DateTime(2026, 2, 6), ExpectedDailyWage = 750, CoverNote = "Experienced in scaffold painting.", Status = "Pending", EmployerComments = null },
            new JobApplication { JobApplicationId = 3, JobPostingId = 2, LabourId = 5, ApplicationDate = new DateTime(2026, 2, 4), ExpectedDailyWage = 950, CoverNote = "7 years in commercial wiring.", Status = "Pending", EmployerComments = null }
        );
    }
}