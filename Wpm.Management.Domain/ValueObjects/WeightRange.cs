namespace Wpm.Management.Domain.ValueObjects
{
    /// <summary>
    /// 体重范围
    /// </summary>
    public record WeightRange
    {
        /// <summary>
        /// 体重下限
        /// </summary>
        public decimal From { get; init; }

        /// <summary>
        /// 体重上限
        /// </summary>
        public decimal To { get; init; }

        public WeightRange(decimal from, decimal to)
        {
            From = from;
            To = to;
        }
    }
}
