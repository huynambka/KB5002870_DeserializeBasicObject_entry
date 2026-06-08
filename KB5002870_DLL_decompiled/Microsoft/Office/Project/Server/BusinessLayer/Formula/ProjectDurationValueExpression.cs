using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class ProjectDurationValueExpression : UnaryExpression
{
	public override string Name => "ProjDurValue";

	public ProjectDurationValueExpression(Expression expression)
		: base(expression, ExpressionType.ProjectDurationValueExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		bool valid = true;
		TimeSpan timeSpan = FormulaConvert.ToDuration(context.TextConverter, value, alignToProjectResolution: true, ref valid);
		if (valid)
		{
			return timeSpan;
		}
		return null;
	}
}
