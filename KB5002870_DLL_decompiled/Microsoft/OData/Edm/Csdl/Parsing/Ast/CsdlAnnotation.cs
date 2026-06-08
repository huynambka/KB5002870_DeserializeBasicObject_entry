namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlAnnotation : CsdlElement
{
	private readonly CsdlExpressionBase expression;

	private readonly string qualifier;

	private readonly string term;

	public CsdlExpressionBase Expression => expression;

	public string Qualifier => qualifier;

	public string Term => term;

	public CsdlAnnotation(string term, string qualifier, CsdlExpressionBase expression, CsdlLocation location)
		: base(location)
	{
		this.expression = expression;
		this.qualifier = qualifier;
		this.term = term;
	}
}
