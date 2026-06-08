using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class MinuteExpression : UnaryExpression
{
	public override string Name => "Minute";

	public MinuteExpression(Expression expression)
		: base(expression, ExpressionType.MinuteExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		bool valid = true;
		object value = base.Expression.Evaluate(context, nodeId);
		DateTime dateTime = FormulaConvert.ToDate(context.TextConverter, value, ref valid);
		if (valid)
		{
			return dateTime.Minute;
		}
		return null;
	}
}
