using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal abstract class CsdlAbstractNavigationSource : CsdlNamedElement
{
	private readonly List<CsdlNavigationPropertyBinding> navigationPropertyBindings;

	public IEnumerable<CsdlNavigationPropertyBinding> NavigationPropertyBindings => navigationPropertyBindings;

	public CsdlAbstractNavigationSource(string name, IEnumerable<CsdlNavigationPropertyBinding> navigationPropertyBindings, CsdlDocumentation documentation, CsdlLocation location)
		: base(name, documentation, location)
	{
		this.navigationPropertyBindings = new List<CsdlNavigationPropertyBinding>(navigationPropertyBindings);
	}
}
