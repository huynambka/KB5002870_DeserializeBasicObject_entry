using System;
using System.Web;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class SPClientSideQuickLinksPrefetchDataGenerator : SPClientSidePrefetchDataGenerator
{
	internal static readonly Guid webPartId = new Guid("c70391ea-0b10-4ee9-b2b4-006d3fcad0cd");

	private static readonly Guid compactCardId = new Guid("c70391ea-0b10-4ee9-b2b4-006d3fcad0cd");

	private static readonly Guid PreloadSelectedDefaultLayoutKillSwitch = new Guid("{63B4B396-3A68-48CE-AF80-121585FCFB97}");

	internal static string ManifestAlias => "QuickLinksWebPart";

	internal override Guid[] GetPreloadedComponentIds()
	{
		if (!SPKillSwitch.IsActivated(PreloadSelectedDefaultLayoutKillSwitch, "04/17/2018", "Preload CompactCard Layout for Quick links web part"))
		{
			return new Guid[2] { webPartId, compactCardId };
		}
		return new Guid[1] { webPartId };
	}

	internal override void GetPrefetchedData(HttpResponse response)
	{
	}
}
