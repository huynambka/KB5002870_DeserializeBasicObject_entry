using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlKey : CsdlElement
{
	private readonly List<CsdlPropertyReference> properties;

	public IEnumerable<CsdlPropertyReference> Properties => properties;

	public CsdlKey(IEnumerable<CsdlPropertyReference> properties, CsdlLocation location)
		: base(location)
	{
		this.properties = new List<CsdlPropertyReference>(properties);
	}
}
