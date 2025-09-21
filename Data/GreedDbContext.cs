using Microsoft.EntityFrameworkCore;
using PF_LAB3_BSIT31A2_BIANCA_DOLLENTE.Models;

namespace PF_LAB3_BSIT31A2_BIANCA_DOLLENTE.Data
{

    public class GreedDbContext : DbContext
    {
        public GreedDbContext(DbContextOptions<GreedDbContext> options)
            : base(options)
        {
        }

        public DbSet<Card> Cards { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Card>(entity =>
            {
  
                entity.ToTable("Cards");


                entity.HasKey(e => e.Id);


                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.CharacterImageUrl)
                    .HasMaxLength(255);

                entity.Property(e => e.CreatedByUserId)
                    .IsRequired()
                    .HasMaxLength(450);


                entity.Property(e => e.Rarity)
                    .HasConversion<string>()
                    .IsRequired();

                entity.Property(e => e.CardType)
                    .HasConversion<string>()
                    .IsRequired();

              
                entity.HasIndex(e => e.CardNumber)
                    .IsUnique()
                    .HasDatabaseName("IX_Cards_CardNumber");

                entity.Property(e => e.CreatedDate)
                    .HasDefaultValueSql("GETDATE()");
            });

        }
    }
}
