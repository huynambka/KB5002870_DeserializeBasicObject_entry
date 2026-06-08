using System.Collections.Generic;

namespace Microsoft.OData.Edm.Vocabularies;

public class EdmApplyExpression : EdmElement, IEdmApplyExpression, IEdmExpression, IEdmElement
{
	private readonly IEdmFunction appliedFunction;

	private readonly IEnumerable<IEdmExpression> arguments;

	public IEdmFunction AppliedFunction => appliedFunction;

	public IEnumerable<IEdmExpression> Arguments => arguments;

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.FunctionApplication;

	public EdmApplyExpression(IEdmFunction appliedFunction, params IEdmExpression[] arguments)
		: this(appliedFunction, (IEnumerable<IEdmExpression>)arguments)
	{
	}

	public EdmApplyExpression(IEdmFunction appliedFunction, IEnumerable<IEdmExpression> arguments)
	{
		EdmUtil.CheckArgumentNull(appliedFunction, "appliedFunction");
		EdmUtil.CheckArgumentNull(arguments, "arguments");
		this.appliedFunction = appliedFunction;
		this.arguments = arguments;
	}
}
