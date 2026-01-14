namespace DesignPatternsSamples.StructuralDesignPatterns.Prototype;

public class RepeatableNotification : ScheduledNotification, IMyCloneable<RepeatableNotification>, ICloneable
{
    public RepeatType RepeatType { get; set; }

    public RepeatableNotification(string theme, string message, DateTime scheduledDate, RepeatType repeatType) 
        : base(theme, message, scheduledDate)
    {
        RepeatType = repeatType;
    }

    public new RepeatableNotification Clone()
    {
        return new RepeatableNotification(Theme, Message, ScheduledDate, RepeatType);
    }
        
    public override string GetNotificationDescription()
    {
        return $"{base.GetNotificationDescription()}; Повторение: {RepeatType}";
    }
    
    object ICloneable.Clone()
    {
        return Clone();
    }
}