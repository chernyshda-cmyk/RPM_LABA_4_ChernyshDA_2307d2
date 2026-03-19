using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_4
{
    public abstract class ComputerFactory
    {
        public abstract Computer CreateComputer();
    }

    public class OfficeComputerFactory : ComputerFactory
    {
        public override Computer CreateComputer()
        {
            return new StandardComputerBuilder()
                .WithCPU("Intel Core i3")
                .WithRAM(8)
                .WithGPU("Встроенная графика")
                .WithAdditionalComponent("Офисная мышь")
                .WithAdditionalComponent("Офисная клавиатура")
                .Build();
        }
    }

    public class GamingComputerFactory : ComputerFactory
    {
        public override Computer CreateComputer()
        {
            return new StandardComputerBuilder()
                .WithCPU("AMD Ryzen 7")
                .WithRAM(32)
                .WithGPU("NVIDIA RTX 4080")
                .WithAdditionalComponent("Механическая клавиатура")
                .WithAdditionalComponent("Игровая мышь RGB")
                .Build();
        }
    }

    public class HomeComputerFactory : ComputerFactory
    {
        public override Computer CreateComputer()
        {
            return new StandardComputerBuilder()
                .WithCPU("Intel Core i5")
                .WithRAM(16)
                .WithGPU("NVIDIA GTX 1650")
                .WithAdditionalComponent("Веб-камера")
                .Build();
        }
    }
}