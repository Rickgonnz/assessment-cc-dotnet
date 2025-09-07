using Lib.Repository.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lib.Repository.Mappings;

public class MonsterExtendedMapping: IEntityTypeConfiguration<Monster>
{
    public void Configure(EntityTypeBuilder<Monster> builder)
    {
        // @TODO missing implementation
        builder.HasMany<Battle>()
           .WithOne(b => b.MonsterARelation)
           .HasForeignKey(b => b.MonsterA)
           .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany<Battle>()
            .WithOne(b => b.MonsterBRelation)
            .HasForeignKey(b => b.MonsterB)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany<Battle>()
            .WithOne(b => b.WinnerRelation)
            .HasForeignKey(b => b.Winner)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
