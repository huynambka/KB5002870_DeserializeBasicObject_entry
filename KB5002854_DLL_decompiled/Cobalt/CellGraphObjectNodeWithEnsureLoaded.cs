using Cobalt.Base.Graphing;
using Cobalt.CellStorage;

namespace Cobalt;

public abstract class CellGraphObjectNodeWithEnsureLoaded : CellGraphObjectNode
{
	private bool _isLoading;

	public bool IsLoaded { get; private set; }

	protected CellGraphObjectNodeWithEnsureLoaded()
	{
		IsLoaded = true;
	}

	protected CellGraphObjectNodeWithEnsureLoaded(CellId cellId)
		: base(cellId)
	{
		IsLoaded = true;
	}

	protected CellGraphObjectNodeWithEnsureLoaded(ObjectId objecId)
		: base(objecId)
	{
		IsLoaded = true;
	}

	protected CellGraphObjectNodeWithEnsureLoaded(CellId cellId, CellObject cellObject)
		: base(cellId, cellObject)
	{
		IsLoaded = false;
	}

	protected void EnsureLoaded()
	{
		if (IsLoaded || _isLoading)
		{
			return;
		}
		_isLoading = true;
		try
		{
			using (new PersistedGraph<Cobalt.Base.BinaryId, CellGraphNodeNew, CellGraphNew, CellGraphCellNode, RootId, CellGraphUpdate>.PushLoadScope(base.TheGraph))
			{
				OnLoadNodeState();
			}
		}
		finally
		{
			_isLoading = false;
		}
		IsLoaded = true;
	}

	protected void MarkLoaded()
	{
		IsLoaded = true;
	}

	protected abstract void OnLoadNodeState();

	public override void MarkDirty(DirtyReason dirtyReason)
	{
		base.MarkDirty(dirtyReason);
		if (dirtyReason == DirtyReason.NodeContent)
		{
			IsLoaded = true;
		}
	}
}
