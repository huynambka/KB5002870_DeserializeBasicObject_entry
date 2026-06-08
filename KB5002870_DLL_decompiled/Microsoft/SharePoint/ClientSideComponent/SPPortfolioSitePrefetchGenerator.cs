using System;
using System.Web;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.ClientSideComponent;

internal sealed class SPPortfolioSitePrefetchGenerator : SPClientSidePrefetchDataGenerator
{
	private static readonly Guid PreloadSelectedDefaultLayoutKillSwitch = new Guid("{A5FF44F2-854F-41B0-BC8D-062E84E6B6EB}");

	private static readonly Guid HeroComponentId = new Guid("c4bd7b2f-7b6e-4599-8485-16504575f590");

	private static readonly Guid ImageGalleryComponentId = new Guid("af8be689-990e-492a-81f7-ba3e4cd3ed9c");

	private static readonly Guid CarouselLayoutComponentId = new Guid("8ac0c53c-e8d0-4e3e-87d0-7449eb0d4027");

	private static readonly Guid[] preloadedComponentIds = new Guid[2] { HeroComponentId, ImageGalleryComponentId };

	private static readonly Guid[] preloadedComponentIdsWithLayout = new Guid[3] { HeroComponentId, ImageGalleryComponentId, CarouselLayoutComponentId };

	internal static string ManifestAlias => "SPPortfolioSitePrefetchGenerator";

	internal override Guid[] GetPreloadedComponentIds()
	{
		if (!SPKillSwitch.IsActivated(PreloadSelectedDefaultLayoutKillSwitch, "04/17/2018", "Preload Carousel Layout for Image Gallery web part"))
		{
			return preloadedComponentIdsWithLayout;
		}
		return preloadedComponentIds;
	}

	internal override void GetPrefetchedData(HttpResponse response)
	{
	}
}
