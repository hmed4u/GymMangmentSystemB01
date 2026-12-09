using GymMangmentSystemB01.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangmentSystemB01.Configurations
{
    public class MemberShipConfiguration : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.Property(x=>x.CreatedAt)
                .HasDefaultValueSql("getdate()");

            builder.HasOne(x=>x.Member)
                .WithMany(x=>x.MemberSubscriptions)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(x => x.Plan)
                .WithMany(x => x.PlanSubscriptions)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
