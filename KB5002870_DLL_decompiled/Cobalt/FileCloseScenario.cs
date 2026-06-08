using System.Linq;

namespace Cobalt;

public class FileCloseScenario : Scenario
{
	public const string ScenarioName = "FileClose";

	public override string Name => "FileClose";

	protected override ulong GetLatencyThreshold => 2000uL;

	public new static FileCloseScenario Get(RoundtripDetails roundtripDetails)
	{
		ReleaseExclusiveLockRequest releaseExclusiveLockRequest = roundtripDetails.Requests.OfType<ReleaseExclusiveLockRequest>().FirstOrDefault();
		if (releaseExclusiveLockRequest != null)
		{
			return new FileCloseScenario(releaseExclusiveLockRequest);
		}
		ReleaseSchemaLockRequest releaseSchemaLockRequest = roundtripDetails.Requests.OfType<ReleaseSchemaLockRequest>().FirstOrDefault();
		if (releaseSchemaLockRequest != null)
		{
			return new FileCloseScenario(releaseSchemaLockRequest);
		}
		return null;
	}

	private FileCloseScenario(ReleaseExclusiveLockRequest request)
	{
		SetResultFromSingleRequest(request);
	}

	private FileCloseScenario(ReleaseSchemaLockRequest request)
	{
		SetResultFromSingleRequest(request);
	}
}
