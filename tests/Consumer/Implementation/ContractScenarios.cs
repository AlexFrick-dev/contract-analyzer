namespace Consumer;

#if BREAK_CT004_CLASS
public partial class MissingClass { }
#endif

#if BREAK_CT004_STRUCT
public partial struct MissingStruct { }
#endif

#if BREAK_CT004_INTERFACE
public partial interface MissingInterface { }
#endif

#if BREAK_CT004_RECORD
public partial record MissingRecord { }
#endif

#if BREAK_CT004_RECORD_STRUCT
public record struct MissingRecordStruct(int X);
#endif

#if BREAK_CT004_ENUM
public enum ImplementationEnum { Value }
#endif

#if BREAK_CT004_DELEGATE
public delegate void ImplementationDelegate();
#endif

#if BREAK_CT005
public partial class CoveredPrimary(int value) { }
public partial class EmptyPrimary() { }
public partial record RecordPrimary(int value) { }
public partial struct StructPrimary(int value) { }
public partial record struct RecordStructPrimary(int value) { }
#endif

#if BREAK_CT005_INTERNAL
internal class InternalPrimary(int value) { }
file class FilePrimary(int value) { }
#endif

#if BREAK_CT005_NESTED
public partial class CoveredPrimaryContainer
{
    private class PrivateNestedPrimary(int value) { }
    internal class InternalNestedPrimary(int value) { }
    public partial class CoveredNestedPrimary(int value) { }
}
#endif

#if BREAK_CT005_INACCESSIBLE
internal class InternalContainer
{
    public class NestedPrimary(int value) { }
}
#endif

#if BREAK_CT004_AND_CT005
public partial class MissingPrimary(int value) { }
#endif

#if BREAK_CT006_FIELD_LIKE
public partial class CoveredClass
{
    public event System.Action MissingFieldLike;
}
#endif

#if BREAK_CT006_CUSTOM
public partial class CoveredClass
{
    public event System.Action MissingCustom
    {
        add { }
        remove { }
    }
}
#endif

#if BREAK_CT007
public partial class Ct007Class : Ct007BaseClass { }
public partial class Ct007Multiple : Ct007BaseClass, ICt007Contract { }
public partial struct Ct007Struct : ICt007Contract { }
public partial record Ct007Record : Ct007BaseRecord { }
public partial record struct Ct007RecordStruct : ICt007Contract { }
public partial interface Ct007Derived : ICt007Contract { }

public partial class Ct007Container
{
    public partial class Ct007Nested : ICt007Contract { }
}

public partial class Ct007Identical : ICt007Contract { }
#endif

#if BREAK_CT007_EXEMPTIONS
internal class Ct007InternalType : ICt007Exempt { }

public partial class Ct007ExplicitImplementation
{
    void ICt007Run.Run() { }
}

public partial class Ct007BaseInitializer
{
    protected Ct007BaseInitializer() : base() { }
}

public partial class Ct007Generic<T> where T : ICt007Exempt
{
    internal ICt007Exempt Field = null!;
    internal ICt007Exempt Property => Field;
    private ICt007Exempt Echo(ICt007Exempt value) => value;
}

public partial class Ct007NestedHelpers
{
    private class Ct007PrivateNested : ICt007Exempt { }
    internal class Ct007InternalNested : Ct007ContractBase { }
}

internal partial class Ct007InternalContainer
{
    public partial class Ct007PublicNested : ICt007Exempt { }
}
#endif
