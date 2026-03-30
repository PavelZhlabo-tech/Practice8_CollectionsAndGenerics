using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_
{
    // Менеджер событий: вызывает событие и передаёт ему данные
    public class EventManager<T>
    {
        // Обработчик события (реализация IEvent<T>)
        private readonly IEvent<T> eventHandler;

        public EventManager(IEvent<T> eventHandler)
        {
            this.eventHandler = eventHandler;
        }

        // Запуск события
        public void RaiseEvent(T data)
        {
            Console.WriteLine("[LOG] Событие вызвано");
            eventHandler.Trigger(data);
        }
    }
}
