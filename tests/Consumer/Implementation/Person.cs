namespace Consumer;

public partial class Person
{
    public partial void Rename(string name) => Validate(name);

    private static void Validate(string name) =>
        System.ArgumentException.ThrowIfNullOrWhiteSpace(name);

#if BREAK_CONTRACT
    public void Delete() { }
#endif
}
