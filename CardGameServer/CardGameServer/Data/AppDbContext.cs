using CardGameServer.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CardGameServer.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserCard> UserCards => Set<UserCard>();
    public DbSet<Deck> Decks => Set<Deck>();
    public DbSet<DeckCard> DeckCards => Set<DeckCard>();
    public DbSet<BattleResult> BattleResults => Set<BattleResult>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<UserCard>()
            .HasIndex(x => new { x.UserId, x.CardId })
            .IsUnique();

        builder.Entity<UserCard>()
            .Property(x => x.Count)
            .IsRequired();

        builder.Entity<Deck>()
            .HasMany(x => x.Cards)
            .WithOne(x => x.Deck)
            .HasForeignKey(x => x.DeckId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<DeckCard>()
            .HasIndex(x => new { x.DeckId, x.CardId })
            .IsUnique();

        builder.Entity<BattleResult>()
            .HasIndex(x => x.BattleId)
            .IsUnique();
    }
}