using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class ByteExpression : UnaryExpression
{
	public override string Name => "CByte";

	public ByteExpression(Expression expression)
		: base(expression, ExpressionType.ByteExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, value))
		{
			return FormulaConvert.ToByte(context.TextConverter, value);
		}
		return null;
	}
}
