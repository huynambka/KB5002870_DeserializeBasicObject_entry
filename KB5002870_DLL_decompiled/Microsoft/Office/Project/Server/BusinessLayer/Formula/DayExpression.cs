using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class DayExpression : UnaryExpression
{
	public override string Name => "Day";

	public DayExpression(Expression expression)
		: base(expression, ExpressionType.DayExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		bool valid = true;
		object value = base.Expression.Evaluate(context, nodeId);
		DateTime dateTime = FormulaConvert.ToDate(context.TextConverter, value, ref valid);
		if (valid)
		{
			return dateTime.Day;
		}
		return null;
	}
}
