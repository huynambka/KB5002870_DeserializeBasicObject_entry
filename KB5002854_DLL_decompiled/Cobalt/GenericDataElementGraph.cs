namespace Cobalt;

public class GenericDataElementGraph : DataElementGraphNew
{
	private readonly bool _allowUnresolvedReferences;

	public GenericDataElementGraph(DataElementGraphStore store, bool allowUnresolvedReferences)
		: base(store)
	{
		_allowUnresolvedReferences = allowUnresolvedReferences;
	}

	protected override DataElementGraphNode OnGetMissingDataElementNode(DataElementGraphNodeId id)
	{
		if (_allowUnresolvedReferences)
		{
			return new UnresolvedDataElementGraphNode(id, 1);
		}
		return null;
	}
}
