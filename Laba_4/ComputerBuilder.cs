using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_4
{
    public interface IComputerBuilder
    {
        IComputerBuilder WithCPU(string cpu);
        IComputerBuilder WithRAM(int ram);
        IComputerBuilder WithGPU(string gpu);
        IComputerBuilder WithAdditionalComponent(string component);
        Computer Build();
    }

    public class StandardComputerBuilder : IComputerBuilder
    {
        private Computer _computer = new Computer();

        public IComputerBuilder WithCPU(string cpu)
        {
            _computer.Cpu = cpu;
            return this;
        }

        public IComputerBuilder WithRAM(int ram)
        {
            _computer.Ram = ram;
            return this;
        }

        public IComputerBuilder WithGPU(string gpu)
        {
            _computer.Gpu = gpu;
            return this;
        }

        public IComputerBuilder WithAdditionalComponent(string component)
        {
            _computer.AdditionalComponents.Add(component);
            return this;
        }

        public Computer Build()
        {
            var result = _computer;

            _computer = new Computer();
            return result;
        }
    }
}