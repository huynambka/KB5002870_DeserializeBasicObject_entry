using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Monitoring;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class VerboseWebPartQueryLatencyDataBuffer : DataBuffer
{
	[DataMember]
	public Guid CorrelationId;

	[DataMember]
	public Guid WebPartId;

	[DataMember]
	public string WebPartTitle;

	[DataMember]
	public int ExclusiveWebpartTimeMs;

	[DataMember]
	public int InclusiveWebpartTimeMs;
}
