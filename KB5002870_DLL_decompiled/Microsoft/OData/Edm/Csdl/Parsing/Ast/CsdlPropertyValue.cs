namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlPropertyValue : CsdlElement
{
	private readonly CsdlExpressionBase expression;

	private readonly string property;

	public string Property => property;

	public CsdlExpressionBase Expression => expression;

	public CsdlPropertyValue(string property, CsdlExpressionBase expression, CsdlLocation location)
		: base(location)
	{
		this.property = property;
		this.expression = expression;
	}
}
