using Wpm.Management.Domain.Events;
using Wpm.Management.Domain.ValueObjects;
using Wpm.SharedKernel;

namespace Wpm.Management.Domain.Entities
{
    /// <summary>
    /// 宠物实体
    /// </summary>
    public class Pet : Entity
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// 年龄
        /// </summary>
        public int Age { get; init; }

        /// <summary>
        /// 颜色
        /// </summary>
        public string Color { get; init; }

        /// <summary>
        /// 体重
        /// </summary>
        public Weight? Weight { get; private set; }

        public WeightClass WeightClass { get; private set; }

        /// <summary>
        /// 性别
        /// </summary>
        public SexOfPet Sex { get; init; }

        /// <summary>
        /// 品种编号
        /// </summary>
        public BreedId BreedId { get; init; }

        public Pet(Guid id, string name, int age, string color, SexOfPet sex, BreedId breedId)
        {
            Id = id;
            Name = name;
            Age = age;
            Color = color;
            Sex = sex;
            BreedId = breedId;
        }

        public void SetWeight(Weight weight, IBreedService breedService)
        {
            Weight = weight;
            SetWeightClass(breedService);
            DomainEvents.PetWeightUpdated.Publish(new OnPetWeightUpdated(Id, Weight));
        }

        private void SetWeightClass(IBreedService breedService)
        {
            var desiredBreed = breedService.GetBreed(BreedId.Value);

            var (from, to) = Sex switch
            {
                SexOfPet.Male => (desiredBreed.MaleIdealWeight.From, desiredBreed.MaleIdealWeight.To),
                SexOfPet.Female => (desiredBreed.FemaleIdealWeight.From, desiredBreed.FemaleIdealWeight.To),
                _ => throw new ArgumentOutOfRangeException($"Valid values are: {string.Join(", ", Enum.GetNames(typeof(SexOfPet)))}", nameof(Sex))
            };

            WeightClass = Weight?.Value switch
            {
                _ when Weight?.Value < from => WeightClass.Underweight,
                _ when Weight?.Value > to => WeightClass.Overweight,
                _ => WeightClass.Ideal
            };
        }
    }

    /// <summary>
    /// 宠物性别枚举
    /// </summary>
    public enum SexOfPet
    {
        /// <summary>
        /// 雄性
        /// </summary>
        Male,

        /// <summary>
        /// 雌性
        /// </summary>
        Female
    }

    /// <summary>
    /// 体重等级枚举
    /// </summary>
    public enum WeightClass
    {
        /// <summary>
        /// 未知，默认值
        /// </summary>
        Unknown,

        /// <summary>
        /// 体重正常
        /// </summary>
        Ideal,

        /// <summary>
        /// 体重不足
        /// </summary>
        Underweight,

        /// <summary>
        /// 超重
        /// </summary>
        Overweight
    }
}
