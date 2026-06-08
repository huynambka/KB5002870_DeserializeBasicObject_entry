using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsLabeledExpressionReferenceExpression : CsdlSemanticsExpression, IEdmLabeledExpressionReferenceExpression, IEdmExpression, IEdmElement, IEdmCheckable
{
	private readonly CsdlLabeledExpressionReferenceExpression expression;

	private readonly IEdmEntityType bindingContext;

	private readonly Cache<CsdlSemanticsLabeledExpressionReferenceExpression, IEdmLabeledExpression> elementCache = new Cache<CsdlSemanticsLabeledExpressionReferenceExpression, IEdmLabeledExpression>();

	private static readonly Func<CsdlSemanticsLabeledExpressionReferenceExpression, IEdmLabeledExpression> ComputeElementFunc = (CsdlSemanticsLabeledExpressionReferenceExpression me) => me.ComputeElement();

	public override CsdlElement Element => expression;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.LabeledExpressionReference;

	public IEdmLabeledExpression ReferencedLabeledExpression => elementCache.GetValue(this, ComputeElementFunc, null);

	public IEnumerable<EdmError> Errors
	{
		get
		{
			if (ReferencedLabeledExpression is IUnresolvedElement)
			{
				return ReferencedLabeledExpression.Errors();
			}
			return Enumerable.Empty<EdmError>();
		}
	}

	public CsdlSemanticsLabeledExpressionReferenceExpression(CsdlLabeledExpressionReferenceExpression expression, IEdmEntityType bindingContext, CsdlSemanticsSchema schema)
		: base(schema, expression)
	{
		this.expression = expression;
		this.bindingContext = bindingContext;
	}

	private IEdmLabeledExpression ComputeElement()
	{
		IEdmLabeledExpression edmLabeledExpression = base.Schema.FindLabeledElement(expression.Label, bindingContext);
		if (edmLabeledExpression != null)
		{
			return edmLabeledExpression;
		}
		return new UnresolvedLabeledElement(expression.Label, base.Location);
	}
}
