using System.Linq;

namespace Cobalt;

public class FileDeleteScenario : Scenario
{
	public const string ScenarioName = "FileDelete";

	public override string Name => "FileDelete";

	protected override ulong GetLatencyThreshold => 2000uL;

	public new static FileDeleteScenario Get(RoundtripDetails roundtripDetails)
	{
		DeleteFileRequest deleteFileRequest = roundtripDetails.Requests.OfType<DeleteFileRequest>().FirstOrDefault();
		if (deleteFileRequest != null)
		{
			return new FileDeleteScenario(deleteFileRequest);
		}
		return null;
	}

	private FileDeleteScenario(DeleteFileRequest request)
	{
		SetResultFromSingleRequest(request);
	}
}
