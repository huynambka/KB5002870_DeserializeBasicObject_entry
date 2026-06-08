using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class RandomExpression : Expression
{
	internal Expression seedExpression;

	private Random random;

	public override string Name => "Rnd";

	public RandomExpression()
		: this(null)
	{
	}

	public RandomExpression(Expression seedExpression)
		: base(ExpressionType.RandomExpression)
	{
		this.seedExpression = seedExpression;
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		if (random == null)
		{
			object value = ((seedExpression == null) ? null : seedExpression.Evaluate(context, nodeId));
			if (FormulaConvert.IsNumeric(context.TextConverter, value))
			{
				bool valid = true;
				int seed = FormulaConvert.ToInt32(context.TextConverter, value, ref valid);
				if (!valid)
				{
					return null;
				}
				random = new Random(seed);
			}
			else
			{
				random = new Random();
			}
		}
		return random.NextDouble();
	}
}
