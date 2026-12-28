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
