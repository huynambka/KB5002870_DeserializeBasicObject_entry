using System;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsLabeledExpression : CsdlSemanticsElement, IEdmLabeledExpression, IEdmNamedElement, IEdmExpression, IEdmElement
{
	private readonly string name;

	private readonly CsdlExpressionBase sourceElement;

	private readonly CsdlSemanticsSchema schema;

	private readonly IEdmEntityType bindingContext;

	private readonly Cache<CsdlSemanticsLabeledExpression, IEdmExpression> expressionCache = new Cache<CsdlSemanticsLabeledExpression, IEdmExpression>();

	private static readonly Func<CsdlSemanticsLabeledExpression, IEdmExpression> ComputeExpressionFunc = (CsdlSemanticsLabeledExpression me) => me.ComputeExpression();

	public override CsdlElement Element => sourceElement;

	public override CsdlSemanticsModel Model => schema.Model;

	public IEdmEntityType BindingContext => bindingContext;

	public IEdmExpression Expression => expressionCache.GetValue(this, ComputeExpressionFunc, null);

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.Labeled;

	public string Name => name;

	public CsdlSemanticsLabeledExpression(string name, CsdlExpressionBase element, IEdmEntityType bindingContext, CsdlSemanticsSchema schema)
		: base(element)
	{
		this.name = name;
		sourceElement = element;
		this.bindingContext = bindingContext;
		this.schema = schema;
	}

	private IEdmExpression ComputeExpression()
	{
		return CsdlSemanticsModel.WrapExpression(sourceElement, BindingContext, schema);
	}
}
