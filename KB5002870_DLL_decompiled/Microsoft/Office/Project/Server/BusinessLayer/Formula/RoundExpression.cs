using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class RoundExpression : Expression
{
	internal Expression valueExpression;

	internal Expression placesExpression;

	public override string Name => "Round";

	public RoundExpression(Expression expression)
		: this(expression, null)
	{
	}

	public RoundExpression(Expression valueExpression, Expression placesExpression)
		: base(ExpressionType.RoundExpression)
	{
		this.valueExpression = valueExpression;
		this.placesExpression = placesExpression;
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		bool valid = true;
		double value = FormulaConvert.ToNumber(context.TextConverter, valueExpression.Evaluate(context, nodeId), HexParseInfo.Int32, allowText: true, ref valid);
		int digits = 0;
		if (valid && placesExpression != null)
		{
			digits = FormulaConvert.ToInt32(context.TextConverter, placesExpression.Evaluate(context, nodeId), ref valid);
		}
		if (!valid)
		{
			return null;
		}
		return Math.Round(value, digits);
	}
}
