namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlExpressionTypeReference : CsdlTypeReference
{
	private readonly ICsdlTypeExpression typeExpression;

	public ICsdlTypeExpression TypeExpression => typeExpression;

	public CsdlExpressionTypeReference(ICsdlTypeExpression typeExpression, bool isNullable, CsdlLocation location)
		: base(isNullable, location)
	{
		this.typeExpression = typeExpression;
	}
}
