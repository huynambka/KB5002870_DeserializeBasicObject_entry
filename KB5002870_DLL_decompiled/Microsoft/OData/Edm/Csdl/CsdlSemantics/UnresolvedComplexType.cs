using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class UnresolvedComplexType : BadComplexType, IUnresolvedElement
{
	public UnresolvedComplexType(string qualifiedName, EdmLocation location)
		: base(qualifiedName, new EdmError[1]
		{
			new EdmError(location, EdmErrorCode.BadUnresolvedComplexType, Strings.Bad_UnresolvedComplexType(qualifiedName))
		})
	{
	}
}
