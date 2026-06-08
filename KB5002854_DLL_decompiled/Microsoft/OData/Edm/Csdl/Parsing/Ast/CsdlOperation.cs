using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlOperation : CsdlFunctionBase
{
	public bool IsBound { get; private set; }

	public string EntitySetPath { get; private set; }

	public CsdlOperation(string name, IEnumerable<CsdlOperationParameter> parameters, CsdlTypeReference returnType, bool isBound, string entitySetPath, CsdlDocumentation documentation, CsdlLocation location)
		: base(name, parameters, returnType, documentation, location)
	{
		IsBound = isBound;
		EntitySetPath = entitySetPath;
	}
}
