namespace Task2_
{
    internal class Program
    {
        //Задание 2: Работа с классами-прототипами(Дженерик-коллекции)

        //Описание:
        //В каждой задаче необходимо создать свою собственную дженерик-коллекцию,
        //аналогичную стандартным дженерик-коллекциям(List<T>, Dictionary<TKey, TValue>,
        //Queue<T>, Stack<T>, LinkedList<T>).
        //Коллекция должна поддерживать базовые операции: добавление, удаление, поиск,
        //сортировку(где это применимо) и другие функциональные возможности.
        //Каждая задача включает два класса:
        //1. Класс-коллекция (дженерик) – содержит массив/список элементов и методы
        //управления.
        //2. Класс-контроллер (сервисный класс) – использует созданную коллекцию для
        //выполнения бизнес-логики.

        //11. Реализация собственной коллекции MyObservableList<T>
        //Класс MyObservableList<T> – аналог ObservableCollection<T>
        //Поддерживает события ItemAdded, ItemRemoved.
        //Класс ObservableListManager<T> – подписывается на события и логирует
        //изменения.
        static void Main(string[] args)
        {
            var list = new MyObservableList<string>();
            var manager = new ObservableListManager<string>(list);

            list.Add("Banana");
            list.Add("Apple");
            list.Add("Cherry");

            list.Remove("Apple");

            manager.AddUnique("Banana"); // не добавит
            manager.AddUnique("Orange"); // добавит

            manager.SortList();

            for (int i = 0; i < list.Count; i++)
                Console.WriteLine(list[i]);
        }
    }
}