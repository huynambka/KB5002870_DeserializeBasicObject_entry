namespace Microsoft.Office.Project.Server.Database;

internal abstract class Constraint : IConstraint
{
	public string ConstraintIdentifier { get; private set; }

	public Constraint(string constraintIdentifier)
	{
		ConstraintIdentifier = constraintIdentifier;
	}
}
