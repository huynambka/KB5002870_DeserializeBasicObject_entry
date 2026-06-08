namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlCollectionType : CsdlElement, ICsdlTypeExpression
{
	private readonly CsdlTypeReference elementType;

	public CsdlTypeReference ElementType => elementType;

	public CsdlCollectionType(CsdlTypeReference elementType, CsdlLocation location)
		: base(location)
	{
		this.elementType = elementType;
	}
}
