using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Internal.Administration;

[DataContract]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class ContentSourceInternal
{
	[DataMember]
	public int id;

	[DataMember]
	public bool systemCreated;

	[DataMember]
	public int type;

	[DataMember]
	public string name;

	[DataMember]
	public SharePointCrawlBehavior wssCrawlStyle;

	[DataMember]
	public int crawlPriority;

	[DataMember]
	public uint httpProtocol;

	[DataMember]
	public string metadata;

	[DataMember]
	public bool followDirectories;

	[DataMember]
	public int pageDepth;

	[DataMember]
	public int siteDepth;

	[DataMember]
	public StartAddressInternal[] startAddresses;

	[DataMember]
	public byte[] fullCrawlTrigger;

	[DataMember]
	public byte[] incCrawlTrigger;

	[DataMember]
	public DateTime nextIncCrawlStart;

	[DataMember]
	public DateTime nextFullCrawlStart;

	[DataMember]
	public string incScheduleDescription;

	[DataMember]
	public string fullScheduleDescription;

	[DataMember]
	public int refreshCrawls;

	[DataMember]
	public bool enableContinuousCrawls;

	[DataMember]
	public ContentSourceDynamicPropsInternal dynamic = new ContentSourceDynamicPropsInternal();
}
