using System;
using System.Web;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010B0 RID: 4272
	internal sealed class SPReportSitePrefetchGenerator : SPClientSidePrefetchDataGenerator
	{
		// Token: 0x1700341A RID: 13338
		// (get) Token: 0x0600AC47 RID: 44103 RVA: 0x00454B64 File Offset: 0x00452D64
		internal static string ManifestAlias
		{
			get
			{
				return "SPReportSitePrefetchGenerator";
			}
		}

		// Token: 0x0600AC48 RID: 44104 RVA: 0x00454B6C File Offset: 0x00452D6C
		internal override Guid[] GetPreloadedComponentIds()
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexPublishingNewsCommSiteLayout))
			{
				return SPReportSitePrefetchGenerator.preloadedComponentIds;
			}
			return new Guid[]
			{
				SPReportSitePrefetchGenerator.heroWebPartId,
				SPReportSitePrefetchGenerator.oldNewsreelWebPartId
			};
		}

		// Token: 0x0600AC49 RID: 44105 RVA: 0x00454BBA File Offset: 0x00452DBA
		internal override void GetPrefetchedData(HttpResponse response)
		{
		}

		// Token: 0x040062DC RID: 25308
		private static readonly Guid heroWebPartId = new Guid("c4bd7b2f-7b6e-4599-8485-16504575f590");

		// Token: 0x040062DD RID: 25309
		private static readonly Guid newsWebPartId = new Guid("8c88f208-6c77-4bdb-86a0-0c47b4316588");

		// Token: 0x040062DE RID: 25310
		private static readonly Guid oldNewsreelWebPartId = new Guid("a5df8fdf-b508-4b66-98a6-d83bc2597f63");

		// Token: 0x040062DF RID: 25311
		private static readonly Guid[] preloadedComponentIds = new Guid[]
		{
			SPReportSitePrefetchGenerator.heroWebPartId,
			SPReportSitePrefetchGenerator.newsWebPartId
		};
	}
}
