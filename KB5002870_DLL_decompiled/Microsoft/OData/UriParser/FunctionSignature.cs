using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal sealed class FunctionSignature
{
	internal delegate IEdmTypeReference CreateArgumentTypeWithFacets(int? precision, int? scale);

	private readonly IEdmTypeReference[] argumentTypes;

	private CreateArgumentTypeWithFacets[] createArgumentTypesWithFacets;

	internal IEdmTypeReference[] ArgumentTypes => argumentTypes;

	internal FunctionSignature(IEdmTypeReference[] argumentTypes, CreateArgumentTypeWithFacets[] createArgumentTypesWithFacets)
	{
		this.argumentTypes = argumentTypes;
		this.createArgumentTypesWithFacets = createArgumentTypesWithFacets;
	}

	internal IEdmTypeReference GetArgumentTypeWithFacets(int index, int? precision, int? scale)
	{
		if (createArgumentTypesWithFacets == null)
		{
			return argumentTypes[index];
		}
		CreateArgumentTypeWithFacets createArgumentTypeWithFacets = createArgumentTypesWithFacets[index];
		if (createArgumentTypeWithFacets == null)
		{
			return argumentTypes[index];
		}
		return createArgumentTypeWithFacets(precision, scale);
	}
}
