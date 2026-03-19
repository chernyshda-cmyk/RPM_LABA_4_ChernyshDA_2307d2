using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Laba_4;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("1. Проверка паттерна Singleton");
        var registry1 = PrototypeRegistry.Instance;
        var registry2 = PrototypeRegistry.Instance;
        Console.WriteLine($"Обе переменные ссылаются на один и тот же объект: {ReferenceEquals(registry1, registry2)}");
        Console.WriteLine();

        Console.WriteLine("2. Сборка ПК (Паттерны Строитель и Фабричный метод)");

        // Используем фабрики для создания нужных сборок
        ComputerFactory officeFactory = new OfficeComputerFactory();
        Computer officePc = officeFactory.CreateComputer();

        ComputerFactory gamingFactory = new GamingComputerFactory();
        Computer gamingPc = gamingFactory.CreateComputer();

        ComputerFactory homeFactory = new HomeComputerFactory();
        Computer homePc = homeFactory.CreateComputer();

        registry1.Register("office", officePc);
        registry1.Register("gaming", gamingPc);
        registry1.Register("home", homePc);
        Console.WriteLine("Сборки успешно созданы через фабрики и добавлены в Реестр.");
        Console.WriteLine();

        Console.WriteLine("3. Паттерн Prototype (Изменение глубокой копии)");
        Computer myGamingPc = registry1.GetPrototype("gaming");
        Console.WriteLine("Оригинал из реестра : " + gamingPc);
        Console.WriteLine("Полученная копия    : " + myGamingPc);

        myGamingPc.Ram = 64;
        myGamingPc.AdditionalComponents.Add("VR-Шлем");

        Console.WriteLine("\nПосле модификации копии");
        Console.WriteLine("Оригинал в реестре (НЕ ИЗМЕНИЛСЯ): " + gamingPc);
        Console.WriteLine("Модифицированная копия           : " + myGamingPc);
        Console.WriteLine();

        Console.WriteLine("4. Разница между Поверхностным и Глубоким копированием");
        Computer basePc = homeFactory.CreateComputer();

        Computer shallowClone = basePc.ShallowCopy();
        Computer deepClone = basePc.DeepCopy();

        shallowClone.AdditionalComponents.Add("Микрофон (Shallow)");
        deepClone.AdditionalComponents.Add("Колонки (Deep)");

        Console.WriteLine("Оригинальный ПК (пострадал от Shallow) : " + basePc);
        Console.WriteLine("Поверхностная копия (ShallowClone)     : " + shallowClone);
        Console.WriteLine("Глубокая копия (DeepClone)             : " + deepClone);

        Console.ReadLine();
    }
}