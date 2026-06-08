using System.Diagnostics;

namespace Microsoft.OData.Edm;

[DebuggerDisplay("Name:{Name}")]
public abstract class EdmNamedElement : EdmElement, IEdmNamedElement, IEdmElement
{
	private readonly string name;

	public string Name => name;

	protected EdmNamedElement(string name)
	{
		EdmUtil.CheckArgumentNull(name, "name");
		this.name = name;
	}
}
