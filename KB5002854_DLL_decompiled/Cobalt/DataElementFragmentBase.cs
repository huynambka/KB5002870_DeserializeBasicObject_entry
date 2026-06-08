namespace Cobalt;

public abstract class DataElementFragmentBase : DataElement
{
	public abstract DataElementId FragmentOf { get; }

	protected DataElementFragmentBase(DataElementGraphNodeId id, DataElementType type, SerialNumber serialNumber, SerialNumber originalRevisionSerialNumber, ulong size = 0uL, bool sizeIncludesBaseOverhead = false)
		: base(id, type, serialNumber, originalRevisionSerialNumber, size, sizeIncludesBaseOverhead)
	{
	}
}
