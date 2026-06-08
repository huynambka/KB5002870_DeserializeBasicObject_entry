using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm;

internal class CyclicComplexType : BadComplexType
{
	public CyclicComplexType(string qualifiedName, EdmLocation location)
		: base(qualifiedName, new EdmError[1]
		{
			new EdmError(location, EdmErrorCode.BadCyclicComplex, Strings.Bad_CyclicComplex(qualifiedName))
		})
	{
	}
}
