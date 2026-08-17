using ECommerceDL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceDL.Data.Configurations
{
    public class OrderConfig : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");

            builder.HasKey(o => o.ID);
            builder.Property(o => o.ID).ValueGeneratedNever();

            builder.Property(o => o.CustomerEmail)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(o => o.OrderDate)
                .IsRequired();

            builder.Property(o => o.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(o => o.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasDefaultValue(OrderStatus.Pending);

            builder.Property(o => o.TotalAmount)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(o => o.OrderNumber).IsRequired().HasMaxLength(20);

            builder.HasIndex(o => o.OrderNumber).IsUnique();

            builder.OwnsOne(o => o.ShippingAddress, a =>
            {
                a.Property(x => x.Country).IsRequired().HasMaxLength(100);
                a.Property(x => x.City).IsRequired().HasMaxLength(100);
                a.Property(x => x.Street).IsRequired().HasMaxLength(100);
            });

            builder.HasMany(o => o.Items)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderID)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
