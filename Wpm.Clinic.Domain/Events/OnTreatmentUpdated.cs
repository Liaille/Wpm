using Wpm.SharedKernel;

namespace Wpm.Clinic.Domain.Events
{
    /// <summary>
    /// 治疗更新领域事件
    /// </summary>
    public record OnTreatmentUpdated : IDomainEvent
    {
        /// <summary>
        /// 会诊编号
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// 治疗内容
        /// </summary>
        public string Treatment { get; init; }

        public OnTreatmentUpdated(Guid id, string treatment)
        {
            Id = id;
            Treatment = treatment;
        }
    }
}
