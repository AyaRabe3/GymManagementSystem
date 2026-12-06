using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class TrainerConfiguration :GymUserConfiguration<Trainer>,IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
           base.Configure(builder);
           
           builder.Property(m => m.CreatedAt)
              .HasDefaultValueSql("GETDATE()");
           
           builder.Property(m => m.HireDate)
              .HasDefaultValueSql("GETDATE()");
        }
    }
}
