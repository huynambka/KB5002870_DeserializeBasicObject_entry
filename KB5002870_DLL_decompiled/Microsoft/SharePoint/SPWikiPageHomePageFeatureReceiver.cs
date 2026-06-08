using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWikiPageHomePageFeatureReceiver : SPFeatureReceiver
{
	private static readonly int SITEPAGES_POWER_USER_ITEM_LIMIT = 10;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		SPWeb sPWeb = properties.Feature.Parent as SPWeb;
		string strUrl = SPUtility.EnsureWikiPageHomePage(sPWeb, SPUtility.ProvisionWikiPageHomePage);
		SPFolder rootFolder = sPWeb.RootFolder;
		string welcomePage = rootFolder.WelcomePage;
		SPFeaturePropertyCollection properties2 = properties.Feature.Properties;
		if (properties2["OldWelcomePage"] == null)
		{
			properties2.Add(new SPFeatureProperty(properties2, "OldWelcomePage", welcomePage));
			properties2.Update();
		}
		string webRelativeUrlFromUrl = sPWeb.GetWebRelativeUrlFromUrl(strUrl);
		rootFolder.WelcomePage = webRelativeUrlFromUrl;
		rootFolder.Update();
		if (IsTeamSite(sPWeb))
		{
			AddSitePagesFeatureOnActivation(sPWeb);
			AddNewsFeature(sPWeb);
		}
	}

	private static void AddNewsFeature(SPWeb web)
	{
		if (SPKillSwitch.IsActivated(new Guid("F5627BD0-8E9D-478D-B248-A1AA716AD0BB"), "11/11/2016", "Install news feature for team site"))
		{
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AddNewsFeature", TaggingUtilities.ReserveTag(20260377u), TaggingUtilities.ReserveTag(20260378u), TaggingUtilities.ReserveTag(20260379u), SPLogType.Diagnostic);
		try
		{
			ULS.SendTraceTag(20260380u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddNewsFeature: call into AddNewsFeature");
			if (web.Features[FeatureIds.NewsPage] != null)
			{
				sPReliabilityMonitor.Success();
				ULS.SendTraceTag(20260381u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddNewsFeature: News Pages feature already activated");
			}
			else if (web.Features[FeatureIds.SitePages] == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20242583u), "AddNewsFeature: skipped as SitePages feature isn't activated");
				ULS.SendTraceTag(20260382u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddNewsFeature: skipped as SitePages feature isn't activated");
			}
			else
			{
				web.Features.Add(FeatureIds.NewsPage);
				sPReliabilityMonitor.Success();
				ULS.SendTraceTag(20260383u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddNewsFeature: Add AddNewsFeature feature complete");
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20242586u), ex);
			ULS.SendExceptionTag(20260384u, ULSCat.msoulscat_WSS_General, ex, "AddNewsFeature: Unexpected failure occurred");
			throw;
		}
	}

	private static void AddSitePagesFeatureOnActivation(SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AddSitePageToNewTeam", TaggingUtilities.ReserveTag(18658711u), TaggingUtilities.ReserveTag(18658712u), TaggingUtilities.ReserveTag(18658713u), SPLogType.Diagnostic);
		if (web.Site.CompatibilityLevel < 15)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18938072u), "Site is not in 15 compatibility mode");
			return;
		}
		ULS.SendTraceTag(18938073u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: Passed compatibility level check");
		if (web.Features[FeatureIds.SitePages] != null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18658715u), "Feature already present");
			return;
		}
		ULS.SendTraceTag(18938074u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: SitePages is not yet present");
		ULS.SendTraceTag(18658714u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding the SitePages feature to the web...");
		web.Features.Add(FeatureIds.SitePages);
		sPReliabilityMonitor.Success();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		if (!(properties.Feature.Parent is SPWeb sPWeb))
		{
			throw new SPException(SPResource.GetString("NoWebException"));
		}
		SPFeaturePropertyCollection properties2 = properties.Feature.Properties;
		SPFeatureProperty sPFeatureProperty = properties2["OldWelcomePage"];
		if (sPFeatureProperty != null)
		{
			SPFolder rootFolder = sPWeb.RootFolder;
			rootFolder.WelcomePage = sPFeatureProperty.Value;
			rootFolder.Update();
		}
		else
		{
			ULS.SendTraceTag(880423794u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WikiPageHomePage] OldWelcomePage feature property not found for web at " + sPWeb.ServerRelativeUrl);
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		SPWeb sPWeb = properties.Feature.Parent as SPWeb;
		if (sPWeb == null)
		{
			throw new SPException(SPResource.GetString(sPWeb.UICulture, "NoWebException"));
		}
		if (upgradeActionName.Equals("WebPartPage"))
		{
			SPList sitePagesLibrary = sPWeb.SitePagesLibrary;
			if (sitePagesLibrary != null)
			{
				sPWeb.Lists.EnsureSitePagesWebPartContentType(sPWeb, sitePagesLibrary);
			}
		}
		else if (upgradeActionName.Equals("AddSitePage"))
		{
			AddSitePagesIfAppropriate(sPWeb);
		}
		else if (upgradeActionName.Equals("AddNewsFeature") && IsTeamSite(sPWeb))
		{
			AddNewsFeature(sPWeb);
		}
		else if (upgradeActionName.Equals("AddGroupifyMenuButton") && IsTeamSite(sPWeb))
		{
			AddGroupifyMenuButton(sPWeb);
		}
		base.FeatureUpgrading(properties, upgradeActionName, parameters);
	}

	private void AddSitePagesIfAppropriate(SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AddSitePageToTeam", TaggingUtilities.ReserveTag(18616774u), TaggingUtilities.ReserveTag(18616775u), TaggingUtilities.ReserveTag(18616776u), SPLogType.Diagnostic);
		try
		{
			ULS.SendTraceTag(18616778u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: Passed flight check");
			if (web.Features[FeatureIds.SitePages] != null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18616779u), "SitePages feature already activated");
				return;
			}
			ULS.SendTraceTag(18616780u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: Passed Site Pages Feature check");
			if (web.Features[new Guid("22A9EF51-737B-4ff2-9346-694633FE4416")] != null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18616781u), "Publishing feature already activated");
				return;
			}
			ULS.SendTraceTag(18616782u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: Passed Publishing Feature check");
			if (!IsTeamSite(web))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18658717u), "Web is not a Team Site template");
				return;
			}
			ULS.SendTraceTag(18658718u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: Passed Web Template check");
			if (!string.IsNullOrEmpty(web.GetProperty(SitePagesFeatureReceiver.SitePagesOptOutKey) as string))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19981440u), "Web has opted out");
				return;
			}
			ULS.SendTraceTag(19981441u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: Passed web opt-out check");
			SPList sitePagesLibrary = web.SitePagesLibrary;
			int num = 0;
			if (sitePagesLibrary != null)
			{
				num = sitePagesLibrary.ItemCount;
				if (sitePagesLibrary.ItemCount > SITEPAGES_POWER_USER_ITEM_LIMIT)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18616783u), "Site Pages library has too many items", new Dictionary<string, object> { { "sitePagesLibraryCount", num } });
					return;
				}
			}
			ULS.SendTraceTag(18616784u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: Passed SitePagesLibraryCount check");
			SPList siteAssetsLibrary = web.SiteAssetsLibrary;
			int num2 = 0;
			if (siteAssetsLibrary != null)
			{
				SPQuery sPQuery = new SPQuery();
				sPQuery.RowLimit = (uint)(SITEPAGES_POWER_USER_ITEM_LIMIT + 1);
				StringBuilder stringBuilder = new StringBuilder("<Where>");
				stringBuilder.Append("<Eq><FieldRef Name=\"File_x0020_Type\" /><Value Type='Text'>aspx</Value></Eq>");
				stringBuilder.Append("</Where>");
				sPQuery.Query = stringBuilder.ToString();
				sPQuery.ViewFields = "<FieldRef Name=\"ID\" />" + "<FieldRef Name=\"File_x0020_Type\" />";
				sPQuery.ViewFieldsOnly = true;
				SPListItemCollection items = siteAssetsLibrary.GetItems(sPQuery);
				num2 = items.Count;
				if (num2 > SITEPAGES_POWER_USER_ITEM_LIMIT)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18616785u), "Site Assets library has too many aspx files", new Dictionary<string, object> { { "siteAssetsLibraryCount", num2 } });
					return;
				}
			}
			ULS.SendTraceTag(18616786u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: Passed SiteAssetsLibraryCount check");
			if (num + num2 > SITEPAGES_POWER_USER_ITEM_LIMIT)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18616787u), "The Site Pages and Site Assets libraries comblined have too many pages", new Dictionary<string, object>
				{
					{ "sitePagesLibraryCount", num },
					{ "siteAssetsLibraryCount", num2 }
				});
				return;
			}
			ULS.SendTraceTag(18616788u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: Passed combined count check. Now activating feature...");
			web.Features.Add(FeatureIds.SitePages);
			sPReliabilityMonitor.Success(new Dictionary<string, object>
			{
				{ "sitePagesLibraryCount", num },
				{ "siteAssetsLibraryCount", num2 }
			});
			ULS.SendTraceTag(18616789u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: SitePages feature activation complete");
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18616790u), ex);
			ULS.SendExceptionTag(18616791u, ULSCat.msoulscat_WSS_General, ex, "AddSitePagesIfAppropriate: Unexpected failure occurred");
			throw;
		}
	}

	private void AddGroupifyMenuButton(SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AddGroupifyMenuButtonToTeamSite", TaggingUtilities.ReserveTag(24421080u), TaggingUtilities.ReserveTag(24421081u), TaggingUtilities.ReserveTag(24421082u), SPComponentId.Groups, SPFeatureId.Groups_Groupify, SPOperationId.Groups_Groupify_AddGroupifyMenuButton);
		if (web.IsRootWeb)
		{
			try
			{
				web.Features.Add(new Guid("5007DF5B-1EEA-49F8-9C02-5DEBC81CE3F2"));
				sPReliabilityMonitor.Success();
				return;
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24421083u), ex);
				ULS.SendExceptionTag(24421084u, ULSCat.msoulscat_WSS_General, ex, "AddGroupifyMenuButtonToTeamSite: Unexpected failure occurred");
				return;
			}
		}
		sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24421085u), "Web is not a rootweb");
	}

	private static bool IsTeamSite(SPWeb web)
	{
		if (web.WebTemplateId == 1)
		{
			return web.Configuration == 0;
		}
		return false;
	}
}
