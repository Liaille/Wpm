using Wpm.SharedKernel;

namespace Wpm.Clinic.Domain.Events
{
    /// <summary>
    /// 诊断更新领域事件
    /// </summary>
    public record OnDiagnosisUpdated : IDomainEvent
    {
        /// <summary>
        /// 会诊编号
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// 诊断内容
        /// </summary>
        public string Diagnosis { get; init; }

        public OnDiagnosisUpdated(Guid id, string diagnosis)
        {
            Id = id;
            Diagnosis = diagnosis;
        }
    }
}
