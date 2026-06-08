using System.Collections.Generic;
using Cobalt.Base.Graphing;

namespace Cobalt;

public abstract class CellGraphNode : GraphNode<CellGraphNode, CellGraph>
{
	private bool _isDirty;

	private bool _isTopologyDirty;

	public CellGraph TheCellGraph => base.TheGraph;

	public DataElementGraph TheDataElementGraph => TheCellGraph.TheDataElementGraph;

	public virtual IList<CellGraphNode> ChildrenNoLoad => ChildList;

	public bool IsDirty => _isDirty;

	public bool IsTopologyDirty => _isTopologyDirty;

	public virtual void SetDirty()
	{
		_isDirty = true;
		SetTopologyDirty();
	}

	internal void ClearDirtyInternal()
	{
		if (_isDirty)
		{
			OnClearDirtyState();
		}
		_isDirty = false;
	}

	public virtual void ClearTopologyDirty()
	{
		if (_isDirty)
		{
			OnClearDirtyState();
		}
		_isDirty = false;
		if (!_isTopologyDirty)
		{
			return;
		}
		_isTopologyDirty = false;
		foreach (CellGraphNode child in base.Children)
		{
			child.ClearTopologyDirty();
		}
	}

	public virtual void OnClearDirtyState()
	{
	}

	protected virtual void SetTopologyDirty()
	{
		if (_isTopologyDirty)
		{
			return;
		}
		_isTopologyDirty = true;
		foreach (CellGraphNode parent in base.Parents)
		{
			parent.SetTopologyDirty();
		}
	}

	protected override void OnAfterConnect(NodeParent nodeParent)
	{
		base.OnAfterConnect(nodeParent);
		if (nodeParent.TheKind == NodeParent.Kind.Node && (TheCellGraph == null || !TheCellGraph.IsLoadInProgressAnywhere))
		{
			SetDirty();
			nodeParent.Node.SetDirty();
		}
	}

	protected override void OnAfterChildDisconnect(CellGraphNode child)
	{
		base.OnAfterChildDisconnect(child);
		if (TheCellGraph == null || !TheCellGraph.IsLoadInProgressAnywhere)
		{
			SetDirty();
		}
	}
}
