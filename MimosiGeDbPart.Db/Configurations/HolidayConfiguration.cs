using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MimosiGeCore.Domain.Models;

namespace MimosiGeDbPart.Db.Configurations;

public sealed class HolidayConfiguration : IEntityTypeConfiguration<Holiday>
{
    public void Configure(EntityTypeBuilder<Holiday> builder)
    {
        builder.ToTable("Holidays",
            t => t.HasComment("არასამუშაო დღეები კვირის გარდა (ხელფასის სამუშაო დღეების დასათვლელად)"));
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasComment("იდენტიფიკატორი");
        builder.Property(e => e.HolidayName).HasMaxLength(100).HasComment("დასახელება");
        builder.Property(e => e.HolidayDate)
            .HasComment("თარიღი; ყოველწლიურისთვის პირველი დღე, საიდანაც მოქმედებს");
        builder.Property(e => e.IsYearly).HasDefaultValue(false)
            .HasComment("ყოველწლიური: ყოველ წელს თარიღის დღესა და თვეზე მეორდება");
        builder.Property(e => e.ValidTo)
            .HasComment("ყოველწლიურის მოქმედების დასასრული (ჩათვლით); ცარიელი: მუდმივად მოქმედებს");
    }
}
