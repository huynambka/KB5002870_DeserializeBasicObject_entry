using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlReferentialConstraintRole : CsdlElementWithDocumentation
{
	private readonly string role;

	private readonly List<CsdlPropertyReference> properties;

	public string Role => role;

	public IEnumerable<CsdlPropertyReference> Properties => properties;

	public CsdlReferentialConstraintRole(string role, IEnumerable<CsdlPropertyReference> properties, CsdlDocumentation documentation, CsdlLocation location)
		: base(documentation, location)
	{
		this.role = role;
		this.properties = new List<CsdlPropertyReference>(properties);
	}

	public int IndexOf(CsdlPropertyReference reference)
	{
		return properties.IndexOf(reference);
	}
}
