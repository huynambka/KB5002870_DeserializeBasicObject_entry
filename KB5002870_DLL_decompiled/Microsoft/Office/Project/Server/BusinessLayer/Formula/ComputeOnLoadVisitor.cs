namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class ComputeOnLoadVisitor : StandardVisitor
{
	private bool foundComputeOnLoadFunction;

	internal ComputeOnLoadVisitor()
	{
	}

	internal bool CheckForComputeOnLoadFunction(Expression expression)
	{
		foundComputeOnLoadFunction = false;
		Visit(expression);
		return foundComputeOnLoadFunction;
	}

	internal override Expression VisitCurrentDateExpression(CurrentDateExpression expression)
	{
		foundComputeOnLoadFunction = true;
		return expression;
	}

	internal override Expression VisitNowExpression(NowExpression expression)
	{
		foundComputeOnLoadFunction = true;
		return expression;
	}

	internal override Expression VisitFieldExpression(FieldExpression expression)
	{
		if (expression.FieldInfo.FieldId == 37748835)
		{
			foundComputeOnLoadFunction = true;
		}
		return expression;
	}
}
