using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class IsDateExpression : UnaryExpression
{
	public override string Name => "IsDate";

	public IsDateExpression(Expression expression)
		: base(expression, ExpressionType.IsDateExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		bool valid = true;
		DateTime date = FormulaConvert.ToDate(context.TextConverter, value, ref valid);
		if (valid)
		{
			FormulaConvert.ConstrainDateTime(date, ref valid);
		}
		return valid;
	}
}
