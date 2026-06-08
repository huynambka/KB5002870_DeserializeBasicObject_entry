using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm;

internal class CyclicEntityContainer : BadEntityContainer
{
	public CyclicEntityContainer(string name, EdmLocation location)
		: base(name, new EdmError[1]
		{
			new EdmError(location, EdmErrorCode.BadCyclicEntityContainer, Strings.Bad_CyclicEntityContainer(name))
		})
	{
	}
}
