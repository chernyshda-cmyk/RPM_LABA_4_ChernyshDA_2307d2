using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace Laba_4
{
    public class Computer
    {
        public string Cpu { get; set; } = "";
        public int Ram { get; set; }
        public string Gpu { get; set; } = "";
        public List<string> AdditionalComponents { get; set; } = new List<string>();

        public Computer ShallowCopy()
        {
            return (Computer)this.MemberwiseClone();
        }

        public Computer DeepCopy()
        {
            var clone = (Computer)this.MemberwiseClone();
            clone.AdditionalComponents = new List<string>(this.AdditionalComponents);
            return clone;
        }

        public override string ToString()
        {
            string components = AdditionalComponents.Count > 0 ? string.Join(", ", AdditionalComponents) : "Нет";
            return $"CPU: {Cpu} | RAM: {Ram}GB | GPU: {Gpu} | Доп. компоненты: [{components}]";
        }
    }
}