namespace Wpm.Clinic.Domain.ValueObjects
{
    /// <summary>
    /// 药物编号
    /// </summary>
    public record DrugId
    {
        public Guid Value { get; init; }

        public DrugId(Guid value)
        {
            Value = value;
        }

        public static implicit operator DrugId(Guid value)
        {
            return new DrugId(value);
        }

        public static implicit operator Guid(DrugId drugId)
        {
            return drugId.Value;
        }
    }
}
