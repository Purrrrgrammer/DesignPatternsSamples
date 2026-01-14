namespace DesignPatternsSamples.StructuralDesignPatterns.Prototype;
//Описание классов
//Иерархия уведомлений
//BaseNotification - базовое уведомление с текстом и темой
//ScheduledNotification - запланированное уведомление, в нем добавляется возможность установить дату отправки
//RepeatableNotification - повторяющееся уведомление, в нем добавляется возможность выбрать
//тип повтора: каждый день, каждую неделю, каждый месяц, каждый год
//
//IMyCloneable<T> 
//Преимущества:
//+ типобезопасность - компилятор знает конкретный тип возвращаемого значения, что исключает ошибку приведения типов
//+ читаемость - четко видно, какой тип мы клонируем
//+ возможность добавить дополнительные ограничения для дженерик параметра
//+ нет упаковки/распаковки для значимых типов, что не снижает производительность
//Недостатки:
//- не входит в .NET Base Class Library - другие разработчики, могут не знать об этом интерфейсе. Также сторонние фреймворки и библиотеки не будут поддерживать этот интерфейс 
//- трудности при реализации в иерархиях наследования - нужно аккуратно реализовать интерфейс в каждом классе и правильно выбирать дженерик параметр
//- нет явного указания, какой тип копирования выполняется (глубокое или поверхностное), что может приводить к ошибкам
//
//ICloneable
//Преимущества:
//+ входит в .NET Base Class Library - знаком разработчикам и широко поддерживается сторонними библиотеками и инструментами
//+ может быть реализован для любого типа, так как возвращает object
//+ не требует знаний о конкретном типе на момент компиляции, что полезно при работе с динамической типизацией 
//+ можно хранить в полиморфных коллекциях (например List<ICloneable>)
//Недостатки:
//- отсутствие типобезопасности (Microsoft даже рекомендует избегать его использования в публичных API)
//- при использовании со значимым типом происходит упаковка/распаковка, что снижает производительность
//- нет явного указания, какой тип копирования выполняется (глубокое или поверхностное), что может приводить к ошибкам

internal sealed class PrototypeSample
{
    public static void Run()
    {
        var newMessageNotificationPrototype = new BaseNotification("New message", "You got new message");
        var newMessageNotificationCopy = newMessageNotificationPrototype.Clone();
        Console.WriteLine(newMessageNotificationPrototype.GetNotificationDescription());
        Console.WriteLine(newMessageNotificationCopy.GetNotificationDescription());
        
        var meetingNotificationPrototype = new ScheduledNotification(
            "Meeting is starting in 15 minutes", 
            "Meeting with partners in the conference room", 
            DateTime.Now
        );
        var meetingNotificationCopy = meetingNotificationPrototype.Clone();
        Console.WriteLine(meetingNotificationPrototype.GetNotificationDescription());
        Console.WriteLine(meetingNotificationCopy.GetNotificationDescription());
        
        var dailyMeetingNotificationPrototype = new RepeatableNotification(
            "Daily meeting is starting in 5 minutes", 
            "Link: https://www.daily.meeting.com/456", 
            DateTime.Now,
            RepeatType.EveryDay
        );
        var dailyMeetingNotificationCopy = dailyMeetingNotificationPrototype.Clone();
        
        Console.WriteLine(dailyMeetingNotificationPrototype.GetNotificationDescription());
        Console.WriteLine(dailyMeetingNotificationCopy.GetNotificationDescription());
    }
}