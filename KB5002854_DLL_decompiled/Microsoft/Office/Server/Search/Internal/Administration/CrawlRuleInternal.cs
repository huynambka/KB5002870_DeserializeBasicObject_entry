using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Search.Internal.Administration;

[DataContract]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class CrawlRuleInternal
{
	[DataMember]
	public string path;

	[DataMember]
	public int type;

	[DataMember]
	public int authenticationType;

	[DataMember]
	public string accountName;

	[DataMember]
	public string contentClass;

	[DataMember]
	public bool suppressIndexing;

	[DataMember]
	public bool followComplexUrls;

	[DataMember]
	public bool crawlAsHttp;

	[DataMember]
	public bool isAdvancedRegularExpression;

	[DataMember]
	public int pluggableSecurityTrimmerId = -1;

	[DataMember]
	public string authUrl;

	[DataMember]
	public string authData;

	[DataMember]
	public string miscData;

	[DataMember]
	public DateTime accountLastModified;
}
