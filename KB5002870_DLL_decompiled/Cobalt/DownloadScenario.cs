using System.Linq;
using Cobalt.AllMetrics;

namespace Cobalt;

public class DownloadScenario : ContentScenario
{
	public const string ScenarioName = "Download";

	public override string Name => "Download";

	protected override ulong GetLatencyThreshold => 2000uL;

	public static DownloadScenario Get(RoundtripDetails roundtripDetails, DownloadUploadScenarioFlags flags = DownloadUploadScenarioFlags.Nil)
	{
		return Get<DownloadScenario>(roundtripDetails, flags);
	}

	protected static T Get<T>(RoundtripDetails roundtripDetails, DownloadUploadScenarioFlags flags = DownloadUploadScenarioFlags.Nil) where T : DownloadScenario, new()
	{
		QueryChangesRequest queryChangesRequest = roundtripDetails.Requests.OfType<QueryChangesRequest>().FirstOrDefault((QueryChangesRequest request) => !flags.HasFlag(DownloadUploadScenarioFlags.Content) || request.PartitionId == FilePartitionId.Content);
		if (queryChangesRequest == null)
		{
			return null;
		}
		T result = new T();
		CellRequestConciseLoggingMetrics metrics = queryChangesRequest.GetMetrics<CellRequestConciseLoggingMetrics>();
		if ((metrics != null && metrics.WasPartialRequest) || (!queryChangesRequest.Completed && !queryChangesRequest.Input.Knowledge.KnowsNothing))
		{
			result.IsPartial = true;
		}
		if (flags.HasFlag(DownloadUploadScenarioFlags.RequirePartial) && !result.IsPartial)
		{
			return null;
		}
		if (flags.HasFlag(DownloadUploadScenarioFlags.NotPartial) && result.IsPartial)
		{
			return null;
		}
		if (queryChangesRequest.Completed && queryChangesRequest.Output.IsPartialResult)
		{
			result.IsMrt = true;
		}
		if (flags.HasFlag(DownloadUploadScenarioFlags.RequireMrt) && !result.IsMrt)
		{
			return null;
		}
		if (flags.HasFlag(DownloadUploadScenarioFlags.NotMrt) && result.IsMrt)
		{
			return null;
		}
		result.SetResultFromSingleRequest(queryChangesRequest);
		return result;
	}
}
