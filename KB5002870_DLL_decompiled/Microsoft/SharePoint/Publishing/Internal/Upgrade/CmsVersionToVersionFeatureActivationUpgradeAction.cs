using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Publishing.Internal.Upgrade;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class CmsVersionToVersionFeatureActivationUpgradeAction : BaseUpgradeAction
{
	private static Guid[] siteCollectionFeaturesToActivateOnOfficeServerBaseSite = new Guid[1] { FeatureIds.AssetLibrary };

	private static Guid[] siteCollectionFeaturesToActivateOnPublishingSite = new Guid[2]
	{
		FeatureIds.AssetLibrary,
		FeatureIds.V2VPublishedLinks
	};

	private static Guid[] webFeaturesToActivateOnOfficeServerBaseWeb = new Guid[0];

	private static Guid[] webFeaturesToActivateOnPublishingWeb = new Guid[0];

	public CmsVersionToVersionFeatureActivationUpgradeAction(SPSite site, SPLog log)
		: base(site, log)
	{
	}

	protected override bool ShouldUpgrade()
	{
		bool result = false;
		if (base.Site.Features[FeatureIds.OfficeServerBaseSite] == null && base.Site.Features[FeatureIds.PublishingResources] == null)
		{
			base.Log.InfoTag(2467336u, "OfficeServerBaseSite and PublishingResources features are not active, skipping {0}.", new object[1] { base.Site.Url });
		}
		else
		{
			base.Log.InfoTag(2467337u, "OfficeServerBaseSite or PublishingResources feature is active, upgrading site collection {0}.", new object[1] { base.Site.Url });
			result = true;
		}
		return result;
	}

	protected override void UpgradePublishingSite(SPSite site)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		base.Log.InfoTag(2467338u, "Begin CmsVersionToVersionFeatureActivationUpgradeAction::UpgradePublishingSite() on site {0}.", new object[1] { base.Site.Url });
		try
		{
			if (base.Site.Features[FeatureIds.OfficeServerBaseSite] != null)
			{
				base.Log.InfoTag(2467339u, "OfficeServerBaseSite feature is active, upgrading site {0}.", new object[1] { base.Site.Url });
				ActivateFeatures(base.Site.Features, siteCollectionFeaturesToActivateOnOfficeServerBaseSite);
			}
			if (base.Site.Features[FeatureIds.PublishingResources] != null)
			{
				base.Log.InfoTag(2467340u, "PublishingResources feature is active, upgrading site {0}.", new object[1] { base.Site.Url });
				ActivateFeatures(base.Site.Features, siteCollectionFeaturesToActivateOnPublishingSite);
			}
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(2467341u, "Failed to activate site collection features on site {0}.", ex, new object[1] { base.Site.Url });
			throw;
		}
		base.Log.InfoTag(2467342u, "End CmsVersionToVersionFeatureActivationUpgradeAction::UpgradePublishingSite() on site {0}.", new object[1] { site.Url });
	}

	protected override void UpgradePublishingWeb(SPWeb web)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		base.Log.InfoTag(2467343u, "Begin CmsVersionToVersionFeatureActivationUpgradeAction::UpgradePublishingWeb() on web {0}.", new object[1] { web.Url });
		try
		{
			if (web.Features[FeatureIds.OfficeServerBaseWeb] != null || web.Features[FeatureIds.Publishing] != null)
			{
				if (web.Features[FeatureIds.OfficeServerBaseWeb] != null)
				{
					base.Log.InfoTag(2467344u, "OfficeServerBaseWeb feature is active, upgrading web {0}.", new object[1] { web.Url });
					ActivateFeatures(web.Features, webFeaturesToActivateOnOfficeServerBaseWeb);
				}
				if (web.Features[FeatureIds.Publishing] != null)
				{
					base.Log.InfoTag(2467345u, "Publishing feature is active, upgrading web {0}.", new object[1] { web.Url });
					ActivateFeatures(web.Features, webFeaturesToActivateOnPublishingWeb);
				}
			}
			else
			{
				base.Log.InfoTag(2467346u, "OfficeServerBaseWeb feature and Publishing feature are not active, skipping web {0}.", new object[1] { web.Url });
			}
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(2467347u, "Failed to activate web features on web {0}.", ex, new object[1] { web.Url });
			throw;
		}
		base.Log.InfoTag(2467348u, "End CmsVersionToVersionFeatureActivationUpgradeAction::UpgradePublishingWeb() on web {0}.", new object[1] { web.Url });
	}
}
