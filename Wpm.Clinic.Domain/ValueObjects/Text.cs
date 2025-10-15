namespace Wpm.Clinic.Domain.ValueObjects
{
    public record Text
    {
        public string Value { get; init; }

        public Text(string value)
        {
            Validate(value);
            Value = value;
        }

        private void Validate(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Text value cannot be null or whitespace.", nameof(value));
            }
            if (value.Length > 500)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Text value cannot exceed 500 characters.");
            }
        }

        public static implicit operator Text(string value)
        {
            return new Text(value);
        }

        public static implicit operator string(Text text)
        {
            return text.Value;
        }
    }
}
