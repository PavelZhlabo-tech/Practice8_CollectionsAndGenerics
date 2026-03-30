using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2_
{
    // Менеджер для работы с наблюдаемым списком
    public class ObservableListManager<T> where T : IComparable<T>
    {
        private readonly MyObservableList<T> _list;

        public ObservableListManager(MyObservableList<T> list)
        {
            _list = list;

            // Подписка на события списка
            _list.ItemAdded += OnItemAdded;
            _list.ItemRemoved += OnItemRemoved;
        }

        private void OnItemAdded(T item)
        {
            Console.WriteLine($"[LOG] Добавлен элемент: {item}");
        }

        private void OnItemRemoved(T item)
        {
            Console.WriteLine($"[LOG] Удалён элемент: {item}");
        }

        // Добавляет элемент, если его ещё нет в списке
        public void AddUnique(T item)
        {
            if (_list.IndexOf(item) == -1)
                _list.Add(item);
        }

        // Сортировка списка
        public void SortList()
        {
            _list.Sort();
            Console.WriteLine("[LOG] Список отсортирован");
        }
    }
}
