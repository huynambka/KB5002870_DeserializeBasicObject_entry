using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class UnresolvedEntityType : BadEntityType, IUnresolvedElement
{
	public UnresolvedEntityType(string qualifiedName, EdmLocation location)
		: base(qualifiedName, new EdmError[1]
		{
			new EdmError(location, EdmErrorCode.BadUnresolvedEntityType, Strings.Bad_UnresolvedEntityType(qualifiedName))
		})
	{
	}
}
