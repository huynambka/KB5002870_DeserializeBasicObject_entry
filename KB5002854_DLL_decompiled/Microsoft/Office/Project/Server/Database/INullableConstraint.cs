namespace Microsoft.Office.Project.Server.Database;

public interface INullableConstraint : IConstraint
{
	bool Nullable { get; }
}
