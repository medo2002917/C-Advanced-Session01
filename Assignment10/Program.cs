namespace Assignment10
{
    #region Q1 - Generic Class (Theory)

    /*
    What is a generic class? Why use generics?

    Answer:
    A generic class is a class with a type parameter, such as Box<T>.
    The actual type is specified when we use the class.

    We use generics for:
    1- Type safety: type errors are caught at compile time.
    2- Code reusability: one implementation works with many types.
    3- Performance: no boxing/unboxing for value types.
    4- Cleaner code: less duplication.
    */

    #endregion

    #region Q2 - Container<T>

    public class Container<T>
    {
        private readonly List<T> _items = new List<T>();

        public void Add(T item)
        {
            _items.Add(item);
        }

        public T Get(int index)
        {
            return _items[index];
        }
    }

    #endregion

    #region Q3 - Multiple Type Parameters

    /*
    What are multiple type parameters?

    Answer:
    A generic type or method can have more than one type parameter,
    and each one can be a different type, such as Pair<TKey, TValue>.
    */

    public class Pair<TKey, TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }

    #endregion

    #region Q4 and Q5 - Generic Methods

    /*
    What is a generic method?

    Answer:
    A method that has its own type parameter, written after the method name.
    It can exist in a non-generic class, and the compiler can usually
    infer the type from the arguments.
    */

    public static class GenericMethods
    {
        public static void Swap<T>(ref T first, ref T second)
        {
            T temp = first;
            first = second;
            second = temp;
        }

        // The constraint is required to be able to call CompareTo().
        public static T FindMax<T>(params T[] values) where T : IComparable<T>
        {
            if (values.Length == 0)
                throw new ArgumentException("The array cannot be empty");

            T max = values[0];

            for (int i = 1; i < values.Length; i++)
            {
                if (values[i].CompareTo(max) > 0)
                    max = values[i];
            }

            return max;
        }
    }

    #endregion

    #region Q6 - Generic Interface

    /*
    What is a generic interface?

    Answer:
    An interface with a type parameter. It defines one contract
    that can be implemented for different types.
    */

    public interface IRepository<T>
    {
        void Add(T item);
        T? Get(int id);
        List<T> GetAll();
        void Remove(int id);
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "Unknown";
    }

    public class ProductRepository : IRepository<Product>
    {
        private readonly List<Product> _products = new List<Product>();

        public void Add(Product item) => _products.Add(item);

        public Product? Get(int id) => _products.Find(p => p.Id == id);

        public List<Product> GetAll() => _products;

        public void Remove(int id) => _products.RemoveAll(p => p.Id == id);
    }

    #endregion

    #region Q7 - struct Constraint

    /*
    What is the 'struct' constraint?

    Answer:
    T must be a non-nullable value type, such as int, double,
    DateTime or any struct.
    */

    public class ValueBox<T> where T : struct
    {
        public T Value { get; set; }

        public ValueBox(T value)
        {
            Value = value;
        }
    }

    #endregion

    #region Q8 - class Constraint

    /*
    What is the 'class' constraint?

    Answer:
    T must be a reference type, such as a class, string, array,
    interface or delegate.
    */

    public class ReferenceBox<T> where T : class
    {
        public T? Item { get; set; }

        public bool IsEmpty() => Item == null;
    }

    #endregion

    #region Q9 - new() Constraint

    /*
    What is the 'new()' constraint?

    Answer:
    T must have a public parameterless constructor,
    so we can write new T() inside the generic code.
    */

    public class Factory<T> where T : new()
    {
        public T Create() => new T();
    }

    #endregion

    #region Q10 - Interface Constraint

    /*
    What is the interface constraint?

    Answer:
    T must implement a specific interface,
    so we can safely use the members of that interface.
    */

    public interface IPrintable
    {
        void Print();
    }

    public class Report : IPrintable
    {
        public void Print() => Console.WriteLine("Report printed");
    }

    public class Printer<T> where T : IPrintable
    {
        public void PrintItem(T item) => item.Print();
    }

    #endregion

    #region Q11 - Base Class Constraint

    /*
    What is the base class constraint?

    Answer:
    T must be a specific class or a class derived from it,
    so we can use the members of the base class.
    */

    public class Person
    {
        public string Name { get; set; } = "Unknown";
    }

    public class Student : Person
    {
    }

    public class PersonService<T> where T : Person
    {
        public void PrintName(T person) => Console.WriteLine($"Name: {person.Name}");
    }

    #endregion

    #region Q12 - Multiple Constraints

    /*
    How do you apply multiple constraints?

    Answer:
    We separate them with commas after 'where', in this order:
    1- class, struct or base class
    2- interfaces
    3- new()
    (struct cannot be combined with new(), because it already implies it.)
    */

    public interface IAuditable
    {
        void Audit();
    }

    public class BaseEntity
    {
        public int Id { get; set; }
    }

    public class Order : BaseEntity, IAuditable
    {
        public void Audit() => Console.WriteLine($"Order {Id} audited");
    }

    public class EntityFactory<T> where T : BaseEntity, IAuditable, new()
    {
        public T Create(int id)
        {
            T entity = new T();
            entity.Id = id;
            entity.Audit();
            return entity;
        }
    }

    #endregion

    #region Q13 and Q14 - default and SafeList<T>

    /*
    What does the 'default' keyword do in generics?

    Answer:
    It returns the default value of T, which we do not know in advance:
    null for reference types, 0 for numeric types, false for bool,
    and a struct with all of its fields set to their default values.
    */

    public class SafeList<T>
    {
        private readonly List<T> _items = new List<T>();

        public void Add(T item) => _items.Add(item);

        public T? Get(int index)
        {
            if (index < 0 || index >= _items.Count)
                return default;

            return _items[index];
        }
    }

    #endregion

    #region Q15, Q16 and Q17 - Covariance and Contravariance

    /*
    Q15: What is covariance? Explain the 'out' keyword.

    Answer:
    Covariance lets us use a more derived type where a less derived type
    is expected: IProducer<Dog> can be assigned to IProducer<Animal>.
    'out' means T is used only as output (return type).

    Q16: What is contravariance? Explain the 'in' keyword.

    Answer:
    Contravariance lets us use a less derived type where a more derived type
    is expected: IProcessor<Animal> can be assigned to IProcessor<Dog>.
    'in' means T is used only as input (method parameter).

    Q17: What is the difference between covariance and contravariance?

    Answer:
    Covariance uses 'out', T is an output, and the conversion goes
    from derived to base (Dog -> Animal).
    Contravariance uses 'in', T is an input, and the conversion goes
    from base to derived (Animal -> Dog).
    Both work only with generic interfaces and delegates,
    and only when the type arguments are reference types.
    */

    public class Animal
    {
        public string Name { get; set; } = "Unknown";
    }

    public class Dog : Animal
    {
    }

    public interface IProducer<out T>
    {
        T Get();
    }

    public class DogProducer : IProducer<Dog>
    {
        public Dog Get() => new Dog { Name = "Buddy" };
    }

    public interface IProcessor<in T>
    {
        void Process(T item);
    }

    public class AnimalProcessor : IProcessor<Animal>
    {
        public void Process(Animal item) => Console.WriteLine($"Processing animal: {item.Name}");
    }

    #endregion

    #region Q18 - Static Members in Generic Types

    /*
    How do static members work in generic types?

    Answer:
    Each closed type has its own copy of the static members.
    Counter<int> and Counter<string> do not share the same static field,
    but all objects of Counter<int> share one.
    */

    public class Counter<T>
    {
        public static int Count;

        public Counter()
        {
            Count++;
        }
    }

    #endregion

    #region Q19 - Generic Inheritance

    /*
    How can you inherit from a generic class?

    Answer:
    1- Keep the type parameter open: class Derived<T> : Base<T>
    2- Specify the type: class IntDerived : Base<int>
    3- Keep it and add more parameters: class Derived<T, U> : Base<T>
    */

    public class Base<T>
    {
        public T Value { get; set; }

        public Base(T value)
        {
            Value = value;
        }

        public void Show() => Console.WriteLine($"Value: {Value}");
    }

    public class OpenDerived<T> : Base<T>
    {
        public OpenDerived(T value) : base(value)
        {
        }
    }

    public class IntDerived : Base<int>
    {
        public IntDerived(int value) : base(value)
        {
        }
    }

    public class ExtendedDerived<T, U> : Base<T>
    {
        public U Extra { get; set; }

        public ExtendedDerived(T value, U extra) : base(value)
        {
            Extra = extra;
        }
    }

    #endregion

    #region Q20 - Cache<TKey, TValue>

    public class Cache<TKey, TValue> where TKey : notnull
    {
        private readonly Dictionary<TKey, (TValue Value, DateTime ExpiresAt)> _items =
            new Dictionary<TKey, (TValue Value, DateTime ExpiresAt)>();

        // Adds a new item, or replaces the item that has the same key.
        public void Add(TKey key, TValue value, TimeSpan duration)
        {
            _items[key] = (value, DateTime.UtcNow.Add(duration));
        }

        public TValue? Get(TKey key)
        {
            if (Contains(key))
                return _items[key].Value;

            return default;
        }

        public bool Remove(TKey key)
        {
            return _items.Remove(key);
        }

        // An expired item is removed when we check for it.
        public bool Contains(TKey key)
        {
            if (!_items.TryGetValue(key, out var item))
                return false;

            if (DateTime.UtcNow >= item.ExpiresAt)
            {
                _items.Remove(key);
                return false;
            }

            return true;
        }
    }

    #endregion

    #region Main

    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q2
            Console.WriteLine("----- Q2: Container<T> -----");
            Container<string> names = new Container<string>();
            names.Add("Ahmed");
            Console.WriteLine(names.Get(0));
            #endregion

            #region Q3
            Console.WriteLine("\n----- Q3: Pair<TKey, TValue> -----");
            Pair<int, string> pair = new Pair<int, string>(1, "One");
            Console.WriteLine($"{pair.Key} - {pair.Value}");
            #endregion

            #region Q4
            Console.WriteLine("\n----- Q4: Swap<T> -----");
            int x = 10, y = 20;
            GenericMethods.Swap(ref x, ref y);
            Console.WriteLine($"x = {x}, y = {y}");
            #endregion

            #region Q5
            Console.WriteLine("\n----- Q5: FindMax<T> -----");
            Console.WriteLine(GenericMethods.FindMax(5, 12, 7));
            Console.WriteLine(GenericMethods.FindMax("apple", "banana"));
            #endregion

            #region Q6
            Console.WriteLine("\n----- Q6: IRepository<T> -----");
            IRepository<Product> repository = new ProductRepository();
            repository.Add(new Product { Id = 1, Name = "Laptop" });
            Console.WriteLine(repository.Get(1)?.Name);
            repository.Remove(1);
            Console.WriteLine($"Products Count: {repository.GetAll().Count}");
            #endregion

            #region Q7 to Q12
            Console.WriteLine("\n----- Q7: struct -----");
            ValueBox<int> valueBox = new ValueBox<int>(10);
            Console.WriteLine(valueBox.Value);

            Console.WriteLine("\n----- Q8: class -----");
            ReferenceBox<string> referenceBox = new ReferenceBox<string>();
            Console.WriteLine($"Is Empty: {referenceBox.IsEmpty()}");

            Console.WriteLine("\n----- Q9: new() -----");
            Factory<Product> factory = new Factory<Product>();
            Console.WriteLine(factory.Create().Name);

            Console.WriteLine("\n----- Q10: Interface -----");
            Printer<Report> printer = new Printer<Report>();
            printer.PrintItem(new Report());

            Console.WriteLine("\n----- Q11: Base Class -----");
            PersonService<Student> service = new PersonService<Student>();
            service.PrintName(new Student { Name = "Mona" });

            Console.WriteLine("\n----- Q12: Multiple Constraints -----");
            EntityFactory<Order> orderFactory = new EntityFactory<Order>();
            orderFactory.Create(100);
            #endregion

            #region Q14
            Console.WriteLine("\n----- Q14: SafeList<T> -----");
            SafeList<int> numbers = new SafeList<int>();
            numbers.Add(50);
            Console.WriteLine($"Index 0: {numbers.Get(0)}");
            Console.WriteLine($"Index 5: {numbers.Get(5)}");
            #endregion

            #region Q15 to Q17
            Console.WriteLine("\n----- Q15: Covariance -----");
            IProducer<Animal> producer = new DogProducer();
            Console.WriteLine(producer.Get().Name);

            Console.WriteLine("\n----- Q16: Contravariance -----");
            IProcessor<Dog> processor = new AnimalProcessor();
            processor.Process(new Dog { Name = "Rex" });
            #endregion

            #region Q18
            Console.WriteLine("\n----- Q18: Static Members -----");
            new Counter<int>();
            new Counter<int>();
            new Counter<string>();
            Console.WriteLine($"Counter<int>: {Counter<int>.Count}");
            Console.WriteLine($"Counter<string>: {Counter<string>.Count}");
            #endregion

            #region Q19
            Console.WriteLine("\n----- Q19: Generic Inheritance -----");
            new OpenDerived<string>("Hello").Show();
            new IntDerived(5).Show();
            ExtendedDerived<int, bool> extended = new ExtendedDerived<int, bool>(7, true);
            extended.Show();
            Console.WriteLine($"Extra: {extended.Extra}");
            #endregion

            #region Q20
            Console.WriteLine("\n----- Q20: Cache<TKey, TValue> -----");
            Cache<string, string> cache = new Cache<string, string>();

            cache.Add("user", "Ali", TimeSpan.FromSeconds(2));
            cache.Add("city", "Cairo", TimeSpan.FromMinutes(5));

            Console.WriteLine($"Get user: {cache.Get("user")}");
            Console.WriteLine($"Contains city: {cache.Contains("city")}");
            Console.WriteLine($"Remove city: {cache.Remove("city")}");
            Console.WriteLine($"Contains city: {cache.Contains("city")}");

            Console.WriteLine("Waiting 3 seconds...");
            Thread.Sleep(3000);
            Console.WriteLine($"Contains user after expiration: {cache.Contains("user")}");
            #endregion
        }
    }

    #endregion
}
