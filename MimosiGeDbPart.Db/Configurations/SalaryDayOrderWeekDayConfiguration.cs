using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MimosiGeCore.Domain.Models;

namespace MimosiGeDbPart.Db.Configurations;

public sealed class SalaryDayOrderWeekDayConfiguration : IEntityTypeConfiguration<SalaryDayOrderWeekDay>
{
    public void Configure(EntityTypeBuilder<SalaryDayOrderWeekDay> builder)
    {
        builder.ToTable("SalaryDayOrderWeekDays",
            t => t.HasComment("არასამუშაო კვირის დღეები ხელფასის დარიცხვის რიცხვის ბრძანებაში"));

        builder.HasKey(e => new { e.SalaryDayOrderId, e.WeekDayId });

        builder.Property(e => e.SalaryDayOrderId).HasComment("ბრძანება");
        builder.Property(e => e.WeekDayId).HasComment("კვირის დღე (1 = ორშაბათი … 7 = კვირა)");
        builder.Property(e => e.IsOfficial).HasComment("ოფიციალური არასამუშაო დღე");
        builder.Property(e => e.IsOwn).HasComment("ცენტრის არასამუშაო დღე");

        builder.HasOne(d => d.SalaryDayOrder).WithMany(p => p.SalaryDayOrderWeekDays)
            .HasForeignKey(d => d.SalaryDayOrderId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(d => d.WeekDay).WithMany().HasForeignKey(d => d.WeekDayId).OnDelete(DeleteBehavior.Restrict);
    }
}
