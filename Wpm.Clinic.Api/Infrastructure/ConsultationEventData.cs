namespace Wpm.Clinic.Api.Infrastructure
{
    public record ConsultationEventData
    {
        /// <summary>
        /// 事件编号，此处为每次会诊操作请求的唯一标识
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// 聚合编号，此处为会诊编号
        /// </summary>
        public string AggregateId { get; init; }

        /// <summary>
        /// 事件名称
        /// </summary>
        public string EventName { get; init; }

        /// <summary>
        /// 事件数据(JSON字符串)
        /// </summary>
        public string Data { get; init; }

        /// <summary>
        /// 程序集限定名
        /// </summary>
        public string AssemblyQualifiedName { get; init; }

        public ConsultationEventData(Guid id, string aggregateId, string eventName, string data, string assemblyQualifiedName)
        {
            Id = id;
            AggregateId = aggregateId;
            EventName = eventName;
            Data = data;
            AssemblyQualifiedName = assemblyQualifiedName;
        }
    }
}
