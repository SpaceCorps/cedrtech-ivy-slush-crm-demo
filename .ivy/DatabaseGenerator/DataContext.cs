using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Test21;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<Agent> Agents { get; set; } = null!;
    public DbSet<DealStatus> DealStatuses { get; set; } = null!;
    public DbSet<ActivityType> ActivityTypes { get; set; } = null!;
    public DbSet<CommunicationSource> CommunicationSources { get; set; } = null!;
    public DbSet<Deal> Deals { get; set; } = null!;
    public DbSet<Activity> Activities { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("customer");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.Name)
                .HasColumnName("name")
                .IsRequired();

            entity.Property(e => e.Email)
                .HasColumnName("email")
                .IsRequired();

            entity.Property(e => e.Phone)
                .HasColumnName("phone");

            entity.Property(e => e.Address)
                .HasColumnName("address");

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .IsRequired();

            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<Agent>(entity =>
        {
            entity.ToTable("agent");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.FirstName)
                .HasColumnName("first_name")
                .IsRequired();

            entity.Property(e => e.LastName)
                .HasColumnName("last_name")
                .IsRequired();

            entity.Property(e => e.Email)
                .HasColumnName("email")
                .IsRequired();

            entity.Property(e => e.Phone)
                .HasColumnName("phone");

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .IsRequired();

            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<DealStatus>(entity =>
        {
            entity.ToTable("deal_status");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.Name)
                .HasColumnName("name")
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .IsRequired();

            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<ActivityType>(entity =>
        {
            entity.ToTable("activity_type");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.Name)
                .HasColumnName("name")
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .IsRequired();

            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<CommunicationSource>(entity =>
        {
            entity.ToTable("communication_source");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.Name)
                .HasColumnName("name")
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .IsRequired();

            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<Deal>(entity =>
        {
            entity.ToTable("deal");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.CustomerId)
                .HasColumnName("customer_id")
                .IsRequired();

            entity.Property(e => e.AgentId)
                .HasColumnName("agent_id");

            entity.Property(e => e.DealStatusId)
                .HasColumnName("deal_status_id")
                .IsRequired();

            entity.Property(e => e.Title)
                .HasColumnName("title")
                .IsRequired();

            entity.Property(e => e.Amount)
                .HasColumnName("amount");

            entity.Property(e => e.CloseDate)
                .HasColumnName("close_date");

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .IsRequired();

            entity.HasOne(e => e.Customer)
                .WithMany(c => c.Deals)
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Agent)
                .WithMany(a => a.Deals)
                .HasForeignKey(e => e.AgentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.DealStatus)
                .WithMany(ds => ds.Deals)
                .HasForeignKey(e => e.DealStatusId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Activity>(entity =>
        {
            entity.ToTable("activity");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.DealId)
                .HasColumnName("deal_id")
                .IsRequired();

            entity.Property(e => e.AgentId)
                .HasColumnName("agent_id")
                .IsRequired();

            entity.Property(e => e.ActivityTypeId)
                .HasColumnName("activity_type_id")
                .IsRequired();

            entity.Property(e => e.CommunicationSourceId)
                .HasColumnName("communication_source_id")
                .IsRequired();

            entity.Property(e => e.Notes)
                .HasColumnName("notes");

            entity.Property(e => e.ActivityDate)
                .HasColumnName("activity_date")
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .IsRequired();

            entity.HasOne(e => e.Deal)
                .WithMany(d => d.Activities)
                .HasForeignKey(e => e.DealId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Agent)
                .WithMany(a => a.Activities)
                .HasForeignKey(e => e.AgentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ActivityType)
                .WithMany(at => at.Activities)
                .HasForeignKey(e => e.ActivityTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.CommunicationSource)
                .WithMany(cs => cs.Activities)
                .HasForeignKey(e => e.CommunicationSourceId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}

public class Customer
{
    [Key] public int Id { get; set; }
    [Required] public string Name { get; set; } = null!;
    [Required] public string Email { get; set; } = null!;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    [Required] public DateTime CreatedAt { get; set; }
    [Required] public DateTime UpdatedAt { get; set; }
    public ICollection<Deal> Deals { get; set; } = new HashSet<Deal>();
}

public class Agent
{
    [Key] public int Id { get; set; }
    [Required] public string FirstName { get; set; } = null!;
    [Required] public string LastName { get; set; } = null!;
    [Required] public string Email { get; set; } = null!;
    public string? Phone { get; set; }
    [Required] public DateTime CreatedAt { get; set; }
    [Required] public DateTime UpdatedAt { get; set; }
    public ICollection<Deal> Deals { get; set; } = new HashSet<Deal>();
    public ICollection<Activity> Activities { get; set; } = new HashSet<Activity>();
}

public class DealStatus
{
    [Key] public int Id { get; set; }
    [Required] public string Name { get; set; } = null!;
    [Required] public DateTime CreatedAt { get; set; }
    [Required] public DateTime UpdatedAt { get; set; }
    public ICollection<Deal> Deals { get; set; } = new HashSet<Deal>();
}

public class ActivityType
{
    [Key] public int Id { get; set; }
    [Required] public string Name { get; set; } = null!;
    [Required] public DateTime CreatedAt { get; set; }
    [Required] public DateTime UpdatedAt { get; set; }
    public ICollection<Activity> Activities { get; set; } = new HashSet<Activity>();
}

public class CommunicationSource
{
    [Key] public int Id { get; set; }
    [Required] public string Name { get; set; } = null!;
    [Required] public DateTime CreatedAt { get; set; }
    [Required] public DateTime UpdatedAt { get; set; }
    public ICollection<Activity> Activities { get; set; } = new HashSet<Activity>();
}

public class Deal
{
    [Key] public int Id { get; set; }
    [Required] public int CustomerId { get; set; }
    [ForeignKey(nameof(CustomerId))] public Customer Customer { get; set; } = null!;
    public int? AgentId { get; set; }
    [ForeignKey(nameof(AgentId))] public Agent? Agent { get; set; }
    [Required] public int DealStatusId { get; set; }
    [ForeignKey(nameof(DealStatusId))] public DealStatus DealStatus { get; set; } = null!;
    [Required] public string Title { get; set; } = null!;
    public decimal? Amount { get; set; }
    public DateTime? CloseDate { get; set; }
    [Required] public DateTime CreatedAt { get; set; }
    [Required] public DateTime UpdatedAt { get; set; }
    public ICollection<Activity> Activities { get; set; } = new HashSet<Activity>();
}

public class Activity
{
    [Key] public int Id { get; set; }
    [Required] public int DealId { get; set; }
    [ForeignKey(nameof(DealId))] public Deal Deal { get; set; } = null!;
    [Required] public int AgentId { get; set; }
    [ForeignKey(nameof(AgentId))] public Agent Agent { get; set; } = null!;
    [Required] public int ActivityTypeId { get; set; }
    [ForeignKey(nameof(ActivityTypeId))] public ActivityType ActivityType { get; set; } = null!;
    [Required] public int CommunicationSourceId { get; set; }
    [ForeignKey(nameof(CommunicationSourceId))] public CommunicationSource CommunicationSource { get; set; } = null!;
    public string? Notes { get; set; }
    [Required] public DateTime ActivityDate { get; set; }
    [Required] public DateTime CreatedAt { get; set; }
    [Required] public DateTime UpdatedAt { get; set; }
}