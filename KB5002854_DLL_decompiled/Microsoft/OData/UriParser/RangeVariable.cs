using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public abstract class RangeVariable
{
	public abstract string Name { get; }

	public abstract IEdmTypeReference TypeReference { get; }

	public abstract int Kind { get; }
}
