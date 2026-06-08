using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class UnresolvedNavigationPropertyPath : BadNavigationProperty, IUnresolvedElement
{
	public UnresolvedNavigationPropertyPath(IEdmStructuredType startingType, string path, EdmLocation location)
		: base(startingType, path, new EdmError[1]
		{
			new EdmError(location, EdmErrorCode.BadUnresolvedNavigationPropertyPath, Strings.Bad_UnresolvedNavigationPropertyPath(path, startingType.FullTypeName()))
		})
	{
	}
}
