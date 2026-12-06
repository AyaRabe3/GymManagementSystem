using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<T> builder)
        {
            builder.Property(u => u.Name)
                .HasColumnType("varchar(50)");
            builder.Property(u => u.Email)
                .HasColumnType("varchar(100)");
            builder.Property(u => u.Phone)
                .HasColumnType("varchar(11)");
            builder.Property(u => u.Phone).IsUnicode();
            builder.Property(u => u.Email).IsUnicode();
            builder.ComplexProperty(u => u.Address);
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Email", "[Email] like '_%@_%._%'");
                t.HasCheckConstraint("CK_Phone", "[Phone] like '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
            });
        }
    
    }
}
