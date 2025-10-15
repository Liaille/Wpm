using Wpm.SharedKernel;

namespace Wpm.Clinic.Domain.Events
{
    /// <summary>
    /// 会诊结束领域事件
    /// </summary>
    public record OnConsultationEnded : IDomainEvent
    {
        /// <summary>
        /// 会诊编号
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// 会诊结束时间
        /// </summary>
        public DateTime EndedAt { get; init; }

        public OnConsultationEnded(Guid id, DateTime endedAt)
        {
            Id = id;
            EndedAt = endedAt;
        }
    }
}
