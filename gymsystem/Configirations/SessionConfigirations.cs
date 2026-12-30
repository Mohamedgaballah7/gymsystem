using gymsystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gymsystem.Configirations
{
    public class SessionConfigirations : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("CK_Capacity", "Capacity between 1 and 25");
                TB.HasCheckConstraint("CK_EndDate", "EndDate > StartDate");

            });
        }
    }
}
