using Wpm.Clinic.Domain.Events;
using Wpm.Clinic.Domain.ValueObjects;
using Wpm.SharedKernel;

namespace Wpm.Clinic.Domain.Entities
{
    /// <summary>
    /// 诊所中的咨询聚合根
    /// </summary>
    public class Consultation : AggregateRoot
    {
        /// <summary>
        /// 咨询开始时间
        /// 替换为使用DateTimeRange类型的When属性
        /// </summary>
        //public DateTime StartedAt { get; init; }

        /// <summary>
        /// 咨询结束时间
        /// 替换为使用DateTimeRange类型的When属性
        /// </summary>
        //public DateTime EndedAt { get; private set; }

        /// <summary>
        /// 会诊开始和结束时间
        /// </summary>
        public DateTimeRange When { get; private set; } = default!;

        /// <summary>
        /// 诊断
        /// </summary>
        public Text? Diagnosis { get; private set; }

        /// <summary>
        /// 治疗
        /// </summary>
        public Text? Treatment { get; private set; }

        /// <summary>
        /// 患者编号
        /// </summary>
        public PatientId PatientId { get; private set; } = default!; // 使用空包容运算符来抑制CS8618未初始化警告，因为它确定会在后续逻辑中赋值

        /// <summary>
        /// 当前体重
        /// </summary>
        public Weight? CurrentWeight { get; private set; }

        /// <summary>
        /// 咨询状态
        /// </summary>
        public ConsultationStatus Status { get; private set; }

        /// <summary>
        /// 给药列表(外部访问)
        /// </summary>
        public IReadOnlyCollection<DrugAdministration> AdministeredDrugs => administeredDrugs;

        /// <summary>
        /// 给药列表(内部访问)
        /// </summary>
        private readonly List<DrugAdministration> administeredDrugs = [];

        /// <summary>
        /// 生命体征读数列表(外部访问)
        /// </summary>
        public IReadOnlyCollection<VitalSigns> VitalSignReadings => vitalSignReadings;

        /// <summary>
        /// 生命体征读数列表(内部访问)
        /// </summary>
        private readonly List<VitalSigns> vitalSignReadings = [];

        public Consultation(PatientId patientId)
        {
            //Id = Guid.NewGuid();
            //PatientId = patientId;
            //Status = ConsultationStatus.Open;
            ////StartedAt = DateTime.UtcNow;
            //When = DateTime.UtcNow;
            // 修改为使用领域事件来创建咨询
            ApplyDomainEvent(new OnConsultationStarted(Guid.NewGuid(), patientId, DateTime.UtcNow));
        }

        public Consultation(IEnumerable<IDomainEvent> domainEvents)
        {
            LoadFromHistory(domainEvents);
        }

        /// <summary>
        /// 添加生命体征读数
        /// </summary>
        /// <param name="vitalSigns"></param>
        public void RegisterVitalSigns(IEnumerable<VitalSigns> vitalSigns)
        {
            ValidateConsultationStatus();
            vitalSignReadings.AddRange(vitalSigns);
        }

        /// <summary>
        /// 添加给药记录
        /// </summary>
        /// <param name="drugId"></param>
        /// <param name="dose"></param>
        public void AdministerDrug(DrugId drugId, Dose dose)
        {
            ValidateConsultationStatus();
            var drugAdministration = new DrugAdministration(drugId, dose);
            administeredDrugs.Add(drugAdministration);
        }

        /// <summary>
        /// 结束咨询
        /// </summary>
        /// <exception cref="InvalidOperationException"></exception>
        public void End()
        {
            //ValidateConsultationStatus();
            //if (Diagnosis == null || Treatment == null || CurrentWeight == null)
            //{
            //    throw new InvalidOperationException("Cannot close consultation without diagnosis, treatment, and current weight.");
            //}
            //Status = ConsultationStatus.Closed;
            ////EndedAt = DateTime.UtcNow;
            //When = new DateTimeRange(When.StartedAt, DateTime.UtcNow);
            // 修改为使用领域事件来结束咨询
            ApplyDomainEvent(new OnConsultationEnded(Id, DateTime.UtcNow));
        }

        public void SetWeight(Weight weight)
        {
            //ValidateConsultationStatus();
            //CurrentWeight = weight;
            // 修改为使用领域事件来更新体重
            ApplyDomainEvent(new OnWeightUpdated(Id, weight));
        }

        public void SetDiagnosis(Text diagnosis)
        {
            //ValidateConsultationStatus();
            //Diagnosis = diagnosis;
            // 修改为使用领域事件来更新诊断
            ApplyDomainEvent(new OnDiagnosisUpdated(Id, diagnosis));
        }

        public void SetTreatment(Text treatment)
        {
            //ValidateConsultationStatus();
            //Treatment = treatment;
            // 修改为使用领域事件来更新治疗
            ApplyDomainEvent(new OnTreatmentUpdated(Id, treatment));
        }

        private void ValidateConsultationStatus()
        {
            if (Status == ConsultationStatus.Closed)
            {
                throw new InvalidOperationException("Cannot modify a closed consultation.");
            }
        }

        protected override void ChangeStateByUsingDomainEvent(IDomainEvent domainEvent)
        {
            switch (domainEvent)
            {
                case OnConsultationStarted e:
                    Id = e.Id;
                    PatientId = e.PatientId;
                    Status = ConsultationStatus.Open;
                    When = e.StartedAt;
                    break;
                case OnDiagnosisUpdated e:
                    ValidateConsultationStatus();
                    Diagnosis = e.Diagnosis;
                    break;
                case OnTreatmentUpdated e:
                    ValidateConsultationStatus();
                    Treatment = e.Treatment;
                    break;
                case OnWeightUpdated e:
                    ValidateConsultationStatus();
                    CurrentWeight = e.Weight;
                    break;
                case OnConsultationEnded e:
                    ValidateConsultationStatus();
                    if (Diagnosis == null || Treatment == null || CurrentWeight == null)
                    {
                        throw new InvalidOperationException("Cannot close consultation without diagnosis, treatment, and current weight.");
                    }
                    Status = ConsultationStatus.Closed;
                    When = new DateTimeRange(When.StartedAt, e.EndedAt);
                    break;
                default:
                    break;
            }
        }
    }

    /// <summary>
    /// 咨询状态枚举
    /// </summary>
    public enum ConsultationStatus
    {
        Open,
        Closed
    }
}
