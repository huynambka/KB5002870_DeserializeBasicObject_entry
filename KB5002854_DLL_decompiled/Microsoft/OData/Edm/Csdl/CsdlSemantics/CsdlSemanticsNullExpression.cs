using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsNullExpression : CsdlSemanticsExpression, IEdmNullExpression, IEdmExpression, IEdmNullValue, IEdmValue, IEdmElement
{
	private readonly CsdlConstantExpression expression;

	public override CsdlElement Element => expression;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.Null;

	public EdmValueKind ValueKind => expression.ValueKind;

	public IEdmTypeReference Type => null;

	public CsdlSemanticsNullExpression(CsdlConstantExpression expression, CsdlSemanticsSchema schema)
		: base(schema, expression)
	{
		this.expression = expression;
	}
}
