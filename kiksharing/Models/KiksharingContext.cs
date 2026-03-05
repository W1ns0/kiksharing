using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace kiksharing.Models;

public partial class KiksharingContext : DbContext
{
    public KiksharingContext()
    {
    }

    public KiksharingContext(DbContextOptions<KiksharingContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Drife> Drives { get; set; }

    public virtual DbSet<Model> Models { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Scooter> Scooters { get; set; }

    public virtual DbSet<StatusDrife> StatusDrives { get; set; }

    public virtual DbSet<StatusPay> StatusPays { get; set; }

    public virtual DbSet<StatusScooter> StatusScooters { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=kiksharing;Username=postgres;Password=1111");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Drife>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("drives_pkey");

            entity.ToTable("drives");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateOfEnd).HasColumnName("date_of_end");
            entity.Property(e => e.DateOfStart).HasColumnName("date_of_start");
            entity.Property(e => e.Distance).HasColumnName("distance");
            entity.Property(e => e.IdScooter)
                .ValueGeneratedOnAdd()
                .HasColumnName("id_scooter");
            entity.Property(e => e.IdStatusDrive)
                .ValueGeneratedOnAdd()
                .HasColumnName("id_status_drive");
            entity.Property(e => e.IdStatusPay)
                .ValueGeneratedOnAdd()
                .HasColumnName("id_status_pay");
            entity.Property(e => e.IdUser)
                .ValueGeneratedOnAdd()
                .HasColumnName("id_user");
            entity.Property(e => e.Price).HasColumnName("price");
            entity.Property(e => e.TimeDrive).HasColumnName("time_drive");
            entity.Property(e => e.TimeEnd).HasColumnName("time_end");
            entity.Property(e => e.TimeStart).HasColumnName("time_start");

            entity.HasOne(d => d.Scooter).WithMany(p => p.Drives)
                .HasForeignKey(d => d.IdScooter)
                .HasConstraintName("fk_drices_to_scooters");

            entity.HasOne(d => d.StatusDrife).WithMany(p => p.Drives)
                .HasForeignKey(d => d.IdStatusDrive)
                .HasConstraintName("fk_drices_to_status_drives");

            entity.HasOne(d => d.StatusPay).WithMany(p => p.Drives)
                .HasForeignKey(d => d.IdStatusPay)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_drices_to_status_pays");

            entity.HasOne(d => d.User).WithMany(p => p.Drives)
                .HasForeignKey(d => d.IdUser)
                .HasConstraintName("fk_drices_to_users");
        });

        modelBuilder.Entity<Model>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("models_pkey");

            entity.ToTable("models");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Height).HasColumnName("height");
            entity.Property(e => e.LimitDrive).HasColumnName("limit_drive");
            entity.Property(e => e.MaxSpeed).HasColumnName("max_speed");
            entity.Property(e => e.ModelName).HasColumnName("model_name");
            entity.Property(e => e.Power).HasColumnName("power");
            entity.Property(e => e.PriceInMinute).HasColumnName("price_in_minute");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.RoleName).HasColumnName("role_name");
        });

        modelBuilder.Entity<Scooter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("scooters_pkey");

            entity.ToTable("scooters");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ChargeNow).HasColumnName("charge_now");
            entity.Property(e => e.DateOfBuy).HasColumnName("date_of_buy");
            entity.Property(e => e.IdModel)
                .ValueGeneratedOnAdd()
                .HasColumnName("id_model");
            entity.Property(e => e.IdStatusScooter)
                .ValueGeneratedOnAdd()
                .HasColumnName("id_status_scooter");
            entity.Property(e => e.MialegeNow).HasColumnName("mialege_now");
            entity.Property(e => e.PlaceNow).HasColumnName("place_now");
            entity.Property(e => e.SerialNumber).HasColumnName("serial_number");

            entity.HasOne(d => d.Model).WithMany(p => p.Scooters)
                .HasForeignKey(d => d.IdModel)
                .HasConstraintName("fk_scooters_to_models");

            entity.HasOne(d => d.StatusScooter).WithMany(p => p.Scooters)
                .HasForeignKey(d => d.IdStatusScooter)
                .HasConstraintName("fk_scooters_to_status_scooter");
        });

        modelBuilder.Entity<StatusDrife>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("status_drives_pkey");

            entity.ToTable("status_drives");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StatusName).HasColumnName("status_name");
        });

        modelBuilder.Entity<StatusPay>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("status_pays_pkey");

            entity.ToTable("status_pays");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StatusName).HasColumnName("status_name");
        });

        modelBuilder.Entity<StatusScooter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("status_scooters_pkey");

            entity.ToTable("status_scooters");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StatusName).HasColumnName("status_name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateOfRegistration).HasColumnName("date_of_registration");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.FullName).HasColumnName("full_name");
            entity.Property(e => e.IdRole)
                .ValueGeneratedOnAdd()
                .HasColumnName("id_role");
            entity.Property(e => e.NumberPhone).HasColumnName("number_phone");
            entity.Property(e => e.Pass).HasColumnName("pass");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdRole)
                .HasConstraintName("fk_users_to_roles");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
