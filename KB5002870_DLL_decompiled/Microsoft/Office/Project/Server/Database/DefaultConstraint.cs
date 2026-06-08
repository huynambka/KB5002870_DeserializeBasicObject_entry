namespace Microsoft.Office.Project.Server.Database;

internal class DefaultConstraint : Constraint, IDefaultConstraint, IConstraint
{
	public string DefaultExpression { get; private set; }

	public DefaultConstraint(string constraintIdentifier, string defaultExpression)
		: base(constraintIdentifier)
	{
		DefaultExpression = defaultExpression;
	}
}
