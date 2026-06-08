namespace Microsoft.Office.Visio.Server.Model;

internal struct EntrySlot
{
	public static readonly EntrySlot Empty = default(EntrySlot);

	private readonly ValueTree owner;

	private readonly Entry entry;

	public ValueTree OwnerTree => owner;

	public Entry Entry => entry;

	public bool IsEmpty => entry == null;

	public EntrySlot(ValueTree owner, Entry entry)
	{
		this.owner = owner;
		this.entry = entry;
	}
}
