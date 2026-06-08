using System.Collections.Generic;
using Microsoft.OData.Edm;

namespace System.Web.OData;

internal class EdmTypeReferenceEqualityComparer : IEqualityComparer<IEdmTypeReference>
{
	public bool Equals(IEdmTypeReference x, IEdmTypeReference y)
	{
		return EdmElementComparer.IsEquivalentTo(x, y);
	}

	public int GetHashCode(IEdmTypeReference obj)
	{
		return ExtensionMethods.FullName(obj)?.GetHashCode() ?? 0;
	}
}
