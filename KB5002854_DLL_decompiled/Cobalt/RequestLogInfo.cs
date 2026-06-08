using System.Collections.Generic;
using Cobalt.AllMetrics;

namespace Cobalt;

public class RequestLogInfo : LogInfo
{
	public static RequestLogInfo Scenario { get; set; }

	public static RequestLogInfo CreateForRequest(Request request, EventLogInfo parent = null)
	{
		return new RequestLogInfo(request, parent);
	}

	private RequestLogInfo(Request request, EventLogInfo parent)
		: base(request.GetType().ToString())
	{
		base.LogProperties = new Dictionary<string, object>
		{
			{ "EventName", base.EventName },
			{
				"RequestResult",
				request.CompletedSuccessfully ? "Success" : request.Error.ToString()
			}
		};
		ResourceConsumptionMetrics metrics = request.GetMetrics<ResourceConsumptionMetrics>();
		if (metrics != null)
		{
			base.LogProperties.Add("CpuTimeInMsec", metrics.CpuTimeInMsec());
			base.LogProperties.Add("ManagedBytes", metrics.ManagedBytes);
			base.LogProperties.Add("ManagedLohBytes", metrics.ManagedLohBytes);
			base.LogProperties.Add("WallClockTimeInMsec", metrics.WallClockTimeInMsec());
		}
		string value = ((request.PartitionId == FilePartitionId.Content) ? "Default" : ((request.PartitionId == FilePartitionId.CoauthMetadata) ? "Metadata" : ((!(request.PartitionId == FilePartitionId.O14EditorsTable)) ? request.PartitionId.GuidId.ToString("B") : "Editors")));
		base.LogProperties.Add("Partition", value);
		CellRequestConciseLoggingMetrics metrics2 = request.GetMetrics<CellRequestConciseLoggingMetrics>();
		if (metrics2 != null)
		{
			base.LogProperties.Add("MrtId", metrics2.MrtId);
			base.LogProperties.Add("MrtSequenceNumber", metrics2.MrtSequenceNumber);
			base.LogProperties.Add("NewFileSize", metrics2.NewFileSize);
			base.LogProperties.Add("OldFileSize", metrics2.OldFileSize);
			base.LogProperties.Add("NoChanges", metrics2.NoChanges);
			base.LogProperties.Add("NewMrtSupported", metrics2.WasMultiSessionTransactionSupported);
			base.LogProperties.Add("IsPartial", metrics2.WasPartialRequest);
		}
		HostBlobStoreMetrics metrics3 = request.GetMetrics<HostBlobStoreMetrics>();
		if (metrics3 != null)
		{
			base.LogProperties.Add("QueriedBlobs", new int?(metrics3.ChangeQueriedBlobs));
			base.LogProperties.Add("QueriedBlobBytes", new ulong?(metrics3.ChangeQueriedBlobBytes));
			base.LogProperties.Add("ReadBlobs", new int?(metrics3.ReadBlobsFound));
			base.LogProperties.Add("ReadBlobBytes", new ulong?(metrics3.ReadBlobBytes));
			base.LogProperties.Add("EffectiveReadBlobBytes", new ulong?(metrics3.EffectiveReadBlobBytes));
			base.LogProperties.Add("BlobReadTime", new int?(checked((int)metrics3.TimeToReadBlobsInMilliseconds)));
			base.LogProperties.Add("WrittenBlobs", new int?(metrics3.WrittenBlobs));
			base.LogProperties.Add("WrittenBlobBytes", new ulong?(metrics3.WrittenBlobBytes));
			base.LogProperties.Add("EffectiveWrittenBlobBytes", new ulong?(metrics3.EffectiveWrittenBlobBytes));
			base.LogProperties.Add("DeletedBlobs", new int?(metrics3.DeletedBlobs));
		}
	}
}
