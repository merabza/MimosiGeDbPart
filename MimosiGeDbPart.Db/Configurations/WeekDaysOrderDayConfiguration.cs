using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MimosiGeCore.Domain.Models;

namespace MimosiGeDbPart.Db.Configurations;

public sealed class WeekDaysOrderDayConfiguration : IEntityTypeConfiguration<WeekDaysOrderDay>
{
    public void Configure(EntityTypeBuilder<WeekDaysOrderDay> builder)
    {
        builder.ToTable("WeekDaysOrderDays",
            t => t.HasComment("კვირის დღეების ბრძანების დღეები: ოფიციალური და ცენტრის დასვენების ნიშნები"));
        builder.HasKey(e => new { e.WeekDaysOrderId, e.WeekDayId });

        builder.Property(e => e.WeekDaysOrderId).HasComment("ბრძანება");
        builder.Property(e => e.WeekDayId).HasComment("კვირის დღე (1 = ორშაბათი … 7 = კვირა)");
        builder.Property(e => e.IsOfficial).HasComment("ოფიციალური დასვენება");
        builder.Property(e => e.IsOwn).HasComment("ცენტრის დასვენება");

        builder.HasOne(d => d.WeekDaysOrder).WithMany(p => p.Days).HasForeignKey(d => d.WeekDaysOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(d => d.WeekDay).WithMany().HasForeignKey(d => d.WeekDayId).OnDelete(DeleteBehavior.Restrict);
    }
}
