using System.Linq;
using Cobalt.AllMetrics;

namespace Cobalt;

public class UploadScenario : ContentScenario
{
	public const string ScenarioName = "Upload";

	public override string Name => "Upload";

	protected override ulong GetLatencyThreshold => 2000uL;

	public bool IsFinalMrt { get; private set; }

	public bool IsNewFile { get; private set; }

	public static UploadScenario Get(RoundtripDetails roundtripDetails, DownloadUploadScenarioFlags flags = DownloadUploadScenarioFlags.Nil)
	{
		return Get<UploadScenario>(roundtripDetails, flags);
	}

	protected static T Get<T>(RoundtripDetails roundtripDetails, DownloadUploadScenarioFlags flags = DownloadUploadScenarioFlags.Nil) where T : UploadScenario, new()
	{
		PutChangesRequest putChangesRequest = roundtripDetails.Requests.OfType<PutChangesRequest>().FirstOrDefault((PutChangesRequest request) => !flags.HasFlag(DownloadUploadScenarioFlags.Content) || request.PartitionId == FilePartitionId.Content);
		if (putChangesRequest == null)
		{
			return null;
		}
		T result = new T();
		CellRequestConciseLoggingMetrics metrics = putChangesRequest.GetMetrics<CellRequestConciseLoggingMetrics>();
		if (metrics != null)
		{
			bool wasPartialRequest = metrics.WasPartialRequest;
			result.IsPartial = wasPartialRequest;
			long? oldFileSize = metrics.OldFileSize;
			result.IsNewFile = oldFileSize == 0;
		}
		if (flags.HasFlag(DownloadUploadScenarioFlags.RequirePartial) && !result.IsPartial)
		{
			return null;
		}
		if (flags.HasFlag(DownloadUploadScenarioFlags.NotPartial) && result.IsPartial)
		{
			return null;
		}
		if (putChangesRequest.Input.PutChangesType != PutChangesRequest.Type.Single)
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
		bool isFinalMrt = putChangesRequest.Input.PutChangesType == PutChangesRequest.Type.LastPartial;
		result.IsFinalMrt = isFinalMrt;
		result.SetResultFromSingleRequest(putChangesRequest);
		return result;
	}
}
