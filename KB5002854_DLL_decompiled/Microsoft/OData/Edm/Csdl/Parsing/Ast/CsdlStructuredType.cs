using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal abstract class CsdlStructuredType : CsdlElementWithDocumentation
{
	protected List<CsdlProperty> structuralProperties;

	protected List<CsdlNavigationProperty> navigationProperties;

	public IEnumerable<CsdlProperty> StructuralProperties => structuralProperties;

	public IEnumerable<CsdlNavigationProperty> NavigationProperties => navigationProperties;

	protected CsdlStructuredType(IEnumerable<CsdlProperty> structuralProperties, IEnumerable<CsdlNavigationProperty> navigationProperties, CsdlDocumentation documentation, CsdlLocation location)
		: base(documentation, location)
	{
		this.structuralProperties = new List<CsdlProperty>(structuralProperties);
		this.navigationProperties = new List<CsdlNavigationProperty>(navigationProperties);
	}
}
