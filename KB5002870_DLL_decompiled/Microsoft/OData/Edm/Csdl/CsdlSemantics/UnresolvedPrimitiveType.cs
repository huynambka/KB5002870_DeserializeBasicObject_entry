using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class UnresolvedPrimitiveType : BadPrimitiveType, IUnresolvedElement
{
	public UnresolvedPrimitiveType(string qualifiedName, EdmLocation location)
		: base(qualifiedName, EdmPrimitiveTypeKind.None, new EdmError[1]
		{
			new EdmError(location, EdmErrorCode.BadUnresolvedPrimitiveType, Strings.Bad_UnresolvedPrimitiveType(qualifiedName))
		})
	{
	}
}
