using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configuration
{
    public class MemebershipConfig : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");

            builder.HasOne(m => m.Plan).WithMany(p => p.Memberships).HasForeignKey(m => m.PlanId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
