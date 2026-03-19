using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_4
{
    public sealed class PrototypeRegistry
    {
        private static readonly Lazy<PrototypeRegistry> _instance =
            new Lazy<PrototypeRegistry>(() => new PrototypeRegistry());

        private readonly Dictionary<string, Computer> _prototypes = new Dictionary<string, Computer>();

        private PrototypeRegistry() { }

        public static PrototypeRegistry Instance => _instance.Value;

        public void Register(string key, Computer computer)
        {
            _prototypes[key] = computer;
        }

        public Computer GetPrototype(string key)
        {
            if (_prototypes.TryGetValue(key, out var prototype))
            {
                return prototype.DeepCopy();
            }
            throw new ArgumentException($"Прототип с ключом '{key}' не найден.");
        }
    }
}