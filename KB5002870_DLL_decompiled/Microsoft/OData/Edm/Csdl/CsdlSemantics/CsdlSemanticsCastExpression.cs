using System;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsCastExpression : CsdlSemanticsExpression, IEdmCastExpression, IEdmExpression, IEdmElement
{
	private readonly CsdlCastExpression expression;

	private readonly IEdmEntityType bindingContext;

	private readonly Cache<CsdlSemanticsCastExpression, IEdmExpression> operandCache = new Cache<CsdlSemanticsCastExpression, IEdmExpression>();

	private static readonly Func<CsdlSemanticsCastExpression, IEdmExpression> ComputeOperandFunc = (CsdlSemanticsCastExpression me) => me.ComputeOperand();

	private readonly Cache<CsdlSemanticsCastExpression, IEdmTypeReference> typeCache = new Cache<CsdlSemanticsCastExpression, IEdmTypeReference>();

	private static readonly Func<CsdlSemanticsCastExpression, IEdmTypeReference> ComputeTypeFunc = (CsdlSemanticsCastExpression me) => me.ComputeType();

	public override CsdlElement Element => expression;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.Cast;

	public IEdmExpression Operand => operandCache.GetValue(this, ComputeOperandFunc, null);

	public IEdmTypeReference Type => typeCache.GetValue(this, ComputeTypeFunc, null);

	public CsdlSemanticsCastExpression(CsdlCastExpression expression, IEdmEntityType bindingContext, CsdlSemanticsSchema schema)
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
