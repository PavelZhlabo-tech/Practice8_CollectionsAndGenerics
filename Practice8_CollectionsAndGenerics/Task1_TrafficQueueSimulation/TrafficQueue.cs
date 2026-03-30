using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice8_CollectionsAndGenerics
{
    public class TrafficQueue
    {
        private Queue queue = new Queue(); // НЕДЖЕНЕРИК очередь
        //Queue в C# без <T> — это старая очередь, которая хранит любые объекты, поэтому нужно вручную приводить типы.
        // Добавление машины
        public void Enter(Car car)
        {
            queue.Enqueue(car);
            Console.WriteLine($"Машина {car.LicensePlate} въехала в очередь.");
        }

        //Здесь мы удаляем машину
        public void Exit()
        {
            if (queue.Count == 0)  //queue.Count — это количество элементов в очереди
            {
                Console.WriteLine("Очередь пуста.");
                return;
            }

            Car car = (Car)queue.Dequeue(); // приведение типа queue.Dequeue() — достаём элемент из очереди
            TimeSpan wait = DateTime.Now - car.EntryTime;

            Console.WriteLine(
                $"Машина {car.LicensePlate} покинула очередь. " +   //это свойство класса Car, которое хранит госномер машины.
                $"Ожидание: {wait.Seconds} сек."

                //wait — это TimeSpan, разница между:

                //временем выхода машины
        
                //временем входа машины
            );
        }

        // Показать все машины
        public void ShowAll()
        {
            Console.WriteLine("\nТекущая очередь:");

            if (queue.Count == 0)
            {
                Console.WriteLine("Пусто.");
                return;
            }

            foreach (Car car in queue)
            {
                Console.WriteLine(car);
            }
        }

        // Количество машин
        public int Count => queue.Count;

        //«Это авто‑свойство, которое возвращает количество элементов во внутренней коллекции.
        //Синтаксис => — это короткая форма записи get { return ... }.»
    }
}
