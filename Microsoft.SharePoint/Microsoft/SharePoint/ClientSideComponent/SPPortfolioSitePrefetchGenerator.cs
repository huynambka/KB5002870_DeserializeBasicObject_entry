using System;
using System.Web;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010B1 RID: 4273
	internal sealed class SPPortfolioSitePrefetchGenerator : SPClientSidePrefetchDataGenerator
	{
		// Token: 0x1700341B RID: 13339
		// (get) Token: 0x0600AC4C RID: 44108 RVA: 0x00454C2D File Offset: 0x00452E2D
		internal static string ManifestAlias
		{
			get
			{
				return "SPPortfolioSitePrefetchGenerator";
			}
		}

		// Token: 0x0600AC4D RID: 44109 RVA: 0x00454C34 File Offset: 0x00452E34
		internal override Guid[] GetPreloadedComponentIds()
		{
			if (!SPKillSwitch.IsActivated(SPPortfolioSitePrefetchGenerator.PreloadSelectedDefaultLayoutKillSwitch, "04/17/2018", "Preload Carousel Layout for Image Gallery web part"))
			{
				return SPPortfolioSitePrefetchGenerator.preloadedComponentIdsWithLayout;
			}
			return SPPortfolioSitePrefetchGenerator.preloadedComponentIds;
		}

		// Token: 0x0600AC4E RID: 44110 RVA: 0x00454C57 File Offset: 0x00452E57
		internal override void GetPrefetchedData(HttpResponse response)
		{
		}

		// Token: 0x040062E0 RID: 25312
		private static readonly Guid PreloadSelectedDefaultLayoutKillSwitch = new Guid("{A5FF44F2-854F-41B0-BC8D-062E84E6B6EB}");

		// Token: 0x040062E1 RID: 25313
		private static readonly Guid HeroComponentId = new Guid("c4bd7b2f-7b6e-4599-8485-16504575f590");

		// Token: 0x040062E2 RID: 25314
		private static readonly Guid ImageGalleryComponentId = new Guid("af8be689-990e-492a-81f7-ba3e4cd3ed9c");

		// Token: 0x040062E3 RID: 25315
		private static readonly Guid CarouselLayoutComponentId = new Guid("8ac0c53c-e8d0-4e3e-87d0-7449eb0d4027");

		// Token: 0x040062E4 RID: 25316
		private static readonly Guid[] preloadedComponentIds = new Guid[]
		{
			SPPortfolioSitePrefetchGenerator.HeroComponentId,
			SPPortfolioSitePrefetchGenerator.ImageGalleryComponentId
		};

		// Token: 0x040062E5 RID: 25317
		private static readonly Guid[] preloadedComponentIdsWithLayout = new Guid[]
		{
			SPPortfolioSitePrefetchGenerator.HeroComponentId,
			SPPortfolioSitePrefetchGenerator.ImageGalleryComponentId,
			SPPortfolioSitePrefetchGenerator.CarouselLayoutComponentId
		};
	}
}
