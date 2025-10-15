using Wpm.SharedKernel;

namespace Wpm.Management.Domain.Events
{
    /// <summary>
    /// 宠物体重更新领域事件
    /// </summary>
    public record OnPetWeightUpdated : IDomainEvent
    {
        /// <summary>
        /// 宠物编号
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// 体重
        /// </summary>
        public decimal Weight { get; init; }

        public OnPetWeightUpdated(Guid id, Weight weight)
        {
            Id = id;
            Weight = weight;
        }
    }
}
