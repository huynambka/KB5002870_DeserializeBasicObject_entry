namespace Microsoft.AnalysisServices.Streaming.OnPremise;

public class OperationRequirements
{
	private long minimumMemory;

	public long MinimumMemory
	{
		get
		{
			return minimumMemory;
		}
		set
		{
			minimumMemory = value;
		}
	}
}
