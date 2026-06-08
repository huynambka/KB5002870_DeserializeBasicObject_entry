using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class UnresolvedEnumType : BadEnumType, IUnresolvedElement
{
	public UnresolvedEnumType(string qualifiedName, EdmLocation location)
		: base(qualifiedName, new EdmError[1]
		{
			new EdmError(location, EdmErrorCode.BadUnresolvedEnumType, Strings.Bad_UnresolvedEnumType(qualifiedName))
		})
	{
	}
}
