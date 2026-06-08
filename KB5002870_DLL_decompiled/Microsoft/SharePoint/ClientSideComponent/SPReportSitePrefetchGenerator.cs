using System;
using System.Web;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.ClientSideComponent;

internal sealed class SPReportSitePrefetchGenerator : SPClientSidePrefetchDataGenerator
{
	private static readonly Guid heroWebPartId = new Guid("c4bd7b2f-7b6e-4599-8485-16504575f590");

	private static readonly Guid newsWebPartId = new Guid("8c88f208-6c77-4bdb-86a0-0c47b4316588");

	private static readonly Guid oldNewsreelWebPartId = new Guid("a5df8fdf-b508-4b66-98a6-d83bc2597f63");

	private static readonly Guid[] preloadedComponentIds = new Guid[2] { heroWebPartId, newsWebPartId };

	internal static string ManifestAlias => "SPReportSitePrefetchGenerator";

	internal override Guid[] GetPreloadedComponentIds()
	{
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexPublishingNewsCommSiteLayout))
		{
			return preloadedComponentIds;
		}
		return new Guid[2] { heroWebPartId, oldNewsreelWebPartId };
	}

	internal override void GetPrefetchedData(HttpResponse response)
	{
	}
}
