using Microsoft.EntityFrameworkCore;
using Wpm.Management.Domain.Entities;
using Wpm.Management.Domain.ValueObjects;

namespace Wpm.Management.Api.Infrastructure
{
    public class ManagementDbContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<Pet> Pets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 指定主键
            modelBuilder.Entity<Pet>().HasKey(p => p.Id);
            // 配置值对象属性 BreedId，以便使用给定的转换表达式在数据库中转换属性值
            modelBuilder.Entity<Pet>().Property(p => p.BreedId)
                                      .HasConversion(v => v.Value, v => BreedId.Create(v));
            modelBuilder.Entity<Pet>().OwnsOne(p => p.Weight);
        }
    }

    public static class ManagementDbContextExtensions
    {
        /// <summary>
        /// 自定义拓展方法，确保数据库创建
        /// </summary>
        /// <param name="app"></param>
        public static void EnsureDbIsCreated(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ManagementDbContext>();
            context.Database.EnsureCreated();
            context.Database.CloseConnection();
        }
    }
}
