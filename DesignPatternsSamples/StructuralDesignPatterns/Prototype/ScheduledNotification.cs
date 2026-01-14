using System.Text;

namespace DesignPatternsSamples.StructuralDesignPatterns.Prototype;

public class ScheduledNotification : BaseNotification, IMyCloneable<ScheduledNotification>, ICloneable
{
    public DateTime ScheduledDate { get; set; }

    public ScheduledNotification(string theme, string message, DateTime scheduledDate) 
        : base(theme, message)
    {
        ScheduledDate = scheduledDate;
    }
        
    public new ScheduledNotification Clone()
    {
        return new ScheduledNotification(Theme, Message, ScheduledDate);
    }
    
    public override string GetNotificationDescription()
    {
        return $"{base.GetNotificationDescription()}; Дата отправки: {ScheduledDate}";
    }
        
    object ICloneable.Clone()
    {
        return Clone();
    }
}