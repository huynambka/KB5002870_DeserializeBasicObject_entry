namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;

public interface IIndexCell
{
	IIndexFragment Fragment { get; }

	string Name { get; }

	string NodeName { get; }

	bool IsAvailable { get; }

	int Index { get; }

	string IndexSystemName { get; }

	void UpdateStateFrom(IIndexCell other);
}
