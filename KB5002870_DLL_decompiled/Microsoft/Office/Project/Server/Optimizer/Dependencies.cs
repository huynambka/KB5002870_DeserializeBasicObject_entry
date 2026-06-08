namespace Microsoft.Office.Project.Server.Optimizer;

public class Dependencies
{
	public enum DependencyType
	{
		MutualExclusive,
		MutualInclusive,
		Depends
	}

	public DependencyType Type;

	public int[] Indexes;
}
