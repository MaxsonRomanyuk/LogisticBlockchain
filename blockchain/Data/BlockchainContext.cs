using blockchain.Models;
using Microsoft.EntityFrameworkCore;

namespace blockchain.Data
{
    public class BlockchainContext : DbContext
    {
        public DbSet<Block> Blocks { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        public BlockchainContext(DbContextOptions<BlockchainContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Block>()
                .HasOne(b => b.Transaction)
                .WithMany()
                .HasForeignKey(b => b.TransactionId);
        }
    }
}
