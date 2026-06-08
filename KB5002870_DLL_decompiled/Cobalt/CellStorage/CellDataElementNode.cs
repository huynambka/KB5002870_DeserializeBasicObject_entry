namespace Cobalt.CellStorage;

public abstract class CellDataElementNode : DataElementNode
{
	protected CellDataElementNode(NewArgs newArgs = null)
		: base(newArgs)
	{
	}

	protected CellDataElementNode(DataElement dataElement, int refCount)
		: base(dataElement, refCount)
	{
	}

	public static DataElementNode Create(DataElement dataElement, int refCount, bool allowUnknownNodeTypes)
	{
		switch (dataElement.Type)
		{
		case DataElementType.StorageManifest:
			return new StorageManifestNode((StorageManifest)dataElement, refCount);
		case DataElementType.CellManifest:
			return new CellManifestNode((CellManifest)dataElement, refCount);
		case DataElementType.RevisionManifest:
			return new RevisionManifestNode((RevisionManifest)dataElement, refCount);
		case DataElementType.ObjectGroup:
			return new ObjectGroupNode((ObjectGroup)dataElement, refCount);
		case DataElementType.ObjectDataBlob:
			return new ObjectDataBlobNode((ObjectDataBlob)dataElement, refCount);
		case DataElementType.Test:
			return new TestDataElementNode((TestDataElement)dataElement, refCount);
		default:
			if (!allowUnknownNodeTypes)
			{
				throw new ErrorExceptionTag(23659776u, ErrorValue.InvalidCellDataElementTopologyUnknownNode);
			}
			return new UnknownCellDataElementNode(dataElement, refCount);
		}
	}
}
