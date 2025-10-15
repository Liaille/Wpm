namespace Wpm.Clinic.Api.Commands
{
    /// <summary>
    /// 结束会诊
    /// </summary>
    public record EndConsultationCommand
    {
        /// <summary>
        /// 患者编号
        /// </summary>
        public Guid ConsultationId { get; set; }
    }
}
