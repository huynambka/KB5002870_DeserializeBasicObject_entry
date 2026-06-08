using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Search.Internal.Administration;

[DataContract]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class CrawlMappingInternal
{
	[DataMember]
	public string source;

	[DataMember]
	public string target;
}
