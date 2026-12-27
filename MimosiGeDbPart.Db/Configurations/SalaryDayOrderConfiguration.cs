using BackendCarcass.Database.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MimosiGeCore.Domain.Models;

namespace MimosiGeDbPart.Db.Configurations;

public sealed class SalaryDayOrderConfiguration : IEntityTypeConfiguration<SalaryDayOrder>
{
    public void Configure(EntityTypeBuilder<SalaryDayOrder> builder)
    {
        builder.ToTable("SalaryDayOrders",
            t => t.HasComment("ბრძანებები ხელფასის დარიცხვის რიცხვისა და არასამუშაო კვირის დღეების შესახებ"));

        builder.HasKey(e => e.Id);
        builder.HasIndex(e => new { e.NumberYear, e.Number }).IsUnique();
        //ერთი თარიღიდან ორი ბრძანება ვერ იმოქმედებს
        builder.HasIndex(e => e.OrderDate).IsUnique();

        builder.Property(e => e.Id).HasComment("იდენტიფიკატორი");
        builder.Property(e => e.NumberYear).HasComment("ნომრის წელი: გამოცემის წლის ბოლო ორი ციფრი");
        builder.Property(e => e.Number)
            .HasComment("რიგითი ნომერი ნომრის წლის შიგნით (მთვლელი ხელფასის სხვა ბრძანებებთან საერთოა)");
        builder.Property(e => e.IssueDate).HasComment("გამოცემის თარიღი (პირველი შენახვის დღე)");
        builder.Property(e => e.OrderDate).HasComment("თარიღი, რომლიდანაც ბრძანება მოქმედებს");
        builder.Property(e => e.SalaryDay)
            .HasComment("ხელფასის დარიცხვის რიცხვი (1–31); უფრო მოკლე თვეში თვის ბოლო დღე");
        builder.Property(e => e.MonthKind).HasComment("რომელი თვის ხელფასი ერიცხება: 1 წინა თვის, 2 მიმდინარე თვის");
        builder.Property(e => e.OrganizationName).HasMaxLength(255)
            .HasComment("ორგანიზაცია (გამოცემისას კონფიგურაციიდან)");
        builder.Property(e => e.SignerTitle).HasMaxLength(255).HasComment("ხელმომწერის თანამდებობა");
        builder.Property(e => e.SignerName).HasMaxLength(255).HasComment("ხელმომწერის სახელი და გვარი");
        builder.Property(e => e.CreatedByUserName).HasMaxLength(UserConfiguration.UserNameMaxLength)
            .HasComment("შემქმნელი მომხმარებელი");
        builder.Property(e => e.CreatedAt).HasComment("შექმნის დრო");
        builder.Property(e => e.ChangedByUserName).HasMaxLength(UserConfiguration.UserNameMaxLength)
            .HasComment("ბოლოს შემცვლელი მომხმარებელი");
        builder.Property(e => e.ChangedAt).HasComment("ბოლო შეცვლის დრო");
    }
}
