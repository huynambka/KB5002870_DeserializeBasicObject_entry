using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class UnresolvedEntitySet : BadEntitySet, IUnresolvedElement
{
	public UnresolvedEntitySet(string name, IEdmEntityContainer container, EdmLocation location)
		: base(name, container, new EdmError[1]
		{
			new EdmError(location, EdmErrorCode.BadUnresolvedEntitySet, Strings.Bad_UnresolvedEntitySet(name))
		})
	{
	}
}
