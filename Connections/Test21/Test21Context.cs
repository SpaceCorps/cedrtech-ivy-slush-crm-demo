using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Test21.Connections.Test21;

public partial class Test21Context : DbContext
{
    public Test21Context(DbContextOptions<Test21Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Activity> Activities { get; set; }

    public virtual DbSet<ActivityType> ActivityTypes { get; set; }

    public virtual DbSet<Agent> Agents { get; set; }

    public virtual DbSet<CommunicationSource> CommunicationSources { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Deal> Deals { get; set; }

    public virtual DbSet<DealStatus> DealStatuses { get; set; }

    public virtual DbSet<EfmigrationsLock> EfmigrationsLocks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Activity>(entity =>
        {
            entity.HasOne(d => d.ActivityType).WithMany(p => p.Activities).OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Agent).WithMany(p => p.Activities).OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.CommunicationSource).WithMany(p => p.Activities).OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Deal).WithMany(p => p.Activities).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Deal>(entity =>
        {
            entity.HasOne(d => d.Agent).WithMany(p => p.Deals).OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Customer).WithMany(p => p.Deals).OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.DealStatus).WithMany(p => p.Deals).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EfmigrationsLock>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
