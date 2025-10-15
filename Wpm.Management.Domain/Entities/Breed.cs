using Wpm.Management.Domain.ValueObjects;
using Wpm.SharedKernel;

namespace Wpm.Management.Domain.Entities
{
    /// <summary>
    /// 宠物品种实体
    /// </summary>
    public class Breed : Entity
    {
        /// <summary>
        /// 品种名称
        /// </summary>
        public string Name { get; init; }

        /// <summary>
        /// 雄性理想体重范围
        /// </summary>
        public WeightRange MaleIdealWeight { get; init; }

        /// <summary>
        /// 雌性理想体重范围
        /// </summary>
        public WeightRange FemaleIdealWeight { get; init; }

        public Breed(Guid id, string name, WeightRange maleIdealWeight, WeightRange femaleIdealWeight)
        {
            Id = id;
            Name = name;
            MaleIdealWeight = maleIdealWeight;
            FemaleIdealWeight = femaleIdealWeight;
        }
    }

    
}
