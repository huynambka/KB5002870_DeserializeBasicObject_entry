using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class YearExpression : UnaryExpression
{
	public override string Name => "Year";

	public YearExpression(Expression expression)
		: base(expression, ExpressionType.YearExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		bool valid = true;
		object value = base.Expression.Evaluate(context, nodeId);
		DateTime dateTime = FormulaConvert.ToDate(context.TextConverter, value, ref valid);
		if (valid && dateTime.Year >= 100)
		{
			return dateTime.Year;
		}
		return null;
	}
}
