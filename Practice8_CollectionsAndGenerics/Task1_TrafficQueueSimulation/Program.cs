using System.Collections;

namespace Practice8_CollectionsAndGenerics
{
    internal class Program
    {
        //Тема: «Коллекции, классы-прототипы, обобщения»

        //Задание 1: Работа с недженерик коллекциями
        //Описание:
        //В каждой задаче необходимо использовать одну из недженерик коллекций(Stack, Queue,
        //Hashtable). Нужно реализовать два класса:
        //1. Модельный класс, содержащий данные сущности.
        //2. Класс-менеджер (или сервис), который будет управлять коллекцией объектов
        //модельного класса и реализовывать бизнес-логику.
        //Каждая задача должна включать в себя действия с коллекцией, такие как добавление,
        //удаление, поиск, сортировка, фильтрация и другие операции.

        //11. Симуляция трафика на дороге(Queue)
        //Класс Car с LicensePlate, EntryTime.
        //Класс TrafficQueue, использующий Queue <Car> для моделирования
        //движения.
        static void Main(string[] args)
        {
            TrafficQueue traffic = new TrafficQueue();

            traffic.Enter(new Car("A123BC"));
            traffic.Enter(new Car("B777TT"));
            traffic.Enter(new Car("X999XX"));

            traffic.ShowAll();

            traffic.Exit();
            traffic.Exit();

            traffic.ShowAll();
        }
    }
}
