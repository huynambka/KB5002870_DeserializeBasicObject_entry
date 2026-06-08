using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class ConstantGIExpression : Expression
{
	private readonly object constant;

	public override string Name
	{
		get
		{
			if (constant != null)
			{
				return constant.ToString();
			}
			return "#ERROR";
		}
	}

	public ConstantGIExpression(object constant)
		: base(ExpressionType.ConstantGIExpression)
	{
		this.constant = constant;
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		return constant;
	}
}
