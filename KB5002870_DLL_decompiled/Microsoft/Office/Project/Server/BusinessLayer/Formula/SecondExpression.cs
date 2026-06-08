using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class SecondExpression : UnaryExpression
{
	public override string Name => "Second";

	public SecondExpression(Expression expression)
		: base(expression, ExpressionType.SecondExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		bool valid = true;
		object value = base.Expression.Evaluate(context, nodeId);
		DateTime dateTime = FormulaConvert.ToDate(context.TextConverter, value, ref valid);
		if (valid)
		{
			return dateTime.Second;
		}
		return null;
	}
}
