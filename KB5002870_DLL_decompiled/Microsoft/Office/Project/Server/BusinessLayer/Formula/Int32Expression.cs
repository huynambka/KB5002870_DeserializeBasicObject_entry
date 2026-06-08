using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class Int32Expression : UnaryExpression
{
	public override string Name => "CLng";

	public Int32Expression(Expression expression)
		: base(expression, ExpressionType.Int32Expression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		bool valid = true;
		int num = FormulaConvert.ToInt32(context.TextConverter, value, ref valid);
		if (valid)
		{
			return num;
		}
		return null;
	}
}
