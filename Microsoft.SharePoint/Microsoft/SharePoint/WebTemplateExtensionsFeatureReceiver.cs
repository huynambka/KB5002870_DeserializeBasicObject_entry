using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.WebTemplateExtensions;
using Microsoft.SharePoint.WebTemplateExtensions;

namespace Microsoft.SharePoint
{
	// Token: 0x020011F5 RID: 4597
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class WebTemplateExtensionsFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x0600B738 RID: 46904 RVA: 0x00499148 File Offset: 0x00497348
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			try
			{
				base.FeatureActivated(properties);
				SPWeb spweb = properties.Feature.Parent as SPWeb;
				if (spweb != null)
				{
					WebTemplateExtensionsFeatureReceiver.TryApplySiteDesign(spweb);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25282137U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "WTE_FeatureReceiver: Exception thrown: {0}", new object[] { ex.ToString() });
			}
			finally
			{
				SPWeb spweb2 = properties.Feature.Parent as SPWeb;
				if (!SPKillSwitch.IsActivated(SPWeb.HasPendingWebTemplateExtensionKillSwitchId, "6/28/2017", "HasPendingWebTemplateExtension"))
				{
					WebTemplateExtensionsFeatureReceiver.TryUnsetHasPendingWebTemplateExtension(spweb2);
				}
			}
		}

		// Token: 0x0600B739 RID: 46905 RVA: 0x004991F0 File Offset: 0x004973F0
		private static void TryApplySiteDesign(SPWeb web)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WTE_FeatureReceiver.TryApplySiteDesign", TaggingUtilities.ReserveTag(22111380U), TaggingUtilities.ReserveTag(22111381U), TaggingUtilities.ReserveTag(22111382U), SPLogType.Engagement, null))
			{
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
						spreliabilityMonitor.Success(null);
						return;
					}
					WebTemplateExtensionsFeatureReceiver.IExecutionEngine executionEngine = new ExecutionEngine();
					if (executionEngine != null)
					{
						WebTemplateExtensionsFeatureReceiver.EnsureProgressList(web);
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
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22816223U), "WebTemplateExtensionsFeatureReceiver.FeatureActivated: failed to create execution engine", null);
						flag = true;
					}
				}
				catch (Exception ex)
				{
					if (!flag)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24933713U), ex, null);
						flag = true;
					}
					ULS.SendTraceTag(25282138U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "WTE_FeatureReceiver.TryApplySiteDesign: Exception thrown: {0}", new object[] { ex.ToString() });
				}
				if (!flag)
				{
					spreliabilityMonitor.Success(null);
				}
			}
		}

		// Token: 0x0600B73A RID: 46906 RVA: 0x0049936C File Offset: 0x0049756C
		internal static void TryUnsetHasPendingWebTemplateExtension(SPWeb web)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WTE_FeatureReceiver.TryUnsetHasPendingWebTemplateExtension", TaggingUtilities.ReserveTag(25282139U), TaggingUtilities.ReserveTag(25282140U), TaggingUtilities.ReserveTag(25282141U), SPLogType.Engagement, null))
			{
				try
				{
					if (web == null)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25282142U), "WTE_FeatureReceiver.TryUnsetHasPendingWebTemplateExtension: Web was null.", null);
					}
					else
					{
						using (SPSite spsite = new SPSite(web.Site.ID))
						{
							using (SPWeb spweb = spsite.OpenWeb(web.ID))
							{
								if (spweb.HasPendingWebTemplateExtension)
								{
									ULS.SendTraceTag(25282143U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WTE_FeatureReceiver.TryUnsetHasPendingWebTemplateExtension: Preparing to unset.");
								}
								else
								{
									ULS.SendTraceTag(25282144U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WTE_FeatureReceiver.TryUnsetHasPendingWebTemplateExtension: Already unset.");
								}
								spweb.HasPendingWebTemplateExtension = false;
								spweb.Update();
								spreliabilityMonitor.Success(null);
							}
						}
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25282145U), ex, null);
				}
			}
		}

		// Token: 0x0600B73B RID: 46907 RVA: 0x0049949C File Offset: 0x0049769C
		internal static bool IsProgressListCreated(SPWeb web)
		{
			try
			{
				string text = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, "_catalogs/wte");
				SPList list = web.GetList(text);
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

		// Token: 0x0600B73C RID: 46908 RVA: 0x004994E4 File Offset: 0x004976E4
		internal static bool EnsureProgressList(SPWeb web)
		{
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WTE_FeatureReceiver.EnsureProgressList", TaggingUtilities.ReserveTag(23978584U), TaggingUtilities.ReserveTag(23978585U), TaggingUtilities.ReserveTag(23978586U), SPLogType.Engagement, null))
			{
				try
				{
					string text = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, "_catalogs/wte");
					SPList list = web.GetList(text);
					if (list != null)
					{
						spreliabilityMonitor.Success(null);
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
					string text2 = "_catalogs/wte";
					string text3 = "de12eebe-9114-4a4a-b7da-7585dc36a907";
					int num = 3415;
					string text4 = "100";
					SPListTemplate.QuickLaunchOptions quickLaunchOptions = SPListTemplate.QuickLaunchOptions.Off;
					web.Lists.Add(localizedString, localizedString2, text2, text3, num, text4, quickLaunchOptions);
					spreliabilityMonitor.Success(null);
					flag = true;
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23978587U), ex, null);
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x04006BE1 RID: 27617
		private const string ProgressListUrlSuffix = "_catalogs/wte";

		// Token: 0x020011F6 RID: 4598
		public interface IExecutionEngine
		{
			// Token: 0x0600B73E RID: 46910
			void RunSiteDesign(SPWeb web, SiteDesignMetadata siteDesignMetadata, string trigger);

			// Token: 0x0600B73F RID: 46911
			void RunSiteDesign(SPWeb web, Guid id, string trigger);
		}
	}
}
