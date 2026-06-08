using System;
using System.Web;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class SPClientSideSiteActivityPrefetchDataGenerator : SPClientSidePrefetchDataGenerator
{
	internal static readonly Guid webPartId = new Guid("eb95c819-ab8f-4689-bd03-0c2d65d47b1f");

	internal static string ManifestAlias => "SiteActivityWebPart";

	internal override Guid[] GetPreloadedComponentIds()
	{
		return new Guid[1] { webPartId };
	}

	internal override void GetPrefetchedData(HttpResponse response)
	{
	}
}
