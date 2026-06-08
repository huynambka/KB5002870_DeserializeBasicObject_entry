using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class MonthExpression : UnaryExpression
{
	public override string Name => "Month";

	public MonthExpression(Expression expression)
		: base(expression, ExpressionType.MonthExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		bool valid = true;
		object value = base.Expression.Evaluate(context, nodeId);
		DateTime dateTime = FormulaConvert.ToDate(context.TextConverter, value, ref valid);
		if (valid)
		{
			return dateTime.Month;
		}
		return null;
	}
}
