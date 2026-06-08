using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Monitoring;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class OMQueryLatencyDataBuffer : QueryDataBufferBase<AggregatedOMQueryLatencyDataBuffer, VerboseOMQueryLatencyDataBuffer>
{
	[DataMember(Order = 2)]
	public Dictionary<string, Dictionary<int, AggregatedOMQueryLatencyDataBuffer>> bucketedQueryTimings = new Dictionary<string, Dictionary<int, AggregatedOMQueryLatencyDataBuffer>>();

	[OnDeserialized]
	private void OnDeserializedMethod(StreamingContext context)
	{
		if (bucketedQueryTimings == null)
		{
			bucketedQueryTimings = new Dictionary<string, Dictionary<int, AggregatedOMQueryLatencyDataBuffer>>();
		}
	}
}
