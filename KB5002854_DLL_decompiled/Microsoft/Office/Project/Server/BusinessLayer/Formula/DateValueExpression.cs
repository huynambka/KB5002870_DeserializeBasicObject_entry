using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class DateValueExpression : UnaryExpression
{
	public override string Name => "DateValue";

	public DateValueExpression(Expression expression)
		: base(expression, ExpressionType.DateValueExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		bool valid = true;
		object value = base.Expression.Evaluate(context, nodeId);
		DateTime dateTime = FormulaConvert.ToDate(context.TextConverter, value, ref valid);
		if (!valid)
		{
			return null;
		}
		return dateTime;
	}
}
