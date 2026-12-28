using BackendCarcass.Database.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MimosiGeCore.Domain.Models;

namespace MimosiGeDbPart.Db.Configurations;

public sealed class SalaryOrderConfiguration : IEntityTypeConfiguration<SalaryOrder>
{
    public void Configure(EntityTypeBuilder<SalaryOrder> builder)
    {
        builder.ToTable("SalaryOrders",
            t => t.HasComment(
                "ხელფასის ბრძანებები: ხელფასის დანიშვნა, დანიშნული ხელფასის მოხსნა, სწავლის საფასურის დაკავება და დაუბეგრავი მინიმუმი"));
        builder.HasKey(e => e.Id);

        //ნომერი არასოდეს მეორდება (D226)
        builder.HasIndex(e => new { e.NumberYear, e.Number }).IsUnique();

        builder.HasIndex(e => e.TeacherContractId);

        builder.Property(e => e.Id).HasComment("იდენტიფიკატორი");
        builder.Property(e => e.OrderType).HasComment(
            "ბრძანების სახე: 1 ხელფასის დანიშვნა, 2 ხელფასის მოხსნა, 3 სწავლის საფასურის დაკავება, 4 დაუბეგრავი მინიმუმი, 5 დაუბეგრავი მინიმუმის გაუქმება");
        builder.Property(e => e.NumberYear).HasComment("ნომრის წელი: გამოცემის წლის ბოლო ორი ციფრი");
        builder.Property(e => e.Number).HasComment("რიგითი ნომერი ნომრის წლის შიგნით");
        builder.Property(e => e.IssueDate).HasComment("გამოცემის თარიღი (პირველი შენახვის დღე)");
        builder.Property(e => e.OrderDate)
            .HasComment(
                "ამოქმედების თარიღი; მოხსნისას პირველი დღე ხელფასის გარეშე");
        builder.Property(e => e.TeacherContractId).HasComment("თანამშრომელი");
        builder.Property(e => e.AssignmentOrderId)
            .HasComment("მოხსნის ბრძანებაში: დანიშვნა, რომლის ხელფასიც იხსნება");
        builder.Property(e => e.SalaryPartTypeId).HasComment("ხელფასის სახე (დანიშვნა): უწყისის მდგენელის ტიპი");
        builder.Property(e => e.GrossAmount).HasComment("დარიცხული ხელფასი (დანიშვნა)");
        builder.Property(e => e.Pension2).HasComment("საპენსიო 2% (დანიშვნა)");
        builder.Property(e => e.IncomeTax).HasComment("საშემოსავლო (დანიშვნა)");
        builder.Property(e => e.NetAmount).HasComment("ხელზე ასაღები (დანიშვნა)");
        builder.Property(e => e.StudentContractId).HasComment("მოსწავლის კონტრაქტი (სწავლის საფასურის დაკავება)");
        builder.Property(e => e.FundingPercent)
            .HasComment("საფასურის რამდენ პროცენტს ფარავს ცენტრი, 0–100 (სწავლის საფასურის დაკავება)");
        builder.Property(e => e.EndDate).HasComment(
            "ბოლო მოქმედი დღე (სწავლის საფასურის დაკავება); ცარიელი: სასწავლო წლის ბოლომდე");
        builder.Property(e => e.TaxFreeAmount)
            .HasComment("წლიური თანხა, რომელიც საშემოსავლოთი არ იბეგრება (დაუბეგრავი მინიმუმი)");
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

        builder.HasOne(d => d.TeacherContract).WithMany().HasForeignKey(d => d.TeacherContractId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.SalaryPartType).WithMany().HasForeignKey(d => d.SalaryPartTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.StudentContract).WithMany().HasForeignKey(d => d.StudentContractId)
            .OnDelete(DeleteBehavior.Restrict);

        //ერთ დანიშვნას ერთი მოხსნა აქვს: ერთი-ერთზე კავშირის FK-ს EF უნიკალურ (ფილტრიან) ინდექსს უკეთებს
        builder.HasOne(d => d.AssignmentOrder).WithOne(p => p.RemovalOrder)
            .HasForeignKey<SalaryOrder>(d => d.AssignmentOrderId).OnDelete(DeleteBehavior.Restrict);
    }
}
