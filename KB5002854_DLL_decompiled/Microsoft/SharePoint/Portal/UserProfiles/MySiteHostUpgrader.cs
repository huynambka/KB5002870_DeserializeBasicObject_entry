using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Portal.Project;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class MySiteHostUpgrader : MySiteUpgraderBase
{
	private static List<Type> oobWebPartsInPersonPage = new List<Type>
	{
		typeof(MySitePersonalSiteUpgradeOnNavigationWebPart),
		typeof(AskMeAboutWebPart),
		typeof(PublishedFeedWebPart),
		typeof(ProfileInfoWebPart),
		typeof(MySharedContext),
		typeof(ProfileManages),
		typeof(TagCloudWebPart)
	};

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "FeatureIsNotSiteScope", new object[0]));
		}
		switch (upgradeActionName)
		{
		case "MySite_MyMicrofeedUpgrade":
			base.Log.InfoTag(2454793u, "Begin MySite_MyMicrofeedUpgrade() [SPWeb Url=" + val.RootWeb.Url + "]");
			MySite_MyMicrofeedUpgrade(val);
			base.Log.InfoTag(2454794u, "End MySite_MyMicrofeedUpgrade() [SPWeb Url=" + val.RootWeb.Url + "]");
			break;
		case "MySiteHost_MicroBlogCtrlUpgrade":
			base.Log.InfoTag(2454795u, "Begin MySiteHost_MicroBlogCtrlUpgrade [SPWeb Url=" + val.RootWeb.Url + "]");
			DoMySiteHost_MicrBlogCtrlUpgrade(val);
			base.Log.InfoTag(2454796u, "End   MySiteHost_MicroBlogCtrlUpgrade [SPWeb Url=" + val.RootWeb.Url + "]");
			break;
		case "MySiteHost_ProfileUpgrade":
			base.Log.InfoTag(2454797u, "Begin MySiteHost_ProfileUpgrade [SPSite Url=" + val.RootWeb.Url + "]");
			DoMySiteHost_ProfileUpgrade(val);
			base.Log.InfoTag(2454798u, "End   MySiteHost_ProfileUpgrade [SPSite Url=" + val.RootWeb.Url + "]");
			break;
		case "MySiteHost_ProfileTagsWebPartUpgrade":
			base.Log.InfoTag(2454799u, "Begin MySiteHost_ProfileTagsWebPartUpgrade [SPSite Url=" + val.RootWeb.Url + "]");
			DoMySiteHost_ProfileTagsWebPartUpgrade(val);
			base.Log.InfoTag(2454800u, "End   MySiteHost_ProfileTagsWebPartUpgrade [SPSite Url=" + val.RootWeb.Url + "]");
			break;
		case "MySite_QuickLaunchUpgrade":
			base.Log.InfoTag(2454801u, "Begin DoMySiteHost_QuickLaunchUpgrade() [SPWeb Url=" + val.RootWeb.Url + "]");
			DoMySiteHost_QuickLaunchUpgrade(val);
			base.Log.InfoTag(2454802u, "End DoMySiteHost_QuickLaunchUpgrade() [SPWeb Url=" + val.RootWeb.Url + "]");
			break;
		case "MySite_TopNavigationUpgrade":
			base.Log.InfoTag(2454803u, "Begin DoMySiteHost_TopNavigationUpgrade() [SPWeb Url=" + val.RootWeb.Url + "]");
			DoMySiteHost_TopNavigationUpgrade(val);
			base.Log.InfoTag(2454804u, "End DoMySiteHost_TopNavigationUpgrade() [SPWeb Url=" + val.RootWeb.Url + "]");
			break;
		case "MySite_DeactivateFeaturesUpgrade":
			base.Log.InfoTag(2454805u, "Begin DoMySiteHost_DeactivateFeaturesUpgrade() [SPWeb Url=" + val.RootWeb.Url + "]");
			DoMySiteHost_DeactivateFeaturesUpgrade(val);
			base.Log.InfoTag(2454806u, "End DoMySiteHost_DeactivateFeaturesUpgrade() [SPWeb Url=" + val.RootWeb.Url + "]");
			break;
		case "MySite_DefaultPageWebpartUpgrade":
			base.Log.InfoTag(2454807u, "Begin MySite_DefaultPageWebpartUpgrade() [SPSite Url=" + val.RootWeb.Url + "]");
			MySite_DefaultPageWebpartUpgrade(val);
			base.Log.InfoTag(2454808u, "End MySite_DefaultPageWebpartUpgrade() [SPSite Url=" + val.RootWeb.Url + "]");
			break;
		case "MySite_DefaultPageRecommendationWebpartUpgrade":
			base.Log.InfoTag(2454809u, "Begin MySite_DefaultPageRecommendationWebpartUpgrade() [SPSite Url=" + val.RootWeb.Url + "]");
			MySite_DefaultPageRecommendationWebpartUpgrade(val);
			base.Log.InfoTag(2454810u, "End MySite_DefaultPageRecommendationWebpartUpgrade() [SPSite Url=" + val.RootWeb.Url + "]");
			break;
		case "MySite_DefaultPageRecommendationWebpartModeUpgrade":
			base.Log.InfoTag(2454811u, "Begin MySite_DefaultPageRecommendationWebpartModeUpgrade() [SPSite Url=" + val.RootWeb.Url + "]");
			MySite_DefaultPageRecommendationWebpartModeUpgrade(val);
			base.Log.InfoTag(2454812u, "End MySite_DefaultPageRecommendationWebpartModeUpgrade() [SPSite Url=" + val.RootWeb.Url + "]");
			break;
		case "MySiteHost_MySitePersonalSiteUpgradeOnNavigationWebPartUpgrade":
			base.Log.InfoTag(2454813u, "Begin MySiteHost_MySitePersonalSiteUpgradeOnNavigationWebPartUpgrade() [SPSite Url=" + val.RootWeb.Url + "]");
			DoMySiteHost_MySitePersonalSiteUpgradeOnNavigationWebPartUpgrade(val);
			base.Log.InfoTag(2454814u, "End MySiteHost_MySitePersonalSiteUpgradeOnNavigationWebPartUpgrade() [SPSite Url=" + val.RootWeb.Url + "]");
			break;
		case "MySiteHost_MySiteFirstRunExperienceWebPartUpgrade":
			base.Log.InfoTag(2454815u, "Begin MySiteHost_MySiteFirstRunExperienceWebPartUpgrade() [SPSite Url=" + val.RootWeb.Url + "]");
			DoMySiteHost_MySiteFirstRunExperienceWebPartUpgrade(val);
			base.Log.InfoTag(2454816u, "End MySiteHost_MySiteFirstRunExperienceWebPartUpgrade() [SPSite Url=" + val.RootWeb.Url + "]");
			break;
		case "MySiteHost_AnalyticsHashTagWebPartUpgrade":
			base.Log.InfoTag(2495622u, "Begin MySiteHost_AnalyticsHashTagWebPartUpgrade() [SPSite Url=" + val.RootWeb.Url + "]");
			DoMySiteHost_AnalyticsHashTagWebPartUpgrade(val);
			base.Log.InfoTag(2495623u, "End MySiteHost_AnalyticsHashTagWebPartUpgrade() [SPSite Url=" + val.RootWeb.Url + "]");
			break;
		case "MySite_SearchResultsUpgrade":
			base.Log.InfoTag(2454817u, "Begin DoMySiteHost_SearchResultsUpgrade() [SPSite Url=" + val.RootWeb.Url + "]");
			DoMySiteHost_SearchResultsUpgrade(val);
			base.Log.InfoTag(2454818u, "End DoMySiteHost_SearchResultsUpgrade() [SPSite Url=" + val.RootWeb.Url + "]");
			break;
		case "MySite_ReactivateUnifiedNavigationUpgrade":
			base.Log.InfoTag(2454819u, "Begin DoMySiteHost_ReactivateUnifiedNavigationFeatures() [SPSite Url=" + val.RootWeb.Url + "]");
			DoMySiteHost_ReactivateUnifiedNavigationFeatures(val);
			base.Log.InfoTag(2454848u, "End DoMySiteHost_ReactivateUnifiedNavigationFeatures() [SPSite Url=" + val.RootWeb.Url + "]");
			break;
		case "MySite_UpgradeDefaultPageFile":
			base.Log.InfoTag(2454849u, "Begin DoMySiteHost_UpgradeDefaultPageFile() [SPSite Url=" + val.RootWeb.Url + "]");
			DoMySiteHost_UpgradeDefaultPageFile(val);
			base.Log.InfoTag(2454850u, "End DoMySiteHost_UpgradeDefaultPageFile() [SPSite Url=" + val.RootWeb.Url + "]");
			break;
		case "MySite_LogoUpgrade":
			base.Log.InfoTag(2454851u, "Begin DoMySiteHost_LogoUpgrade() [SPSite Url=" + val.RootWeb.Url + "]");
			DoMySiteHost_LogoUpgrade(val);
			base.Log.InfoTag(2454852u, "End DoMySiteHost_LogoUpgrade() [SPSite Url=" + val.RootWeb.Url + "]");
			break;
		case "MySiteHost_LocalizeWebPartTitlesAndDescriptions":
			base.Log.InfoTag(2454853u, "Begin DoMySiteHost_LocalizeWebPartTitlesAndDescriptions() [SPSite Url=" + val.RootWeb.Url + "]");
			DoMySiteHost_LocalizeWebPartTitlesAndDescriptions(val);
			base.Log.InfoTag(2454854u, "End DoMySiteHost_LocalizeWebPartTitlesAndDescriptions() [SPSite Url=" + val.RootWeb.Url + "]");
			break;
		case "MySiteHost_RemoveExtraPeopleWebParts":
			base.Log.InfoTag(2483794u, "Begin DoMySiteHost_RemoveExtraPeopleWebParts() [SPSite Url=" + val.RootWeb.Url + "]");
			DoMySiteHost_RemoveExtraPeopleWebParts(val);
			base.Log.InfoTag(2483795u, "End DoMySiteHost_RemoveExtraPeopleWebParts() [SPSite Url=" + val.RootWeb.Url + "]");
			break;
		case "MySiteHost_CopyAdditionalWebPartsFromPersonPageToImmersivePage":
			base.Log.InfoTag(4297357u, "Begin DoMySiteHost_CopyAdditionalWebPartsFromPersonPageToImmersivePage() [SPSite Url=" + val.RootWeb.Url + "]");
			DoMySiteHost_CopyAdditionalWebPartsFromPersonPageToImmersivePage(val);
			base.Log.InfoTag(4297358u, "End DoMySiteHost_CopyAdditionalWebPartsFromPersonPageToImmersivePage() [SPSite Url=" + val.RootWeb.Url + "]");
			break;
		case "MySiteHost_CreateMySiteRedirectPageDefaultPage":
			try
			{
				base.Log.InfoTag(5572675u, "Begin DoMySiteHost_CreateMySiteRedirectPageDefaultPage() [SPSite Url=" + val.RootWeb.Url + "]");
				DoMySiteHost_CreateMySiteRedirectPageDefaultPage(val);
				base.Log.InfoTag(5572676u, "End DoMySiteHost_CreateMySiteRedirectPageDefaultPage() [SPSite Url=" + val.RootWeb.Url + "]");
				break;
			}
			catch (Exception ex)
			{
				base.Log.InfoTag(5572677u, "DoMySiteHost_CreateMySiteRedirectPageDefaultPage failed [SPSite Url=" + val.RootWeb.Url + "], Exception=" + ex.ToString());
				break;
			}
		case "MySite_QuickLaunchPeopleUpgrade":
		case "MySite_RenameQuickLaunchUpgrade":
			break;
		}
	}

	private void MySite_MyMicrofeedUpgrade(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		SPWeb val = rootWeb;
		try
		{
			if (rootWeb.WebTemplateId == MySiteConstants.MySiteHostWebTemplateId)
			{
				base.Log.InfoTag(2454855u, "Begin MySite_MyMicrofeedUpgrade() [SPWeb Url=" + rootWeb.Url + "]");
				UpgradeWebParts(rootWeb);
				rootWeb.Update();
				base.Log.InfoTag(2454856u, "End MySite_MyMicrofeedUpgrade() [SPWeb Url=" + rootWeb.Url + "]");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void MySite_DefaultPageWebpartUpgrade(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		SPWeb val = rootWeb;
		try
		{
			if (rootWeb.WebTemplateId == MySiteConstants.MySiteHostWebTemplateId)
			{
				base.Log.InfoTag(2454857u, "Begin MySite_DefaultPageWebpartUpgrade() [SPWeb Url=" + rootWeb.Url + "]");
				UpgradeDefaultPageWebParts(rootWeb);
				rootWeb.Update();
				base.Log.InfoTag(2454858u, "End MySite_DefaultPageWebpartUpgrade() [SPWeb Url=" + rootWeb.Url + "]");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void MySite_DefaultPageRecommendationWebpartUpgrade(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		SPWeb val = rootWeb;
		try
		{
			if (rootWeb.WebTemplateId == MySiteConstants.MySiteHostWebTemplateId)
			{
				base.Log.InfoTag(2454859u, "Begin MySite_DefaultPageRecommendationWebpartUpgrade() [SPWeb Url=" + rootWeb.Url + "]");
				AddRecommendationWebPartToDefaultPage(rootWeb);
				rootWeb.Update();
				base.Log.InfoTag(2454860u, "End MySite_DefaultPageRecommendationWebpartUpgrade() [SPWeb Url=" + rootWeb.Url + "]");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void MySite_DefaultPageRecommendationWebpartModeUpgrade(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		SPWeb val = rootWeb;
		try
		{
			if (rootWeb.WebTemplateId == MySiteConstants.MySiteHostWebTemplateId)
			{
				base.Log.InfoTag(2454861u, "Begin MySite_DefaultPageRecommendationWebpartModeUpgrade() [SPWeb Url=" + rootWeb.Url + "]");
				UpdateModeForRecommendationWebPartOnDefaultPage(rootWeb);
				base.Log.InfoTag(2454862u, "End MySite_DefaultPageRecommendationWebpartModeUpgrade() [SPWeb Url=" + rootWeb.Url + "]");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void DoMySiteHost_MicrBlogCtrlUpgrade(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null && rootWeb.WebTemplateId == MySiteConstants.MySiteHostWebTemplateId)
		{
			base.Log.InfoTag(2454863u, "Begin MicrBlogCtrl Feature Upgrade [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
			ReactivateFeature(site.Features, MySiteConstants.MySiteMicroBlogCtrlFeatureGuid, addIfMissing: true);
			base.Log.InfoTag(2454864u, "End   MicrBlogCtrl Feature Upgrade [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
		}
	}

	private void DoMySiteHost_ProfileUpgrade(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		SPWeb val = rootWeb;
		try
		{
			if (rootWeb.WebTemplateId == MySiteConstants.MySiteHostWebTemplateId)
			{
				base.Log.InfoTag(2454865u, "Begin MySiteHost_ProfileUpgrade() [SPWeb Url=" + rootWeb.Url + "]");
				UpgradeProfileWebParts(rootWeb);
				UnghostProfileFiles(rootWeb);
				rootWeb.Update();
				base.Log.InfoTag(2454866u, "End MySiteHost_ProfileUpgrade() [SPWeb Url=" + rootWeb.Url + "]");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void DoMySiteHost_ProfileTagsWebPartUpgrade(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		SPWeb val = rootWeb;
		try
		{
			if (rootWeb.WebTemplateId == MySiteConstants.MySiteHostWebTemplateId)
			{
				base.Log.InfoTag(2454867u, "Begin MySiteHost_ProfileTagsWebPartUpgrade() [SPWeb Url=" + rootWeb.Url + "]");
				MoveProfileTagsWebPart(rootWeb);
				rootWeb.Update();
				base.Log.InfoTag(2454868u, "End MySiteHost_ProfileTagsWebPartUpgrade() [SPWeb Url=" + rootWeb.Url + "]");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void DoMySiteHost_QuickLaunchUpgrade(SPSite site)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		SPWeb rootWeb = site.RootWeb;
		base.Log.InfoTag(2454869u, "Removing all quick launch nav nodes from " + rootWeb.Url);
		try
		{
			List<SPNavigationNode> list = new List<SPNavigationNode>();
			foreach (SPNavigationNode item2 in (SPBaseCollection)rootWeb.Navigation.QuickLaunch)
			{
				SPNavigationNode item = item2;
				list.Add(item);
			}
			foreach (SPNavigationNode item3 in list)
			{
				rootWeb.Navigation.QuickLaunch.Delete(item3);
			}
		}
		catch (Exception ex)
		{
			base.Log.InfoTag(2454870u, "Error removing Quicklaunch nodes. Exception: " + ex.ToString());
			throw;
		}
		base.Log.InfoTag(2454871u, "Adding My Site quick launch nav nodes to " + rootWeb.Url);
		try
		{
			SPNavigationNode val = new SPNavigationNode("$Resources:spscore,GlobalQuickLaunch_Default_Text", "default.aspx");
			SPNavigationNode val2 = new SPNavigationNode("$Resources:spscore,GlobalQuickLaunch_Profile_Text", "person.aspx");
			rootWeb.Navigation.QuickLaunch.AddAsLast(val);
			rootWeb.Navigation.QuickLaunch.AddAsLast(val2);
			rootWeb.Update();
		}
		catch (Exception ex2)
		{
			base.Log.InfoTag(2454872u, "Error adding Quicklaunch nodes. Exception: " + ex2.ToString());
			throw;
		}
	}

	private void DoMySiteHost_TopNavigationUpgrade(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		SPWeb val = rootWeb;
		try
		{
			if (rootWeb.WebTemplateId == MySiteConstants.MySiteHostWebTemplateId)
			{
				base.Log.InfoTag(2454873u, "Begin DoMySiteHost_TopNavigationUpgrade() [SPWeb Url=" + rootWeb.Url + "]");
				UpgradeTopNavHostFiles(rootWeb);
				UpgradeTopNavNodes(rootWeb);
				rootWeb.Update();
				base.Log.InfoTag(2454874u, "End DoMySiteHost_TopNavigationUpgrade() [SPWeb Url=" + rootWeb.Url + "]");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void DoMySiteHost_DeactivateFeaturesUpgrade(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null && rootWeb.WebTemplateId == MySiteConstants.MySiteHostWebTemplateId)
		{
			base.Log.InfoTag(2454875u, "Begin Deactivate Features Upgrade [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
			DeactivateFeature(rootWeb.Features, MySiteConstants.MySiteQuickLaunchGuid);
			DeactivateFeature(site.Features, MySiteConstants.MySiteUnifiedQuickLaunchGuid);
			DeactivateFeature(site.Features, MySiteConstants.MySiteMasterGuid);
			base.Log.InfoTag(2454876u, "End Deactivate Features Upgrade [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
		}
	}

	private void DoMySiteHost_ReactivateUnifiedNavigationFeatures(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null && rootWeb.WebTemplateId == MySiteConstants.MySiteHostWebTemplateId)
		{
			base.Log.InfoTag(2454877u, "Begin Reactivate Unified Navigation Features [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
			UpgradeUtility.ReactivateFeature(base.Log, rootWeb.Features, MySiteConstants.MySiteUnifiedNavigationGuid, addIfMissing: true);
			base.Log.InfoTag(2454878u, "End Reactivate Unified Navigation Features [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
		}
	}

	private void DoMySiteHost_MySiteFirstRunExperienceWebPartUpgrade(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site", "DoMySiteHost_MySiteFirstRunExperienceWebPartUpgrade(SPSite site)");
		}
		base.Log.InfoTag(2454879u, "Begin DoMySiteHost_MySiteFirstRunExperienceWebPartUpgrade for [SPSite Url=" + site.Url + "]");
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb == null)
		{
			base.Log.ErrorTag(2454880u, "MySiteFirstRunExperienceWebPart Upgrade: The RootWeb of the site is null [SPSite Url=" + site.Url + "]");
			throw new InvalidValueException("MySiteFirstRunExperienceWebPart Upgrade: The RootWeb of the site is null [SPSite Url=" + site.Url + "]");
		}
		if (rootWeb.WebTemplateId != MySiteConstants.MySiteHostWebTemplateId)
		{
			base.Log.ErrorTag(2454881u, "MySiteFirstRunExperienceWebPart Upgrade: Attempting to invoke upgrade action on a site other than the My Site Host [SPSite Url=" + site.Url + "]");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureUnsupportedInCurrentCompatibilityLevel", new object[0]));
		}
		AddWebPartToServerPage("Default.aspx", rootWeb, bFirstRun: true);
		base.Log.InfoTag(2454882u, "End MySiteFirstRunExperienceWebPart Upgrade [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
	}

	private void DoMySiteHost_MySitePersonalSiteUpgradeOnNavigationWebPartUpgrade(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site", "DoMySiteHost_MySitePersonalSiteUpgradeOnNavigationWebPartUpgrade(SPSite site)");
		}
		base.Log.InfoTag(2454883u, "Begin DoMySiteHost_MySitePersonalSiteUpgradeOnNavigationWebPartUpgrade for [SPSite Url=" + site.Url + "]");
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb == null)
		{
			base.Log.ErrorTag(2454912u, "MySitePersonalSiteUpgradeOnNavigationWebPart Upgrade: The RootWeb of the site is null [SPSite Url=" + site.Url + "]");
			throw new InvalidValueException("MySitePersonalSiteUpgradeOnNavigationWebPart Upgrade: The RootWeb of the site is null [SPSite Url=" + site.Url + "]");
		}
		if (rootWeb.WebTemplateId != MySiteConstants.MySiteHostWebTemplateId)
		{
			base.Log.ErrorTag(2454913u, "MySitePersonalSiteUpgradeOnNavigationWebPart Upgrade: Attempting to invoke upgrade action on a site other than the My Site Host [SPSite Url=" + site.Url + "]");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureUnsupportedInCurrentCompatibilityLevel", new object[0]));
		}
		AddWebPartToServerPage("Default.aspx", rootWeb, bFirstRun: false);
		AddWebPartToServerPage("Person.aspx", rootWeb, bFirstRun: false);
		base.Log.InfoTag(2454914u, "End MySitePersonalSiteUpgradeOnNavigationWebPart Upgrade [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
	}

	private void DoMySiteHost_AnalyticsHashTagWebPartUpgrade(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site", "DoMySiteHost_AnalyticsHashTagWebPartUpgrade(SPSite site)");
		}
		base.Log.InfoTag(2495624u, "Begin DoMySiteHost_AnalyticsHashTagWebPartUpgrade for [SPSite Url=" + site.Url + "]");
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb == null)
		{
			base.Log.ErrorTag(2495625u, "AnalyticsHashTagWebPart Upgrade: The RootWeb of the site is null [SPSite Url=" + site.Url + "]");
			throw new InvalidValueException("AnalyticsHashTagWebPart Upgrade: The RootWeb of the site is null [SPSite Url=" + site.Url + "]");
		}
		if (rootWeb.WebTemplateId != MySiteConstants.MySiteHostWebTemplateId)
		{
			base.Log.ErrorTag(2495626u, "AnalyticsHashTagWebPart Upgrade: Attempting to invoke upgrade action on a site other than the My Site Host [SPSite Url=" + site.Url + "]");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureUnsupportedInCurrentCompatibilityLevel", new object[0]));
		}
		AddAnalyticsHashTagWebPartToDefaultPage(rootWeb);
		base.Log.InfoTag(2495627u, "End AnalyticsHashTagWebPart Upgrade [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
	}

	private void AddWebPartToServerPage(string serverPage, SPWeb rootWeb, bool bFirstRun)
	{
		if (string.IsNullOrEmpty(serverPage))
		{
			throw new ArgumentException("Active Server Page name cannot be empty", "serverPage");
		}
		if (rootWeb == null)
		{
			throw new ArgumentNullException("rootWeb", "SPWeb cannot be null");
		}
		SPFile file = rootWeb.GetFile(serverPage);
		WebPart webPart = null;
		if (file.Exists)
		{
			base.Log.InfoTag(2454915u, "MySitePersonalSiteUpgradeOnNavigationWebPart Upgrade: Attempting to add MySitePersonalSiteUpgradeOnNavigationWebPart part to " + serverPage + " - ENTER");
			MySiteUpgraderBase.CheckoutFile(file);
			try
			{
				SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
				try
				{
					if (bFirstRun)
					{
						if (MySiteUpgraderBase.HasWebPart(limitedWebPartManager, typeof(MySiteFirstRunExperienceWebPart)))
						{
							RemoveWebParts(limitedWebPartManager, typeof(MySiteFirstRunExperienceWebPart));
						}
						webPart = (WebPart)(object)new MySiteFirstRunExperienceWebPart();
						webPart.ChromeType = PartChromeType.None;
						webPart.Title = SPUtility.GetLocalizedString("$Resources:spscore,MySiteFirstRunExperienceWebPart_Title;", (string)null, rootWeb.Language);
						AddWebPart(limitedWebPartManager, "MiddleLeftZone", 3, webPart);
					}
					else
					{
						if (MySiteUpgraderBase.HasWebPart(limitedWebPartManager, typeof(MySitePersonalSiteUpgradeOnNavigationWebPart)))
						{
							RemoveWebParts(limitedWebPartManager, typeof(MySitePersonalSiteUpgradeOnNavigationWebPart));
						}
						webPart = (WebPart)(object)new MySitePersonalSiteUpgradeOnNavigationWebPart();
						webPart.ChromeType = PartChromeType.None;
						webPart.Title = "$Resources:spscore,MySitePersonalSiteUpgradeOnNavigation_WebPart_Title;";
						webPart.Description = "$Resources:spscore,MySitePersonalSiteUpgradeOnNavigation_WebPart_Description;";
						AddWebPart(limitedWebPartManager, "MiddleLeftZone", 3, webPart);
					}
				}
				finally
				{
					((IDisposable)limitedWebPartManager)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				MySiteUpgraderBase.UndoFileCheckout(file);
				base.Log.ErrorTag(2454916u, "MySitePersonalSiteUpgradeOnNavigationWebPart Upgrade: Could not add web part to " + serverPage + " page[ Exception: " + ex.Message + " ]");
				throw;
			}
			MySiteUpgraderBase.CheckInFile(file);
			base.Log.InfoTag(2454917u, "MySitePersonalSiteUpgradeOnNavigationWebPart Upgrade: Successfully added MySitePersonalSiteUpgradeOnNavigationWebPart part to " + serverPage + " - EXIT");
		}
		else
		{
			base.Log.WarningTag(2454918u, "MySitePersonalSiteUpgradeOnNavigationWebPart Upgrade: " + serverPage + " does not exist. Skipping page for upgrade.");
		}
	}

	private void DoMySiteHost_SearchResultsUpgrade(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null && rootWeb.WebTemplateId == MySiteConstants.MySiteHostWebTemplateId)
		{
			base.Log.InfoTag(2454919u, "Begin Search Results Page Upgrade [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
			rootWeb.AllProperties["SRCH_TRAGET_RESULTS_PAGE"] = UrlUtility.EnsureTrailingSlash(SPUtility.GetLayoutsFolder(site)) + "OSSSearchResults.aspx";
			rootWeb.Update();
			base.Log.InfoTag(2454920u, "End Search Results Page Upgrade [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
		}
	}

	private void DoMySiteHost_UpgradeDefaultPageFile(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null && rootWeb.WebTemplateId == MySiteConstants.MySiteHostWebTemplateId)
		{
			base.Log.InfoTag(2454921u, "DoMySiteHost_TopNavigationUpgrade - updating aspx pages - ENTER");
			string[] filesList = new string[1] { "default.aspx" };
			UnghostFiles(rootWeb, filesList);
			base.Log.InfoTag(2454922u, "DoMySiteHost_TopNavigationUpgrade - updating aspx pages - EXIT");
		}
	}

	private void DoMySiteHost_LogoUpgrade(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null && rootWeb.WebTemplateId == MySiteConstants.MySiteHostWebTemplateId)
		{
			base.Log.InfoTag(2454923u, "Begin My Site Host Logo Upgrade [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
			rootWeb.SiteLogoUrl = "";
			rootWeb.Update();
			base.Log.InfoTag(2454924u, "End My Site Host Logo Upgrade [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
		}
	}

	private void DoMySiteHost_LocalizeWebPartTitlesAndDescriptions(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null && rootWeb.WebTemplateId == MySiteConstants.MySiteHostWebTemplateId)
		{
			base.Log.InfoTag(2454925u, "BEGIN MySiteHost_LocalizeWebPartTitlesAndDescriptions() [SPWeb Url=" + rootWeb.Url + "]");
			LocalizeWebPartsOnDefaultAspx(rootWeb);
			LocalizeWebPartsOnPersonAspx(rootWeb);
			base.Log.InfoTag(2454926u, "END MySiteHost_LocalizeWebPartTitlesAndDescriptions() [SPWeb Url=" + rootWeb.Url + "]");
		}
	}

	private void DoMySiteHost_RemoveExtraPeopleWebParts(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null && rootWeb.WebTemplateId == MySiteConstants.MySiteHostWebTemplateId)
		{
			base.Log.InfoTag(2483796u, "Begin RemoveExtraPeopleWebParts() [SPWeb Url=" + rootWeb.Url + "]");
			RemoveExtraPeopleWebParts(rootWeb);
			base.Log.InfoTag(2483797u, "End RemoveExtraPeopleWebParts() [SPWeb Url=" + rootWeb.Url + "]");
		}
	}

	private void RemoveExtraPeopleWebParts(SPWeb web)
	{
		SPFile file = web.GetFile("MyPeople.aspx");
		if (!file.Exists)
		{
			return;
		}
		base.Log.InfoTag(2483798u, "Begin: RemoveExtraPeopleWebParts from MyPeople.aspx");
		MySiteUpgraderBase.CheckoutFile(file);
		try
		{
			SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
			try
			{
				Type typeFromHandle = typeof(PeopleWebPart);
				if (MySiteUpgraderBase.HasWebPart(limitedWebPartManager, typeFromHandle) && ((ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts).Count > 1)
				{
					List<WebPart> list = new List<WebPart>();
					foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
					{
						if (MySiteUpgraderBase.IsSameWebPartType(typeFromHandle, item.GetType()))
						{
							list.Add(item);
						}
					}
					list.RemoveAt(0);
					foreach (WebPart item2 in list)
					{
						base.Log.DebugTag(2483799u, "Removing web part: " + item2.GetType().ToString());
						limitedWebPartManager.DeleteWebPart(item2);
					}
				}
			}
			finally
			{
				((IDisposable)limitedWebPartManager)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			base.Log.InfoTag(2483800u, "MySitePersonalSiteUpgradeOnNavigationWebPart Upgrade: Error removing People web part from MyPeople.aspx page [ Exception: " + ex.Message + " ]");
			throw;
		}
		finally
		{
			MySiteUpgraderBase.CheckInFile(file);
		}
		base.Log.InfoTag(2483801u, "End: RemoveExtraPeopleWebParts from MyPeople.aspx");
	}

	private void LocalizeWebPartsOnDefaultAspx(SPWeb web)
	{
		SPFile file = web.GetFile("Default.aspx");
		if (!file.Exists)
		{
			return;
		}
		MySiteUpgraderBase.CheckoutFile(file);
		try
		{
			SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
			try
			{
				foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
				{
					if (item.GetType() == typeof(MySitePersonalSiteUpgradeOnNavigationWebPart))
					{
						item.Title = "$Resources:spscore,MySitePersonalSiteUpgradeOnNavigation_WebPart_Title;";
						item.Description = "$Resources:spscore,MySitePersonalSiteUpgradeOnNavigation_WebPart_Description;";
						limitedWebPartManager.SaveChanges(item);
					}
					else if (item.GetType() == typeof(MicroFeedWebPart))
					{
						item.Title = "$Resources:spscore,MicroFeed_WebPart_Title;";
						item.Description = "$Resources:spscore,MicroFeed_WebPart_Description;";
						limitedWebPartManager.SaveChanges(item);
					}
					else if (item.GetType() == typeof(FollowedCountsWebPart))
					{
						item.Title = "$Resources:spscore,FollowedCounts_WebPart_Title;";
						item.Description = "$Resources:spscore,FollowedCounts_WebPart_Description;";
						limitedWebPartManager.SaveChanges(item);
					}
					else if (item.GetType() == typeof(ProjectSearchBrowseWebpart))
					{
						ProjectDisplayMode mode = ProjectDisplayMode.FeedRecommendations;
						string categoryName = ProjectDiscoveryHelper.CategoryStrings[0];
						item.Title = ProjectDiscoveryHelper.GetTitleResourceForModeAndCategory(mode, categoryName);
						item.Description = ProjectDiscoveryHelper.GetDescriptionResourceForMode(mode);
						limitedWebPartManager.SaveChanges(item);
					}
				}
			}
			finally
			{
				((IDisposable)limitedWebPartManager)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			base.Log.InfoTag(2454927u, "EXCEPTION MySiteHost_LocalizeWebPartTitlesAndDescriptions - LocalizeWebPartsOnDefaultAspx: ", ex);
			throw;
		}
		finally
		{
			MySiteUpgraderBase.CheckInFile(file);
		}
	}

	private void LocalizeWebPartsOnPersonAspx(SPWeb web)
	{
		SPFile file = web.GetFile("Person.aspx");
		if (!file.Exists)
		{
			return;
		}
		MySiteUpgraderBase.CheckoutFile(file);
		try
		{
			SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
			try
			{
				foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
				{
					if (item.GetType() == typeof(MySitePersonalSiteUpgradeOnNavigationWebPart))
					{
						item.Title = "$Resources:spscore,MySitePersonalSiteUpgradeOnNavigation_WebPart_Title;";
						item.Description = "$Resources:spscore,MySitePersonalSiteUpgradeOnNavigation_WebPart_Description;";
						limitedWebPartManager.SaveChanges(item);
					}
					else if (item.GetType() == typeof(AskMeAboutWebPart))
					{
						item.Title = "$Resources:spscore,MySiteOnet_WebPart_AskMeAbout_Title;";
						item.Description = "$Resources:spscore,MySiteOnet_WebPart_AskMeAbout_Description;";
						limitedWebPartManager.SaveChanges(item);
					}
					else if (item.GetType() == typeof(PublishedFeedWebPart))
					{
						item.Title = "$Resources:spscore,PublishedFeed_WebPart_Title;";
						item.Description = "$Resources:spscore,PublishedFeed_WebPart_Description;";
						limitedWebPartManager.SaveChanges(item);
					}
					else if (item.GetType() == typeof(ProfileInfoWebPart))
					{
						item.Title = "$Resources:spscore,ProfileInfo_WebPart_Title;";
						item.Description = "$Resources:spscore,ProfileInfo_WebPart_Description;";
						limitedWebPartManager.SaveChanges(item);
					}
					else if (item.GetType() == typeof(MySharedContext))
					{
						item.Title = "$Resources:spscore,InCommon_WebPart_15_Title;";
						item.Description = "$Resources:spscore,InCommon_WebPart_15_Description;";
						limitedWebPartManager.SaveChanges(item);
					}
					else if (item.GetType() == typeof(ProfileManages))
					{
						item.Title = "$Resources:spscore,ProfileManages_WebPart_15_Title;";
						item.Description = "$Resources:spscore,ProfileManages_WebPart_15_Description;";
						limitedWebPartManager.SaveChanges(item);
					}
					else if (item.GetType() == typeof(TagCloudWebPart))
					{
						item.Title = "$Resources:spscore,TagCloudWebPart_Title;";
						item.Description = "$Resources:spscore,TagCloudWebPart_Description;";
						limitedWebPartManager.SaveChanges(item);
					}
				}
			}
			finally
			{
				((IDisposable)limitedWebPartManager)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			base.Log.InfoTag(2454928u, "EXCEPTION MySiteHost_LocalizeWebPartTitlesAndDescriptions - LocalizeWebPartsOnPersonAspx: ", ex);
			throw;
		}
		finally
		{
			MySiteUpgraderBase.CheckInFile(file);
		}
	}

	private void UpgradeWebParts(SPWeb web)
	{
		SPFile file = web.GetFile("Default.aspx");
		WebPart webPart = null;
		if (file.Exists)
		{
			base.Log.InfoTag(2454929u, "MySiteHostWebpartUpgrader - Adding consolidated feed part - ENTER");
			MySiteUpgraderBase.CheckoutFile(file);
			try
			{
				SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
				try
				{
					webPart = (WebPart)(object)new MicroFeedWebPart();
					webPart.ChromeType = PartChromeType.None;
					webPart.Title = "$Resources:spscore,MicroFeed_WebPart_Title;";
					webPart.Description = "$Resources:spscore,MicroFeed_WebPart_Description;";
					AddWebPart(limitedWebPartManager, "TopZone", 1, webPart);
				}
				finally
				{
					((IDisposable)limitedWebPartManager)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				base.Log.InfoTag(2454930u, "Exception: ", ex);
				throw;
			}
			finally
			{
				MySiteUpgraderBase.CheckInFile(file);
			}
			base.Log.InfoTag(2454931u, "MySiteHostWebpartUpgrader - Adding consolidated feed part - EXIT");
		}
		file = web.GetFile("Person.aspx");
		if (!file.Exists)
		{
			return;
		}
		base.Log.InfoTag(2454932u, "MySiteHostWebpartUpgrader - Adding published feed part - ENTER");
		MySiteUpgraderBase.CheckoutFile(file);
		try
		{
			SPLimitedWebPartManager limitedWebPartManager2 = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
			try
			{
				webPart = (WebPart)(object)new PublishedFeedWebPart();
				webPart.ChromeType = PartChromeType.None;
				webPart.Title = "$Resources:spscore,PublishedFeed_WebPart_Title;";
				webPart.Description = "$Resources:spscore,PublishedFeed_WebPart_Description;";
				AddWebPart(limitedWebPartManager2, "MiddleLeftZone", 1, webPart);
			}
			finally
			{
				((IDisposable)limitedWebPartManager2)?.Dispose();
			}
		}
		catch (Exception ex2)
		{
			base.Log.InfoTag(2454933u, "Exception: ", ex2);
			throw;
		}
		finally
		{
			MySiteUpgraderBase.CheckInFile(file);
		}
		base.Log.InfoTag(2454934u, "MySiteHostWebpartUpgrader - Adding published feed part - EXIT");
	}

	private void UpgradeDefaultPageWebParts(SPWeb web)
	{
		SPFile file = web.GetFile("Default.aspx");
		WebPart webPart = null;
		if (file.Exists)
		{
			base.Log.InfoTag(2454935u, "MySite_DefaultPageWebpartUpgrade - Removing default.aspx webparts and re-adding consolidated feed and followed count parts - ENTER");
			MySiteUpgraderBase.CheckoutFile(file);
			try
			{
				SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
				try
				{
					if (MySiteUpgraderBase.HasWebPart(limitedWebPartManager, typeof(ConsolidatedNewsFeedWebPart)))
					{
						RemoveWebParts(limitedWebPartManager, typeof(ConsolidatedNewsFeedWebPart));
					}
					if (MySiteUpgraderBase.HasWebPart(limitedWebPartManager, typeof(MicroFeedWebPart)))
					{
						RemoveWebParts(limitedWebPartManager, typeof(MicroFeedWebPart));
					}
					if (MySiteUpgraderBase.HasWebPart(limitedWebPartManager, typeof(FollowedCountsWebPart)))
					{
						RemoveWebParts(limitedWebPartManager, typeof(FollowedCountsWebPart));
					}
					webPart = (WebPart)(object)new MicroFeedWebPart();
					webPart.ChromeType = PartChromeType.None;
					webPart.Title = "$Resources:spscore,MicroFeed_WebPart_Title;";
					webPart.Description = "$Resources:spscore,MicroFeed_WebPart_Description;";
					AddWebPart(limitedWebPartManager, "MiddleLeftZone", 1, webPart);
					webPart = (WebPart)(object)new FollowedCountsWebPart();
					webPart.ChromeType = PartChromeType.None;
					webPart.Title = "$Resources:spscore,FollowedCounts_WebPart_Title;";
					webPart.Description = "$Resources:spscore,FollowedCounts_WebPart_Description;";
					AddWebPart(limitedWebPartManager, "MiddleRightZone", 1, webPart);
				}
				finally
				{
					((IDisposable)limitedWebPartManager)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				base.Log.InfoTag(2454936u, "MySite_DefaultPageWebpartUpgrade - Exception: ", ex);
				throw;
			}
			finally
			{
				MySiteUpgraderBase.CheckInFile(file);
			}
			base.Log.InfoTag(2454937u, "MySite_DefaultPageWebpartUpgrade - Removing default.aspx webparts and re-adding consolidated feed and followed count parts - EXIT");
		}
		else
		{
			base.Log.InfoTag(2454938u, "MySite_DefaultPageWebpartUpgrade - Could not find default.aspx.");
		}
	}

	private static WebPart MakeRecommendationWebPart(string categoryString, ProjectDisplayMode mode)
	{
		ProjectSearchBrowseWebpart projectSearchBrowseWebpart = new ProjectSearchBrowseWebpart();
		projectSearchBrowseWebpart.Mode = mode;
		projectSearchBrowseWebpart.ID = "projectSearchBrowseWebPart";
		projectSearchBrowseWebpart.CategoryString = categoryString;
		projectSearchBrowseWebpart.ChromeType = PartChromeType.TitleOnly;
		projectSearchBrowseWebpart.Title = ProjectDiscoveryHelper.GetTitleResourceForModeAndCategory(mode, categoryString);
		projectSearchBrowseWebpart.Description = ProjectDiscoveryHelper.GetDescriptionResourceForMode(mode);
		projectSearchBrowseWebpart.AllowEdit = false;
		projectSearchBrowseWebpart.Style.Add("overflow", "hidden");
		projectSearchBrowseWebpart.Style.Add("width", "auto");
		return projectSearchBrowseWebpart;
	}

	private void AddRecommendationWebPartToDefaultPage(SPWeb web)
	{
		SPFile file = web.GetFile("Default.aspx");
		WebPart webPart = null;
		if (file.Exists)
		{
			base.Log.InfoTag(2454939u, "MySite_DefaultPageRecommendationWebpartUpgrade - Adding recommendation part to middle right zone of default.aspx - ENTER");
			MySiteUpgraderBase.CheckoutFile(file);
			try
			{
				SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
				try
				{
					webPart = MakeRecommendationWebPart(ProjectDiscoveryHelper.CategoryStrings[0], ProjectDisplayMode.FeedRecommendations);
					AddWebPart(limitedWebPartManager, "MiddleRightZone", 1, webPart);
				}
				finally
				{
					((IDisposable)limitedWebPartManager)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				base.Log.InfoTag(2454940u, "MySite_DefaultPageRecommendationWebpartUpgrade - Exception: ", ex);
				throw;
			}
			finally
			{
				MySiteUpgraderBase.CheckInFile(file);
			}
			base.Log.InfoTag(2454941u, "MySite_DefaultPageRecommendationWebpartUpgrade - Adding recommendation part to middle right zone of default.aspx - EXIT");
		}
		else
		{
			base.Log.InfoTag(2454942u, "MySite_DefaultPageRecommendationWebpartUpgrade - Could not find default.aspx.");
		}
	}

	private void AddAnalyticsHashTagWebPartToDefaultPage(SPWeb web)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		SPFile file = web.GetFile("Default.aspx");
		WebPart webPart = null;
		if (file.Exists)
		{
			base.Log.InfoTag(2495628u, "MySiteHost_DefaultPageAnalyticsHashTagWebPartUpgrade - Adding AnalyticsHashTagWebPart to middle right zone of default.aspx - ENTER");
			MySiteUpgraderBase.CheckoutFile(file);
			try
			{
				SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
				try
				{
					if (MySiteUpgraderBase.HasWebPart(limitedWebPartManager, typeof(AnalyticsHashTagWebPart)))
					{
						RemoveWebParts(limitedWebPartManager, typeof(AnalyticsHashTagWebPart));
					}
					webPart = (WebPart)new AnalyticsHashTagWebPart();
					webPart.ChromeType = PartChromeType.None;
					webPart.Title = SPUtility.GetLocalizedString("$Resources:spscore,AnalyticsHashTagWebPart_WebPart_Title;", (string)null, web.Language);
					webPart.Description = SPUtility.GetLocalizedString("$Resources:spscore,AnalyticsHashTagWebPart_WebPart_Description;", (string)null, web.Language);
					AddWebPart(limitedWebPartManager, "MiddleRightZone", 2, webPart);
				}
				finally
				{
					((IDisposable)limitedWebPartManager)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				base.Log.InfoTag(2495629u, "MySiteHost_DefaultPageAnalyticsHashTagWebPartUpgrade - Exception: ", ex);
				throw;
			}
			finally
			{
				MySiteUpgraderBase.CheckInFile(file);
			}
			base.Log.InfoTag(2495630u, "MySiteHost_DefaultPageAnalyticsHashTagWebPartUpgrade - Adding trending tags part to middle right zone of default.aspx - EXIT");
		}
		else
		{
			base.Log.InfoTag(2495631u, "MySiteHost_DefaultPageAnalyticsHashTagWebPartUpgrade - Could not find default.aspx.");
		}
	}

	private void UpdateModeForRecommendationWebPartOnDefaultPage(SPWeb web)
	{
		SPFile file = web.GetFile("Default.aspx");
		ProjectSearchBrowseWebpart projectSearchBrowseWebpart = null;
		checked
		{
			if (file.Exists)
			{
				base.Log.InfoTag(2454943u, "MySite_DefaultPageRecommendationWebpartModeUpgrade - fixing mode for recommendation part on middle right zone of default.aspx - ENTER");
				try
				{
					SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
					try
					{
						bool flag = false;
						if (limitedWebPartManager != null && ((ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts).Count > 0)
						{
							for (int num = ((ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts).Count - 1; num >= 0; num--)
							{
								projectSearchBrowseWebpart = limitedWebPartManager.WebParts[num] as ProjectSearchBrowseWebpart;
								if (projectSearchBrowseWebpart != null)
								{
									flag = true;
									break;
								}
							}
						}
						if (flag)
						{
							projectSearchBrowseWebpart.CategoryString = "Document";
							projectSearchBrowseWebpart.Mode = ProjectDisplayMode.FeedRecommendations;
							limitedWebPartManager.SaveChanges((WebPart)projectSearchBrowseWebpart);
						}
						else
						{
							base.Log.InfoTag(2454944u, "MySite_DefaultPageRecommendationWebpartUpgrade - failed to find webpart");
						}
					}
					finally
					{
						((IDisposable)limitedWebPartManager)?.Dispose();
					}
				}
				catch (Exception ex)
				{
					base.Log.InfoTag(2454945u, "MySite_DefaultPageRecommendationWebpartModeUpgrade - Exception: ", ex);
					throw;
				}
				base.Log.InfoTag(2454946u, "MySite_DefaultPageRecommendationWebpartModeUpgrade - fixing mode for recommendation part on middle right zone of default.aspx - EXIT");
			}
			else
			{
				base.Log.InfoTag(2454947u, "MySite_DefaultPageRecommendationWebpartModeUpgrade - Could not find default.aspx.");
			}
		}
	}

	private void MoveProfileTagsWebPart(SPWeb web)
	{
		SPFile file = web.GetFile("Person.aspx");
		WebPart webPart = null;
		if (!file.Exists)
		{
			return;
		}
		base.Log.InfoTag(2454976u, "DoMySiteHost_ProfileTagsWebPartUpgrade - Moving profile page tags web part - ENTER");
		MySiteUpgraderBase.CheckoutFile(file);
		try
		{
			SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
			try
			{
				if (MySiteUpgraderBase.HasWebPart(limitedWebPartManager, typeof(TagCloudWebPart)))
				{
					RemoveWebParts(limitedWebPartManager, typeof(TagCloudWebPart));
				}
				webPart = (WebPart)(object)new TagCloudWebPart();
				webPart.ChromeType = PartChromeType.TitleOnly;
				webPart.Title = "$Resources:spscore,TagCloudWebPart_Title;";
				webPart.Description = "$Resources:spscore,TagCloudWebPart_Description;";
				AddWebPart(limitedWebPartManager, "MiddleRightZone", 4, webPart);
			}
			finally
			{
				((IDisposable)limitedWebPartManager)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			base.Log.InfoTag(2454977u, "Exception: ", ex);
			throw;
		}
		finally
		{
			MySiteUpgraderBase.CheckInFile(file);
		}
		base.Log.InfoTag(2454978u, "DoMySiteHost_ProfileTagsWebPartUpgrade - Moving profile page tags web part - EXIT");
	}

	private void UpgradeProfileWebParts(SPWeb web)
	{
		SPFile file = web.GetFile("Person.aspx");
		WebPart webPart = null;
		if (!file.Exists)
		{
			return;
		}
		base.Log.InfoTag(2454979u, "DoMySiteHost_ProfileUpgrade - Rearranging profile page web parts - ENTER");
		MySiteUpgraderBase.CheckoutFile(file);
		try
		{
			SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
			try
			{
				if (MySiteUpgraderBase.HasWebPart(limitedWebPartManager, typeof(PublishedFeedWebPart)))
				{
					RemoveWebParts(limitedWebPartManager, typeof(PublishedFeedWebPart));
				}
				if (MySiteUpgraderBase.HasWebPart(limitedWebPartManager, typeof(AskMeAboutWebPart)))
				{
					RemoveWebParts(limitedWebPartManager, typeof(AskMeAboutWebPart));
				}
				if (MySiteUpgraderBase.HasWebPart(limitedWebPartManager, typeof(PublishedNewsFeedWebPart)))
				{
					RemoveWebParts(limitedWebPartManager, typeof(PublishedNewsFeedWebPart));
				}
				if (MySiteUpgraderBase.HasWebPart(limitedWebPartManager, typeof(SocialCommentWebPart)))
				{
					RemoveWebParts(limitedWebPartManager, typeof(SocialCommentWebPart));
				}
				if (MySiteUpgraderBase.HasWebPart(limitedWebPartManager, typeof(MySharedContext)))
				{
					RemoveWebParts(limitedWebPartManager, typeof(MySharedContext));
				}
				if (MySiteUpgraderBase.HasWebPart(limitedWebPartManager, typeof(TagCloudWebPart)))
				{
					RemoveWebParts(limitedWebPartManager, typeof(TagCloudWebPart));
				}
				if (MySiteUpgraderBase.HasWebPart(limitedWebPartManager, typeof(ProfileManages)))
				{
					RemoveWebParts(limitedWebPartManager, typeof(ProfileManages));
				}
				webPart = (WebPart)(object)new AskMeAboutWebPart();
				webPart.ChromeType = PartChromeType.TitleOnly;
				webPart.Title = "$Resources:spscore,MySiteOnet_WebPart_AskMeAbout_Title;";
				webPart.Description = "$Resources:spscore,MySiteOnet_WebPart_AskMeAbout_Description;";
				AddWebPart(limitedWebPartManager, "MiddleLeftZone", 1, webPart);
				webPart = (WebPart)(object)new PublishedFeedWebPart();
				webPart.ChromeType = PartChromeType.None;
				webPart.Title = "$Resources:spscore,PublishedFeed_WebPart_Title;";
				webPart.Description = "$Resources:spscore,PublishedFeed_WebPart_Description;";
				AddWebPart(limitedWebPartManager, "MiddleLeftZone", 2, webPart);
				webPart = (WebPart)(object)new ProfileInfoWebPart();
				webPart.ChromeType = PartChromeType.None;
				webPart.Title = "$Resources:spscore,ProfileInfo_WebPart_Title;";
				webPart.Description = "$Resources:spscore,ProfileInfo_WebPart_Description;";
				AddWebPart(limitedWebPartManager, "MiddleRightZone", 1, webPart);
				webPart = (WebPart)(object)new MySharedContext();
				webPart.ChromeType = PartChromeType.TitleOnly;
				webPart.Title = "$Resources:spscore,InCommon_WebPart_15_Title;";
				webPart.Description = "$Resources:spscore,InCommon_WebPart_15_Description;";
				AddWebPart(limitedWebPartManager, "MiddleRightZone", 2, webPart);
				webPart = (WebPart)(object)new ProfileManages();
				webPart.ChromeType = PartChromeType.TitleOnly;
				webPart.Title = "$Resources:spscore,ProfileManages_WebPart_15_Title;";
				webPart.Description = "$Resources:spscore,ProfileManages_WebPart_15_Description;";
				AddWebPart(limitedWebPartManager, "MiddleRightZone", 3, webPart);
				webPart = (WebPart)(object)new TagCloudWebPart();
				webPart.ChromeType = PartChromeType.TitleOnly;
				webPart.Title = "$Resources:spscore,TagCloudWebPart_Title;";
				webPart.Description = "$Resources:spscore,TagCloudWebPart_Description;";
				AddWebPart(limitedWebPartManager, "MiddleRightZone", 4, webPart);
			}
			finally
			{
				((IDisposable)limitedWebPartManager)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			base.Log.InfoTag(2454980u, "Exception: ", ex);
			throw;
		}
		finally
		{
			MySiteUpgraderBase.CheckInFile(file);
		}
		base.Log.InfoTag(2454981u, "DoMySiteHost_ProfileUpgrade - Rearranging profile page web parts - EXIT");
	}

	private void UnghostProfileFiles(SPWeb web)
	{
		base.Log.InfoTag(2454982u, "DoMySiteHost_ProfileUpgrade - Unghosting aspx pages - ENTER");
		string[] filesList = new string[4] { "MyPeople.aspx", "OrganizationView.aspx", "person.aspx", "personContent.aspx" };
		UnghostFiles(web, filesList);
		base.Log.InfoTag(2454983u, "DoMySiteHost_ProfileUpgrade - Unghosting aspx pages - EXIT");
	}

	private void UpgradeTopNavHostFiles(SPWeb web)
	{
		base.Log.InfoTag(2454984u, "DoMySiteHost_TopNavigationUpgrade - updating aspx pages - ENTER");
		string[] filesList = new string[3] { "default.aspx", "MyPeople.aspx", "person.aspx" };
		UnghostFiles(web, filesList);
		base.Log.InfoTag(2454985u, "DoMySiteHost_TopNavigationUpgrade - updating aspx pages - EXIT");
	}

	private void UnghostFiles(SPWeb web, string[] filesList)
	{
		base.Log.InfoTag(2454986u, "MySiteHostUpgrader.UnghostFiles - updating aspx pages - ENTER");
		foreach (string text in filesList)
		{
			SPFile file = web.GetFile(text);
			if (!file.Exists)
			{
				base.Log.InfoTag(2454987u, "File to backup " + text + " does not exist. Skipping.");
			}
			else
			{
				file.RevertContentStream();
			}
		}
		base.Log.InfoTag(2454988u, "MySiteHostUpgrader.UnghostFiles - updating aspx pages - EXIT");
	}

	private void UpgradeTopNavNodes(SPWeb web)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected O, but got Unknown
		base.Log.InfoTag(2454989u, "DoMySiteHost_TopNavigationUpgrade - updating topnav nodes - ENTER");
		base.Log.InfoTag(2454990u, "Removing all top navigation nodes from " + web.Url);
		try
		{
			List<SPNavigationNode> list = new List<SPNavigationNode>();
			foreach (SPNavigationNode item2 in (SPBaseCollection)web.Navigation.TopNavigationBar)
			{
				SPNavigationNode item = item2;
				list.Add(item);
			}
			foreach (SPNavigationNode item3 in list)
			{
				web.Navigation.TopNavigationBar.Delete(item3);
			}
		}
		catch (Exception ex)
		{
			base.Log.InfoTag(2454991u, "Error removing TopNavigationBar nodes. Exception: " + ex.ToString());
			throw;
		}
		base.Log.InfoTag(2454992u, "Adding My Site top navigation nodes to " + web.Url);
		try
		{
			SPNavigationNode val = new SPNavigationNode("$Resources:spscore,GlobalTopNav_MySite_Text", "default.aspx");
			web.Navigation.TopNavigationBar.AddAsLast(val);
		}
		catch (Exception ex2)
		{
			base.Log.InfoTag(2454993u, "Error adding TopNavigationBar nodes. Exception: " + ex2.ToString());
			throw;
		}
		base.Log.InfoTag(2454994u, "DoMySiteHost_TopNavigationUpgrade - updating topnav nodes - EXIT");
	}

	private void DoMySiteHost_CopyAdditionalWebPartsFromPersonPageToImmersivePage(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null)
		{
			if (rootWeb.WebTemplateId == MySiteConstants.MySiteHostWebTemplateId)
			{
				base.Log.InfoTag(4297359u, "Begin CopyAdditionalWebPartsFromPersonPageToImmersivePage() [SPWeb Url=" + rootWeb.Url + "]");
				CopyAdditionalWebPartsFromPersonPageToImmersivePage(rootWeb);
				base.Log.InfoTag(4297360u, "End CopyAdditionalWebPartsFromPersonPageToImmersivePage() [SPWeb Url=" + rootWeb.Url + "]");
			}
		}
		else
		{
			base.Log.InfoTag(4297361u, "Root web is null for SPSite Url=" + site.Url + ".");
		}
	}

	private void CopyAdditionalWebPartsFromPersonPageToImmersivePage(SPWeb web)
	{
		SPFile file = web.GetFile("Person.aspx");
		SPFile file2 = web.GetFile("PersonImmersive.aspx");
		if (file.Exists && file2.Exists)
		{
			base.Log.InfoTag(4297362u, "Begin: CopyAdditionalWebPartsFromPersonPageToImmersivePage from Person.aspx");
			MySiteUpgraderBase.CheckoutFile(file2);
			try
			{
				SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
				try
				{
					SPLimitedWebPartManager limitedWebPartManager2 = file2.GetLimitedWebPartManager(PersonalizationScope.Shared);
					try
					{
						int num = 1;
						foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
						{
							Type webPartType = item.GetType();
							if (!oobWebPartsInPersonPage.Exists((Type x) => x == webPartType))
							{
								AddWebPart(limitedWebPartManager2, "BottomZone", checked(num++), item);
							}
						}
					}
					finally
					{
						((IDisposable)limitedWebPartManager2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)limitedWebPartManager)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				base.Log.InfoTag(4297363u, "CopyAdditionalWebPartsFromPersonPageToImmersivePage Upgrade: Error while copying web part from Person.aspx page [ Exception: " + ex.Message + " ]");
			}
			finally
			{
				MySiteUpgraderBase.CheckInFile(file2);
			}
			base.Log.InfoTag(4297364u, "End: CopyAdditionalWebPartsFromPersonPageToImmersivePage from Person.aspx");
		}
		else
		{
			if (!file.Exists)
			{
				base.Log.InfoTag(4297365u, "Person.aspx was not found [SPWeb Url=" + web.Url + "]");
			}
			if (!file2.Exists)
			{
				base.Log.InfoTag(4297366u, "PersonImmersive.aspx was not found [SPWeb Url=" + web.Url + "]");
			}
		}
	}

	private void DoMySiteHost_CreateMySiteRedirectPageDefaultPage(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null)
		{
			MySiteHostFeatureReceiver.DoMySiteHost_CreateMySiteRedirectPageDefaultPage(site, rootWeb, base.Log);
		}
		else
		{
			base.Log.InfoTag(5572681u, "Root web is null for SPSite Url=" + site.Url + ".");
		}
	}
}
