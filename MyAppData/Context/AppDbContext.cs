using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using MyAppData.Entities;

namespace MyAppData.Context;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<EmployeeRegistration> EmployeeRegistrations { get; set; }

    public virtual DbSet<MstDepartment> MstDepartments { get; set; }

    public virtual DbSet<MstDesignation> MstDesignations { get; set; }

    public virtual DbSet<MstMainMenu> MstMainMenus { get; set; }

    public virtual DbSet<MstMenu> MstMenus { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<UserMenuPermission> UserMenuPermissions { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.CityId).HasName("PK__Cities__F2D21B76F7D1E3BB");

            entity.Property(e => e.CityName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.CountryId).HasName("PK__Countrie__10D1609FD2FC5CC3");

            entity.Property(e => e.CountryCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CountryName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<EmployeeRegistration>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__Employee__7AD04FF165DD5F0B");

            entity.ToTable("EmployeeRegistration");

            entity.HasIndex(e => e.Username, "UQ__Employee__536C85E435A6F050").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Employee__A9D10534E7E472A4").IsUnique();

            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.AddressLine1)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.AddressLine2)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DateOfBirth).HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.HireDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PasswordHash).IsUnicode(false);
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PostalCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ProfileImage)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.Salary).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MstDepartment>(entity =>
        {
            entity.HasKey(e => e.DeptId).HasName("PK__MstDepar__014881AE7A37D35A");

            entity.Property(e => e.DeptName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.EntryDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Status).HasDefaultValue(0);
        });

        modelBuilder.Entity<MstDesignation>(entity =>
        {
            entity.HasKey(e => e.DesigId).HasName("PK__MstDesig__3408A96A680678C4");

            entity.Property(e => e.DesigName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Desig_Name");
            entity.Property(e => e.EntryDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Status).HasDefaultValue(0);
        });

        modelBuilder.Entity<MstMainMenu>(entity =>
        {
            entity.HasKey(e => e.MainMenuId).HasName("PK__MstMainM__1F6B39675050C52C");

            entity.Property(e => e.Icon).HasMaxLength(100);
            entity.Property(e => e.MenuName).HasMaxLength(200);
            entity.Property(e => e.MenuUrl)
                .HasMaxLength(500)
                .HasColumnName("MenuURL");
        });

        modelBuilder.Entity<MstMenu>(entity =>
        {
            entity.HasKey(e => e.MenuId).HasName("PK__MstMenus__C99ED230463B5EF0");

            entity.Property(e => e.MenuUrl).HasMaxLength(200);
            entity.Property(e => e.SubMenuName).HasMaxLength(100);

            entity.HasOne(d => d.MainMenu).WithMany(p => p.MstMenus)
                .HasForeignKey(d => d.MainMenuId)
                .HasConstraintName("FK__MstMenus__MainMe__09A971A2");
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.HasKey(e => e.StateId).HasName("PK__States__C3BA3B3A8E2CC8A2");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.StateCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.StateName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<UserMenuPermission>(entity =>
        {
            entity.HasKey(e => e.PermissionId).HasName("PK__UserMenu__EFA6FB2FE804CACF");

            entity.HasOne(d => d.User).WithMany(p => p.UserMenuPermissions)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__UserMenuP__UserI__0C85DE4D");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
