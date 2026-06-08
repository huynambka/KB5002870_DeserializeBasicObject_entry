using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class SearchTaxonomyRefinementWebPartsHtmlFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val != null)
		{
			SPSiteSubscription siteSubscription = val.SiteSubscription;
			if (siteSubscription == null)
			{
				SPSite.InvalidateCacheEntry(new Uri(val.Url), val.ID);
				SPSite val2 = new SPSite(val.Url);
				try
				{
					siteSubscription = val2.SiteSubscription;
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			if (siteSubscription == null || SPTenantAdmin.CheckTenantLicenses(siteSubscription, new string[1] { "SPO_Enterprise" }))
			{
				ULS.SendTraceTag(5854666u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Proceeding with SearchTaxonomyRefinementWebPartsHtml feature activation. subscription is null: " + (siteSubscription == null));
				((SPFeatureReceiver)this).FeatureActivated(properties);
			}
			else
			{
				ULS.SendTraceTag(5854667u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Not activating SearchTaxonomyRefinementWebPartsHtml because the site isn't licensed.");
				val.Features.Remove(properties.Definition.Id);
			}
			return;
		}
		ULS.SendTraceTag(5854668u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Not activating SearchTaxonomyRefinementWebPartsHtml because the site object is null.");
		throw new Exception("Failed to find SPSite object");
	}
}
