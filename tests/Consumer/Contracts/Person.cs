namespace Consumer;

public partial class Person
{
    public partial void Rename(string name);
    public partial string Name { get; set; }
    public partial string this[int index] { get; set; }
    public partial Person(string name);
}
