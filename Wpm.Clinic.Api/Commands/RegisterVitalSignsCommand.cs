using Wpm.Clinic.Domain.ValueObjects;

namespace Wpm.Clinic.Api.Commands
{
    /// <summary>
    /// 登记生命体征
    /// </summary>
    public record RegisterVitalSignsCommand 
    {
        /// <summary>
        /// 会诊编号
        /// </summary>
        public Guid ConsultationId { get; set; }

        /// <summary>
        /// 生命体征读数列表
        /// </summary>
        public required IEnumerable<VitalSignsReading> VitalSignReadings { get; set; }
    }
}
