using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlAction : CsdlOperation
{
	public CsdlAction(string name, IEnumerable<CsdlOperationParameter> parameters, CsdlTypeReference returnType, bool isBound, string entitySetPath, CsdlDocumentation documentation, CsdlLocation location)
		: base(name, parameters, returnType, isBound, entitySetPath, documentation, location)
	{
	}
}
