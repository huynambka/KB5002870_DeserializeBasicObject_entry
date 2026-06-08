using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Publishing;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class CrossSiteCollectionPublishingFeatureHandler : SPFeatureReceiver
{
	private const string AddReportingFeatureUpgradeAction = "AddReportingFeature";

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("XSPFeatureActivate", TaggingUtilities.ReserveTag(6162459u), TaggingUtilities.ReserveTag(6162460u), TaggingUtilities.ReserveTag(6162461u), (SPLogType)0);
		try
		{
			SPLog.GetInstance(typeof(CrossSiteCollectionPublishingFeatureHandler));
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
				if (siteSubscription == null || SPTenantAdmin.CheckTenantLicenses(siteSubscription, new string[1] { "SPO_Enterprise" }) || !SPFarm.IsSPO)
				{
					ULS.SendTraceTag(4223941u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Proceeding with CrossSiteCollectionPublishing feature activation. subscription is null: " + (siteSubscription == null));
					try
					{
						((SPFeatureReceiver)this).FeatureActivated(properties);
					}
					catch (Exception ex)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6162462u), ex);
						throw;
					}
					sPReliabilityMonitor.Success();
				}
				else
				{
					sPReliabilityMonitor.ExpectedFailure(4223942u, "Not activating XSP because the site isn't licensed.");
					val.Features.Remove(properties.Definition.Id);
				}
				return;
			}
			sPReliabilityMonitor.ExpectedFailure(4223943u, "Not activating XSP because the site object is null.");
			throw new Exception("Failed to find SPSite object");
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex2);
			throw;
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		CommonUtilities.ConfirmNotNull(upgradeActionName, "upgradeActionName");
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		SPLog instance = SPLog.GetInstance(typeof(CrossSiteCollectionPublishingFeatureHandler));
		string text;
		if (val == null)
		{
			instance.Error("Reporting feature could not be activated because no site was provided");
		}
		else if ((text = upgradeActionName) != null && text == "AddReportingFeature")
		{
			AddReportingFeature(instance, val);
		}
	}

	private static void AddReportingFeature(SPLog log, SPSite site)
	{
		log.Info("Begin: Add Reporting Feature on Site at '{0}'.", new object[1] { site.Url });
		if (site != null && (SPPersistedObject)(object)site.WebApplication != (SPPersistedObject)null && (SPPersistedObject)(object)((SPPersistedObject)site.WebApplication).Farm != (SPPersistedObject)null && (SPPersistedObject)(object)((SPPersistedObject)site.WebApplication).Farm.FeatureDefinitions[DlcFeatureIds.Reporting] != (SPPersistedObject)null)
		{
			try
			{
				CommonUtilities.ActivateFeature(site.Features, DlcFeatureIds.Reporting, "dlc");
				log.Info("Reporting Feature activated on Site at '{0}'.", new object[1] { site.Url });
			}
			catch (Exception ex)
			{
				log.Error("Reporting feature could not be activated on Site at '{0}' because '{1}'.", new object[2] { site.Url, ex.Message });
			}
		}
		else
		{
			log.Error("CrossSiteCollectionPublishing could not activate Reporting on Site at '{0}'. FeatureDefinition not on the farm.", new object[1] { site.Url });
		}
		log.Info("End: Add Reporting Feature on Site at '{0}'.", new object[1] { site.Url });
	}
}
