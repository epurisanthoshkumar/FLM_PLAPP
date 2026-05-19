using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace FLM_PLAPP.Models;

public partial class PlappContext : DbContext
{
    public PlappContext()
    {
    }

    public PlappContext(DbContextOptions<PlappContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Addharmaster> Addharmasters { get; set; }

    public virtual DbSet<Companycategorymaster> Companycategorymasters { get; set; }

    public virtual DbSet<Pancardmaster> Pancardmasters { get; set; }

    public virtual DbSet<Pincodemaster> Pincodemasters { get; set; }

    public virtual DbSet<Rulesmaster> Rulesmasters { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=localhost;Initial Catalog=PLAPP;Integrated Security=True;Encrypt=False;Trust Server Certificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Addharmaster>(entity =>
        {
            entity.ToTable("addharmaster");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Addhaarcardnumber)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("addhaarcardnumber");
            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("address");
            entity.Property(e => e.Dob).HasColumnName("dob");
            entity.Property(e => e.Fathername)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("fathername");
            entity.Property(e => e.Firstname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("firstname");
            entity.Property(e => e.Gender).HasColumnName("gender");
            entity.Property(e => e.Lastname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("lastname");
            entity.Property(e => e.Middlenaame)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("middlenaame");
        });

        modelBuilder.Entity<Companycategorymaster>(entity =>
        {
            entity.ToTable("companycategorymaster");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Category)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("category");
            entity.Property(e => e.Companyname)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("companyname");
        });

        modelBuilder.Entity<Pancardmaster>(entity =>
        {
            entity.ToTable("pancardmaster");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Dob).HasColumnName("dob");
            entity.Property(e => e.Fathername)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Firstname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("firstname");
            entity.Property(e => e.Lastname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("lastname");
            entity.Property(e => e.Middlename)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("middlename");
            entity.Property(e => e.Pancard)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("pancard");
        });

        modelBuilder.Entity<Pincodemaster>(entity =>
        {
            entity.ToTable("pincodemaster");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Circle)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("circle");
            entity.Property(e => e.District)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("district");
            entity.Property(e => e.Pincode).HasColumnName("pincode");
            entity.Property(e => e.Servicable).HasColumnName("servicable");
            entity.Property(e => e.State)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("state");
            entity.Property(e => e.Village)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("village");
        });

        modelBuilder.Entity<Rulesmaster>(entity =>
        {
            entity.ToTable("rulesmaster");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Maxvalue).HasColumnName("maxvalue");
            entity.Property(e => e.Minvalue).HasColumnName("minvalue");
            entity.Property(e => e.Rulename)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("rulename");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
