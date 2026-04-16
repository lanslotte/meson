using Microsoft.EntityFrameworkCore;
using MesonApp.Models;
using System.IO;

namespace MesonApp.Global
{
    public class DatabaseContext : DbContext
    {
        // DbSet<T> 属性对应数据库中的表
        public DbSet<CTask> Tasks { get; set; }
        public DbSet<Node> Nodes { get; set; }

        // 配置数据库连接
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
            // optionsBuilder.EnableSensitiveDataLogging();
            // optionsBuilder.EnableDetailedErrors();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<CTask>().HasKey(t => t.Id);
            modelBuilder.Entity<Node>().HasKey(n => n.Id);
            modelBuilder.Entity<Node>()
                .HasOne(n => n.Task)
                .WithMany(t => t.Nodes)
                .HasForeignKey(n => n.TaskId);

            // 添加复合索引：TaskId + SortIndex
            modelBuilder.Entity<Node>()
                .HasIndex(n => new { n.TaskId, n.SortIndex })
                .HasDatabaseName("IX_Nodes_TaskId_SortIndex");

        }
    }
}
