using gymsystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gymsystem.Configirations
{

    public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(U => U.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(U => U.Phone).HasColumnType("varchar").HasMaxLength(11);
           
            builder.HasIndex(U => U.Email).IsUnique();
            builder.HasIndex(U => U.Phone).IsUnique();

            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("Ck_Email", "Email like '%@_%._%'");
                TB.HasCheckConstraint("Ck_Phone", "Len(Phone) = 11 And Phone like '01[0125]%'");
            });

            builder.ComplexProperty(U => U.Address);
        }
    }
}
