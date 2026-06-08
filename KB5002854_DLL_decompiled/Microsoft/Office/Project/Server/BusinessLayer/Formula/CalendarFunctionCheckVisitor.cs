namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class CalendarFunctionCheckVisitor : StandardVisitor
{
	private bool foundCalendarFunction;

	internal CalendarFunctionCheckVisitor()
	{
	}

	internal bool CheckForCalendarFunction(Expression expression)
	{
		foundCalendarFunction = false;
		Visit(expression);
		return foundCalendarFunction;
	}

	internal override Expression VisitDateSubtractExpression(DateSubtractExpression expression)
	{
		foundCalendarFunction = true;
		return expression;
	}

	internal override Expression VisitProjDateDiffExpression(ProjDateDiffExpression expression)
	{
		foundCalendarFunction = true;
		return expression;
	}

	internal override Expression VisitProjDateAddExpression(ProjDateAddExpression expression)
	{
		foundCalendarFunction = true;
		return expression;
	}
}
