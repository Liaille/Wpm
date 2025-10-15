namespace Wpm.Clinic.Api.Commands
{
    /// <summary>
    /// 设置治疗方案
    /// </summary>
    public record SetTreatmentCommand
    {
        /// <summary>
        /// 会诊编号
        /// </summary>
        public Guid ConsultationId { get; set; }

        /// <summary>
        /// 治疗方案内容
        /// </summary>
        public required string Treatment { get; set; }
    }
}
