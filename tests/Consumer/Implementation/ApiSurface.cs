namespace Consumer;

public partial class CoveredClass { }
public partial struct CoveredStruct { }
public partial interface CoveredInterface { }
public partial record CoveredRecord { }
public partial record struct CoveredRecordStruct { }

public partial class CoveredEvents
{
    public partial event System.Action Changed
    {
        add { }
        remove { }
    }

    public static partial event System.Action StaticChanged
    {
        add { }
        remove { }
    }

    internal event System.Action InternalChanged
    {
        add { }
        remove { }
    }
}

public partial class ContractPrimary { }

internal enum InternalState { Ready }
internal delegate void InternalCallback();
