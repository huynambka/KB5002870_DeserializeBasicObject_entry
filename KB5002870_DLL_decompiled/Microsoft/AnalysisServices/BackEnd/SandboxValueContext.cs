namespace Microsoft.AnalysisServices.BackEnd;

public sealed class SandboxValueContext
{
	public string DAXFilters { get; private set; }

	public SandboxValueContext(string daxFilters)
	{
		DAXFilters = daxFilters;
	}

	public override bool Equals(object obj)
	{
		SandboxValueContext sandboxValueContext = obj as SandboxValueContext;
		if (obj == null)
		{
			return false;
		}
		return DAXFilters.Equals(sandboxValueContext.DAXFilters);
	}

	public override int GetHashCode()
	{
		return DAXFilters.GetHashCode();
	}
}
