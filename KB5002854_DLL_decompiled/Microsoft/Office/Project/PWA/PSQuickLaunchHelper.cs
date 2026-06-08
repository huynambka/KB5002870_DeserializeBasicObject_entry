using System;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Navigation;

namespace Microsoft.Office.Project.PWA;

internal class PSQuickLaunchHelper
{
	internal const string PROJECT_DRILL_DOWN_PAGE = "ProjectDrillDown.aspx";

	internal const string FMT_MANAGED_LINK = "{0}/ProjectDrillDown.aspx?{1}={2}&ret=1";

	internal const string PROJ_UID_PARAM = "ProjUid";

	internal static void UpdateLinks(SPFeatureReceiverProperties properties)
	{
		RemoveQuickLaunchLink(properties);
		AddQuickLaunchLink(properties);
	}

	internal static void AddQuickLaunchLink(SPFeatureReceiverProperties properties)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPWeb val = (SPWeb)properties.Feature.Parent;
		if (val == null)
		{
			ULS.SendTraceTag(1414287u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "ProjectMode-FeatureActivation: Cannot obtain web object.");
			return;
		}
		try
		{
			string projCenterQuickLinkUrl = GetProjCenterQuickLinkUrl(val);
			AddLinkNode(val, projCenterQuickLinkUrl, "$Resources:pwafeatures,PAGE_COST_CONSTRAINT_ANALYSIS_CM_PROJECTS_GROUP_TITLE");
			string quickLinkUrl = GetQuickLinkUrl(val);
			AddLinkNode(val, quickLinkUrl, "$Resources:pwafeatures,ProjectSite_ProjectDetails_LinkTitle");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1414289u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "ProjectMode-FeatureActivating: add quick link Exception: {0}", ex);
		}
	}

	internal static void AddLinkNode(SPWeb web, string url, string title)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		if (string.IsNullOrEmpty(url))
		{
			ULS.SendTraceTag(3768769u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "ProjectMode-Feature Activation: Could not retrieve QuickLaunch link: {0}.", PIIUtility.FormatForPIIScrub(title));
			return;
		}
		SPNavigationNode quickLinkForUrl = Config.GetQuickLinkForUrl(web, url);
		if (quickLinkForUrl == null)
		{
			quickLinkForUrl = new SPNavigationNode(title, url, true);
			SPNavigationNodeCollection quickLaunch = web.Navigation.QuickLaunch;
			quickLinkForUrl = quickLaunch.AddAsLast(quickLinkForUrl);
			ULS.SendTraceTag(3768770u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "ProjectMode-FeatureActivated: QuickLaunch link {0} added.", PIIUtility.FormatForPIIScrub(quickLinkForUrl.Url));
		}
	}

	internal static void RemoveQuickLaunchLink(SPFeatureReceiverProperties properties)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPWeb val = (SPWeb)properties.Feature.Parent;
		if (val == null)
		{
			ULS.SendTraceTag(1414290u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "ProjectMode-FeatureDeactivating: Cannot obtain web object.");
			return;
		}
		try
		{
			string quickLinkUrl = GetQuickLinkUrl(val);
			SPNavigationNode quickLinkForUrl = Config.GetQuickLinkForUrl(val, quickLinkUrl);
			if (quickLinkForUrl != null)
			{
				SPNavigationNodeCollection quickLaunch = val.Navigation.QuickLaunch;
				quickLaunch.Delete(quickLinkForUrl);
				quickLinkForUrl.Delete();
				val.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1414291u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "ProjectMode-FeatureActivated: Remove quick link Exception: {0}", ex);
		}
	}

	internal static string GetQuickLinkUrl(SPWeb web)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		string quickLinkUrl = string.Empty;
		SPSite val = new SPSite(GetPwaUrl(web));
		try
		{
			if (!SPSiteUtility.DoActionForPwaWeb(val, delegate(SPWeb pwaWeb)
			{
				quickLinkUrl = Config.GetQuickLinkUrl(web, pwaWeb);
			}))
			{
				ULS.SendTraceTag(1414292u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "ManagedMode-FeaturerReceiver: Project Site WebUrl:{0} No PWA subweb was found", web.Url);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return quickLinkUrl;
	}

	private static string GetProjCenterQuickLinkUrl(SPWeb web)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		string projCenterQuickLinkUrl = string.Empty;
		SPSite val = new SPSite(GetPwaUrl(web));
		try
		{
			if (!SPSiteUtility.DoActionForPwaWeb(val, delegate(SPWeb pwaWeb)
			{
				projCenterQuickLinkUrl = pwaWeb.ServerRelativeUrl + "/Projects.aspx";
			}))
			{
				ULS.SendTraceTag(3768771u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "ManagedMode-FeaturerReceiver: Project Site WebUrl:{0} No PWA subweb was found", web.Url);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return projCenterQuickLinkUrl;
	}

	private static string GetPwaUrl(SPWeb web)
	{
		string text = (web.AllProperties.ContainsKey("PWAURL") ? (web.AllProperties["PWAURL"] as string) : string.Empty);
		if (string.IsNullOrWhiteSpace(text))
		{
			text = web.Url;
		}
		return text;
	}
}
