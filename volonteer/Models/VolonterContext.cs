using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace volonteer.Models;

public partial class VolonterContext : DbContext
{
    public VolonterContext()
    {
    }

    public VolonterContext(DbContextOptions<VolonterContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Event> Events { get; set; }

    public virtual DbSet<EventStatus> EventStatuses { get; set; }

    public virtual DbSet<RegistrationStatus> RegistrationStatuses { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<VolonteerRegistration> VolonteerRegistrations { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=volonter;Username=postgres;Password=1111");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("categories_pkey");

            entity.ToTable("categories");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CategoryName).HasColumnName("category_name");
        });

        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("events_pkey");

            entity.ToTable("events");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.EventName).HasColumnName("event_name");
            entity.Property(e => e.EventPlace).HasColumnName("event_place");
            entity.Property(e => e.IdCategory).HasColumnName("id_category");
            entity.Property(e => e.IdCoordinator).HasColumnName("id_coordinator");
            entity.Property(e => e.IdEventStatus).HasColumnName("id_event_status");
            entity.Property(e => e.NumberOfVolunteers).HasColumnName("number_of_volunteers");

            entity.HasOne(d => d.Category).WithMany(p => p.Events)
                .HasForeignKey(d => d.IdCategory)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_events_to_categories");

            entity.HasOne(d => d.User).WithMany(p => p.Events)
                .HasForeignKey(d => d.IdCoordinator)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_events_to_users");

            entity.HasOne(d => d.EventStatus).WithMany(p => p.Events)
                .HasForeignKey(d => d.IdEventStatus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_events_to_event_statuses");
        });

        modelBuilder.Entity<EventStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("event_statuses_pkey");

            entity.ToTable("event_statuses");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StatusName).HasColumnName("status_name");
        });

        modelBuilder.Entity<RegistrationStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("registration_statuses_pkey");

            entity.ToTable("registration_statuses");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StatusName).HasColumnName("status_name");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.RoleName).HasColumnName("role_name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.IdRole).HasColumnName("id_role");
            entity.Property(e => e.Login).HasColumnName("login");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Patronimyc).HasColumnName("patronimyc");
            entity.Property(e => e.Surname).HasColumnName("surname");
            entity.Property(e => e.UserPassword).HasColumnName("user_password");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdRole)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_users_to_roles");
        });

        modelBuilder.Entity<VolonteerRegistration>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("volonteer_registration_pkey");

            entity.ToTable("volonteer_registration");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateOfRegistration).HasColumnName("date_of_registration");
            entity.Property(e => e.IdEvent).HasColumnName("id_event");
            entity.Property(e => e.IdRegistrationStatus).HasColumnName("id_registration_status");
            entity.Property(e => e.IdVolonteer).HasColumnName("id_volonteer");

            entity.HasOne(d => d.Event).WithMany(p => p.VolonteerRegistrations)
                .HasForeignKey(d => d.IdEvent)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_volonteer_registration_to_events");

            entity.HasOne(d => d.RegistrationStatus).WithMany(p => p.VolonteerRegistrations)
                .HasForeignKey(d => d.IdRegistrationStatus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_volonteer_registration_to_registration_statuses");

            entity.HasOne(d => d.User).WithMany(p => p.VolonteerRegistrations)
                .HasForeignKey(d => d.IdVolonteer)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_volonteer_registration_to_users");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
