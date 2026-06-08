using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class HourExpression : UnaryExpression
{
	public override string Name => "Hour";

	public HourExpression(Expression expression)
		: base(expression, ExpressionType.HourExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		bool valid = true;
		object value = base.Expression.Evaluate(context, nodeId);
		DateTime dateTime = FormulaConvert.ToDate(context.TextConverter, value, ref valid);
		if (valid)
		{
			return dateTime.Hour;
		}
		return null;
	}
}
