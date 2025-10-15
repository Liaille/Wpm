using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Wpm.Clinic.Api.Commands;
using Wpm.Clinic.Api.Infrastructure;
using Wpm.Clinic.Domain.Entities;
using Wpm.Clinic.Domain.ValueObjects;
using Wpm.SharedKernel;

namespace Wpm.Clinic.Api.Application
{
    public class ClinicApplicationService(ClinicDbContext dbContext)
    {
        public async Task<Guid> Handle(StartConsultationCommand command)
        {
            Consultation consultation = new(command.PatientId);
            //await dbContext.Consultations.AddAsync(consultation);
            // 替换dbContext.SaveChangesAsync为SaveAsync
            //await dbContext.SaveChangesAsync();
            await SaveAsync(consultation);
            return consultation.Id;
        }

        public async Task Handle(EndConsultationCommand command)
        {
            //Consultation? consultation = await dbContext.Consultations.FindAsync(command.ConsultationId) ?? throw new KeyNotFoundException($"Consultation {command.ConsultationId} not found.");
            Consultation consultation = await LoadAsync(command.ConsultationId);
            consultation.End();
            await SaveAsync(consultation);
        }

        public async Task Handle(SetDiagnosisCommand command)
        {
            //Consultation? consultation = await dbContext.Consultations.FindAsync(command.ConsultationId) ?? throw new KeyNotFoundException($"Consultation {command.ConsultationId} not found.");
            Consultation consultation = await LoadAsync(command.ConsultationId);
            consultation.SetDiagnosis(command.Diagnosis);
            await SaveAsync(consultation);
        }

        public async Task Handle(SetTreatmentCommand command)
        {
            //Consultation? consultation = await dbContext.Consultations.FindAsync(command.ConsultationId) ?? throw new KeyNotFoundException($"Consultation {command.ConsultationId} not found.");
            Consultation consultation = await LoadAsync(command.ConsultationId);
            consultation.SetTreatment(command.Treatment);
            await SaveAsync(consultation);
        }

        public async Task Handle(SetWeightCommand command)
        {
            //Consultation? consultation = await dbContext.Consultations.FindAsync(command.ConsultationId) ?? throw new KeyNotFoundException($"Consultation {command.ConsultationId} not found.");
            Consultation consultation = await LoadAsync(command.ConsultationId);
            consultation.SetWeight(command.Weight);
            await SaveAsync(consultation);
        }

        public async Task Handle(AdministerDrugCommand command)
        {
            //Consultation? consultation = await dbContext.Consultations.FindAsync(command.ConsultationId) ?? throw new KeyNotFoundException($"Consultation {command.ConsultationId} not found.");
            Consultation consultation = await LoadAsync(command.ConsultationId);
            consultation.AdministerDrug(command.DrugId, new Dose(command.Quantity, command.Unit));
            await SaveAsync(consultation);
        }

        public async Task Handle(RegisterVitalSignsCommand command)
        {
            //Consultation? consultation = await dbContext.Consultations.FindAsync(command.ConsultationId) ?? throw new KeyNotFoundException($"Consultation {command.ConsultationId} not found.");
            Consultation consultation = await LoadAsync(command.ConsultationId);
            var vitalSigns = command.VitalSignReadings.Select(vs => new VitalSigns(vs.ReadingDateTime, vs.Temperature, vs.HeartRate, vs.RespiratoryRate));
            consultation.RegisterVitalSigns(vitalSigns);
            await SaveAsync(consultation);
        }

        public async Task SaveAsync(Consultation consultation)
        {
            var aggregateId = $"{nameof(Consultation)}-{consultation.Id}";
            var changes = consultation.Changes.Select(e => new ConsultationEventData(Guid.NewGuid(),
                                                                                     aggregateId,
                                                                                     e.GetType().Name,
                                                                                     JsonConvert.SerializeObject(e),
                                                                                     e.GetType().AssemblyQualifiedName ?? string.Empty));
            if (!changes.Any()) return;
            foreach (var change in changes)
            {
                await dbContext.Consultations.AddAsync(change);
            }
            await dbContext.SaveChangesAsync();
            consultation.ClearChanges();
        }

        public async Task<Consultation> LoadAsync(Guid id)
        {
            string aggregateId = $"{nameof(Consultation)}-{id}";
            var result = await dbContext.Consultations
                                        .Where(e => e.AggregateId == aggregateId)
                                        .ToListAsync();
            var domainEvents = result.Select(e =>
            {
                var assemblyQualifiedName = e.AssemblyQualifiedName;
                var eventType = Type.GetType(assemblyQualifiedName);
                var data = JsonConvert.DeserializeObject(e.Data, eventType!);
                return data as IDomainEvent;
            });

            var aggregate = new Consultation(domainEvents!);

            return aggregate;
        }
    }
}
