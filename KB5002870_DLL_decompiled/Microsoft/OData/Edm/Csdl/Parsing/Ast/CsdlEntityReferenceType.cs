namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlEntityReferenceType : CsdlElement, ICsdlTypeExpression
{
	private readonly CsdlTypeReference entityType;

	public CsdlTypeReference EntityType => entityType;

	public CsdlEntityReferenceType(CsdlTypeReference entityType, CsdlLocation location)
		: base(location)
	{
		this.entityType = entityType;
	}
}
