using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class OctExpression : UnaryExpression
{
	private const int maxValue = int.MaxValue;

	public override string Name => "Oct";

	public OctExpression(Expression expression)
		: base(expression, ExpressionType.OctExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		bool valid = true;
		int result = FormulaConvert.ToInt32(context.TextConverter, value, ref valid);
		if (!valid)
		{
			return null;
		}
		return FormulaConvert.NumberToOctString(result, int.MaxValue, context.TextConverter.NumberFormat.NegativeSign);
	}
}
