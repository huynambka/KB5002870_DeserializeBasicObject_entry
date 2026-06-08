using System;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsStringConstantExpression : CsdlSemanticsExpression, IEdmStringConstantExpression, IEdmExpression, IEdmStringValue, IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	private readonly CsdlConstantExpression expression;

	private readonly Cache<CsdlSemanticsStringConstantExpression, string> valueCache = new Cache<CsdlSemanticsStringConstantExpression, string>();

	private static readonly Func<CsdlSemanticsStringConstantExpression, string> ComputeValueFunc = (CsdlSemanticsStringConstantExpression me) => me.ComputeValue();

	public override CsdlElement Element => expression;

	public string Value => valueCache.GetValue(this, ComputeValueFunc, null);

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.StringConstant;

	public IEdmTypeReference Type => null;

	public EdmValueKind ValueKind => expression.ValueKind;

	public CsdlSemanticsStringConstantExpression(CsdlConstantExpression expression, CsdlSemanticsSchema schema)
		: base(schema, expression)
	{
		this.expression = expression;
	}

	private string ComputeValue()
	{
		return expression.Value;
	}
}
