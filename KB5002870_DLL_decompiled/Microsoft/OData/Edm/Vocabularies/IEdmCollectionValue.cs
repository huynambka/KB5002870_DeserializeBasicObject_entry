using System.Collections.Generic;

namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmCollectionValue : IEdmValue, IEdmElement
{
	IEnumerable<IEdmDelayedValue> Elements { get; }
}
