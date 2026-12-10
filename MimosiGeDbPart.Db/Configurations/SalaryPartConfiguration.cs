using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MimosiGeCore.Domain.Models;

namespace MimosiGeDbPart.Db.Configurations;

public sealed record SalaryPartConfiguration : IEntityTypeConfiguration<SalaryPart>
{
    public void Configure(EntityTypeBuilder<SalaryPart> entity)
    {
        entity.ToTable("SalaryParts", t => t.HasComment("ხელფასის მდგენელები (დანამატები და გამოქვითვები)"));
        entity.HasKey(e => e.SpId);

        entity.HasIndex(e => e.TeacherContractId);

        entity.HasIndex(e => e.ShId);

        entity.HasIndex(e => e.SalaryOrderId);

        entity.Property(e => e.SpId).HasComment("მდგენელის იდენტიფიკატორი");
        entity.Property(e => e.SalaryPartTypeId).HasComment("ხელფასის მდგენელის ტიპი");
        entity.Property(e => e.ShId).HasComment("სათაურის იდენტიფიკატორი");
        entity.Property(e => e.SpAmount).HasDefaultValue(0m).HasComment("თანხა (გამოქვითვაც დადებითი რიცხვით იწერება)")
            .HasColumnType("money");
        entity.Property(e => e.TeacherContractId).HasComment("თანამშრომელი");
        entity.Property(e => e.SalaryOrderId)
            .HasComment("დანიშვნის ბრძანება, რომლის ხელფასიც გამოთვლამ ჩაწერა (ხელით შეტანილს არ აქვს)");

        entity.HasOne(d => d.SalaryHeader).WithMany(p => p.SalaryParts).HasForeignKey(d => d.ShId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(d => d.SalaryPartType).WithMany(p => p.SalaryParts).HasForeignKey(d => d.SalaryPartTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(d => d.TeacherContract).WithMany(p => p.SalaryParts).HasForeignKey(d => d.TeacherContractId)
            .OnDelete(DeleteBehavior.Restrict);

        //ბრძანების წაშლა ჯერ მის მდგენელებს შლის
        entity.HasOne(d => d.SalaryOrder).WithMany(p => p.SalaryParts).HasForeignKey(d => d.SalaryOrderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
