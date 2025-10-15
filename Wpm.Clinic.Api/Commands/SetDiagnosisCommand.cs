namespace Wpm.Clinic.Api.Commands
{
    /// <summary>
    /// 设置诊断
    /// </summary>
    public record SetDiagnosisCommand
    {
        /// <summary>
        /// 会诊编号
        /// </summary>
        public Guid ConsultationId { get; set; }

        /// <summary>
        /// 诊断内容
        /// </summary>
        public required string Diagnosis { get; set; }
    }
}
