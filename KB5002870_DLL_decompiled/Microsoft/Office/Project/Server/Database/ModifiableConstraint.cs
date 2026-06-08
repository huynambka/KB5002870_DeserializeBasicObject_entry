namespace Microsoft.Office.Project.Server.Database;

internal class ModifiableConstraint : IConstraint
{
	public string ConstraintIdentifier { get; set; }

	public ModifiableConstraint(IConstraint constraint)
	{
		ConstraintIdentifier = constraint.ConstraintIdentifier;
	}

	public ModifiableConstraint(string constraintIdentifier)
	{
		ConstraintIdentifier = constraintIdentifier;
	}
}
