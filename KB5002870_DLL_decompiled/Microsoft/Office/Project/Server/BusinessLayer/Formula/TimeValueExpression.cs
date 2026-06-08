using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class TimeValueExpression : UnaryExpression
{
	public override string Name => "TimeValue";

	public TimeValueExpression(Expression expression)
		: base(expression, ExpressionType.TimeValueExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		bool valid = true;
		object value = base.Expression.Evaluate(context, nodeId);
		DateTime dateTime = FormulaConvert.ToDate(context.TextConverter, value, ref valid);
		if (valid)
		{
			return FormulaConvert.InternalBaseDate.Add(dateTime.TimeOfDay);
		}
		return null;
	}
}
