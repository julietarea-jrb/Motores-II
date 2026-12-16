public struct TalismanStolenEvent
{
    public TalismanDefinition Talisman { get; }

    public TalismanStolenEvent(TalismanDefinition talisman)
    {
        Talisman = talisman;
    }
}