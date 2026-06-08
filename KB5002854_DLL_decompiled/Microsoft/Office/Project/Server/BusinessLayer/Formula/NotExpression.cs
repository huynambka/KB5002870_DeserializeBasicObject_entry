using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class NotExpression : UnaryExpression
{
	public override string Name => "Not";

	public NotExpression(Expression expression)
		: base(expression, ExpressionType.NotExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object obj = base.Expression.Evaluate(context, nodeId);
		if (obj == null)
		{
			return null;
		}
		bool valid = true;
		bool flag = FormulaConvert.ToFlag(context.TextConverter, obj, ref valid);
		return valid && !flag;
	}
}
