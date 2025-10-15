namespace Wpm.Clinic.Api.Commands
{
    /// <summary>
    /// 开始会诊
    /// </summary>
    public record StartConsultationCommand
    {
        /// <summary>
        /// 患者编号
        /// </summary>
        public Guid PatientId { get; set; }
    }
}
