using GymMangmentSystemB01.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangmentSystemB01.Configurations
{
    public class TraineConfiguration : GymUseConfiguration<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("getdate()");

            builder.Property(x => x.HireDate)
                .HasDefaultValueSql("getdate()");

        }

    }
}
