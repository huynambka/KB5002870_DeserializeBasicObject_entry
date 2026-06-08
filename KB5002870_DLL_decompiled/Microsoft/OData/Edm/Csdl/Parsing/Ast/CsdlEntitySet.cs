using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlEntitySet : CsdlAbstractNavigationSource
{
	private readonly string elementType;

	public string ElementType => elementType;

	public CsdlEntitySet(string name, string elementType, IEnumerable<CsdlNavigationPropertyBinding> navigationPropertyBindings, CsdlDocumentation documentation, CsdlLocation location)
		: base(name, navigationPropertyBindings, documentation, location)
	{
		this.elementType = elementType;
	}
}
