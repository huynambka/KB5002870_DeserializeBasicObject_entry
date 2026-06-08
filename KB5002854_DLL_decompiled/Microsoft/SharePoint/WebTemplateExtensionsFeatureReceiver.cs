using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.WebTemplateExtensions;
using Microsoft.SharePoint.WebTemplateExtensions;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class WebTemplateExtensionsFeatureReceiver : SPFeatureReceiver
{
	public interface IExecutionEngine
	{
		void RunSiteDesign(SPWeb web, SiteDesignMetadata siteDesignMetadata, string trigger);

		void RunSiteDesign(SPWeb web, Guid id, string trigger);
	}

	private const string ProgressListUrlSuffix = "_catalogs/wte";

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		try
		{
			base.FeatureActivated(properties);
			if (properties.Feature.Parent is SPWeb web)
			{
				TryApplySiteDesign(web);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25282137u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "WTE_FeatureReceiver: Exception thrown: {0}", ex.ToString());
		}
		finally
		{
			SPWeb web2 = properties.Feature.Parent as SPWeb;
			if (!SPKillSwitch.IsActivated(SPWeb.HasPendingWebTemplateExtensionKillSwitchId, "6/28/2017", "HasPendingWebTemplateExtension"))
			{
				TryUnsetHasPendingWebTemplateExtension(web2);
			}
		}
	}

	private static void TryApplySiteDesign(SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WTE_FeatureReceiver.TryApplySiteDesign", TaggingUtilities.ReserveTag(22111380u), TaggingUtilities.ReserveTag(22111381u), TaggingUtilities.ReserveTag(22111382u));
		bool flag = false;
		try
		{
			Guid webTemplateExtensionId = WebTemplateExtensionIdUtility.GetWebTemplateExtensionId(web);
			SiteDesignMetadata siteDesignMetadata = null;
			if (VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.WebTemplateExtensionsDefaults, web.Site.SiteSubscription) && webTemplateExtensionId == Guid.Empty)
			{
				siteDesignMetadata = new StorageProvider(web.Site.SafeSubScriptionId).GetDefaultSiteDesign(web);
			}
			if (webTemplateExtensionId == Guid.Empty && siteDesignMetadata == null)
			{
				sPReliabilityMonitor.Success();
				return;
			}
			IExecutionEngine executionEngine = new ExecutionEngine();
			if (executionEngine != null)
			{
				EnsureProgressList(web);
				if (webTemplateExtensionId == Guid.Empty)
				{
					executionEngine.RunSiteDesign(web, siteDesignMetadata, null);
				}
				else
				{
					executionEngine.RunSiteDesign(web, webTemplateExtensionId, null);
				}
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22816223u), "WebTemplateExtensionsFeatureReceiver.FeatureActivated: failed to create execution engine");
				flag = true;
			}
		}
		catch (Exception ex)
		{
			if (!flag)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24933713u), ex);
				flag = true;
			}
			ULS.SendTraceTag(25282138u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "WTE_FeatureReceiver.TryApplySiteDesign: Exception thrown: {0}", ex.ToString());
		}
		if (!flag)
		{
			sPReliabilityMonitor.Success();
		}
	}

	internal static void TryUnsetHasPendingWebTemplateExtension(SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WTE_FeatureReceiver.TryUnsetHasPendingWebTemplateExtension", TaggingUtilities.ReserveTag(25282139u), TaggingUtilities.ReserveTag(25282140u), TaggingUtilities.ReserveTag(25282141u));
		try
		{
			if (web == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25282142u), "WTE_FeatureReceiver.TryUnsetHasPendingWebTemplateExtension: Web was null.");
				return;
			}
			using SPSite sPSite = new SPSite(web.Site.ID);
			using SPWeb sPWeb = sPSite.OpenWeb(web.ID);
			if (sPWeb.HasPendingWebTemplateExtension)
			{
				ULS.SendTraceTag(25282143u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WTE_FeatureReceiver.TryUnsetHasPendingWebTemplateExtension: Preparing to unset.");
			}
			else
			{
				ULS.SendTraceTag(25282144u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WTE_FeatureReceiver.TryUnsetHasPendingWebTemplateExtension: Already unset.");
			}
			sPWeb.HasPendingWebTemplateExtension = false;
			sPWeb.Update();
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25282145u), ex);
		}
	}

	internal static bool IsProgressListCreated(SPWeb web)
	{
		try
		{
			string strUrl = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, "_catalogs/wte");
			SPList list = web.GetList(strUrl);
			if (list != null)
			{
				return true;
			}
		}
		catch (FileNotFoundException)
		{
		}
		return false;
	}

	internal static bool EnsureProgressList(SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WTE_FeatureReceiver.EnsureProgressList", TaggingUtilities.ReserveTag(23978584u), TaggingUtilities.ReserveTag(23978585u), TaggingUtilities.ReserveTag(23978586u));
		try
		{
			string strUrl = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, "_catalogs/wte");
			SPList list = web.GetList(strUrl);
			if (list != null)
			{
				sPReliabilityMonitor.Success();
				return false;
			}
		}
		catch (FileNotFoundException)
		{
		}
		try
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:core,WebTemplateExtensionsList_DisplayName", null, web.Language);
			string localizedString2 = SPUtility.GetLocalizedString("$Resources:core,WebTemplateExtensionsList_Description", null, web.Language);
			string url = "_catalogs/wte";
			string featureId = "de12eebe-9114-4a4a-b7da-7585dc36a907";
			int templateType = 3415;
			string docTemplateType = "100";
			SPListTemplate.QuickLaunchOptions quickLaunchOptions = SPListTemplate.QuickLaunchOptions.Off;
			web.Lists.Add(localizedString, localizedString2, url, featureId, templateType, docTemplateType, quickLaunchOptions);
			sPReliabilityMonitor.Success();
			return true;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23978587u), ex2);
			return false;
		}
	}
}
