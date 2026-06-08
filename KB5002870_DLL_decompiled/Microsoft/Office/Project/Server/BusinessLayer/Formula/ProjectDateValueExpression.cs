using System;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class ProjectDateValueExpression : UnaryExpression
{
	public override string Name => "ProjDateValue";

	public ProjectDateValueExpression(Expression expression)
		: base(expression, ExpressionType.ProjectDateValueExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object obj = base.Expression.Evaluate(context, nodeId);
		if (obj is string)
		{
			if (obj.Equals(WinProjConsts.NA_VALUE))
			{
				return WinConst.s_bad_date;
			}
			bool valid = true;
			DateTime dateTime = FormulaConvert.ToDate(context.TextConverter, MissingTimeAction.DefaultStart, obj, ref valid);
			if (valid)
			{
				return dateTime;
			}
		}
		return null;
	}
}
