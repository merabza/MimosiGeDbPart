using BackendCarcass.Database.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MimosiGeCore.Domain.Models;

namespace MimosiGeDbPart.Db.Configurations;

public sealed class WeekDaysOrderConfiguration : IEntityTypeConfiguration<WeekDaysOrder>
{
    public void Configure(EntityTypeBuilder<WeekDaysOrder> builder)
    {
        builder.ToTable("WeekDaysOrders",
            t => t.HasComment("ბრძანებები კვირის დღეების შესახებ: ოფიციალური და ცენტრის დასვენების დღეები"));
        builder.HasKey(e => e.Id);

        //ნომერი არასოდეს მეორდება
        builder.HasIndex(e => new { e.NumberYear, e.Number }).IsUnique();

        //ერთი დღიდან ერთი ბრძანება მოქმედებს
        builder.HasIndex(e => e.EffectiveDate).IsUnique();

        builder.Property(e => e.Id).HasComment("იდენტიფიკატორი");
        builder.Property(e => e.NumberYear).HasComment("ნომრის წელი: გამოცემის წლის ბოლო ორი ციფრი");
        builder.Property(e => e.Number).HasComment("რიგითი ნომერი ნომრის წლის შიგნით");
        builder.Property(e => e.IssueDate).HasComment("გამოცემის თარიღი (პირველი შენახვის დღე)");
        builder.Property(e => e.EffectiveDate)
            .HasComment("ამოქმედების თარიღი; ბრძანება შემდეგი ბრძანების ამოქმედებამდე მოქმედებს");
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
