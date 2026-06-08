using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Publishing.Internal.Upgrade;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class CmsVersionToVersionImageLibraryUpgradeAction : BaseUpgradeAction
{
	private const int AssetLibraryThumbnailSize = 128;

	private const int AssetLibraryWebPreviewWidth = 320;

	private const int AssetLibraryWebPreviewHeight = 320;

	public CmsVersionToVersionImageLibraryUpgradeAction(SPSite site, SPLog log)
		: base(site, log)
	{
	}

	protected override void UpgradePublishingSite(SPSite site)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(site, "site");
		base.Log.InfoTag(2467349u, "Begin CmsVersionToVersionImageLibraryUpgradeAction::UpgradePublishingSite() on site {0}.", new object[1] { site.Url });
		try
		{
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(base.Site.RootWeb);
			SPDocumentLibrary val = (SPDocumentLibrary)publishingWeb.GetPublishingListWithCleanup(PublishingWeb.PublishingListType.SiteCollectionImages, throwExceptionOnInvalidWeb: false);
			if (val != null)
			{
				AssetLibrary.UpgradeDocumentLibrary(val, addViews: true, accessFileStreams: true, base.Log);
			}
			else
			{
				base.Log.WarningTag(2467350u, "The 'SiteCollectionImages' document library is missing on site {0}. Skipping...", new object[1] { site.Url });
			}
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(2467351u, "Failed to upgrade site collection images library on site {0}.", ex, new object[1] { site.Url });
			throw;
		}
		base.Log.InfoTag(2467352u, "End CmsVersionToVersionImageLibraryUpgradeAction::UpgradePublishingSite() on site {0}.", new object[1] { site.Url });
	}

	protected override void UpgradePublishingWeb(SPWeb web)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(web, "web");
		base.Log.InfoTag(2467353u, "Begin CmsVersionToVersionImageLibraryUpgradeAction::UpgradePublishingWeb() on web {0}.", new object[1] { web.Url });
		try
		{
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(web);
			SPDocumentLibrary val = (SPDocumentLibrary)publishingWeb.GetPublishingListWithCleanup(PublishingWeb.PublishingListType.Images, throwExceptionOnInvalidWeb: false);
			if (val != null)
			{
				AssetLibrary.UpgradeDocumentLibrary(val, addViews: true, accessFileStreams: true, base.Log);
			}
			else
			{
				base.Log.WarningTag(2467354u, "The 'PublishingImages' document library is missing on web {0}. Skipping...", new object[1] { web.Url });
			}
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(2467355u, "Failed to upgrade images library on web {0}.", ex, new object[1] { web.Url });
			throw;
		}
		base.Log.InfoTag(2467356u, "End CmsVersionToVersionImageLibraryUpgradeAction::UpgradePublishingWeb() on web {0}.", new object[1] { web.Url });
	}
}
