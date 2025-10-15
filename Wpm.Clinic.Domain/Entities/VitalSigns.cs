using Wpm.SharedKernel;

namespace Wpm.Clinic.Domain.Entities
{
    /// <summary>
    /// 生命体征读数
    /// </summary>
    public class VitalSigns : Entity
    {
        /// <summary>
        /// 读取时间
        /// </summary>
        public DateTime ReadingDateTime { get; init; }

        /// <summary>
        /// 体温
        /// </summary>
        public decimal Temperature { get; init; }

        /// <summary>
        /// 心率
        /// </summary>
        public int HeartRate { get; init; }

        /// <summary>
        /// 呼吸频率
        /// </summary>
        public int RespiratoryRate { get; init; }

        public VitalSigns()
        {
            
        }

        public VitalSigns(DateTime readingDateTime, decimal temperature, int heartRate, int respiratoryRate)
        {
            Id = Guid.NewGuid();
            ReadingDateTime = readingDateTime;
            Temperature = temperature;
            HeartRate = heartRate;
            RespiratoryRate = respiratoryRate;
        }
    }
}
