using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class SearchEnterpriseWebPartsFeatureReceiver : SPFeatureReceiver
{
	private static readonly string[] OldWebparts = new string[1] { "cbs_catalog.webpart" };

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
			if (siteSubscription == null || SPTenantAdmin.CheckTenantLicenses(val.SiteSubscription, new string[1] { "SPO_Enterprise" }) || !SPFarm.IsSPO)
			{
				ULS.SendTraceTag(4223944u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Proceeding with SearchDrivenContent feature activation. subscription is null: " + (siteSubscription == null));
				((SPFeatureReceiver)this).FeatureActivated(properties);
			}
			else
			{
				ULS.SendTraceTag(4223945u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Not activating SearchDrivenContent because the site isn't licensed.");
				val.Features.Remove(properties.Definition.Id);
			}
			return;
		}
		ULS.SendTraceTag(4223946u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Not activating SearchDrivenContent because the site object is null.");
		throw new Exception("Failed to find SPSite object");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		if (string.Equals(upgradeActionName, "RemoveOldWebparts", StringComparison.Ordinal))
		{
			_ = properties.Feature.Parent;
			SPLog instance = SPLog.GetInstance(typeof(SearchEnterpriseWebPartsFeatureReceiver));
			instance.Info("SearchEnterpriseWebPartsFeatureReceiver removing catalog web part.");
			try
			{
				SearchWebPartsFeatureReceiver.RemoveWebparts(properties, OldWebparts);
				instance.Info("SearchEnterpriseWebPartsFeatureReceiver finished removing catalog web part.");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2471109u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Upgrade failed: {0}", ex);
				instance.Error("SearchEnterpriseWebPartsFeatureReceiver failed to remove catalog web part: {0}.", ex);
				throw;
			}
		}
	}
}
