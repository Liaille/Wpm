namespace Wpm.Management.Domain.ValueObjects
{
    public record BreedId
    {
        private readonly IBreedService? breedService;
        public Guid Value { get; init; }

        private BreedId(Guid value)
        {
            Value = value;
        }

        /// <summary>
        /// 此处另外一个选择是创建另一个领域服务IBreedIdValidationService
        /// 来专门创建BreedId和验证品种ID
        /// </summary>
        /// <param name="value"></param>
        /// <param name="breedService"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public BreedId(Guid value, IBreedService breedService)
        {
            this.breedService = breedService ?? throw new ArgumentNullException(nameof(breedService));
            ValidateBreedId(value);
            Value = value;
        }

        public static BreedId Create(Guid value)
        {
            return new BreedId(value);
        }

        /// <summary>
        /// 校验注入的IBreedService中是否存在该品种ID
        /// </summary>
        /// <param name="breadId"></param>
        /// <exception cref="KeyNotFoundException"></exception>
        private void ValidateBreedId(Guid breadId)
        {
            if (breedService?.GetBreed(breadId) == null) throw new KeyNotFoundException($"Breed with ID {breadId} not found.");
        }
    }
}
