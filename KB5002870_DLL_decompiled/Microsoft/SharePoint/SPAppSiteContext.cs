using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "5D861CDF-2818-4912-AFD3-82CAA1032837", Name = "AppSiteContext", ValueObject = true)]
[DataContract]
public sealed class SPAppSiteContext
{
	[ClientCallableProperty(SetProperty = false)]
	[DataMember]
	public string SiteUrl { get; private set; }

	internal SPAppSiteContext(string siteUrl)
	{
		SiteUrl = siteUrl;
	}
}
