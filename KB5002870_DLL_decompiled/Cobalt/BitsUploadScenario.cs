using System.Linq;

namespace Cobalt;

public class BitsUploadScenario : Scenario
{
	public const string ScenarioName = "BitsUpload";

	public override string Name => "BitsUpload";

	protected override ulong GetLatencyThreshold => 2000uL;

	public new static BitsUploadScenario Get(RoundtripDetails roundtripDetails)
	{
		CommitStreamUpdateRequest commitStreamUpdateRequest = roundtripDetails.Requests.OfType<CommitStreamUpdateRequest>().FirstOrDefault();
		if (commitStreamUpdateRequest != null)
		{
			return new BitsUploadScenario(commitStreamUpdateRequest);
		}
		return null;
	}

	private BitsUploadScenario(CommitStreamUpdateRequest request)
	{
		SetResultFromSingleRequest(request);
	}
}
