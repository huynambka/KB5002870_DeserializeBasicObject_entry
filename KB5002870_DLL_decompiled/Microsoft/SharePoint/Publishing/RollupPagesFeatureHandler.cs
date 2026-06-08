using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class RollupPagesFeatureHandler : SPFeatureReceiver
{
	private const string UpgradeActionRemoveObsoleteRollupPagesFeatures = "RemoveObsoleteRollupPagesFeatures";

	private const string RollupPageLayoutsFeatureId = "588B23D5-8E23-4B1B-9FE3-2F2F62965F2D";

	private const string TopicPagesFeatureId = "5EBE1445-5910-4C6E-AC27-DA2E93B60F48";

	private const string TopicPageLayoutsFeatureId = "742D4C0E-303B-41D7-8015-AAD1DFD54CBD";

	private const string TopicPageContentTypeId = "0x010100C568DB52D9D0A14D9B2FDCC96666E9F2007948130EC3DB064584E219954237AF3900D9B73C8817994A6f9AB6CC68958C5AAE";

	private const string RollupPageContentTypeId = "0x010100C568DB52D9D0A14D9B2FDCC96666E9F2007948130EC3DB064584E219954237AF3900F90C0E4ADA724E15A72BF399783D53CB";

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1435093u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "RollupPages feature activation triggered");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1435094u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "RollupPages feature deactivation triggered");
	}

	internal static void RemoveObsoleteRollupPageContent(SPSite site, SPLog upgradeLog)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		if (PublishingSite.IsPublishingSite(site))
		{
			upgradeLog.Info("Removing obsolete RollupPage content on site collection {0}", new object[1] { site.Url });
			ULS.SendTraceTag(2373390u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Removing obsolete RollupPage content on site collection {0}", site.Url);
			bool flag = true;
			PublishingSite publishingSite = new PublishingSite(site);
			SPContentTypeId obsoleteContentTypeId = default(SPContentTypeId);
			((SPContentTypeId)(ref obsoleteContentTypeId))._002Ector("0x010100C568DB52D9D0A14D9B2FDCC96666E9F2007948130EC3DB064584E219954237AF3900D9B73C8817994A6f9AB6CC68958C5AAE");
			SPContentTypeId obsoleteContentTypeId2 = default(SPContentTypeId);
			((SPContentTypeId)(ref obsoleteContentTypeId2))._002Ector("0x010100C568DB52D9D0A14D9B2FDCC96666E9F2007948130EC3DB064584E219954237AF3900F90C0E4ADA724E15A72BF399783D53CB");
			flag &= RemoveObsoleteContentTypeUsage(publishingSite, obsoleteContentTypeId, upgradeLog);
			flag &= RemoveObsoleteContentTypeUsage(publishingSite, obsoleteContentTypeId2, upgradeLog);
			flag &= RemoveObsoletePageLayouts(publishingSite, obsoleteContentTypeId, upgradeLog);
			flag &= RemoveObsoletePageLayouts(publishingSite, obsoleteContentTypeId2, upgradeLog);
			flag &= SafeRemoveSiteFeature(site, Guid.Parse("742D4C0E-303B-41D7-8015-AAD1DFD54CBD"), upgradeLog);
			if (flag & SafeRemoveSiteFeature(site, Guid.Parse("588B23D5-8E23-4B1B-9FE3-2F2F62965F2D"), upgradeLog))
			{
				upgradeLog.Info("Successfully removed obsolete RollupPage content on site collection {0}", new object[1] { site.Url });
				ULS.SendTraceTag(2373391u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully removed obsolete RollupPage content on site collection {0}", site.Url);
			}
			else
			{
				upgradeLog.Info("Obsolete RollupPage content on site collection {0} is not completely removed.", new object[1] { site.Url });
				ULS.SendTraceTag(2373392u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Obsolete RollupPage content on site collection {0} is not completely removed.", site.Url);
			}
		}
	}

	private unsafe static bool RemoveObsoleteContentTypeUsage(PublishingSite publishingSite, SPContentTypeId obsoleteContentTypeId, SPLog upgradeLog)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		SPContentType val = publishingSite.ContentTypes[obsoleteContentTypeId];
		if (val != null)
		{
			PageLayout replacementPageLayout = GetReplacementPageLayout(publishingSite, val, upgradeLog);
			if (replacementPageLayout == null)
			{
				upgradeLog.Info("Could not get replacement page layout for obsolete content type {0} in site-collection {1}", new object[2]
				{
					((object)(*(SPContentTypeId*)(&obsoleteContentTypeId))/*cast due to .constrained prefix*/).ToString(),
					publishingSite.Site.Url
				});
				ULS.SendTraceTag(2373393u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Could not get replacement page layout for obsolete content type {0} in site-collection {1}", ((object)(*(SPContentTypeId*)(&obsoleteContentTypeId))/*cast due to .constrained prefix*/).ToString(), publishingSite.Site.Url);
				return false;
			}
			IList<SPContentTypeUsage> usages = SPContentTypeUsage.GetUsages(val);
			foreach (SPContentTypeUsage item in usages)
			{
				if (item.IsUrlToList)
				{
					SPWeb val2 = publishingSite.Site.OpenWeb(item.Url, false);
					try
					{
						if (PublishingWeb.IsPublishingWeb(val2))
						{
							upgradeLog.Info("Removing obsolete SPWeb Features on web {0}", new object[1] { val2.Url });
							ULS.SendTraceTag(2373394u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Removing obsolete SPWeb Features on web {0}", val2.Url);
							if (replacementPageLayout != null)
							{
								PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(val2);
								flag &= ReplaceObsoleteContentType(publishingWeb, val.Id, replacementPageLayout, upgradeLog);
							}
							flag &= SafeRemoveWebFeature(val2, Guid.Parse("5EBE1445-5910-4C6E-AC27-DA2E93B60F48"), upgradeLog);
							val2.Update();
							ULS.SendTraceTag(2373395u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully removed obsolete SPWeb Features on web {0}", val2.Url);
						}
						else
						{
							upgradeLog.Info("Cannot remove content type {0} from non-publishing web {0}", new object[2] { item.Id, val2.Url });
							ULS.SendTraceTag(2373396u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Cannot remove content type {0} from non-publishing web {0}", item.Id, val2.Url);
							flag = false;
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				else
				{
					upgradeLog.Info("Usage of content type {0} is {1} which is not a list; don't know how to remove", new object[2] { item.Id, item.Url });
					ULS.SendTraceTag(2373397u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Usage of content type {0} is {1} which is not a list; don't know how to remove", item.Id, item.Url);
					flag = false;
				}
			}
		}
		return flag;
	}

	private static PageLayout GetReplacementPageLayout(PublishingSite publishingSite, SPContentType obsoleteContentType, SPLog upgradeLog)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		PageLayoutCollection pageLayouts = publishingSite.GetPageLayouts(obsoleteContentType.Parent, excludeObsolete: true);
		if (pageLayouts.Count == 0)
		{
			pageLayouts = publishingSite.GetPageLayouts(publishingSite.ContentTypes[ContentTypeId.SearchBoundPage], excludeObsolete: true);
			if (pageLayouts.Count == 0)
			{
				pageLayouts = publishingSite.GetPageLayouts(publishingSite.ContentTypes[ContentTypeId.ArticlePage], excludeObsolete: true);
			}
		}
		if (pageLayouts.Count > 0)
		{
			return pageLayouts[0];
		}
		upgradeLog.Info("Unable to find a replacement page layout in site collection '{1}'", new object[1] { publishingSite.Site.Url });
		ULS.SendTraceTag(2373398u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Unable to find a replacement page layout in site collection '{1}'", publishingSite.Site.Url);
		return null;
	}

	private static bool SafeRemoveWebFeature(SPWeb web, Guid featureId, SPLog upgradeLog)
	{
		bool result = true;
		try
		{
			if (web.Features[featureId] != null)
			{
				web.Features.Remove(featureId);
			}
		}
		catch (Exception ex)
		{
			result = false;
			upgradeLog.Info("Exception while removing obsolete SPWeb feature {0} from web {1}: {2}", new object[3]
			{
				featureId.ToString(),
				web.Url,
				ex.ToString()
			});
			ULS.SendTraceTag(2373399u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Exception while removing obsolete SPWeb feature {0} from web {1}: {2}", featureId.ToString(), web.Url, ex.ToString());
		}
		return result;
	}

	private static bool SafeRemoveSiteFeature(SPSite site, Guid featureId, SPLog upgradeLog)
	{
		bool result = true;
		try
		{
			if (site.Features[featureId] != null)
			{
				site.Features.Remove(featureId);
			}
		}
		catch (Exception ex)
		{
			result = false;
			upgradeLog.Info("Exception while removing obsolete SPSite feature {0} from site-collection {1}: {2}", new object[3]
			{
				featureId.ToString(),
				site.Url,
				ex.ToString()
			});
			ULS.SendTraceTag(2373400u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Exception while removing obsolete SPSite feature {0} from site-collection {1}: {2}", featureId.ToString(), site.Url, ex.ToString());
		}
		return result;
	}

	private unsafe static bool ReplaceObsoleteContentType(PublishingWeb publishingWeb, SPContentTypeId obsoleteContentTypeId, PageLayout replacementPageLayout, SPLog upgradeLog)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		bool succeeded = true;
		SPList pagesList = publishingWeb.PagesList;
		if (pagesList.ContentTypes[obsoleteContentTypeId] != null)
		{
			try
			{
				ContentIterator contentIterator = new ContentIterator("RollupPagesCleanupIterator");
				contentIterator.ProcessListItems(publishingWeb.PagesList, ContentIterator.ItemsOfContentTypeOrChildQuery(((object)(*(SPContentTypeId*)(&obsoleteContentTypeId))/*cast due to .constrained prefix*/).ToString()), fRecursive: true, delegate(SPListItemCollection items)
				{
					ContentIterator contentIterator2 = new ContentIterator("RollupPageCleanupIterator");
					contentIterator2.ProcessItems(items, fIncludeFolderItems: true, delegate(SPListItem item)
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Invalid comparison between Unknown and I4
						//IL_0027: Unknown result type (might be due to invalid IL or missing references)
						//IL_002c: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						//IL_005d: Unknown result type (might be due to invalid IL or missing references)
						if ((int)item.FileSystemObjectType == 1)
						{
							IList<SPContentType> contentTypeOrder = item.Folder.ContentTypeOrder;
							SPContentType val = null;
							for (int i = 0; i < contentTypeOrder.Count; i = checked(i + 1))
							{
								val = contentTypeOrder[i];
								SPContentTypeId id = val.Id;
								if (((SPContentTypeId)(ref id)).IsChildOf(obsoleteContentTypeId))
								{
									contentTypeOrder.RemoveAt(i);
								}
							}
							CommonUtilities.SetDefaultContentType(item.Folder, replacementPageLayout.AssociatedContentTypeId);
							ULS.SendTraceTag(2373401u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Removed obsolete content type {0} from folder {1}", ((object)(*(SPContentTypeId*)(&obsoleteContentTypeId))/*cast due to .constrained prefix*/).ToString(), item.Folder.ServerRelativeUrl);
						}
						else
						{
							PublishingPage publishingPage = PublishingPage.GetPublishingPage(item);
							succeeded &= ReplaceObsoleteContentTypeFromPublishingPage(publishingPage, replacementPageLayout, upgradeLog);
						}
					}, delegate(SPListItem item, Exception e)
					{
						//IL_001c: Unknown result type (might be due to invalid IL or missing references)
						//IL_006d: Unknown result type (might be due to invalid IL or missing references)
						succeeded = false;
						upgradeLog.Info("Exception while replacing obsolete content type {0} on list item {1} in web {2}: {3}", new object[4]
						{
							obsoleteContentTypeId,
							item.Url,
							publishingWeb.Web.Url,
							e.ToString()
						});
						ULS.SendTraceTag(2373402u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Exception while replacing obsolete content type {0} on list item {1} in web {2}: {3}", obsoleteContentTypeId, item.Url, publishingWeb.Web.Url, e.ToString());
						return false;
					});
				}, null);
				pagesList.ContentTypes.Delete(obsoleteContentTypeId);
				ULS.SendTraceTag(2373403u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Removed obsolete content type binding '{0}' from list '{1}'", ((object)(*(SPContentTypeId*)(&obsoleteContentTypeId))/*cast due to .constrained prefix*/).ToString(), pagesList.RootFolder.ServerRelativeUrl);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				succeeded = false;
				upgradeLog.Info("Exception while removing obsolete content type binding '{0}' from list '{1}': {2}", new object[3]
				{
					obsoleteContentTypeId,
					pagesList.RootFolder.ServerRelativeUrl,
					((object)ex2).ToString()
				});
				ULS.SendTraceTag(2373404u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Exception while removing obsolete content type binding '{0}' from list '{1}': {2}", obsoleteContentTypeId, pagesList.RootFolder.ServerRelativeUrl, ((object)ex2).ToString());
			}
		}
		return succeeded;
	}

	private static bool ReplaceObsoleteContentTypeFromPublishingPage(PublishingPage page, PageLayout replacementPageLayout, SPLog upgradeLog)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if ((int)page.ListItem.File.CheckOutType != 2)
		{
			upgradeLog.Info("PublishingPage {0} is checked out and cannot be modified.", new object[1] { page.ListItem.File.ServerRelativeUrl });
			ULS.SendTraceTag(2373405u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "PublishingPage {0} is checked out and cannot be modified.", page.ListItem.File.ServerRelativeUrl);
			return false;
		}
		page.Layout = replacementPageLayout;
		page.SetContentType(replacementPageLayout.AssociatedContentTypeId);
		page.ListItem.SystemUpdate();
		ULS.SendTraceTag(2373406u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Changed content type and page layout on PublishingPage {0}", page.ListItem.File.ServerRelativeUrl);
		return true;
	}

	private static bool RemoveObsoletePageLayouts(PublishingSite publishingSite, SPContentTypeId obsoleteContentTypeId, SPLog upgradeLog)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		SPList catalog = publishingSite.Site.GetCatalog((SPListTemplateType)116);
		if (catalog == null)
		{
			return true;
		}
		List<string> list = new List<string>();
		PageLayoutCollection pageLayouts = publishingSite.PageLayouts;
		foreach (PageLayout item in pageLayouts)
		{
			if (item.AssociatedContentType == null)
			{
				continue;
			}
			SPContentTypeId id = item.AssociatedContentType.Id;
			if (((SPContentTypeId)(ref id)).IsChildOf(obsoleteContentTypeId))
			{
				SPFile file = item.File;
				if ((int)file.CheckOutType == 2 && !file.UIVersionLabel.Equals("1.0", StringComparison.Ordinal))
				{
					list.Add(item.Name.Substring(0, checked(item.Name.Length - 5)));
					continue;
				}
				upgradeLog.Info("Obsolete page layout '{0}' in site collection '{1}' is checked out or modified; it has not been removed", new object[2]
				{
					item.Name,
					publishingSite.Site.Url
				});
				ULS.SendTraceTag(2373407u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Obsolete page layout '{0}' in site collection '{1}' is checked out or modified; it has not been removed", item.Name, publishingSite.Site.Url);
			}
		}
		foreach (string item2 in list)
		{
			if (pageLayouts.Contains(item2, catalog.RootFolder))
			{
				try
				{
					pageLayouts.Delete(item2, catalog.RootFolder);
					ULS.SendTraceTag(2373408u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Removed obsolete page layout '{0}' from site collection '{1}'", item2, publishingSite.Site.Url);
				}
				catch (Exception ex)
				{
					upgradeLog.Info("Exception while deleting obsolete page layout '{0}' from site collection '{1}': {2}", new object[3]
					{
						item2,
						publishingSite.Site.Url,
						ex.ToString()
					});
					ULS.SendTraceTag(2373409u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Exception while deleting obsolete page layout '{0}' from site collection '{1}': {2}", item2, publishingSite.Site.Url, ex.ToString());
				}
			}
		}
		return true;
	}
}
