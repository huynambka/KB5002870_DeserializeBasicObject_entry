using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlFunction : CsdlOperation
{
	public bool IsComposable { get; private set; }

	public CsdlFunction(string name, IEnumerable<CsdlOperationParameter> parameters, CsdlTypeReference returnType, bool isBound, string entitySetPath, bool isComposable, CsdlDocumentation documentation, CsdlLocation location)
		: base(name, parameters, returnType, isBound, entitySetPath, documentation, location)
	{
		IsComposable = isComposable;
	}
}
