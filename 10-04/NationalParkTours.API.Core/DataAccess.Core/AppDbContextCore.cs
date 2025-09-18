using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using NationalParkTours.API.Core.DataAccess.Core.Models;

namespace NationalParkTours.API.Core.DataAccess.Core;

public partial class AppDbContextCore : DbContext
{
    public AppDbContextCore()
    {
    }

    public AppDbContextCore(DbContextOptions<AppDbContextCore> options)
        : base(options)
    {
    }

    public virtual DbSet<AuthorizedApp> AuthorizedApps { get; set; }

    public virtual DbSet<Booking> Bookings { get; set; }

    public virtual DbSet<Tour> Tours { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(LocalDB)\\MSSQLLocalDB;Database=NationalParkTours;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuthorizedApp>(entity =>
        {
            entity.HasKey(e => e.AuthorizedAppId).HasName("PK__tmp_ms_x__CC36C94E8DE92E49");

            entity.Property(e => e.AppSecret)
                .HasMaxLength(32)
                .IsUnicode(false);
            entity.Property(e => e.AppToken)
                .HasMaxLength(32)
                .IsUnicode(false);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.TokenExpiration).HasColumnType("datetime");
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.BookingId).HasName("PK__Bookings__73951AED63BB1CB6");

            entity.Property(e => e.CustomerFullName).HasMaxLength(200);
            entity.Property(e => e.CustomerPhone).HasMaxLength(15);

            entity.HasOne(d => d.Tour).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.TourId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Booking_Tour");
        });

        modelBuilder.Entity<Tour>(entity =>
        {
            entity.HasKey(e => e.TourId).HasName("PK__Tours__604CEA3072366A68");

            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Notes).IsUnicode(false);
            entity.Property(e => e.Price).HasColumnType("money");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
