using System.Collections.Generic;

namespace Microsoft.SharePoint.Linq.Provider;

internal abstract class SPDataContentType
{
	public abstract bool Hidden { get; }

	public abstract string Id { get; }

	public abstract string Name { get; }

	public abstract string Description { get; }

	public abstract SPDataContentType Parent { get; }

	public abstract IEnumerable<SPDataField> Fields { get; }
}
