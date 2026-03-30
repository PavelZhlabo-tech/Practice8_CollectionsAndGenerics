using System;
using System.Collections.Generic;

namespace Task2_
{
    public class MyObservableList<T>
    {
        // Внутренний список, где реально хранятся элементы
        private readonly List<T> items = new List<T>();

        // Событие вызывается, когда элемент добавлен
        public event Action<T> ItemAdded;

        // Событие вызывается, когда элемент удалён
        public event Action<T> ItemRemoved;

        // Добавление элемента + уведомление подписчиков
        public void Add(T item)
        {
            items.Add(item);
            ItemAdded?.Invoke(item); // вызвать событие, если есть подписчики
        }

        // Удаление элемента + уведомление, если удаление реально произошло
        public void Remove(T item)
        {
            if (items.Remove(item))   // Remove возвращает true, если элемент найден и удалён
                ItemRemoved?.Invoke(item);
        }

        // Проверка наличия элемента
        public bool Contains(T item) => items.Contains(item);

        // Сортировка, если тип поддерживает сравнение
        public void Sort()
        {
            if (typeof(IComparable<T>).IsAssignableFrom(typeof(T)))
                items.Sort();
        }

        // Индексатор — доступ к элементу по индексу
        public T this[int index] => items[index];

        // Количество элементов
        public int Count => items.Count;

        // Поиск индекса элемента
        public int IndexOf(T item) => items.IndexOf(item);
    }
}

