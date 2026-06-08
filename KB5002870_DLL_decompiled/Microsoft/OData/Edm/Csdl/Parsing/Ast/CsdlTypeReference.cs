namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal abstract class CsdlTypeReference : CsdlElement
{
	private readonly bool isNullable;

	public bool IsNullable => isNullable;

	protected CsdlTypeReference(bool isNullable, CsdlLocation location)
		: base(location)
	{
		this.isNullable = isNullable;
	}
}
