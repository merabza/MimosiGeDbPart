using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MimosiGeCore.Domain.Models;

namespace MimosiGeDbPart.Db.Configurations;

public sealed class SalaryOrderWeekDayConfiguration : IEntityTypeConfiguration<SalaryOrderWeekDay>
{
    public void Configure(EntityTypeBuilder<SalaryOrderWeekDay> builder)
    {
        builder.ToTable("SalaryOrderWeekDays",
            t => t.HasComment("თანამშრომლის სამუშაო კვირის დღეები ხელფასის დანიშვნის ბრძანებაში"));
        builder.HasKey(e => new { e.SalaryOrderId, e.WeekDayId });

        builder.Property(e => e.SalaryOrderId).HasComment("დანიშვნის ბრძანება");
        builder.Property(e => e.WeekDayId).HasComment("სამუშაო კვირის დღე (1 = ორშაბათი … 7 = კვირა)");

        builder.HasOne(d => d.SalaryOrder).WithMany(p => p.SalaryOrderWeekDays).HasForeignKey(d => d.SalaryOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(d => d.WeekDay).WithMany().HasForeignKey(d => d.WeekDayId).OnDelete(DeleteBehavior.Restrict);
    }
}
