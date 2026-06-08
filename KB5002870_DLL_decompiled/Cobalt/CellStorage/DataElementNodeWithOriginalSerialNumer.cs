using Cobalt.Base.Graphing;

namespace Cobalt.CellStorage;

public abstract class DataElementNodeWithOriginalSerialNumer : DataElementNode
{
	private SerialNumber _originalRevisionSerialNumber;

	public SerialNumber OriginalRevisionSerialNumber
	{
		get
		{
			return _originalRevisionSerialNumber;
		}
		set
		{
			MarkDirty(DirtyReason.NodeContent);
			_originalRevisionSerialNumber = value;
		}
	}

	protected DataElementNodeWithOriginalSerialNumer(NewArgs newArgs = null)
		: base(newArgs)
	{
	}

	protected DataElementNodeWithOriginalSerialNumer(DataElement dataElement, int refCount)
		: base(dataElement, refCount)
	{
	}

	protected DataElementNodeWithOriginalSerialNumer(DataElementGraphNodeId id, SerialNumber serialNumber, int refCount)
		: base(id, serialNumber, refCount)
	{
	}

	protected void SetLoadedOriginalRevisionSerialNumber(SerialNumber serialNumber)
	{
		_originalRevisionSerialNumber = serialNumber;
	}
}
