using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Monitoring;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AggregatedOMQueryLatencyDataBuffer : DataBuffer
{
	[DataMember]
	public string TenantId;

	[DataMember]
	public string ApplicationType;

	[DataMember]
	public string ResultPageUrl;

	[DataMember]
	public string ImsFlow;

	[DataMember]
	public string CustomTags;

	[DataMember]
	public int NumQueries;

	[DataMember]
	public int TotalQueryTimeMs;

	[DataMember]
	public int IMSProxyTimeMs;

	[DataMember]
	public int QPTimeMs;

	[DataMember]
	public string Constellation;
}
