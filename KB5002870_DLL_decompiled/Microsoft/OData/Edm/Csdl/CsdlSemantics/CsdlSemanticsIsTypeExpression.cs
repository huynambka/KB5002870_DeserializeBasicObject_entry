using System;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsIsTypeExpression : CsdlSemanticsExpression, IEdmIsTypeExpression, IEdmExpression, IEdmElement
{
	private readonly CsdlIsTypeExpression expression;

	private readonly IEdmEntityType bindingContext;

	private readonly Cache<CsdlSemanticsIsTypeExpression, IEdmExpression> operandCache = new Cache<CsdlSemanticsIsTypeExpression, IEdmExpression>();

	private static readonly Func<CsdlSemanticsIsTypeExpression, IEdmExpression> ComputeOperandFunc = (CsdlSemanticsIsTypeExpression me) => me.ComputeOperand();

	private readonly Cache<CsdlSemanticsIsTypeExpression, IEdmTypeReference> typeCache = new Cache<CsdlSemanticsIsTypeExpression, IEdmTypeReference>();

	private static readonly Func<CsdlSemanticsIsTypeExpression, IEdmTypeReference> ComputeTypeFunc = (CsdlSemanticsIsTypeExpression me) => me.ComputeType();

	public override CsdlElement Element => expression;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.IsType;

	public IEdmExpression Operand => operandCache.GetValue(this, ComputeOperandFunc, null);

	public IEdmTypeReference Type => typeCache.GetValue(this, ComputeTypeFunc, null);

	public CsdlSemanticsIsTypeExpression(CsdlIsTypeExpression expression, IEdmEntityType bindingContext, CsdlSemanticsSchema schema)
		: base(schema, expression)
	{
		this.expression = expression;
		this.bindingContext = bindingContext;
	}

	private IEdmExpression ComputeOperand()
	{
		return CsdlSemanticsModel.WrapExpression(expression.Operand, bindingContext, base.Schema);
	}

	private IEdmTypeReference ComputeType()
	{
		return CsdlSemanticsModel.WrapTypeReference(base.Schema, expression.Type);
	}
}
