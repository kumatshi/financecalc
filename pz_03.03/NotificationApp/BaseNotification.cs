namespace NotificationApp
{
    public abstract class BaseNotification : INotification
    {
        protected INotification _wrappedNotification;

        public BaseNotification(INotification wrappedNotification)
        {
            _wrappedNotification = wrappedNotification;
        }

        public virtual void Send(string message)
        {
            _wrappedNotification?.Send(message);
        }
    }
}
