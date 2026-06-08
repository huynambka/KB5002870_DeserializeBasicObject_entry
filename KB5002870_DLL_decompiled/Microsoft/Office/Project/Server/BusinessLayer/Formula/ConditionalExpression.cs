using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class ConditionalExpression : Expression
{
	internal Expression conditionExpression;

	internal Expression trueExpression;

	internal Expression falseExpression;

	public override string Name => "IIf";

	public ConditionalExpression(Expression conditionExpression, Expression trueExpression, Expression falseExpression)
		: base(ExpressionType.ConditionalExpression)
	{
		this.conditionExpression = conditionExpression;
		this.trueExpression = trueExpression;
		this.falseExpression = falseExpression;
		InitDependentFields(Expression.Merge(this.conditionExpression.GetDependentFields(), this.trueExpression.GetDependentFields(), this.falseExpression.GetDependentFields()));
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = conditionExpression.Evaluate(context, nodeId);
		bool valid = true;
		bool flag = FormulaConvert.ToFlag(context.TextConverter, value, ref valid);
		if (valid)
		{
			if (flag)
			{
				return trueExpression.Evaluate(context, nodeId);
			}
			return falseExpression.Evaluate(context, nodeId);
		}
		return null;
	}

	public override string ToString()
	{
		return string.Concat(Name, "(", conditionExpression, ", ", trueExpression, ", ", falseExpression, ")");
	}
}
