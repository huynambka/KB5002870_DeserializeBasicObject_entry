using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal abstract class CsdlFunctionBase : CsdlNamedElement
{
	private readonly List<CsdlOperationParameter> parameters;

	private readonly CsdlTypeReference returnType;

	public IEnumerable<CsdlOperationParameter> Parameters => parameters;

	public CsdlTypeReference ReturnType => returnType;

	protected CsdlFunctionBase(string name, IEnumerable<CsdlOperationParameter> parameters, CsdlTypeReference returnType, CsdlDocumentation documentation, CsdlLocation location)
		: base(name, documentation, location)
	{
		this.parameters = new List<CsdlOperationParameter>(parameters);
		this.returnType = returnType;
	}
}
