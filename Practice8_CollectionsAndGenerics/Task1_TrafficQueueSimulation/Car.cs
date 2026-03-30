using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice8_CollectionsAndGenerics
{
    // Класс автомобиля
    public class Car
    {
        public string LicensePlate { get; }  //номерной знак

        //Свойства с { get; }
        //можно установить только в конструкторе, а потом они становятся неизменяемыми.

        //То есть:

        //машина въехала - время зафиксировано

        //номер машины задан - больше не меняется

        //Это логично:
        //номер машины и время въезда не должны меняться после создания объекта.

        public DateTime EntryTime { get; }  //Время входа
        //DateTime — тип данных(дата и время).
        public Car(string licensePlate)
        {
            LicensePlate = licensePlate;
            EntryTime = DateTime.Now; //Эта строка означает:  «Записать в свойство EntryTime текущее время — прямо в момент создания объекта.»           
           
        }

        public override string ToString()
        {
            return $"Автомобиль въехал {LicensePlate} {EntryTime:T} ";
        }
    }
}
