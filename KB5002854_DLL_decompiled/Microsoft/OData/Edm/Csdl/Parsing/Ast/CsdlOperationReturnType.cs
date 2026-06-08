namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlOperationReturnType : CsdlElement
{
	private readonly CsdlTypeReference returnType;

	public CsdlTypeReference ReturnType => returnType;

	public CsdlOperationReturnType(CsdlTypeReference returnType, CsdlLocation location)
		: base(location)
	{
		this.returnType = returnType;
	}
}
