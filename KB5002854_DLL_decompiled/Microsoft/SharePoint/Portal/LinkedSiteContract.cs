using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Portal;

[ClientCallableType(ServerTypeId = "{5B146473-A3B1-44DD-9804-A3AFCA99E173}", ValueObject = true)]
public class LinkedSiteContract
{
	[ClientCallable]
	internal string DisplayName { get; set; }

	[ClientCallable]
	internal string SiteId { get; set; }

	[ClientCallable]
	public string WebId { get; set; }

	[ClientCallable]
	public string GroupId { get; set; }

	[ClientCallable]
	public string Url { get; set; }

	[ClientCallable]
	public string PictureUrl { get; set; }

	[ClientCallable]
	public LinkedSiteContract()
	{
	}

	[ClientCallable]
	public LinkedSiteContract(SPListItem item)
	{
		DisplayName = ((SPItem)item)["DisplayName"].ToString();
		Url = ((SPItem)item)["Url"].ToString();
		PictureUrl = ((SPItem)item)["PictureUrl"].ToString();
		SiteId = ((SPItem)item)["SpSiteId"].ToString();
		WebId = ((SPItem)item)["SpWebId"].ToString();
		GroupId = ((SPItem)item)["GroupId"].ToString();
	}
}
