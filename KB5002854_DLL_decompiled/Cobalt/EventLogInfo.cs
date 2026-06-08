using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.AllMetrics;

namespace Cobalt;

public class EventLogInfo : LogInfo
{
	public static EventLogInfo CreateForCobaltOriginatedEvent(RoundtripDetails roundtripDetails)
	{
		if (!roundtripDetails.RequestBatch.HasExecuted)
		{
			throw new ArgumentException("requestBatch");
		}
		return new EventLogInfo(roundtripDetails);
	}

	public static EventLogInfo CreateForNonCobaltOriginatedEvent(string eventName, ResourceMonitor resourceMonitor)
	{
		return new EventLogInfo(eventName, resourceMonitor);
	}

	private EventLogInfo(RoundtripDetails roundtripDetails)
		: base(GetEventName(roundtripDetails))
	{
		base.LogProperties = new Dictionary<string, object> { { "EventName", base.EventName } };
		RequestBatch requestBatch = roundtripDetails.RequestBatch;
		ResourceConsumptionMetrics metrics = requestBatch.GetMetrics<ResourceConsumptionMetrics>();
		if (metrics != null)
		{
			base.LogProperties.Add("CpuTimeInMsec", metrics.CpuTimeInMsec());
			base.LogProperties.Add("ManagedBytes", metrics.ManagedBytes);
			base.LogProperties.Add("ManagedLohBytes", metrics.ManagedLohBytes);
			base.LogProperties.Add("WallClockTimeInMsec", metrics.WallClockTimeInMsec());
		}
		CoreRequestBatchOption coreRequestBatchOption = requestBatch.RequestBatchOptions.TheOptions.OfType<CoreRequestBatchOption>().FirstOrDefault();
		if (coreRequestBatchOption != null)
		{
			base.LogProperties.Add("RequestSource", coreRequestBatchOption.Input.RoundtripClientScenario.RequestSourceProp);
			base.LogProperties.Add("DocumentStatus", coreRequestBatchOption.Input.RoundtripClientScenario.DocumentStatusProp);
			base.LogProperties.Add("LocalCache", coreRequestBatchOption.Input.RoundtripClientScenario.LocalCacheProp);
		}
		base.LogProperties.Add("RequestsCount", checked(requestBatch.Requests.Count() - requestBatch.Requests.Count((Request x) => x.RequestCategory == RequestCategory.NoOp)));
		Error[] source = (from r in requestBatch.Requests
			where r.Failed
			select r.Error).ToArray();
		base.LogProperties.Add("Result", (!source.Any()) ? "Success" : "Failure");
		base.LogProperties.Add("Extension", roundtripDetails.FileExtension);
	}

	private EventLogInfo(string eventName, ResourceMonitor resourceMonitor)
		: base(eventName)
	{
		base.LogProperties = new Dictionary<string, object> { { "EventName", eventName } };
		if (resourceMonitor != null)
		{
			base.LogProperties.Add("CpuTimeInMsec", resourceMonitor.CpuTimeInMsec);
			base.LogProperties.Add("ManagedBytes", resourceMonitor.ManagedBytes);
			base.LogProperties.Add("ManagedLohBytes", resourceMonitor.ManagedLohBytes);
			base.LogProperties.Add("WallClockTimeInMsec", resourceMonitor.WallClockTimeInMsec);
		}
	}

	public static string GetEventName(RoundtripDetails roundtripDetails)
	{
		Scenario scenario = Scenario.GetMostDetailed(Scenario.Get(roundtripDetails)).FirstOrDefault();
		if (scenario == null)
		{
			return "Unknown";
		}
		return scenario.Name;
	}

	public static bool IsContentUpload(RequestBatch requestBatch, out bool isPartial, out bool isMrt, out bool isFinal)
	{
		return IsContentUpload(requestBatch.Requests, out isPartial, out isMrt, out isFinal);
	}

	private static bool IsContentUpload(IEnumerable<Request> requests, out bool isPartial, out bool isMrt, out bool isFinal)
	{
		isPartial = false;
		isFinal = false;
		isMrt = false;
		PutChangesRequest putChangesRequest = requests.OfType<PutChangesRequest>().FirstOrDefault((PutChangesRequest request) => request.PartitionId == FilePartitionId.Content);
		if (putChangesRequest != null)
		{
			CellRequestConciseLoggingMetrics metrics = putChangesRequest.GetMetrics<CellRequestConciseLoggingMetrics>();
			if (metrics != null && metrics.WasPartialRequest)
			{
				isPartial = true;
			}
			if (putChangesRequest.Input.PutChangesType != PutChangesRequest.Type.Single)
			{
				isMrt = true;
			}
			if (putChangesRequest.Input.PutChangesType != PutChangesRequest.Type.Partial)
			{
				isFinal = true;
			}
			return true;
		}
		return false;
	}

	public static bool IsContentDownload(RequestBatch requestBatch, out bool isPartial, out bool isMrt, out bool isFinal)
	{
		return IsContentDownload(requestBatch.Requests, out isPartial, out isMrt, out isFinal);
	}

	private static bool IsContentDownload(IEnumerable<Request> requests, out bool isPartial, out bool isMrt, out bool isFinal)
	{
		isPartial = false;
		isMrt = false;
		isFinal = true;
		QueryChangesRequest queryChangesRequest = requests.OfType<QueryChangesRequest>().FirstOrDefault((QueryChangesRequest request) => request.PartitionId == FilePartitionId.Content);
		if (queryChangesRequest != null)
		{
			CellRequestConciseLoggingMetrics metrics = queryChangesRequest.GetMetrics<CellRequestConciseLoggingMetrics>();
			if ((metrics != null && metrics.WasPartialRequest) || (!queryChangesRequest.Completed && queryChangesRequest.Input.Knowledge != null && !queryChangesRequest.Input.Knowledge.KnowsNothing))
			{
				isPartial = true;
			}
			if (queryChangesRequest.Completed && queryChangesRequest.Output.IsPartialResult)
			{
				isMrt = true;
			}
			if (queryChangesRequest.Completed && queryChangesRequest.Output.IsPartialResult)
			{
				isFinal = false;
			}
			return true;
		}
		return false;
	}
}
