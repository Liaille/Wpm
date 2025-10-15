using Microsoft.EntityFrameworkCore;
using Wpm.Clinic.Domain.Entities;
using Wpm.Clinic.Domain.ValueObjects;

namespace Wpm.Clinic.Api.Infrastructure
{
    public class ClinicDbContext(DbContextOptions options) : DbContext(options)
    {
        //public DbSet<Consultation> Consultations { get; set; }

        // 替换为使用事件数据表来存储会诊记录
        public DbSet<ConsultationEventData> Consultations { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    modelBuilder.Entity<Consultation>(entity =>
        //    {
        //        entity.HasKey(c => c.Id);

        //        entity.Property(c => c.PatientId)
        //            .HasConversion(v => v.Value, v => new PatientId(v));

        //        entity.OwnsOne(c => c.Diagnosis);
        //        entity.OwnsOne(c => c.Treatment);
        //        entity.OwnsOne(c => c.CurrentWeight);
        //        entity.OwnsOne(c => c.When);

        //        entity.OwnsMany(c => c.AdministeredDrugs, a =>
        //        {
        //            a.WithOwner().HasForeignKey("ConsultationId");
        //            a.OwnsOne(d => d.DrugId);
        //            a.OwnsOne(d => d.Dose);
        //        });

        //        entity.OwnsMany(c => c.VitalSignReadings, v =>
        //        {
        //            v.WithOwner().HasForeignKey("ConsultationId");
        //        });
        //    });

        //    modelBuilder.Entity<DrugAdministration>(entity =>
        //    {
        //        entity.HasKey(d => d.Id);

        //        entity.Property(d => d.DrugId)
        //            .HasConversion(v => v.Value, v => new DrugId(v));

        //        entity.OwnsOne(d => d.Dose);
        //    });

        //    modelBuilder.Entity<VitalSigns>(entity =>
        //    {
        //        entity.HasKey(v => v.Id);
        //    });
        //}


    }

    public static class ClinicDbContextExtensions
    {
        /// <summary>
        /// 自定义拓展方法，确保数据库和表创建
        /// </summary>
        /// <param name="app"></param>
        public static void EnsureDbIsCreated(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
            context.Database.EnsureCreated();
            context.Database.CloseConnection();
        }
    }
}
