using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MimosiGeCore.Domain.Models;

namespace MimosiGeDbPart.Db.Configurations;

public sealed class WeekDaysOrderNumberConfiguration : IEntityTypeConfiguration<WeekDaysOrderNumber>
{
    public void Configure(EntityTypeBuilder<WeekDaysOrderNumber> builder)
    {
        builder.ToTable("WeekDaysOrderNumbers",
            t => t.HasComment("კვირის დღეების ბრძანებების ნომრების მთვლელი ნომრის წლების მიხედვით"));
        builder.HasKey(e => e.NumberYear);

        builder.Property(e => e.NumberYear).ValueGeneratedNever()
            .HasComment("ნომრის წელი: გამოცემის წლის ბოლო ორი ციფრი");
        //ერთდროული შენახვისას ერთი ნომერი ორჯერ არ გაიცემა (როგორც SalaryOrderNumbers)
        builder.Property(e => e.LastNumber).IsConcurrencyToken().HasComment("ბოლოს გაცემული ნომერი");
    }
}
