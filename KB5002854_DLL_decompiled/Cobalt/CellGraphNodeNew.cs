using Cobalt.Base.Graphing;

namespace Cobalt;

public abstract class CellGraphNodeNew : PersistedGraph<Cobalt.Base.BinaryId, CellGraphNodeNew, CellGraphNew, CellGraphCellNode, RootId, CellGraphUpdate>.PersistedGraphNode
{
	protected CellGraphNodeNew(int refCount = 0)
		: base(refCount)
	{
	}
}
