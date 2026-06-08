using System;
using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class CurrentDateExpression : Expression
{
	public override string Name => "Date";

	public CurrentDateExpression()
		: base(ExpressionType.CurrentDateExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		return PlatformContextUtility.GetTodaysDate(context.GetPlatformContext());
	}
}
