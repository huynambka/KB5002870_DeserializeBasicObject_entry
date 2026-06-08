using System;
using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class TimeExpression : Expression
{
	public override string Name => "Time";

	public TimeExpression()
		: base(ExpressionType.TimeExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		return PlatformContextUtility.GetCurrentDateTime(context.GetPlatformContext()).TimeOfDay;
	}
}
