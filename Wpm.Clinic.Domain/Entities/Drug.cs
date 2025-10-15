using Wpm.SharedKernel;

namespace Wpm.Clinic.Domain.Entities
{
    /// <summary>
    /// 药物
    /// </summary>
    public class Drug : Entity
    {
        public required string Name { get; init; }
    }
}
