using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal abstract class CsdlNamedStructuredType : CsdlStructuredType
{
	protected string baseTypeName;

	protected bool isAbstract;

	protected bool isOpen;

	protected string name;

	public string BaseTypeName => baseTypeName;

	public bool IsAbstract => isAbstract;

	public bool IsOpen => isOpen;

	public string Name => name;

	protected CsdlNamedStructuredType(string name, string baseTypeName, bool isAbstract, bool isOpen, IEnumerable<CsdlProperty> structuralproperties, IEnumerable<CsdlNavigationProperty> navigationProperties, CsdlDocumentation documentation, CsdlLocation location)
		: base(structuralproperties, navigationProperties, documentation, location)
	{
		this.isAbstract = isAbstract;
		this.isOpen = isOpen;
		this.name = name;
		this.baseTypeName = baseTypeName;
	}
}
