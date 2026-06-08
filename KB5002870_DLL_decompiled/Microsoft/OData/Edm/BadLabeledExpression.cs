using System;
using System.Collections.Generic;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal class BadLabeledExpression : BadElement, IEdmLabeledExpression, IEdmNamedElement, IEdmExpression, IEdmElement
{
	private readonly string name;

	private readonly Cache<BadLabeledExpression, IEdmExpression> expressionCache = new Cache<BadLabeledExpression, IEdmExpression>();

	private static readonly Func<BadLabeledExpression, IEdmExpression> ComputeExpressionFunc = (BadLabeledExpression me) => me.ComputeExpression();

	public string Name => name;

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.Labeled;

	public IEdmExpression Expression => expressionCache.GetValue(this, ComputeExpressionFunc, null);

	public BadLabeledExpression(string name, IEnumerable<EdmError> errors)
		: base(errors)
	{
		this.name = name ?? string.Empty;
	}

	private IEdmExpression ComputeExpression()
	{
		return EdmNullExpression.Instance;
	}
}
