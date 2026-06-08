using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class UnresolvedEntityContainer : BadEntityContainer, IUnresolvedElement
{
	public UnresolvedEntityContainer(string name, EdmLocation location)
		: base(name, new EdmError[1]
		{
			new EdmError(location, EdmErrorCode.BadUnresolvedEntityContainer, Strings.Bad_UnresolvedEntityContainer(name))
		})
	{
	}
}
