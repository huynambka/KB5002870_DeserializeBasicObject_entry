namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningParameter
{
	private string name;

	private string paramValue;

	public string Name => name;

	public string Value => paramValue;

	internal MiningParameter(string name, string paramValue)
	{
		this.name = name;
		this.paramValue = paramValue;
	}

	public override string ToString()
	{
		return Name;
	}
}
