using System;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsIfExpression : CsdlSemanticsExpression, IEdmIfExpression, IEdmExpression, IEdmElement
{
	private readonly CsdlIfExpression expression;

	private readonly IEdmEntityType bindingContext;

	private readonly Cache<CsdlSemanticsIfExpression, IEdmExpression> testCache = new Cache<CsdlSemanticsIfExpression, IEdmExpression>();

	private static readonly Func<CsdlSemanticsIfExpression, IEdmExpression> ComputeTestFunc = (CsdlSemanticsIfExpression me) => me.ComputeTest();

	private readonly Cache<CsdlSemanticsIfExpression, IEdmExpression> ifTrueCache = new Cache<CsdlSemanticsIfExpression, IEdmExpression>();

	private static readonly Func<CsdlSemanticsIfExpression, IEdmExpression> ComputeIfTrueFunc = (CsdlSemanticsIfExpression me) => me.ComputeIfTrue();

	private readonly Cache<CsdlSemanticsIfExpression, IEdmExpression> ifFalseCache = new Cache<CsdlSemanticsIfExpression, IEdmExpression>();

	private static readonly Func<CsdlSemanticsIfExpression, IEdmExpression> ComputeIfFalseFunc = (CsdlSemanticsIfExpression me) => me.ComputeIfFalse();

	public override CsdlElement Element => expression;

	public IEdmEntityType BindingContext => bindingContext;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.If;

	public IEdmExpression TestExpression => testCache.GetValue(this, ComputeTestFunc, null);

	public IEdmExpression TrueExpression => ifTrueCache.GetValue(this, ComputeIfTrueFunc, null);

	public IEdmExpression FalseExpression => ifFalseCache.GetValue(this, ComputeIfFalseFunc, null);

	public CsdlSemanticsIfExpression(CsdlIfExpression expression, IEdmEntityType bindingContext, CsdlSemanticsSchema schema)
		: base(schema, expression)
	{
		this.expression = expression;
		this.bindingContext = bindingContext;
	}

	private IEdmExpression ComputeTest()
	{
		return CsdlSemanticsModel.WrapExpression(expression.Test, BindingContext, base.Schema);
	}

	private IEdmExpression ComputeIfTrue()
	{
		return CsdlSemanticsModel.WrapExpression(expression.IfTrue, BindingContext, base.Schema);
	}

	private IEdmExpression ComputeIfFalse()
	{
		return CsdlSemanticsModel.WrapExpression(expression.IfFalse, BindingContext, base.Schema);
	}
}
