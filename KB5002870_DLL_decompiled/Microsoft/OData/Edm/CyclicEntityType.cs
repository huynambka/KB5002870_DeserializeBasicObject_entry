using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm;

internal class CyclicEntityType : BadEntityType
{
	public CyclicEntityType(string qualifiedName, EdmLocation location)
		: base(qualifiedName, new EdmError[1]
		{
			new EdmError(location, EdmErrorCode.BadCyclicEntity, Strings.Bad_CyclicEntity(qualifiedName))
		})
	{
	}
}
