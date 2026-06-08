using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class SpaceExpression : UnaryExpression
{
	private const char Space = ' ';

	public override string Name => "Space";

	public SpaceExpression(Expression countExpression)
		: base(countExpression, ExpressionType.SpaceExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		bool valid = true;
		int num = FormulaConvert.ToInt32(context.TextConverter, value, ref valid);
		if (valid && num >= 0 && num < 256)
		{
			return new string(' ', num);
		}
		return null;
	}
}
