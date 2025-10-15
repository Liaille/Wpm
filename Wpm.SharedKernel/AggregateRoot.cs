namespace Wpm.SharedKernel
{
    public abstract class AggregateRoot : Entity
    {
        private readonly List<IDomainEvent> changes = [];

        /// <summary>
        /// 聚合根在当前时刻的版本号
        /// </summary>
        public int Version { get; private set; }

        public IReadOnlyCollection<IDomainEvent> Changes => changes.AsReadOnly();

        public void ClearChanges() => changes.Clear();

        protected void ApplyDomainEvent(IDomainEvent domainEvent)
        {
            ChangeStateByUsingDomainEvent(domainEvent);
            changes.Add(domainEvent);
            Version++;
        }

        /// <summary>
        /// 用于从事件数组中加载聚合根的状态
        /// </summary>
        /// <param name="history"></param>
        public void LoadFromHistory(IEnumerable<IDomainEvent> history)
        {
            foreach (var e in history)
            {
                ApplyDomainEvent(e);
            }
            ClearChanges();
        }

        protected abstract void ChangeStateByUsingDomainEvent(IDomainEvent domainEvent);
    }
}
