using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_
{
    public class SimpleEvent<T> : IEvent<T>
    {
        private readonly List<Action<T>> handlers = new List<Action<T>>();

        // Подписка на событие
        public void Subscribe(Action<T> handler)
        {
            handlers.Add(handler);
        }

        // Отписка
        public void Unsubscribe(Action<T> handler)
        {
            handlers.Remove(handler);
        }

        // Запуск события
        public void Trigger(T data)
        {
            foreach (var handler in handlers)
                handler(data);
        }
    }
}
