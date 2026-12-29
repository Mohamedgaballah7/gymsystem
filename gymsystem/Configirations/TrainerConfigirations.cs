using gymsystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gymsystem.Configirations
{
    public class TrainerConfigirations : GymUserConfigurations<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            base.Configure(builder);
            builder.Property(T => T.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
