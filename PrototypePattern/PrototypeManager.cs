using System;
using System.Collections.Generic;

namespace PrototypePattern
{

    public class PrototypeManager
    {
        private Dictionary<string, IPrototype> _prototypes = new Dictionary<string, IPrototype>();

        public void AddPrototype(string key, IPrototype prototype)
        {
            if (!_prototypes.ContainsKey(key))
            {
                _prototypes.Add(key, prototype);
                Console.WriteLine($"Добавлен прототип: {key}");
            }
        }

        public IPrototype GetPrototype(string key)
        {
            if (_prototypes.TryGetValue(key, out var prototype))
            {
                return prototype.Clone();
            }

            throw new ArgumentException($"Прототип с ключом '{key}' не найден");
        }
    }
}