using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementManifest;

namespace Cobalt.FragmentStorage;

public class BinaryDataElementManifest : DataElementManifest
{
	private bool _isEmpty;

	public ulong TotalSize { get; private set; }

	public RangeSet DataRange { get; private set; }

	public override bool IsComplete
	{
		get
		{
			if (DataRange.IsSingleRange)
			{
				return DataRange.SingleRange == Range.CreateFromFirstAndSize(0, TotalSize);
			}
			return false;
		}
	}

	public override bool IsEmpty => _isEmpty;

	public BinaryDataElementManifest()
	{
		_isEmpty = true;
	}

	public override void AddFragment(DataElementFragmentBase fragment)
	{
		if (!(fragment is BinaryDataElementFragment binaryDataElementFragment))
		{
			throw new ErrorExceptionTag(23660311u, ErrorValue.FragmentSizeMismatch);
		}
		if (!_isEmpty && TotalSize != binaryDataElementFragment.Data.TotalSize)
		{
			throw new ErrorExceptionTag(23660312u, ErrorValue.FragmentSizeMismatch);
		}
		TotalSize = binaryDataElementFragment.Data.TotalSize;
		DataRange = RangeSet.Union(DataRange, binaryDataElementFragment.Data.FragmentRange);
		_isEmpty = false;
	}

	public BinaryDataElementManifest(BaseElement element)
		: base(element)
	{
		BinaryDataElementManifestElement binaryDataElementManifestElement = element.FindChild<BinaryDataElementManifestElement>();
		TotalSize = binaryDataElementManifestElement.TotalSize;
		DataRange = binaryDataElementManifestElement.DataRange;
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		writer.Write(new BinaryDataElementManifestElement
		{
			TotalSize = TotalSize,
			DataRange = DataRange
		});
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Total Size", TotalSize);
		diagnosticDumpTable.AddRow("Data Range", DataRange);
		return diagnosticDumpTable;
	}
}
