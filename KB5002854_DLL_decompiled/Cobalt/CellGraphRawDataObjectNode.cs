using System;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;
using Cobalt.CellStorage;

namespace Cobalt;

public abstract class CellGraphRawDataObjectNode : CellGraphObjectNodeWithEnsureLoaded
{
	private class NodeContents : PersistedGraph<Cobalt.Base.BinaryId, CellGraphNodeNew, CellGraphNew, CellGraphCellNode, RootId, CellGraphUpdate>.NodeContents
	{
		private readonly Atom _data;

		public NodeContents(Atom data)
		{
			_data = data;
		}

		public override int GetHashCode2()
		{
			return Hashing.Hash(_data);
		}

		public override bool Equals(PersistedGraph<Cobalt.Base.BinaryId, CellGraphNodeNew, CellGraphNew, CellGraphCellNode, RootId, CellGraphUpdate>.NodeContents other)
		{
			if (other is NodeContents nodeContents)
			{
				return Bytes.AreEqualBytes(_data, nodeContents._data);
			}
			return false;
		}
	}

	private CopyOnWriteAtom _data;

	public virtual Bytes Data
	{
		get
		{
			EnsureLoaded();
			return _data;
		}
		set
		{
			EnsureLoaded();
			SetData(value);
		}
	}

	protected CellGraphRawDataObjectNode()
	{
		_data = new CopyOnWriteAtom(Atom.Empty);
		_data.BeforeChangeEvent += DataOnDirtyEvent;
	}

	protected CellGraphRawDataObjectNode(ObjectId objectId)
		: base(objectId)
	{
		_data = new CopyOnWriteAtom(Atom.Empty);
		_data.BeforeChangeEvent += DataOnDirtyEvent;
	}

	protected CellGraphRawDataObjectNode(CellId cellId, CellObject cellObject)
		: base(cellId, cellObject)
	{
		_data = new CopyOnWriteAtom(Atom.Empty);
		_data.BeforeChangeEvent += DataOnDirtyEvent;
	}

	public void SetData(ByteData data)
	{
		EnsureLoaded();
		_data.Overwrite(data);
	}

	protected override Atom SaveData()
	{
		return _data.GetAtom();
	}

	protected override PersistedGraph<Cobalt.Base.BinaryId, CellGraphNodeNew, CellGraphNew, CellGraphCellNode, RootId, CellGraphUpdate>.NodeContents GetContents2()
	{
		return new NodeContents(_data.GetAtom());
	}

	protected override void OnLoadNodeState()
	{
		_data.BeforeChangeEvent -= DataOnDirtyEvent;
		_data = new CopyOnWriteAtom(LoadData(PartitionId.Default));
		_data.BeforeChangeEvent += DataOnDirtyEvent;
	}

	private void DataOnDirtyEvent(object sender, EventArgs eventArgs)
	{
		MarkDirty(DirtyReason.NodeContent);
	}
}
