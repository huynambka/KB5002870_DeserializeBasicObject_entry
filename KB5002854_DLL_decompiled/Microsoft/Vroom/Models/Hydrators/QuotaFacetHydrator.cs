using System;
using System.Web.OData.Query;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Models.Edm;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Models.Hydrators;

[ServiceImplementation(typeof(IModelHydrator<ISPList, QuotaFacet>))]
[SingletonLifetime]
internal class QuotaFacetHydrator : ModelHydratorBase<QuotaFacet>, IModelHydrator<ISPList, QuotaFacet>
{
	private static readonly Guid ExposeFileCountKillSwitch = Guid.Parse("9f58751b-1abb-4ff8-becc-c5d88206b107");

	public QuotaFacetHydrator(ISelma selma, IEdmModelFactory edmModelFactory)
		: base(selma, edmModelFactory)
	{
	}

	public bool CanHydrateFrom(ISPList data)
	{
		return data != null;
	}

	public void Hydrate(QuotaFacet quotaFacet, ISPList list, ODataQueryOptions queryOptions)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		ObjectExtensions.ThrowIfArgumentNull((object)quotaFacet, "quotaFacet");
		ObjectExtensions.ThrowIfArgumentNull((object)list, "list");
		SPStorageMetrics storageMetrics = list.RootFolder.StorageMetrics;
		ISPSite site = list.Web.Site;
		SPQuota quota = site.Quota;
		long storageMaximumLevel = quota.StorageMaximumLevel;
		long storage = site.Usage.Storage;
		long storageWarningLevel = quota.StorageWarningLevel;
		site.GetRecycleBinStatistics(out var _, out var size);
		quotaFacet.Deleted = size;
		quotaFacet.Total = storageMaximumLevel;
		quotaFacet.Remaining = ((storageMaximumLevel > 0) ? (storageMaximumLevel - storage) : long.MaxValue);
		quotaFacet.State = "normal";
		quotaFacet.Used = storageMetrics.TotalFileStreamSize;
		if (storageMaximumLevel > 0 && storage > storageMaximumLevel)
		{
			quotaFacet.State = "exceeded";
		}
		else if (storageWarningLevel > 0 && storage > storageWarningLevel)
		{
			quotaFacet.State = "nearing";
		}
		if (!Selma.Get<IFeatureHelper>().IsKilled(ExposeFileCountKillSwitch, "20180205", "ExposeFileCountKillSwitch"))
		{
			quotaFacet.FileCount = storageMetrics.TotalFileCount;
		}
	}
}
