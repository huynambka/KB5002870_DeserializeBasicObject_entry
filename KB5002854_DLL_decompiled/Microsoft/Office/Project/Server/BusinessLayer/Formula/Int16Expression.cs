using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class Int16Expression : UnaryExpression
{
	public override string Name => "CInt";

	public Int16Expression(Expression expression)
		: base(expression, ExpressionType.Int16Expression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		bool valid = true;
		value = FormulaConvert.ToInt16(context.TextConverter, value, ref valid);
		if (valid)
		{
			return value;
		}
		return null;
	}
}
