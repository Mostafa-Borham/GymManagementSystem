using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(x => x.Phone).HasColumnType("varchar").HasMaxLength(50);
            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.Phone).IsUnique();
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("Email_FormatCheck", "Email LIKE '_@_%._%'");
                t.HasCheckConstraint("Phone_FormatCheck", "Len(Phone) = 11 AND Phone LIKE '+[0-9]%'");
            });
            builder.ComplexProperty(x => x.Address);
        }
    }
}
