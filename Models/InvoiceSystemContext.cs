using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Invoice_System_Project_18_02.Models;

public partial class InvoiceSystemContext : DbContext
{
    public InvoiceSystemContext()
    {
    }

    public InvoiceSystemContext(DbContextOptions<InvoiceSystemContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Tblcustomer> Tblcustomers { get; set; }

    public virtual DbSet<TblinvoiceDetail> TblinvoiceDetails { get; set; }

    public virtual DbSet<TblinvoicePayment> TblinvoicePayments { get; set; }

    public virtual DbSet<TblinvoiceProduct> TblinvoiceProducts { get; set; }

    public virtual DbSet<Tblproduct> Tblproducts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-1VL7656;Database=InvoiceSystem; Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tblcustomer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__tblcusto__CD65CB85CA385D80");

            entity.ToTable("tblcustomers");

            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.City)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("city");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Customer_name");
            entity.Property(e => e.EmailAddress)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("email_address");
            entity.Property(e => e.MobileNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("mobile_number");
        });

        modelBuilder.Entity<TblinvoiceDetail>(entity =>
        {
            entity.HasKey(e => e.InvoiceId).HasName("PK__tblinvoi__F58DFD49E2C4CF5B");

            entity.ToTable("tblinvoice_details");

            entity.Property(e => e.InvoiceId).HasColumnName("invoice_id");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.InvoiceDate).HasColumnName("invoice_date");
            entity.Property(e => e.TotalAmount).HasColumnName("total_amount");

            entity.HasOne(d => d.Customer).WithMany(p => p.TblinvoiceDetails)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("fk_ciid");
        });

        modelBuilder.Entity<TblinvoicePayment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__tblinvoi__ED1FC9EA239548A3");

            entity.ToTable("tblinvoice_payments");

            entity.Property(e => e.PaymentId).HasColumnName("payment_id");
            entity.Property(e => e.InvoiceId).HasColumnName("invoice_id");
            entity.Property(e => e.PaymentAmount).HasColumnName("payment_amount");
            entity.Property(e => e.PaymentDate).HasColumnName("payment_date");
            entity.Property(e => e.PaymentDescription)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("payment_description");
            entity.Property(e => e.PaymentMode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("payment_mode");

            entity.HasOne(d => d.Invoice).WithMany(p => p.TblinvoicePayments)
                .HasForeignKey(d => d.InvoiceId)
                .HasConstraintName("fk_iid");
        });

        modelBuilder.Entity<TblinvoiceProduct>(entity =>
        {
            entity.HasKey(e => e.InvoiceProductId).HasName("PK__tblinvoi__8C8C7E0109DD6249");

            entity.ToTable("tblinvoice_products");

            entity.Property(e => e.InvoiceProductId).HasColumnName("invoice_product_id");
            entity.Property(e => e.InvoiceId).HasColumnName("invoice_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");

            entity.HasOne(d => d.Invoice).WithMany(p => p.TblinvoiceProducts)
                .HasForeignKey(d => d.InvoiceId)
                .HasConstraintName("fk_id");

            entity.HasOne(d => d.Product).WithMany(p => p.TblinvoiceProducts)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("fk_pid");
        });

        modelBuilder.Entity<Tblproduct>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PK__tblprodu__47027DF529F4245A");

            entity.ToTable("tblproducts");

            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Gst).HasColumnName("gst");
            entity.Property(e => e.ProductName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("product_name");
            entity.Property(e => e.Rate).HasColumnName("rate");
            entity.Property(e => e.StockQuantity).HasColumnName("stock_quantity");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
