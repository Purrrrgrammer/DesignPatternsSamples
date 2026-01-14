using System.Text;

namespace DesignPatternsSamples.StructuralDesignPatterns.Prototype;

public class BaseNotification : IMyCloneable<BaseNotification>, ICloneable
{
    public string Theme { get; init; }
    public string Message { get; init; }

    public BaseNotification(string theme, string message)
    {
        Theme = theme;
        Message = message;
    }

    public BaseNotification Clone()
    {
        return new (Theme, Message);
    }

    public virtual string GetNotificationDescription()
    {
        return $"Тема: {Theme}; Сообщение: {Message}";
    }

    object ICloneable.Clone()
    {
        return Clone();
    }
}