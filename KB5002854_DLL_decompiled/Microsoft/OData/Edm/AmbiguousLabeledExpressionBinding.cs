using System;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal class AmbiguousLabeledExpressionBinding : AmbiguousBinding<IEdmLabeledExpression>, IEdmLabeledExpression, IEdmNamedElement, IEdmExpression, IEdmElement
{
	private readonly Cache<AmbiguousLabeledExpressionBinding, IEdmExpression> expressionCache = new Cache<AmbiguousLabeledExpressionBinding, IEdmExpression>();

	private static readonly Func<AmbiguousLabeledExpressionBinding, IEdmExpression> ComputeExpressionFunc = (AmbiguousLabeledExpressionBinding me) => me.ComputeExpression();

	public IEdmExpression Expression => expressionCache.GetValue(this, ComputeExpressionFunc, null);

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.Labeled;

	public AmbiguousLabeledExpressionBinding(IEdmLabeledExpression first, IEdmLabeledExpression second)
		: base(first, second)
	{
	}

	private IEdmExpression ComputeExpression()
	{
		return EdmNullExpression.Instance;
	}
}
