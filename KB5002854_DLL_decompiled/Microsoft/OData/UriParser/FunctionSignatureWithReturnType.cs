using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class FunctionSignatureWithReturnType
{
	private readonly IEdmTypeReference[] argumentTypes;

	private readonly IEdmTypeReference returnType;

	public IEdmTypeReference ReturnType => returnType;

	public IEdmTypeReference[] ArgumentTypes => argumentTypes;

	public FunctionSignatureWithReturnType(IEdmTypeReference returnType, params IEdmTypeReference[] argumentTypes)
	{
		this.argumentTypes = argumentTypes;
		this.returnType = returnType;
	}
}
