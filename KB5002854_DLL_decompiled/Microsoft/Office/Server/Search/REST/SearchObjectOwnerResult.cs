using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "SearchObjectOwnerResult", ServerTypeId = "{7f6dc0fc-c9bf-4835-9db2-07803bfd6cb6}", SampleUrl = "{apiroot}/searchsetting/getpromotedresultqueryrules", ValueObject = true)]
public sealed class SearchObjectOwnerResult
{
	[ClientCallable]
	[DataMember]
	public string TenantId { get; set; }

	[ClientCallable]
	[DataMember]
	public string SiteCollectionId { get; set; }

	[ClientCallable]
	[DataMember]
	public string SiteId { get; set; }
}
