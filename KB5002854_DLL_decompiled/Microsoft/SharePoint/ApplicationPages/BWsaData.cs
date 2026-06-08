using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ApplicationPages;

[DataContract]
public class BWsaData
{
	[DataMember(IsRequired = true)]
	internal long StartTime;

	[DataMember(IsRequired = true)]
	internal long EndTime;

	[DataMember(IsRequired = true)]
	internal uint Flags;

	[DataMember(IsRequired = false)]
	internal string CorrelationId;

	[DataMember(IsRequired = false)]
	internal string FlightId;

	[DataMember(IsRequired = true)]
	internal BWsaDatapoint[] wsaDatapoints;

	[DataMember(IsRequired = true)]
	internal BWsaStreamEntry[] wsaStreams;

	internal uint cbStreams;

	internal uint cbDataSize;

	public Dictionary<uint, uint> serverDatapoints;

	public Guid userGuid;
}
