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
            t => t.HasComment("ხელფასის ბრძანებები: ყოველთვიური ხელფასის დანიშვნა და დანიშნული ხელფასის მოხსნა"));
        builder.HasKey(e => e.Id);

        //ნომერი არასოდეს მეორდება (D226)
        builder.HasIndex(e => new { e.NumberYear, e.Number }).IsUnique();

        builder.HasIndex(e => e.TeacherContractId);

        builder.Property(e => e.Id).HasComment("იდენტიფიკატორი");
        builder.Property(e => e.OrderType).HasComment("ბრძანების სახე: 1 ხელფასის დანიშვნა, 2 ხელფასის მოხსნა");
        builder.Property(e => e.NumberYear).HasComment("ნომრის წელი: გამოცემის წლის ბოლო ორი ციფრი");
        builder.Property(e => e.Number).HasComment("რიგითი ნომერი ნომრის წლის შიგნით");
        builder.Property(e => e.IssueDate).HasComment("გამოცემის თარიღი (პირველი შენახვის დღე)");
        builder.Property(e => e.OrderDate)
            .HasComment("დანიშვნისას ამოქმედების თარიღი, მოხსნისას პირველი დღე ხელფასის გარეშე");
        builder.Property(e => e.TeacherContractId).HasComment("თანამშრომელი");
        builder.Property(e => e.AssignmentOrderId)
            .HasComment("მოხსნის ბრძანებაში: დანიშვნა, რომლის ხელფასიც იხსნება");
        builder.Property(e => e.SalaryPartTypeId).HasComment("ხელფასის სახე (დანიშვნა): უწყისის მდგენელის ტიპი");
        builder.Property(e => e.GrossAmount).HasComment("დარიცხული ხელფასი (დანიშვნა)");
        builder.Property(e => e.Pension2).HasComment("საპენსიო 2% (დანიშვნა)");
        builder.Property(e => e.IncomeTax).HasComment("საშემოსავლო (დანიშვნა)");
        builder.Property(e => e.NetAmount).HasComment("ხელზე ასაღები (დანიშვნა)");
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

        //ერთ დანიშვნას ერთი მოხსნა აქვს: ერთი-ერთზე კავშირის FK-ს EF უნიკალურ (ფილტრიან) ინდექსს უკეთებს
        builder.HasOne(d => d.AssignmentOrder).WithOne(p => p.RemovalOrder)
            .HasForeignKey<SalaryOrder>(d => d.AssignmentOrderId).OnDelete(DeleteBehavior.Restrict);
    }
}
