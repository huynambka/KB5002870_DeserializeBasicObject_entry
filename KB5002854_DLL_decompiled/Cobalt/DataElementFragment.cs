namespace Cobalt;

public abstract class DataElementFragment : DataElementFragmentBase
{
	private readonly DataElementId _fragmentOf;

	private readonly SerialNumber _serialNumberOf;

	private readonly DataElementType _fragmentOfDataElementType;

	private readonly DataElementHashes _hashesOf;

	public override DataElementId FragmentOf => _fragmentOf;

	public SerialNumber SerialNumberOf => _serialNumberOf;

	public DataElementType FragmentOfDataElementType => _fragmentOfDataElementType;

	public DataElementHashes HashesOf => _hashesOf;

	public abstract ulong SerializedSizeOf { get; }

	public abstract DataElementFragment CloneFragment(SerialNumber serialNumber, SerialNumber serialNumberOf);

	protected DataElementFragment(DataElementGraphNodeId id, DataElementType type, SerialNumber serialNumber, SerialNumber originalRevisionSerialNumber, ulong size, bool sizeIncludesBaseOverhead, DataElementType fragmentOfDataElementType, DataElementId fragmentOf, SerialNumber serialNumberOf, DataElementHashes hashesOf)
		: base(id, type, serialNumber, originalRevisionSerialNumber, size, sizeIncludesBaseOverhead)
	{
		_fragmentOfDataElementType = fragmentOfDataElementType;
		_fragmentOf = fragmentOf;
		_serialNumberOf = serialNumberOf;
		_hashesOf = new DataElementHashes();
		_hashesOf.Merge(hashesOf);
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
		table.AddRow("Fragment Of DataElementId", FragmentOf);
		table.AddRow("Fragment Of SerialNumber", SerialNumberOf);
		table.AddRow("Fragment Of DataElementType", FragmentOfDataElementType);
		table.AddRow("Fragment Of DataElementHashes", HashesOf);
	}
}
