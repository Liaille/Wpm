namespace Wpm.Clinic.Api.Commands
{
    /// <summary>
    /// 生命体征读数
    /// </summary>
    public record VitalSignsReading
    {
        /// <summary>
        /// 读数时间
        /// </summary>
        public DateTime ReadingDateTime { get; set; }

        /// <summary>
        /// 体温
        /// </summary>
        public decimal Temperature { get; set; }

        /// <summary>
        /// 心率
        /// </summary>
        public int HeartRate { get; set; }

        /// <summary>
        /// 呼吸频率
        /// </summary>
        public int RespiratoryRate { get; set; }
    }
}
