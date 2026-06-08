using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementManifest;

namespace Cobalt.FragmentStorage;

public class ObjectDataBlobManifest : DataElementManifest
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

	public ObjectDataBlobManifest()
	{
		_isEmpty = true;
	}

	public override void AddFragment(DataElementFragmentBase fragment)
	{
		if (!(fragment is ObjectDataBlobFragment objectDataBlobFragment))
		{
			throw new ErrorExceptionTag(23660314u, ErrorValue.FragmentSizeMismatch);
		}
		ObjectDataBlobStateFullData objectDataBlobStateFullData = objectDataBlobFragment.State as ObjectDataBlobStateFullData;
		ObjectDataBlobStatePartialData objectDataBlobStatePartialData = objectDataBlobFragment.State as ObjectDataBlobStatePartialData;
		ObjectDataBlobStateExcludedData objectDataBlobStateExcludedData = objectDataBlobFragment.State as ObjectDataBlobStateExcludedData;
		checked
		{
			if (objectDataBlobStateFullData != null)
			{
				if (!_isEmpty && TotalSize != (ulong)objectDataBlobStateFullData.Data.Length)
				{
					throw new ErrorExceptionTag(23660315u, ErrorValue.FragmentSizeMismatch);
				}
				TotalSize = (ulong)objectDataBlobStateFullData.Data.Length;
				DataRange = new RangeSet(Range.CreateFromFirstAndSize(0, TotalSize));
				_isEmpty = false;
			}
			else if (objectDataBlobStatePartialData != null)
			{
				if (!_isEmpty && TotalSize != objectDataBlobStatePartialData.DataFragment.TotalSize)
				{
					throw new ErrorExceptionTag(23660316u, ErrorValue.FragmentSizeMismatch);
				}
				TotalSize = objectDataBlobStatePartialData.DataFragment.TotalSize;
				DataRange = RangeSet.Union(DataRange, objectDataBlobStatePartialData.DataFragment.FragmentRange);
				_isEmpty = false;
			}
			else if (objectDataBlobStateExcludedData == null)
			{
				throw new CatastrophicBugException();
			}
		}
	}

	public ObjectDataBlobManifest(BaseElement element)
		: base(element)
	{
		ObjectDataBlobManifestElement objectDataBlobManifestElement = element.FindChild<ObjectDataBlobManifestElement>();
		TotalSize = objectDataBlobManifestElement.TotalSize;
		DataRange = objectDataBlobManifestElement.DataRange;
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		writer.Write(new ObjectDataBlobManifestElement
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
