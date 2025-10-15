namespace Wpm.Clinic.Api.Commands
{
    /// <summary>
    /// 设置体重
    /// </summary>
    public record SetWeightCommand
    {
        /// <summary>
        /// 会诊编号
        /// </summary>
        public Guid ConsultationId { get; set; }

        /// <summary>
        /// 体重
        /// </summary>
        public decimal Weight { get; set; }
    }
}
