namespace Wpm.Clinic.Domain.ValueObjects
{
    /// <summary>
    /// 患者编号
    /// </summary>
    public record PatientId
    {
        public Guid Value { get; init; }

        public PatientId(Guid value)
        {
            if (value == Guid.Empty) throw new ArgumentException("PatientId cannot be an empty GUID.", nameof(value));
            Value = value;
        }

        public static implicit operator PatientId(Guid value)
        {
            return new PatientId(value);
        }

        public static implicit operator Guid(PatientId patientId)
        {
            return patientId.Value;
        }
    }
}
