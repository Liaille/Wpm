using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wpm.Clinic.Domain.ValueObjects
{
    public record DateTimeRange
    {
        public DateTime StartedAt { get; init; }

        public DateTime? EndedAt { get; init; }

        public string? Duration { get 
            {
                if (EndedAt is null) return "Ongoing";
                TimeSpan elapsedTime = EndedAt.Value - StartedAt;
                return $"Duration: {elapsedTime.Days} days, {elapsedTime.Hours} hours, {elapsedTime.Minutes} minutes, {elapsedTime.Seconds} seconds.";
            } 
        }

        public DateTimeRange(DateTime startedAt)
        {
            StartedAt = startedAt;
        }

        public DateTimeRange(DateTime startedAt, DateTime endedAt)
        {
            ValidateRange(startedAt, endedAt);
            StartedAt = startedAt;
            EndedAt = endedAt;
        }

        public static implicit operator DateTimeRange(DateTime startedAt) => new(startedAt);

        private static void ValidateRange(DateTime startedAt, DateTime endedAt)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(endedAt, startedAt, nameof(endedAt));
        }
    }
}
