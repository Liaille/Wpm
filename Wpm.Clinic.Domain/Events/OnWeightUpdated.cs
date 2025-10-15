using Wpm.SharedKernel;

namespace Wpm.Clinic.Domain.Events
{
    /// <summary>
    /// 体重更新领域事件
    /// </summary>
    public record OnWeightUpdated : IDomainEvent
    {
        /// <summary>
        /// 会诊编号
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// 体重
        /// </summary>
        public decimal Weight { get; init; }

        public OnWeightUpdated(Guid id, decimal weight)
        {
            Id = id;
            Weight = weight;
        }
    }
}
