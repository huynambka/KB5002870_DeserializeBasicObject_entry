using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlSingleton : CsdlAbstractNavigationSource
{
	private readonly string type;

	public string Type => type;

	public CsdlSingleton(string name, string type, IEnumerable<CsdlNavigationPropertyBinding> navigationPropertyBindings, CsdlDocumentation documentation, CsdlLocation location)
		: base(name, navigationPropertyBindings, documentation, location)
	{
		this.type = type;
	}
}
