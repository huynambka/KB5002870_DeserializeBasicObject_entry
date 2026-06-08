using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlComplexType : CsdlNamedStructuredType
{
	public CsdlComplexType(string name, string baseTypeName, bool isAbstract, bool isOpen, IEnumerable<CsdlProperty> structuralProperties, IEnumerable<CsdlNavigationProperty> navigationProperties, CsdlDocumentation documentation, CsdlLocation location)
		: base(name, baseTypeName, isAbstract, isOpen, structuralProperties, navigationProperties, documentation, location)
	{
	}
}
