using System;
using Cobalt.Base;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;

namespace Cobalt.CellStorage;

public class ObjectDataBlobNode : DataElementNodeWithOriginalSerialNumer
{
	private Atom _data;

	public Atom Data
	{
		get
		{
			return _data;
		}
		set
		{
			MarkDirty(DirtyReason.NodeContent);
			_data = value;
		}
	}

	public override int CountOfChildren => 0;

	public override ChildEdgeEqualityType ChildEdgeEqualityType => ChildEdgeEqualityType.Unordered;

	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 17u);

	public override ulong SerializedSize => checked(base.SerializedSize + 10 + (ulong)Data.Length);

	public ObjectDataBlobNode(NewArgs newArgs = null)
		: base(newArgs)
	{
	}

	public ObjectDataBlobNode(ObjectDataBlob objectDataBlob, int refCount)
		: base(objectDataBlob, refCount)
	{
		_data = ((ObjectDataBlobStateFullData)objectDataBlob.State).Data;
		SetLoadedOriginalRevisionSerialNumber(objectDataBlob.OriginalRevisionSerialNumber);
	}

	public ObjectDataBlobNode WithData(Atom data)
	{
		Data = data;
		return this;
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
		return 0;
	}

	public override bool AreNodeContentsEqual(DataElementGraphNode other)
	{
		if (!(other is ObjectDataBlobNode objectDataBlobNode))
		{
			return false;
		}
		return Bytes.AreEqualBytes(_data, objectDataBlobNode._data);
	}

	internal override void ResolveDelayLoadedChildren(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
		table.AddRow("Object Payload Size", new ByteSize(Data.Length));
	}

	protected override DataElement OnGetDataElement()
	{
		ObjectDataBlob.Builder builder = new ObjectDataBlob.Builder(Id, base.SerialNumber);
		builder.Data = Data;
		ObjectDataBlob.Builder builder2 = builder;
		if (!base.OriginalRevisionSerialNumber.IsNil)
		{
			builder2.SetOriginalRevisionSerialNumber(base.OriginalRevisionSerialNumber);
		}
		return builder2.FinishBuild();
	}
}
