using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class UnresolvedProperty : BadProperty, IUnresolvedElement
{
	public UnresolvedProperty(IEdmStructuredType declaringType, string name, EdmLocation location)
		: base(declaringType, name, new EdmError[1]
		{
			new EdmError(location, EdmErrorCode.BadUnresolvedProperty, Strings.Bad_UnresolvedProperty(name))
		})
	{
	}
}
