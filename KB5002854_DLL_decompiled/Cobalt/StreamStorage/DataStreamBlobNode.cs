using System;
using Cobalt.Base;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;
using Cobalt.DataElementSync;

namespace Cobalt.StreamStorage;

public abstract class DataStreamBlobNode : StreamBlobNode, IEquatable<DataStreamBlobNode>
{
	public override int CountOfChildren => 0;

	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 32u);

	public override ulong SerializedSize => checked((ulong)(base.XorHash.Length + GetData().Length));

	protected DataStreamBlobNode(NewArgs newArgs = null)
		: base(newArgs)
	{
	}

	protected DataStreamBlobNode(DataElementGraphNodeId id, CompleteDataElementNodeSyncFragment CompleteDataElementNodeSyncFragment)
		: base(id, CompleteDataElementNodeSyncFragment)
	{
	}

	protected DataStreamBlobNode(DataElementGraphNodeId id, StreamNodeBaseMetadata nodeMetadata, ArrayGuid serialNumberGuid)
		: base(id, nodeMetadata, serialNumberGuid)
	{
		base.XorHash = nodeMetadata.XorHash;
	}

	protected DataStreamBlobNode(DataElementGraphNodeId id, SerialNumber serialNumber, int refCount, byte[] xorHash)
		: base(id, serialNumber, refCount)
	{
		base.XorHash = xorHash;
	}

	protected DataStreamBlobNode(StreamBlockDataElement dataElement, int refCount)
		: base(dataElement, refCount)
	{
		base.XorHash = dataElement.XorHash;
	}

	public abstract void SetData(Atom value);

	public abstract Atom GetData();

	public bool Equals(DataStreamBlobNode other, bool checkSerialNumber)
	{
		if (other == null)
		{
			return false;
		}
		if (Id == other.Id && (!checkSerialNumber || base.SerialNumber == other.SerialNumber) && ByteArrayUtils.AreEqualBytes(base.XorHash, other.XorHash))
		{
			return Bytes.AreEqualBytes(GetData(), other.GetData());
		}
		return false;
	}

	public bool Equals(DataStreamBlobNode other)
	{
		return Equals(other, checkSerialNumber: true);
	}

	public override string ToString()
	{
		return $"Data len={GetData().Length}";
	}

	public override DataElementGraphNode GetChild(int index, bool onlyIfLoaded = false)
	{
		throw new ArgumentOutOfRangeException("index");
	}

	public override DataElementGraphNodeId GetChildId(int index)
	{
		throw new ArgumentOutOfRangeException();
	}

	public override int GetContentHash()
	{
		return Hashing.CombineHashes(base.XorHash.GetHashCode(), GetData().GetHashCode());
	}

	public override bool AreNodeContentsEqual(DataElementGraphNode other)
	{
		if (!(other is DataStreamBlobNode dataStreamBlobNode))
		{
			return false;
		}
		if (ByteArrayUtils.AreEqualBytes(base.XorHash, dataStreamBlobNode.XorHash))
		{
			return Bytes.AreEqualBytes(GetData(), dataStreamBlobNode.GetData());
		}
		return false;
	}

	internal override void ResolveDelayLoadedChildren(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
	}

	protected override NodeCompleteSyncContents GetNodeSyncContents()
	{
		DataBlobNodeContents dataBlobNodeContents = new DataBlobNodeContents();
		dataBlobNodeContents.Length = Length;
		dataBlobNodeContents.XorHash = base.XorHash;
		dataBlobNodeContents.Data = GetData();
		return dataBlobNodeContents;
	}

	protected override DataElement OnGetDataElement()
	{
		return new StreamBlockDataElement(Id, base.SerialNumber, base.XorHash, GetData());
	}

	public override void FindData(GraphIterator<DataElementGraphNode> iterator, Range absoluteRangeToFind, ulong absoluteOffsetOfThisNode, out DataStreamBlobNode foundDataStreamBlobNode, out Range absoluteRangeOfFoundNode)
	{
		if (iterator.CurrentNode != this)
		{
			throw new ArgumentException();
		}
		Range range = Range.CreateFromFirstAndSize(absoluteOffsetOfThisNode, Length);
		if (range.Intersects(absoluteRangeToFind))
		{
			foundDataStreamBlobNode = this;
			absoluteRangeOfFoundNode = range;
		}
		else
		{
			foundDataStreamBlobNode = null;
			absoluteRangeOfFoundNode = Range.Nil;
		}
	}
}
