namespace laba_RPM_3_170326
{
    public class Computer : ICloneable
    {
        public string CPU { get; set; } = "";
        public int RAM { get; set; }
        public string GPU { get; set; } = "";
        public List<string> AdditionalComponents { get; set; } = new List<string>();

        public void Display()
        {
            Console.WriteLine($"[Computer] CPU: {CPU}, RAM: {RAM}GB, GPU: {GPU}");
            Console.WriteLine($" Components: {(AdditionalComponents.Count > 0 ? string.Join(", ", AdditionalComponents) : "None")}");
            Console.WriteLine(new string('-', 40));
        }

        // Реализация Prototype
        public object Clone() => ShallowCopy();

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
    }

    public class ComputerBuilder
    {
        private Computer _computer = new Computer();

        public ComputerBuilder WithCPU(string cpu) { _computer.CPU = cpu; return this; }
        public ComputerBuilder WithRAM(int ram) { _computer.RAM = ram; return this; }
        public ComputerBuilder WithGPU(string gpu) { _computer.GPU = gpu; return this; }
        public ComputerBuilder WithComponent(string component)
        {
            _computer.AdditionalComponents.Add(component);
            return this;
        }

        public Computer Build()
        {
            Computer result = _computer;
            _computer = new Computer();
            return result;
        }
    }

    public abstract class ComputerFactory
    {
        public abstract Computer Create();
    }

    public class OfficeComputerFactory : ComputerFactory
    {
        public override Computer Create() => new ComputerBuilder()
            .WithCPU("Intel i3").WithRAM(8).WithGPU("Integrated").WithComponent("Wi-Fi Card").Build();
    }

    public class GamingComputerFactory : ComputerFactory
    {
        public override Computer Create() => new ComputerBuilder()
            .WithCPU("Intel i9").WithRAM(32).WithGPU("RTX 4090").WithComponent("Liquid Cooling").Build();
    }

    public class HomeComputerFactory : ComputerFactory
    {
        public override Computer Create() => new ComputerBuilder()
            .WithCPU("AMD Ryzen 5").WithRAM(16).WithGPU("GTX 1660").WithComponent("DVD Drive").Build();
    }

    public sealed class PrototypeRegistry
    {
        private static readonly Lazy<PrototypeRegistry> _instance =
            new Lazy<PrototypeRegistry>(() => new PrototypeRegistry());

        private readonly Dictionary<string, Computer> _prototypes = new Dictionary<string, Computer>();

        private PrototypeRegistry() { }

        public static PrototypeRegistry Instance => _instance.Value;

        public void Register(string key, Computer prototype)
        {
            lock (_prototypes) { _prototypes[key] = prototype; }
        }

        public Computer Get(string key)
        {
            lock (_prototypes)
            {
                return _prototypes.ContainsKey(key) ? _prototypes[key].DeepCopy() : null;
            }
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            var officeFactory = new OfficeComputerFactory();
            var gamingFactory = new GamingComputerFactory();

            Computer officePc = officeFactory.Create();
            Computer gamingPc = gamingFactory.Create();

            var registry = PrototypeRegistry.Instance;
            registry.Register("Workstation", officePc);
            registry.Register("Extreme", gamingPc);

            Console.WriteLine("--- Исходные конфигурации из реестра ---");
            registry.Get("Workstation").Display();

            Console.WriteLine("--- Тест копирования (Prototype) ---");
            Computer original = registry.Get("Extreme");
            Computer shallow = original.ShallowCopy();
            Computer deep = original.DeepCopy();

            original.AdditionalComponents.Add("RGB Strip");

            Console.WriteLine("Оригинал (добавили RGB Strip):");
            original.Display();

            Console.WriteLine("Поверхностная копия (список изменился вместе с оригиналом):");
            shallow.Display();

            Console.WriteLine("Глубокая копия (список остался прежним):");
            deep.Display();
        }
    }
}
