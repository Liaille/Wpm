using Wpm.SharedKernel;

namespace Wpm.Clinic.Domain.Events
{
    /// <summary>
    /// 会诊开始领域事件
    /// </summary>
    public record OnConsultationStarted : IDomainEvent
    {
        /// <summary>
        /// 会诊编号
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// 患者编号
        /// </summary>
        public Guid PatientId { get; init; }

        /// <summary>
        /// 会诊开始时间
        /// </summary>
        public DateTime StartedAt { get; init; }

        public OnConsultationStarted(Guid id, Guid patientId, DateTime startedAt)
        {
            Id = id;
            PatientId = patientId;
            StartedAt = startedAt;
        }
    }
}
