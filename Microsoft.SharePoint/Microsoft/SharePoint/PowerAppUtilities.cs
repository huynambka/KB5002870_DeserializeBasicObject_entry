using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020011D8 RID: 4568
	internal static class PowerAppUtilities
	{
		// Token: 0x0600B66C RID: 46700 RVA: 0x0049386D File Offset: 0x00491A6D
		public static SPView CreateAppView(SPList list, SPAppViewCreationInfo appViewCreationInfo, bool personalView, SPVisualizationAppTarget visualizationAppTarget)
		{
			appViewCreationInfo.IsPrivate = personalView;
			return PowerAppUtilities.CreateAppView(list, appViewCreationInfo, visualizationAppTarget);
		}

		// Token: 0x0600B66D RID: 46701 RVA: 0x00493880 File Offset: 0x00491A80
		public static SPView CreateAppView(SPList list, SPAppViewCreationInfo appViewCreationInfo, SPVisualizationAppTarget visualizationAppTarget)
		{
			SPView spview = null;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CreateAppView", TaggingUtilities.ReserveTag(18391390U), TaggingUtilities.ReserveTag(18391391U), TaggingUtilities.ReserveTag(18391392U), SPLogType.Engagement, null))
			{
				try
				{
					spview = PowerAppUtilities.CreateAppViewHelper(list, appViewCreationInfo, PowerAppUtilities.CreateUrlOptions(list, visualizationAppTarget), null);
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(18391393U, ULSCat.msoulscat_WSS_General, ex);
					throw;
				}
			}
			return spview;
		}

		// Token: 0x0600B66E RID: 46702 RVA: 0x00493910 File Offset: 0x00491B10
		public static SPVisualizationAppSynchronizationResult GetMappedApp(SPList list, Guid appId, SPVisualizationAppTarget visualizationAppTarget)
		{
			SPVisualizationAppSynchronizationResult spvisualizationAppSynchronizationResult = new SPVisualizationAppSynchronizationResult();
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetMappedApp", TaggingUtilities.ReserveTag(18391394U), TaggingUtilities.ReserveTag(18391395U), TaggingUtilities.ReserveTag(18391424U), SPLogType.Engagement, null))
			{
				try
				{
					ULS.SendTraceTag(18391425U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Looking for app view for appId " + appId.ToString("B").ToLower() + "...");
					bool flag = false;
					if (!SPKillSwitch.IsActivated(PowerAppUtilities.FindAppViewByVisibilityKillSwitchId, "12/14/2016", "Filter by public or private PowerApp views"))
					{
						List<SPView> list2 = PowerAppUtilities.FindAppViews(list.Views, appId);
						flag = list2 != null && list2.Count > 0;
						using (List<SPView>.Enumerator enumerator = list2.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								SPView spview = enumerator.Current;
								PowerAppUtilities.GetMappedAppHelper(spview, PowerAppUtilities.CreateUrlOptions(list, visualizationAppTarget));
								spvisualizationAppSynchronizationResult.AppMappedViews.Add(spview);
							}
							goto IL_010D;
						}
					}
					SPView spview2 = PowerAppUtilities.FindAppView(list.Views, appId);
					if (spview2 != null)
					{
						flag = true;
						PowerAppUtilities.GetMappedAppHelper(spview2, PowerAppUtilities.CreateUrlOptions(list, visualizationAppTarget));
						spvisualizationAppSynchronizationResult.AppMappedViews.Add(spview2);
					}
					IL_010D:
					if (flag)
					{
						ULS.SendTraceTag(18391426U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Found it.");
					}
					else
					{
						ULS.SendTraceTag(18391427U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Did not find it.");
					}
					ULS.SendTraceTag(18748753U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Syncing app info for appId: " + appId.ToString("B").ToLower());
					ResourceProviderSyncUtility.SyncAppInfo(spvisualizationAppSynchronizationResult, list, appId);
					ULS.SendTraceTag(18748754U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Sync complete for appId: " + appId.ToString("B").ToLower());
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(18391428U, ULSCat.msoulscat_WSS_General, ex);
					throw;
				}
			}
			return spvisualizationAppSynchronizationResult;
		}

		// Token: 0x0600B66F RID: 46703 RVA: 0x00493B34 File Offset: 0x00491D34
		public static SPVisualizationAppSynchronizationResult GetMappedApps(SPList list, SPVisualizationAppTarget visualizationAppTarget)
		{
			SPVisualizationAppSynchronizationResult spvisualizationAppSynchronizationResult = new SPVisualizationAppSynchronizationResult();
			List<SPView> list2 = new List<SPView>();
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetMappedApps", TaggingUtilities.ReserveTag(18391429U), TaggingUtilities.ReserveTag(18391430U), TaggingUtilities.ReserveTag(18391431U), SPLogType.Engagement, null))
			{
				try
				{
					foreach (object obj in list.Views)
					{
						SPView spview = (SPView)obj;
						ULS.SendTraceTag(18391432U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, string.Concat(new string[]
						{
							"Checking if view '",
							spview.Title,
							"' of list ",
							list.ID.ToString("B").ToLower(),
							" is an App View"
						}));
						if (PowerAppUtilities.IsValidAppView(spview))
						{
							ULS.SendTraceTag(18391433U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "It is an App view, ensuring it is up to date.");
							list2.Add(spview);
						}
						else
						{
							ULS.SendTraceTag(18391434U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "It is not an App view, nothing to do here.");
						}
					}
					int count = list2.Count;
					ULS.SendTraceTag(18748755U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Mapped view count: " + count.ToString(CultureInfo.InvariantCulture));
					if (count > 0)
					{
						foreach (SPView spview2 in list2)
						{
							PowerAppUtilities.GetMappedAppHelper(spview2, PowerAppUtilities.CreateUrlOptions(list, visualizationAppTarget));
							spvisualizationAppSynchronizationResult.AppMappedViews.Add(spview2);
						}
					}
					ULS.SendTraceTag(18748756U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Syncing app info from the RP.");
					ResourceProviderSyncUtility.SyncAppsInfo(spvisualizationAppSynchronizationResult, list);
					ULS.SendTraceTag(18748757U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Done syncing app info from the RP.");
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(18391435U, ULSCat.msoulscat_WSS_General, ex);
					throw;
				}
			}
			return spvisualizationAppSynchronizationResult;
		}

		// Token: 0x0600B670 RID: 46704 RVA: 0x00493D98 File Offset: 0x00491F98
		public static SPView PublishAppView(SPList list, Guid appId, SPVisualizationAppTarget visualizationAppTarget)
		{
			SPView spview = null;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("PublishAppView", TaggingUtilities.ReserveTag(18391436U), TaggingUtilities.ReserveTag(18391437U), TaggingUtilities.ReserveTag(18391438U), SPLogType.Engagement, null))
			{
				try
				{
					spview = PowerAppUtilities.ChangeAppViewPublishedState(list, appId, true, PowerAppUtilities.CreateUrlOptions(list, visualizationAppTarget));
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(18391439U, ULSCat.msoulscat_WSS_General, ex);
					throw;
				}
			}
			return spview;
		}

		// Token: 0x0600B671 RID: 46705 RVA: 0x00493E28 File Offset: 0x00492028
		public static SPView UnpublishAppView(SPList list, Guid appId, SPVisualizationAppTarget visualizationAppTarget)
		{
			SPView spview = null;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("UnpublishAppView", TaggingUtilities.ReserveTag(18391440U), TaggingUtilities.ReserveTag(18391441U), TaggingUtilities.ReserveTag(18391442U), SPLogType.Engagement, null))
			{
				try
				{
					spview = PowerAppUtilities.ChangeAppViewPublishedState(list, appId, false, PowerAppUtilities.CreateUrlOptions(list, visualizationAppTarget));
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(18391443U, ULSCat.msoulscat_WSS_General, ex);
					throw;
				}
			}
			return spview;
		}

		// Token: 0x0600B672 RID: 46706 RVA: 0x00493EB8 File Offset: 0x004920B8
		internal static string GetPowerAppFormDesignUrl(SPList list, SPVisualizationAppTarget visualizationAppTarget)
		{
			PowerAppUtilities.UrlOptions urlOptions = PowerAppUtilities.CreateUrlOptions(list, visualizationAppTarget);
			if (urlOptions.VisualizationAppTarget == SPVisualizationAppTarget.Browser)
			{
				string text;
				if (urlOptions.TestEnvironment)
				{
					if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerAppsAndAndProcessSimpleDevEnvironment))
					{
						ULS.SendTraceTag(36767255U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetPowerAppFormDesignUrl: building browser development environment design URL");
						text = "https://test.create.powerapps.com/studio/";
					}
					else
					{
						ULS.SendTraceTag(22561247U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetPowerAppFormDesignUrl: building browser test environment design URL");
						text = "https://int.create.powerapps.com/studio/";
					}
				}
				else
				{
					ULS.SendTraceTag(22561248U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetPowerAppFormDesignUrl: building browser production environment design URL");
					text = "https://create.powerapps.com/studio/";
				}
				text += "#";
				IPowerAppsFormInfo powerAppsFormData = SPFormsCustomization.GetPowerAppsFormData(list, true);
				StringBuilder stringBuilder = new StringBuilder();
				if (powerAppsFormData != null && !string.IsNullOrEmpty(powerAppsFormData.AppId))
				{
					ULS.SendTraceTag(22561249U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AppFormDesignUrl: building edit existing form app url: {0}", new object[] { powerAppsFormData.AppId });
					stringBuilder.Append(text);
					stringBuilder.Append("action=sp-edit-formdata");
					stringBuilder.Append("&app-id=" + powerAppsFormData.AppId);
				}
				else
				{
					ULS.SendTraceTag(22561250U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AppFormDesignUrl: building create new form app url.");
					stringBuilder.Append(PowerAppUtilities.GetPowerAppsDesignUrlCommon(list, urlOptions, text, PowerAppUtilities.CreateFormAction));
					stringBuilder.Append("&list-url=" + HttpUtility.UrlEncode(SPUtility.GetFullUrl(list.ParentWeb.Site, list.DefaultViewUrl)));
					stringBuilder.Append("&app-name=" + HttpUtility.UrlEncode(PowerAppUtilities.GetFormAppName(list)));
				}
				return stringBuilder.ToString();
			}
			throw new NotImplementedException();
		}

		// Token: 0x0600B673 RID: 46707 RVA: 0x00494054 File Offset: 0x00492254
		internal static Guid GetTenantId(SPList list)
		{
			Guid guid = Guid.Empty;
			ULS.SendTraceTag(18429395U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetTenantId: start");
			SPSiteSubscription siteSubscription = list.ParentWeb.Site.SiteSubscription;
			if (siteSubscription != null)
			{
				ULS.SendTraceTag(18429396U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetTenantId: found a subscription");
				using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(siteSubscription.Id.Id, true))
				{
					if (sptenantStore != null)
					{
						ULS.SendTraceTag(18429397U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetTenantId: found a tenant store");
						if (sptenantStore.CompanyId != Guid.Empty)
						{
							guid = sptenantStore.CompanyId;
							ULS.SendTraceTag(18429398U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetTenantId: found a company id - " + guid.ToString("D").ToLower());
						}
					}
					else
					{
						guid = siteSubscription.Id.Id;
						ULS.SendTraceTag(18429399U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetTenantId: using subscription id - " + guid.ToString("D").ToLower());
					}
				}
			}
			ULS.SendTraceTag(18429400U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetTenantId: end");
			return guid;
		}

		// Token: 0x0600B674 RID: 46708 RVA: 0x00494188 File Offset: 0x00492388
		private static PowerAppUtilities.UrlOptions CreateUrlOptions(SPList list, SPVisualizationAppTarget visualizationAppTarget)
		{
			return new PowerAppUtilities.UrlOptions
			{
				VisualizationAppTarget = visualizationAppTarget,
				TenantId = PowerAppUtilities.GetTenantId(list),
				TestEnvironment = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerAppsAndAndProcessSimpleTestEnvironment)
			};
		}

		// Token: 0x0600B675 RID: 46709 RVA: 0x004941C4 File Offset: 0x004923C4
		private static SPView CreateAppViewHelper(SPList list, SPAppViewCreationInfo appViewCreationInfo, bool personalView, PowerAppUtilities.UrlOptions urlOptions, SPVisualization visualizationInfo = null)
		{
			appViewCreationInfo.IsPrivate = personalView;
			return PowerAppUtilities.CreateAppViewHelper(list, appViewCreationInfo, urlOptions, visualizationInfo);
		}

		// Token: 0x0600B676 RID: 46710 RVA: 0x004941D8 File Offset: 0x004923D8
		private static SPView CreateAppViewHelper(SPList list, SPAppViewCreationInfo appViewCreationInfo, PowerAppUtilities.UrlOptions urlOptions, SPVisualization visualizationInfo = null)
		{
			if (!SPKillSwitch.IsActivated(PowerAppUtilities.FindAppViewByVisibilityKillSwitchId, "12/14/2016", "Filter by public or private PowerApp views") && appViewCreationInfo.AppId != Guid.Empty)
			{
				SPView spview = PowerAppUtilities.FindAppView(list.Views, appViewCreationInfo.AppId, appViewCreationInfo.IsPrivate);
				if (spview != null)
				{
					ULS.SendTraceTag(20992725U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "CreateAppViewHelper() : Found an already existing {0} view with id {1}. Cannot create another {0} app view of the same ID.", new object[]
					{
						appViewCreationInfo.IsPrivate ? "private" : "public",
						appViewCreationInfo.AppId.ToString("D").ToLower()
					});
					throw new InvalidOperationException();
				}
			}
			SPView spview2 = list.Views.Add(appViewCreationInfo.Title, null, null, 1U, false, false, SPViewCollection.SPViewType.Html, appViewCreationInfo.IsPrivate);
			if (visualizationInfo != null)
			{
				ULS.SendTraceTag(18391444U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Using passed in visualization info.");
				spview2.VisualizationInfo = visualizationInfo;
			}
			else
			{
				ULS.SendTraceTag(18391445U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Creating new visualization info.");
				Guid guid = appViewCreationInfo.AppId;
				if (guid == Guid.Empty)
				{
					guid = Guid.NewGuid();
				}
				SPVisualization spvisualization = PowerAppUtilities.CreateVisualization(spview2, guid, urlOptions, null, null);
				spview2.VisualizationInfo = spvisualization;
			}
			spview2.Hidden = true;
			if (!SPKillSwitch.IsActivated(PowerAppUtilities.AppViewAvoidThrottleKillSwitchId, "7/19/2016", "Avoid list item throttling for PowerApp views"))
			{
				spview2.Scope = SPViewScope.Recursive;
			}
			ULS.SendTraceTag(18391446U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Updating the view.");
			spview2.Update();
			return spview2;
		}

		// Token: 0x0600B677 RID: 46711 RVA: 0x00494349 File Offset: 0x00492549
		private static SPView FindAppView(SPViewCollection views, Guid appId)
		{
			return PowerAppUtilities.FindAppView(views, appId, false);
		}

		// Token: 0x0600B678 RID: 46712 RVA: 0x00494354 File Offset: 0x00492554
		private static SPView FindAppView(SPViewCollection views, Guid appId, bool isPrivate)
		{
			SPView spview = null;
			List<SPView> list = PowerAppUtilities.FindAppViews(views, appId);
			if (!SPKillSwitch.IsActivated(PowerAppUtilities.FindAppViewByVisibilityKillSwitchId, "12/14/2016", "Filter by public or private PowerApp views"))
			{
				using (List<SPView>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPView spview2 = enumerator.Current;
						if (spview2.PersonalView == isPrivate)
						{
							ULS.SendTraceTag(20992726U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "FindAppView() : Found {0} view with id {1}", new object[]
							{
								isPrivate ? "private" : "public",
								spview2.ID.ToString("D").ToLower() + "."
							});
							spview = spview2;
							break;
						}
					}
					return spview;
				}
			}
			if (list.Count > 0)
			{
				spview = list[0];
			}
			return spview;
		}

		// Token: 0x0600B679 RID: 46713 RVA: 0x00494438 File Offset: 0x00492638
		private static List<SPView> FindAppViews(SPViewCollection views, Guid appId)
		{
			List<SPView> list = new List<SPView>();
			ULS.SendTraceTag(18391447U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Looking for appView with app id " + appId.ToString("D").ToLower() + ".");
			foreach (object obj in views)
			{
				SPView spview = (SPView)obj;
				if (PowerAppUtilities.IsValidAppView(spview) && spview.VisualizationInfo.VisualizationAppInfo.Id == appId)
				{
					if (SPKillSwitch.IsActivated(PowerAppUtilities.FindAppViewByVisibilityKillSwitchId, "12/14/2016", "Filter by public or private PowerApp views"))
					{
						ULS.SendTraceTag(18391448U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "FindAppView() : Found view with id " + spview.ID.ToString("D").ToLower() + ".");
						list.Add(spview);
						break;
					}
					ULS.SendTraceTag(20992727U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "FindAppViews() : Found matching view (by appId) with view id {0}", new object[] { spview.ID.ToString("D").ToLower() + "." });
					list.Add(spview);
				}
			}
			if (list == null)
			{
				ULS.SendTraceTag(18391449U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Did not find a corresponding view.");
			}
			return list;
		}

		// Token: 0x0600B67A RID: 46714 RVA: 0x004945AC File Offset: 0x004927AC
		private static bool IsValidAppView(SPView view)
		{
			return view.VisualizationInfo != null && view.VisualizationInfo.VisualizationType == SPVisualizationType.VisualizationApp && view.VisualizationInfo.VisualizationAppInfo != null && view.VisualizationInfo.VisualizationAppInfo.Id != Guid.Empty;
		}

		// Token: 0x0600B67B RID: 46715 RVA: 0x004945F8 File Offset: 0x004927F8
		private static string GetPowerAppDesignUrl(SPList list, SPView view, Guid appId, PowerAppUtilities.UrlOptions urlOptions)
		{
			ULS.SendTraceTag(22561251U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetPowerAppDesignUrl: view-id=" + view.ID.ToString("D").ToLower());
			ULS.SendTraceTag(22561280U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetPowerAppDesignUrl: app-id=" + appId.ToString("D").ToLower());
			string text;
			if (urlOptions.VisualizationAppTarget == SPVisualizationAppTarget.Browser)
			{
				if (urlOptions.TestEnvironment)
				{
					if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerAppsAndAndProcessSimpleDevEnvironment))
					{
						ULS.SendTraceTag(36767256U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetPowerAppDesignUrl: building browser development environment design URL for appId =" + appId.ToString("D").ToLower());
						text = "https://test.create.powerapps.com/api/start";
					}
					else
					{
						ULS.SendTraceTag(22561281U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetPowerAppDesignUrl: building browser test environment design URL for appId =" + appId.ToString("D").ToLower());
						text = "https://int.create.powerapps.com/api/start";
					}
				}
				else
				{
					ULS.SendTraceTag(22561282U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AppDesignUrl: building browser production environment design URL for appId =" + appId.ToString("D").ToLower());
					text = "https://create.powerapps.com/api/start";
				}
			}
			else
			{
				if (urlOptions.VisualizationAppTarget != SPVisualizationAppTarget.RichClient)
				{
					ULS.SendTraceTag(22561283U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AppDesignUrl: unknown Visualization App Target type, defaulting to RichClient. Passed in visualization type: " + urlOptions.VisualizationAppTarget.ToString());
				}
				ULS.SendTraceTag(22561284U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AppDesignUrl: building client app design URL for appId =" + appId.ToString("D").ToLower());
				text = "ms-apps:///app-from-sharepoint";
			}
			text += "?";
			StringBuilder stringBuilder = new StringBuilder(PowerAppUtilities.GetPowerAppsDesignUrlCommon(list, urlOptions, text, "sp-new-data"));
			stringBuilder.Append("&view-id=" + view.ID.ToString("D").ToLower());
			stringBuilder.Append("&app-name=" + HttpUtility.UrlEncode(view.Title));
			stringBuilder.Append("&app-id=" + HttpUtility.UrlEncode(appId.ToString("D").ToLower()));
			return stringBuilder.ToString();
		}

		// Token: 0x0600B67C RID: 46716 RVA: 0x00494830 File Offset: 0x00492A30
		private static string GetPowerAppsDesignUrlCommon(SPList list, PowerAppUtilities.UrlOptions urlOptions, string serviceUrl, string action)
		{
			ULS.SendTraceTag(22561285U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Crafting an App Design Url.");
			ULS.SendTraceTag(22561286U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "AppDesignUrl: tenant-id=" + urlOptions.TenantId.ToString("D").ToLower());
			ULS.SendTraceTag(22561287U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "AppDesignUrl: list-id=" + list.ID.ToString("D").ToLower());
			StringBuilder stringBuilder = new StringBuilder(serviceUrl);
			stringBuilder.Append("action=" + action);
			stringBuilder.Append("&tenant-id=" + urlOptions.TenantId.ToString("D").ToLower());
			stringBuilder.Append("&site-id=" + HttpUtility.UrlEncode(list.ParentWeb.Url.ToString()));
			stringBuilder.Append("&list-id=" + list.ID.ToString("D").ToLower());
			if ((!(action == PowerAppUtilities.CreateFormAction) || (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerAppsAndAndProcessSimpleDevEnvironment))) && urlOptions.TestEnvironment && urlOptions.VisualizationAppTarget == SPVisualizationAppTarget.Browser)
			{
				stringBuilder.Append("&portal=tip1");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600B67D RID: 46717 RVA: 0x00494994 File Offset: 0x00492B94
		private static string GetPowerAppRuntimeUrl(Guid appId, PowerAppUtilities.UrlOptions urlOptions)
		{
			ULS.SendTraceTag(18391455U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "AppRuntimeUrl: app-id=" + appId.ToString("D").ToLower());
			string text;
			if (urlOptions.VisualizationAppTarget == SPVisualizationAppTarget.Browser)
			{
				if (urlOptions.TestEnvironment)
				{
					ULS.SendTraceTag(18429404U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "AppRuntimeUrl: building browser test environment runtime URL for appId =" + appId.ToString("D").ToLower());
					text = "https://tip1.web.powerapps.com/apps/{0}?source=sharepoint";
				}
				else
				{
					ULS.SendTraceTag(18429405U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "AppRuntimeUrl: building browser production environment runtime URL for appId =" + appId.ToString("D").ToLower());
					text = "https://web.powerapps.com/apps/{0}?source=sharepoint";
				}
			}
			else
			{
				if (urlOptions.VisualizationAppTarget != SPVisualizationAppTarget.RichClient)
				{
					ULS.SendTraceTag(18748759U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "AppDesignUrl: unknown Visualization App Target type, defaulting to RichClient. Passed in visualization type: " + urlOptions.VisualizationAppTarget.ToString());
				}
				ULS.SendTraceTag(18429406U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "AppRuntimeUrl: building client app runtime URL for appId =" + appId.ToString("D").ToLower());
				text = "ms-apps:///providers/Microsoft.PowerApps/apps/{0}";
			}
			return string.Format(CultureInfo.InvariantCulture, text, new object[] { appId.ToString("D").ToLower() });
		}

		// Token: 0x0600B67E RID: 46718 RVA: 0x00494ADC File Offset: 0x00492CDC
		private static void GetMappedAppHelper(SPView appView, PowerAppUtilities.UrlOptions urlOptions)
		{
			ULS.SendTraceTag(18391456U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetMappedApp start for view " + appView.ID.ToString("D").ToLower());
			Guid id = appView.VisualizationInfo.VisualizationAppInfo.Id;
			ULS.SendTraceTag(18391457U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetMappedApp app-id=" + id.ToString("D").ToLower());
			string powerAppRuntimeUrl = PowerAppUtilities.GetPowerAppRuntimeUrl(id, urlOptions);
			ULS.SendTraceTag(18391459U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetMappedApp New RuntimeUrl for app-id=" + id.ToString("D").ToLower() + " is " + powerAppRuntimeUrl);
			string powerAppDesignUrl = PowerAppUtilities.GetPowerAppDesignUrl(appView.ParentList, appView, id, urlOptions);
			ULS.SendTraceTag(18391490U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetMappedApp New DesignUrl for app-id=" + id.ToString("D").ToLower() + " is " + powerAppDesignUrl);
			appView.VisualizationInfo = PowerAppUtilities.CreateVisualization(appView, appView.VisualizationInfo.VisualizationAppInfo.Id, urlOptions, PowerAppUtilities.CreateUri(powerAppDesignUrl), PowerAppUtilities.CreateUri(powerAppRuntimeUrl));
			ULS.SendTraceTag(18391494U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetMappedApp end for view " + appView.ID.ToString("D").ToLower());
		}

		// Token: 0x0600B67F RID: 46719 RVA: 0x00494C34 File Offset: 0x00492E34
		private static SPView ChangeAppViewPublishedState(SPList list, Guid appId, bool shouldBePublished, PowerAppUtilities.UrlOptions urlOptions)
		{
			ULS.SendTraceTag(18391495U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ChangeAppViewPublishedState start for view with app-id=" + appId.ToString("D").ToLower());
			SPView spview = null;
			SPView spview3;
			if (!SPKillSwitch.IsActivated(PowerAppUtilities.FindAppViewByVisibilityKillSwitchId, "12/14/2016", "Filter by public or private PowerApp views"))
			{
				SPView spview2 = PowerAppUtilities.FindAppView(list.Views, appId, !shouldBePublished);
				if (spview2 != null)
				{
					ULS.SendTraceTag(20992728U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ChangeAppViewPublishedState() : Found an already existing {0} view with id {1}. Another app view with the same level of visibility and appId cannot exist.", new object[]
					{
						shouldBePublished ? "public" : "private",
						appId.ToString("D").ToLower()
					});
					throw new InvalidOperationException();
				}
				spview3 = PowerAppUtilities.FindAppView(list.Views, appId, shouldBePublished);
			}
			else
			{
				spview3 = PowerAppUtilities.FindAppView(list.Views, appId);
			}
			if (spview3 != null)
			{
				ULS.SendTraceTag(18391496U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ChangeAppViewPublishedState found view for app-id=" + appId.ToString("D").ToLower() + ". View id is " + spview3.ID.ToString("D").ToLower());
				if (spview3.PersonalView == shouldBePublished)
				{
					ULS.SendTraceTag(18391497U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ChangeAppViewPublishedState need to clone view for app-id=" + appId.ToString("D").ToLower());
					SPAppViewCreationInfo spappViewCreationInfo = new SPAppViewCreationInfo();
					spappViewCreationInfo.Title = spview3.Title;
					if (!SPKillSwitch.IsActivated(PowerAppUtilities.CreateAppViewWithVisibilityKillSwitchId, "12/14/2016", "Create public or private PowerApp views"))
					{
						spappViewCreationInfo.IsPrivate = !shouldBePublished;
						spview = PowerAppUtilities.CreateAppViewHelper(list, spappViewCreationInfo, urlOptions, spview3.VisualizationInfo);
					}
					else
					{
						spview = PowerAppUtilities.CreateAppViewHelper(list, spappViewCreationInfo, !shouldBePublished, urlOptions, spview3.VisualizationInfo);
					}
					if (spview == null)
					{
						ULS.SendTraceTag(18391499U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ChangeAppViewPublishedState couldn't create the new view for app-id=" + appId.ToString("D").ToLower() + ". Will not delete the old view.");
						throw new InvalidOperationException();
					}
					ULS.SendTraceTag(18391498U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, string.Concat(new object[]
					{
						"ChangeAppViewPublishedState new view cloned for app-id=",
						appId.ToString("D").ToLower(),
						". New View id is ",
						spview.ID
					}));
					spview3.Delete();
				}
				else
				{
					spview = spview3;
				}
			}
			ULS.SendTraceTag(18391500U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ChangeAppViewPublishedState end for view with app-id=" + appId.ToString("D").ToLower());
			return spview;
		}

		// Token: 0x0600B680 RID: 46720 RVA: 0x00494EAC File Offset: 0x004930AC
		private static SPVisualization CreateVisualization(SPView view, Guid id, PowerAppUtilities.UrlOptions urlOptions, Uri designUri = null, Uri runtimeUri = null)
		{
			return new SPVisualization
			{
				VisualizationType = SPVisualizationType.VisualizationApp,
				VisualizationAppInfo = new SPVisualizationAppInfo(),
				VisualizationAppInfo = 
				{
					Id = id,
					DesignUri = (designUri ?? PowerAppUtilities.CreateUri(PowerAppUtilities.GetPowerAppDesignUrl(view.ParentList, view, id, urlOptions))),
					RuntimeUri = runtimeUri
				}
			};
		}

		// Token: 0x0600B681 RID: 46721 RVA: 0x00494F10 File Offset: 0x00493110
		private static Uri CreateUri(string url)
		{
			Uri uri = new Uri(url);
			if (!SPKillSwitch.IsActivated(PowerAppUtilities.ProperlyEncodeUrlInQueryString, "9/11/2017", "STS_Properly_Encode_Urls_In_QueryString_For_Uri_Output"))
			{
				UriBuilder uriBuilder = new UriBuilder(url);
				NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
				foreach (string text in nameValueCollection.AllKeys)
				{
					nameValueCollection[text] = SPHttpUtility.UrlKeyValueEncode(nameValueCollection[text]);
				}
				uriBuilder.Query = nameValueCollection.ToString();
				uri = uriBuilder.Uri;
			}
			return uri;
		}

		// Token: 0x0600B682 RID: 46722 RVA: 0x00494F98 File Offset: 0x00493198
		private static string GetFormAppName(SPList list)
		{
			string text = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("PowerAppsForms_DefaultName", new object[0]), new object[]
			{
				list.Title,
				list.ParentWeb.Title
			});
			SPVisualizationAppSynchronizationResult spvisualizationAppSynchronizationResult = new SPVisualizationAppSynchronizationResult();
			ResourceProviderSyncUtility.ValidateAppName(spvisualizationAppSynchronizationResult, list, text);
			if (spvisualizationAppSynchronizationResult.SynchronizationStatus != SPVisualizationAppSynchronizationStatus.Success)
			{
				ULS.SendTraceTag(24479375U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "PowerAppUtilities.GetFormAppName: Form name '", new object[] { text, "'was invalid. Will generate one using ID instead." });
				text = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("PowerAppsForms_NameFromId", new object[0]), new object[] { list.ID });
			}
			return text;
		}

		// Token: 0x04006B27 RID: 27431
		private static readonly Guid CreateAppViewWithVisibilityKillSwitchId = new Guid("A4A0BC5F-AEEB-46F6-993A-9D1889D698A8");

		// Token: 0x04006B28 RID: 27432
		private static readonly string CreateFormAction = "sp-new-formdata";

		// Token: 0x04006B29 RID: 27433
		private static readonly Guid AppViewAvoidThrottleKillSwitchId = new Guid("5F88A42E-E12A-49EE-B8F3-D48F9FCDD2C8");

		// Token: 0x04006B2A RID: 27434
		private static readonly Guid FindAppViewByVisibilityKillSwitchId = new Guid("F7D26AE1-8992-4D40-AA16-384DFFCCB8A4");

		// Token: 0x04006B2B RID: 27435
		private static readonly Guid ProperlyEncodeUrlInQueryString = new Guid("0DB33C4F-7B9B-4191-9155-D521971AA308");

		// Token: 0x020011D9 RID: 4569
		private class UrlOptions
		{
			// Token: 0x170036F4 RID: 14068
			// (get) Token: 0x0600B684 RID: 46724 RVA: 0x004950A7 File Offset: 0x004932A7
			// (set) Token: 0x0600B685 RID: 46725 RVA: 0x004950AF File Offset: 0x004932AF
			public SPVisualizationAppTarget VisualizationAppTarget { get; set; }

			// Token: 0x170036F5 RID: 14069
			// (get) Token: 0x0600B686 RID: 46726 RVA: 0x004950B8 File Offset: 0x004932B8
			// (set) Token: 0x0600B687 RID: 46727 RVA: 0x004950C0 File Offset: 0x004932C0
			public Guid TenantId { get; set; }

			// Token: 0x170036F6 RID: 14070
			// (get) Token: 0x0600B688 RID: 46728 RVA: 0x004950C9 File Offset: 0x004932C9
			// (set) Token: 0x0600B689 RID: 46729 RVA: 0x004950D1 File Offset: 0x004932D1
			public bool TestEnvironment { get; set; }
		}
	}
}
