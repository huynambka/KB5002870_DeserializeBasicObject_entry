using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class StringExpression : UnaryExpression
{
	public override string Name => "CStr";

	public StringExpression(Expression expression)
		: base(expression, ExpressionType.StringExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object obj = base.Expression.Evaluate(context, nodeId);
		if (!FormulaConvert.IsNull(obj))
		{
			return FormulaConvert.ToString(context.TextConverter, obj);
		}
		return null;
	}
}
