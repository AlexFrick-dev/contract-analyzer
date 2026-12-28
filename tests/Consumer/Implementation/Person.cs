namespace Consumer;

public partial class Person
{
    public partial void Rename(string name) => Validate(name);
    public partial string Name { get => _name; set => _name = value; }
    public partial string this[int index] { get => _name; set => _name = value; }
    public partial Person(string name) { Name = name; }

    private string _name = string.Empty;

    private Person() { }
    static Person() { }

    private static void Validate(string name) =>
        System.ArgumentException.ThrowIfNullOrWhiteSpace(name);

#if BREAK_CT001
    public void Delete() { }
#endif

#if BREAK_CT002_PROPERTY
    public string MissingProperty { get; set; } = string.Empty;
#endif

#if BREAK_CT002_INDEXER
    public string this[string key] { get => _name; set => _name = value; }
#endif

#if BREAK_CT003
    public Person(int age) { }
#endif
}
