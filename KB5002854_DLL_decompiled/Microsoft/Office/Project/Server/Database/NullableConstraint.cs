namespace Microsoft.Office.Project.Server.Database;

internal class NullableConstraint : Constraint, INullableConstraint, IConstraint
{
	public bool Nullable { get; private set; }

	public NullableConstraint(string constraintIdentifier, bool nullable)
		: base(constraintIdentifier)
	{
		Nullable = nullable;
	}
}
