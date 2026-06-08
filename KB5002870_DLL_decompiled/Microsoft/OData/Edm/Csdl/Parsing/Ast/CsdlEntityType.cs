using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlEntityType : CsdlNamedStructuredType
{
	private readonly CsdlKey key;

	private readonly bool hasStream;

	public CsdlKey Key => key;

	public bool HasStream => hasStream;

	public CsdlEntityType(string name, string baseTypeName, bool isAbstract, bool isOpen, bool hasStream, CsdlKey key, IEnumerable<CsdlProperty> structualProperties, IEnumerable<CsdlNavigationProperty> navigationProperties, CsdlDocumentation documentation, CsdlLocation location)
		: base(name, baseTypeName, isAbstract, isOpen, structualProperties, navigationProperties, documentation, location)
	{
		this.key = key;
		this.hasStream = hasStream;
	}
}
