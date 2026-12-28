namespace Consumer;

public partial class CoveredClass { }
public partial struct CoveredStruct { }
public partial interface CoveredInterface { }
public partial record CoveredRecord { }
public partial record struct CoveredRecordStruct { }

public partial class CoveredEvents
{
    public partial event System.Action Changed;
    public static partial event System.Action StaticChanged;
}

public class ContractOnlyEventSurface
{
    public event System.Action Changed
    {
        add { }
        remove { }
    }
}

public enum ContractOnlyEnum
{
    Value
}

public delegate void ContractOnlyDelegate();

public partial class ContractPrimary(string value)
{
    public string Name => value;
}
public partial class CoveredPrimary { }

#if BREAK_CT005
public partial class EmptyPrimary { }
public partial record RecordPrimary { }
public partial struct StructPrimary { }
public partial record struct RecordStructPrimary { }
#endif

#if BREAK_CT005_NESTED
public partial class CoveredPrimaryContainer
{
    public partial class CoveredNestedPrimary { }
}
#endif

#if BREAK_CT007
public class Ct007BaseClass { }
public record Ct007BaseRecord { }
public interface ICt007Contract { }

public partial class Ct007Class { }
public partial class Ct007Multiple { }
public partial struct Ct007Struct { }
public partial record Ct007Record { }
public partial record struct Ct007RecordStruct { }
public partial interface Ct007Derived { }

public partial class Ct007Container
{
    public partial class Ct007Nested { }
}

public partial class Ct007Identical : ICt007Contract { }
#endif

#if BREAK_CT007_EXEMPTIONS
public interface ICt007Exempt
{
}

public interface ICt007Run
{
    void Run();
}

public class Ct007ContractBase { }
public interface Ct007ContractOnlyDerived : ICt007Exempt { }
public partial class Ct007ExplicitImplementation : ICt007Run { }
public partial class Ct007BaseInitializer { }
public partial class Ct007Generic<T> where T : ICt007Exempt { }
public partial class Ct007NestedHelpers { }

internal partial class Ct007InternalContainer
{
    public partial class Ct007PublicNested { }
}
#endif
