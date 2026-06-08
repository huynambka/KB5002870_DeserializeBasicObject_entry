using System.Linq;

namespace Cobalt;

public class FileRenameScenario : Scenario
{
	public const string ScenarioName = "FileRename";

	public override string Name => "FileRename";

	protected override ulong GetLatencyThreshold => 2000uL;

	public new static FileRenameScenario Get(RoundtripDetails roundtripDetails)
	{
		RenameFileRequest renameFileRequest = roundtripDetails.Requests.OfType<RenameFileRequest>().FirstOrDefault();
		if (renameFileRequest != null)
		{
			return new FileRenameScenario(renameFileRequest);
		}
		return null;
	}

	private FileRenameScenario(RenameFileRequest request)
	{
		SetResultFromSingleRequest(request);
	}
}
