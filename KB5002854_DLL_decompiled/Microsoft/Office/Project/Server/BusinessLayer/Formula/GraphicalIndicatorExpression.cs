using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class GraphicalIndicatorExpression : Expression
{
	public override string Name => "GraphicalIndicator";

	public GraphicalIndicatorExpression(Expression operatorExpression, Expression testExpression, Expression indexExpression)
		: base(ExpressionType.GraphicalIndicatorExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		return null;
	}
}
