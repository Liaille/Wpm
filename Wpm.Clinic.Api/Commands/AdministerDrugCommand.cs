using Wpm.Clinic.Domain.ValueObjects;

namespace Wpm.Clinic.Api.Commands
{
    /// <summary>
    /// 给药
    /// </summary>
    public record AdministerDrugCommand 
    { 
        /// <summary>
        /// 会诊编号
        /// </summary>
        public Guid ConsultationId { get; set; }

        /// <summary>
        /// 药物编号
        /// </summary>
        public Guid DrugId { get; set; }

        /// <summary>
        /// 药物剂量
        /// </summary>
        public decimal Quantity { get; set; }

        /// <summary>
        /// 计量单位
        /// </summary>
        public UnitOfMeasure Unit { get; set; }
    }
}
