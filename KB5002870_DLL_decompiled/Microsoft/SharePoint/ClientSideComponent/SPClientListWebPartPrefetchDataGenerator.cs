using System;
using System.Web;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class SPClientListWebPartPrefetchDataGenerator : SPClientSidePrefetchDataGenerator
{
	internal static readonly Guid webPartId = new Guid("f92bf067-bc19-489e-a556-7fe95f508720");

	internal static string ManifestAlias => "ListWebPart";

	internal override Guid[] GetPreloadedComponentIds()
	{
		return new Guid[1] { webPartId };
	}

	internal override void GetPrefetchedData(HttpResponse response)
	{
	}
}
