using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MimosiGeCore.Domain.Models;

namespace MimosiGeDbPart.Db.Configurations;

public sealed class SalaryHeaderOrderConfiguration : IEntityTypeConfiguration<SalaryHeaderOrder>
{
    public void Configure(EntityTypeBuilder<SalaryHeaderOrder> builder)
    {
        builder.ToTable("SalaryHeaderOrders",
            t => t.HasComment("ბრძანებები, რომლებითაც უწყისი დაითვალა (უწყისის გამოთვლა წერს)"));
        builder.HasKey(e => new { e.ShId, e.SalaryOrderId });

        builder.HasIndex(e => e.SalaryOrderId);

        builder.Property(e => e.ShId).HasComment("უწყისი");
        builder.Property(e => e.SalaryOrderId).HasComment("ბრძანება");

        //გამოთვლილი ჩანაწერებია: უწყისთან ან ბრძანებასთან ერთად იშლება
        builder.HasOne(d => d.SalaryHeader).WithMany(p => p.SalaryHeaderOrders).HasForeignKey(d => d.ShId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(d => d.SalaryOrder).WithMany(p => p.SalaryHeaderOrders).HasForeignKey(d => d.SalaryOrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
