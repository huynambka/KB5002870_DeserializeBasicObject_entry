using System;
using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class TimerExpression : Expression
{
	public override string Name => "Timer";

	public TimerExpression()
		: base(ExpressionType.TimerExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		bool valid = true;
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(context.GetPlatformContext());
		return FormulaConvert.ToInt32(context.TextConverter, currentDateTime.TimeOfDay.TotalSeconds, ref valid);
	}
}
