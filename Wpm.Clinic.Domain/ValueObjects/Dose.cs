namespace Wpm.Clinic.Domain.ValueObjects
{
    /// <summary>
    /// 药物剂量
    /// </summary>
    public record Dose
    {
        /// <summary>
        /// 数量
        /// </summary>
        public decimal Quantity { get; init; }

        /// <summary>
        /// 单位
        /// </summary>
        public UnitOfMeasure Unit { get; init; }

        public Dose(decimal quantity, UnitOfMeasure unit)
        {
            Quantity = quantity;
            Unit = unit;
        }
    }

    /// <summary>
    /// 药物的计量单位枚举
    /// </summary>
    public enum  UnitOfMeasure
    {
        mg,
        ml,
        tablet
    }
}
