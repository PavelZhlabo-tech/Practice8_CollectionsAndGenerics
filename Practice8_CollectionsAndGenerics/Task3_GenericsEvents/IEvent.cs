using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_
{
    public interface IEvent<T> //IEvent<T> в одном предложении
    // Это контракт, который говорит: “любой класс‑событие обязан уметь запускаться и принимать данные типа T”.

    //interface — это набор правил, которые должен выполнять класс.

    //void Trigger(T data)
    //Это метод, который обязан быть реализован в любом классе, который использует этот интерфейс.

    //Он означает:

    //«Запусти событие и передай в него данные типа T».
    {
        void Trigger(T data); // Запускает событие
    }
}
