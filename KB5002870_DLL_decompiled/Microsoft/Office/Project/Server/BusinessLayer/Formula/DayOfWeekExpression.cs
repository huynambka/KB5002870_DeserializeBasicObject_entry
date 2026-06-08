using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class DayOfWeekExpression : Expression
{
	internal Expression dateExpression;

	internal Expression startExpression;

	public override string Name => "Weekday";

	public DayOfWeekExpression(Expression dateExpression)
		: this(dateExpression, null)
	{
		this.dateExpression = dateExpression;
	}

	public DayOfWeekExpression(Expression dateExpression, Expression startExpression)
		: base(ExpressionType.DayOfWeekExpression)
	{
		this.dateExpression = dateExpression;
		this.startExpression = startExpression;
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		bool valid = true;
		object value = dateExpression.Evaluate(context, nodeId);
		DateTime dateTime = FormulaConvert.ToDate(context.TextConverter, value, ref valid);
		if (valid)
		{
			int num = 0;
			if (startExpression != null)
			{
				object value2 = startExpression.Evaluate(context, nodeId);
				num = FormulaConvert.ToInt32(context.TextConverter, value2, ref valid) - 1;
				if (valid && num == -1)
				{
					num = 0;
				}
			}
			if (valid && num >= 0 && num <= 6)
			{
				return (int)(dateTime.DayOfWeek + 7 - num) % 7 + 1;
			}
		}
		return null;
	}
}
