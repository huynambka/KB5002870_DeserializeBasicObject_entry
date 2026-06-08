using System;
using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class NowExpression : Expression
{
	public override string Name => "Now";

	public NowExpression()
		: base(ExpressionType.NowExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		return PlatformContextUtility.GetCurrentDateTime(context.GetPlatformContext());
	}
}
