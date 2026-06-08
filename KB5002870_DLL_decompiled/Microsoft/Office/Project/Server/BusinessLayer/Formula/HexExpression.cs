using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class HexExpression : UnaryExpression
{
	public override string Name => "Hex";

	public HexExpression(Expression expression)
		: base(expression, ExpressionType.HexExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		bool valid = true;
		int num = FormulaConvert.ToInt32(context.TextConverter, value, ref valid);
		if (valid)
		{
			return num.ToString("X", NumberFormatInfo.InvariantInfo);
		}
		return null;
	}
}
