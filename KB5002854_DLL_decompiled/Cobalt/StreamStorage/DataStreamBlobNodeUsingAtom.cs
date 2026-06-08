using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;
using Cobalt.DataElementSync;

namespace Cobalt.StreamStorage;

public sealed class DataStreamBlobNodeUsingAtom : DataStreamBlobNode
{
	private Atom _data;

	private bool _loaded;

	private IDataElementNodeLoader _dataElementNodeLoader;

	public override ulong Length => checked((ulong)GetData().Length);

	public static void Register()
	{
		DataElementNode.Register(new DataElementGraphNodeType(IdSpace.Core, 32u), (DataElementGraphNodeId id, NodeMetadata nodeMetadata, ArrayGuid serialNumberGuid, IDataElementNodeLoader dataElementNodeLoader) => new DataStreamBlobNodeUsingAtom(id, (DataBlobNodeMetadata)nodeMetadata, serialNumberGuid, dataElementNodeLoader), (DataElementGraphNodeId id, CompleteDataElementNodeSyncFragment CompleteDataElementNodeSyncFragment) => new DataStreamBlobNodeUsingAtom(id, CompleteDataElementNodeSyncFragment));
	}

	public DataStreamBlobNodeUsingAtom(DataElementGraphUpdate update)
		: base(update)
	{
		_loaded = true;
	}

	public DataStreamBlobNodeUsingAtom(DataElementGraphNodeId id)
		: base(id)
	{
		_loaded = true;
	}

	public DataStreamBlobNodeUsingAtom()
	{
		_loaded = true;
	}

	public DataStreamBlobNodeUsingAtom(DataElementGraphNodeId id, CompleteDataElementNodeSyncFragment CompleteDataElementNodeSyncFragment)
		: base(id, CompleteDataElementNodeSyncFragment)
	{
		_loaded = true;
		_data = ((DataBlobNodeContents)CompleteDataElementNodeSyncFragment.Contents).Data;
	}

	public override void FinishConstructFromSyncFragments(CompleteDataElementNodeSyncFragment CompleteDataElementNodeSyncFragment, PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
	}

	public DataStreamBlobNodeUsingAtom(DataElementGraphNodeId id, DataBlobNodeMetadata nodeMetadata, ArrayGuid serialNumberGuid, IDataElementNodeLoader dataElementNodeLoader)
		: base(id, nodeMetadata, serialNumberGuid)
	{
		_dataElementNodeLoader = dataElementNodeLoader;
		base.IsUnderConstruction = false;
	}

	public DataStreamBlobNodeUsingAtom(DataElementGraphNodeId id, SerialNumber serialNumber, int refCount, byte[] xorHash, Atom data)
		: base(id, serialNumber, refCount, xorHash)
	{
		SetData(data);
		base.IsUnderConstruction = false;
	}

	public DataStreamBlobNodeUsingAtom(StreamBlockDataElement dataElement, int refCount)
		: base(dataElement, refCount)
	{
		SetData(dataElement.Data);
	}

	public override void SetData(Atom value)
	{
		_loaded = true;
		MarkDirty(DirtyReason.NodeContent);
		_data = value;
	}

	public override Atom GetData()
	{
		if (!_loaded)
		{
			IList<DataElementBlobData> blobData = _dataElementNodeLoader.GetBlobData(Id);
			if (blobData.Count != 1 && blobData[0].Id != 0)
			{
				throw new ErrorExceptionTag(36235218u, ErrorValue.StreamGraphSchemaInvalid);
			}
			_data = blobData[0].Data;
			_loaded = true;
		}
		return _data;
	}
}
