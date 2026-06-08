using System.Collections.Generic;

namespace Microsoft.OData.Edm.Vocabularies;

public class EdmCollectionValue : EdmValue, IEdmCollectionValue, IEdmValue, IEdmElement
{
	private readonly IEnumerable<IEdmDelayedValue> elements;

	public IEnumerable<IEdmDelayedValue> Elements => elements;

	public override EdmValueKind ValueKind => EdmValueKind.Collection;

	public EdmCollectionValue(IEdmCollectionTypeReference type, IEnumerable<IEdmDelayedValue> elements)
		: base(type)
	{
		this.elements = elements;
	}
}
