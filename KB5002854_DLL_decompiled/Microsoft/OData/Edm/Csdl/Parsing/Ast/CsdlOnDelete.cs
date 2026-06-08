namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlOnDelete : CsdlElementWithDocumentation
{
	private readonly EdmOnDeleteAction action;

	public EdmOnDeleteAction Action => action;

	public CsdlOnDelete(EdmOnDeleteAction action, CsdlDocumentation documentation, CsdlLocation location)
		: base(documentation, location)
	{
		this.action = action;
	}
}
