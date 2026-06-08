using System.Collections.Generic;
using Microsoft.OData.Edm;

namespace System.Web.OData;

internal class FunctionImportComparer : IEqualityComparer<IEdmFunctionImport>
{
	public bool Equals(IEdmFunctionImport left, IEdmFunctionImport right)
	{
		if (object.ReferenceEquals(left, right))
		{
			return true;
		}
		if (object.ReferenceEquals(left, null) || object.ReferenceEquals(right, null))
		{
			return false;
		}
		return ((IEdmNamedElement)left).Name == ((IEdmNamedElement)right).Name;
	}

	public int GetHashCode(IEdmFunctionImport functionImport)
	{
		if (object.ReferenceEquals(functionImport, null))
		{
			return 0;
		}
		if (((IEdmNamedElement)functionImport.Function).Name != null)
		{
			return ((IEdmNamedElement)functionImport.Function).Name.GetHashCode();
		}
		return 0;
	}
}
