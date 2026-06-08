using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

[DataContract]
internal class WsaData
{
	internal Dictionary<uint, WsaDatapoint> DictWsaSatapoints;

	internal Dictionary<uint, WsaStreamEntry> DictWsaStreams;

	[DataMember(IsRequired = true)]
	internal long StartTime { get; set; }

	[DataMember(IsRequired = true)]
	internal long EndTime { get; set; }

	[DataMember(IsRequired = true)]
	internal uint Flags { get; set; }

	[DataMember(IsRequired = false)]
	internal string CorrelationId { get; set; }

	[DataMember(Name = "wsaDatapoints", IsRequired = true)]
	internal WsaDatapoint[] WsaDatapoints
	{
		get
		{
			return DictWsaSatapoints.Values.ToArray();
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "WsaDatapointsValue");
			foreach (WsaDatapoint wsaDatapoint in value)
			{
				CommonUtilities.ConfirmNotNull(wsaDatapoint, "datapoint");
				DictWsaSatapoints[wsaDatapoint.Id] = wsaDatapoint;
			}
		}
	}

	[DataMember(Name = "wsaStreams", IsRequired = true)]
	internal WsaStreamEntry[] WsaStreams
	{
		get
		{
			return DictWsaStreams.Values.ToArray();
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "WsaStreamsValue");
			foreach (WsaStreamEntry wsaStreamEntry in value)
			{
				CommonUtilities.ConfirmNotNull(wsaStreamEntry, "wsaStream");
				DictWsaStreams[wsaStreamEntry.Id] = wsaStreamEntry;
			}
		}
	}

	internal WsaData()
	{
		StartTime = Ticks.GetTicks64();
		EndTime = 0L;
		CorrelationId = null;
		Flags = 16u;
		DictWsaSatapoints = new Dictionary<uint, WsaDatapoint>();
		DictWsaStreams = new Dictionary<uint, WsaStreamEntry>();
	}
}
