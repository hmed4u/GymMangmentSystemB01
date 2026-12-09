using GymMangmentSystemB01.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace GymMangmentSystemB01.Configurations
{
    public class MemberConfigurations : GymUseConfiguration<Member> , IEntityTypeConfiguration<Member> 
    { 
        public new void Configure(EntityTypeBuilder<Member> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.CreatedAt)
                .HasColumnName("JoinDate")
                .HasDefaultValueSql("getdate()");
        }

    }
}
