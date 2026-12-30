namespace VoltLedger.Domain.Common;

public abstract class EntidadeBase
{
    public Guid Id{get; private set;}

    protected EntidadeBase()
    {
        Id = Guid.NewGuid();
    }
}

