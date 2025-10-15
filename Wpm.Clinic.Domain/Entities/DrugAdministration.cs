using Wpm.Clinic.Domain.ValueObjects;
using Wpm.SharedKernel;

namespace Wpm.Clinic.Domain.Entities
{
    /// <summary>
    /// 药物给药
    /// </summary>
    #nullable disable
    public class DrugAdministration : Entity
    {
        /// <summary>
        /// 药物编号
        /// </summary>
        public DrugId DrugId { get; init; }

        /// <summary>
        /// 药物剂量
        /// </summary>
        public Dose Dose { get; init; }

        public DrugAdministration()
        {

        }

        public DrugAdministration(DrugId drugId, Dose dose)
        {
            Id = Guid.NewGuid();
            DrugId = drugId;
            Dose = dose;
        }
    }
}
