using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class SessionSettings
{
	[DataMember]
	public Guid sessionGuid { get; internal set; }

	[DataMember]
	public string cacheLocation { get; internal set; }

	[DataMember]
	public string replayLocation { get; internal set; }

	[DataMember]
	public uint timeoutPeriodInMilliseconds { get; internal set; }

	[DataMember]
	public Guid globalGuid { get; internal set; }

	[DataMember]
	public string username { get; internal set; }

	[DataMember]
	public Guid userId { get; internal set; }

	[DataMember]
	public int ulsLogWatchLevel { get; internal set; }

	[DataMember]
	public string enabledCompatFeatures { get; internal set; }

	[DataMember(Order = 0)]
	public string ownerName { get; internal set; }

	[DataMember(Order = 1)]
	public Guid ownerId { get; internal set; }
}
