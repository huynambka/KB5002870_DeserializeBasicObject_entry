using System;

namespace Microsoft.OData.Edm.Vocabularies;

public class EdmLabeledExpressionReferenceExpression : EdmElement, IEdmLabeledExpressionReferenceExpression, IEdmExpression, IEdmElement
{
	private IEdmLabeledExpression referencedLabeledExpression;

	public IEdmLabeledExpression ReferencedLabeledExpression
	{
		get
		{
			return referencedLabeledExpression;
		}
		set
		{
			EdmUtil.CheckArgumentNull(value, "value");
			if (referencedLabeledExpression != null)
			{
				throw new InvalidOperationException(Strings.ValueHasAlreadyBeenSet);
			}
			referencedLabeledExpression = value;
		}
	}

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.LabeledExpressionReference;

	public EdmLabeledExpressionReferenceExpression()
	{
	}

	public EdmLabeledExpressionReferenceExpression(IEdmLabeledExpression referencedLabeledExpression)
	{
		EdmUtil.CheckArgumentNull(referencedLabeledExpression, "referencedLabeledExpression");
		this.referencedLabeledExpression = referencedLabeledExpression;
	}
}
