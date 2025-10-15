namespace Wpm.SharedKernel
{
    /// <summary>
    /// 领域事件分发器
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class DomainEventDispatcher<T> where T : IDomainEvent
    {
        private List<Action<T>> Actions { get; } = [];

        /// <summary>
        /// 订阅领域事件
        /// </summary>
        /// <param name="action"></param>
        public void Subscribe(Action<T> action)
        {
            if (Actions.Exists(a => a.Method == action.Method)) return;
            Actions.Add(action);
        }

        /// <summary>
        /// 发布领域事件
        /// </summary>
        /// <param name="args"></param>
        public void Publish(T args)
        {
            foreach (var action in Actions)
            {
                action.Invoke(args);
            }
        }
    }
}
