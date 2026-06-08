using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class DateExpression : UnaryExpression
{
	public override string Name => "CDate";

	public DateExpression(Expression expression)
		: base(expression, ExpressionType.DateExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		bool valid = true;
		object value = base.Expression.Evaluate(context, nodeId);
		DateTime dateTime = FormulaConvert.ToDate(context.TextConverter, value, ref valid);
		if (valid)
		{
			return dateTime;
		}
		return null;
	}
}
