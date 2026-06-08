using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal static class PowerAppUtilities
{
	private class UrlOptions
	{
		public SPVisualizationAppTarget VisualizationAppTarget { get; set; }

		public Guid TenantId { get; set; }

		public bool TestEnvironment { get; set; }
	}

	private static readonly Guid CreateAppViewWithVisibilityKillSwitchId = new Guid("A4A0BC5F-AEEB-46F6-993A-9D1889D698A8");

	private static readonly string CreateFormAction = "sp-new-formdata";

	private static readonly Guid AppViewAvoidThrottleKillSwitchId = new Guid("5F88A42E-E12A-49EE-B8F3-D48F9FCDD2C8");

	private static readonly Guid FindAppViewByVisibilityKillSwitchId = new Guid("F7D26AE1-8992-4D40-AA16-384DFFCCB8A4");

	private static readonly Guid ProperlyEncodeUrlInQueryString = new Guid("0DB33C4F-7B9B-4191-9155-D521971AA308");

	public static SPView CreateAppView(SPList list, SPAppViewCreationInfo appViewCreationInfo, bool personalView, SPVisualizationAppTarget visualizationAppTarget)
	{
		appViewCreationInfo.IsPrivate = personalView;
		return CreateAppView(list, appViewCreationInfo, visualizationAppTarget);
	}

	public static SPView CreateAppView(SPList list, SPAppViewCreationInfo appViewCreationInfo, SPVisualizationAppTarget visualizationAppTarget)
	{
		SPView sPView = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CreateAppView", TaggingUtilities.ReserveTag(18391390u), TaggingUtilities.ReserveTag(18391391u), TaggingUtilities.ReserveTag(18391392u));
		try
		{
			sPView = CreateAppViewHelper(list, appViewCreationInfo, CreateUrlOptions(list, visualizationAppTarget));
			sPReliabilityMonitor.Success();
			return sPView;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(18391393u, ULSCat.msoulscat_WSS_General, ex);
			throw;
		}
	}

	public static SPVisualizationAppSynchronizationResult GetMappedApp(SPList list, Guid appId, SPVisualizationAppTarget visualizationAppTarget)
	{
		SPVisualizationAppSynchronizationResult sPVisualizationAppSynchronizationResult = new SPVisualizationAppSynchronizationResult();
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetMappedApp", TaggingUtilities.ReserveTag(18391394u), TaggingUtilities.ReserveTag(18391395u), TaggingUtilities.ReserveTag(18391424u));
		try
		{
			ULS.SendTraceTag(18391425u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Looking for app view for appId " + appId.ToString("B").ToLower() + "...");
			bool flag = false;
			if (!SPKillSwitch.IsActivated(FindAppViewByVisibilityKillSwitchId, "12/14/2016", "Filter by public or private PowerApp views"))
			{
				List<SPView> list2 = FindAppViews(list.Views, appId);
				flag = list2 != null && list2.Count > 0;
				foreach (SPView item in list2)
				{
					GetMappedAppHelper(item, CreateUrlOptions(list, visualizationAppTarget));
					sPVisualizationAppSynchronizationResult.AppMappedViews.Add(item);
				}
			}
			else
			{
				SPView sPView = FindAppView(list.Views, appId);
				if (sPView != null)
				{
					flag = true;
					GetMappedAppHelper(sPView, CreateUrlOptions(list, visualizationAppTarget));
					sPVisualizationAppSynchronizationResult.AppMappedViews.Add(sPView);
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(18391426u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Found it.");
			}
			else
			{
				ULS.SendTraceTag(18391427u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Did not find it.");
			}
			ULS.SendTraceTag(18748753u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Syncing app info for appId: " + appId.ToString("B").ToLower());
			ResourceProviderSyncUtility.SyncAppInfo(sPVisualizationAppSynchronizationResult, list, appId);
			ULS.SendTraceTag(18748754u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Sync complete for appId: " + appId.ToString("B").ToLower());
			sPReliabilityMonitor.Success();
			return sPVisualizationAppSynchronizationResult;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(18391428u, ULSCat.msoulscat_WSS_General, ex);
			throw;
		}
	}

	public static SPVisualizationAppSynchronizationResult GetMappedApps(SPList list, SPVisualizationAppTarget visualizationAppTarget)
	{
		SPVisualizationAppSynchronizationResult sPVisualizationAppSynchronizationResult = new SPVisualizationAppSynchronizationResult();
		List<SPView> list2 = new List<SPView>();
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetMappedApps", TaggingUtilities.ReserveTag(18391429u), TaggingUtilities.ReserveTag(18391430u), TaggingUtilities.ReserveTag(18391431u));
		try
		{
			foreach (SPView view in list.Views)
			{
				ULS.SendTraceTag(18391432u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Checking if view '" + view.Title + "' of list " + list.ID.ToString("B").ToLower() + " is an App View");
				if (IsValidAppView(view))
				{
					ULS.SendTraceTag(18391433u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "It is an App view, ensuring it is up to date.");
					list2.Add(view);
				}
				else
				{
					ULS.SendTraceTag(18391434u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "It is not an App view, nothing to do here.");
				}
			}
			int count = list2.Count;
			ULS.SendTraceTag(18748755u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Mapped view count: " + count.ToString(CultureInfo.InvariantCulture));
			if (count > 0)
			{
				foreach (SPView item in list2)
				{
					GetMappedAppHelper(item, CreateUrlOptions(list, visualizationAppTarget));
					sPVisualizationAppSynchronizationResult.AppMappedViews.Add(item);
				}
			}
			ULS.SendTraceTag(18748756u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Syncing app info from the RP.");
			ResourceProviderSyncUtility.SyncAppsInfo(sPVisualizationAppSynchronizationResult, list);
			ULS.SendTraceTag(18748757u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Done syncing app info from the RP.");
			sPReliabilityMonitor.Success();
			return sPVisualizationAppSynchronizationResult;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(18391435u, ULSCat.msoulscat_WSS_General, ex);
			throw;
		}
	}

	public static SPView PublishAppView(SPList list, Guid appId, SPVisualizationAppTarget visualizationAppTarget)
	{
		SPView sPView = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PublishAppView", TaggingUtilities.ReserveTag(18391436u), TaggingUtilities.ReserveTag(18391437u), TaggingUtilities.ReserveTag(18391438u));
		try
		{
			sPView = ChangeAppViewPublishedState(list, appId, shouldBePublished: true, CreateUrlOptions(list, visualizationAppTarget));
			sPReliabilityMonitor.Success();
			return sPView;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(18391439u, ULSCat.msoulscat_WSS_General, ex);
			throw;
		}
	}

	public static SPView UnpublishAppView(SPList list, Guid appId, SPVisualizationAppTarget visualizationAppTarget)
	{
		SPView sPView = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("UnpublishAppView", TaggingUtilities.ReserveTag(18391440u), TaggingUtilities.ReserveTag(18391441u), TaggingUtilities.ReserveTag(18391442u));
		try
		{
			sPView = ChangeAppViewPublishedState(list, appId, shouldBePublished: false, CreateUrlOptions(list, visualizationAppTarget));
			sPReliabilityMonitor.Success();
			return sPView;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(18391443u, ULSCat.msoulscat_WSS_General, ex);
			throw;
		}
	}

	internal static string GetPowerAppFormDesignUrl(SPList list, SPVisualizationAppTarget visualizationAppTarget)
	{
		UrlOptions urlOptions = CreateUrlOptions(list, visualizationAppTarget);
		string text = null;
		if (urlOptions.VisualizationAppTarget == SPVisualizationAppTarget.Browser)
		{
			if (urlOptions.TestEnvironment)
			{
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerAppsAndAndProcessSimpleDevEnvironment))
				{
					ULS.SendTraceTag(36767255u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetPowerAppFormDesignUrl: building browser development environment design URL");
					text = "https://test.create.powerapps.com/studio/";
				}
				else
				{
					ULS.SendTraceTag(22561247u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetPowerAppFormDesignUrl: building browser test environment design URL");
					text = "https://int.create.powerapps.com/studio/";
				}
			}
			else
			{
				ULS.SendTraceTag(22561248u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetPowerAppFormDesignUrl: building browser production environment design URL");
				text = "https://create.powerapps.com/studio/";
			}
			text += "#";
			IPowerAppsFormInfo powerAppsFormData = SPFormsCustomization.GetPowerAppsFormData(list, noThrow: true);
			StringBuilder stringBuilder = new StringBuilder();
			if (powerAppsFormData != null && !string.IsNullOrEmpty(powerAppsFormData.AppId))
			{
				ULS.SendTraceTag(22561249u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AppFormDesignUrl: building edit existing form app url: {0}", powerAppsFormData.AppId);
				stringBuilder.Append(text);
				stringBuilder.Append("action=sp-edit-formdata");
				stringBuilder.Append("&app-id=" + powerAppsFormData.AppId);
			}
			else
			{
				ULS.SendTraceTag(22561250u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AppFormDesignUrl: building create new form app url.");
				stringBuilder.Append(GetPowerAppsDesignUrlCommon(list, urlOptions, text, CreateFormAction));
				stringBuilder.Append("&list-url=" + HttpUtility.UrlEncode(SPUtility.GetFullUrl(list.ParentWeb.Site, list.DefaultViewUrl)));
				stringBuilder.Append("&app-name=" + HttpUtility.UrlEncode(GetFormAppName(list)));
			}
			return stringBuilder.ToString();
		}
		throw new NotImplementedException();
	}

	internal static Guid GetTenantId(SPList list)
	{
		Guid result = Guid.Empty;
		ULS.SendTraceTag(18429395u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetTenantId: start");
		SPSiteSubscription siteSubscription = list.ParentWeb.Site.SiteSubscription;
		if (siteSubscription != null)
		{
			ULS.SendTraceTag(18429396u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetTenantId: found a subscription");
			using SPTenantStore sPTenantStore = SPTenantStore.LoadFromSiteSubscriptionId(siteSubscription.Id.Id, useTenantStoreCache: true);
			if (sPTenantStore != null)
			{
				ULS.SendTraceTag(18429397u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetTenantId: found a tenant store");
				if (sPTenantStore.CompanyId != Guid.Empty)
				{
					result = sPTenantStore.CompanyId;
					ULS.SendTraceTag(18429398u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetTenantId: found a company id - " + result.ToString("D").ToLower());
				}
			}
			else
			{
				result = siteSubscription.Id.Id;
				ULS.SendTraceTag(18429399u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetTenantId: using subscription id - " + result.ToString("D").ToLower());
			}
		}
		ULS.SendTraceTag(18429400u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetTenantId: end");
		return result;
	}

	private static UrlOptions CreateUrlOptions(SPList list, SPVisualizationAppTarget visualizationAppTarget)
	{
		UrlOptions urlOptions = new UrlOptions();
		urlOptions.VisualizationAppTarget = visualizationAppTarget;
		urlOptions.TenantId = GetTenantId(list);
		urlOptions.TestEnvironment = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerAppsAndAndProcessSimpleTestEnvironment);
		return urlOptions;
	}

	private static SPView CreateAppViewHelper(SPList list, SPAppViewCreationInfo appViewCreationInfo, bool personalView, UrlOptions urlOptions, SPVisualization visualizationInfo = null)
	{
		appViewCreationInfo.IsPrivate = personalView;
		return CreateAppViewHelper(list, appViewCreationInfo, urlOptions, visualizationInfo);
	}

	private static SPView CreateAppViewHelper(SPList list, SPAppViewCreationInfo appViewCreationInfo, UrlOptions urlOptions, SPVisualization visualizationInfo = null)
	{
		if (!SPKillSwitch.IsActivated(FindAppViewByVisibilityKillSwitchId, "12/14/2016", "Filter by public or private PowerApp views") && appViewCreationInfo.AppId != Guid.Empty)
		{
			SPView sPView = FindAppView(list.Views, appViewCreationInfo.AppId, appViewCreationInfo.IsPrivate);
			if (sPView != null)
			{
				ULS.SendTraceTag(20992725u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "CreateAppViewHelper() : Found an already existing {0} view with id {1}. Cannot create another {0} app view of the same ID.", appViewCreationInfo.IsPrivate ? "private" : "public", appViewCreationInfo.AppId.ToString("D").ToLower());
				throw new InvalidOperationException();
			}
		}
		SPView sPView2 = list.Views.Add(appViewCreationInfo.Title, null, null, 1u, bPaged: false, bMakeViewDefault: false, SPViewCollection.SPViewType.Html, appViewCreationInfo.IsPrivate);
		if (visualizationInfo != null)
		{
			ULS.SendTraceTag(18391444u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Using passed in visualization info.");
			sPView2.VisualizationInfo = visualizationInfo;
		}
		else
		{
			ULS.SendTraceTag(18391445u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Creating new visualization info.");
			Guid guid = appViewCreationInfo.AppId;
			if (guid == Guid.Empty)
			{
				guid = Guid.NewGuid();
			}
			SPVisualization visualizationInfo2 = CreateVisualization(sPView2, guid, urlOptions);
			sPView2.VisualizationInfo = visualizationInfo2;
		}
		sPView2.Hidden = true;
		if (!SPKillSwitch.IsActivated(AppViewAvoidThrottleKillSwitchId, "7/19/2016", "Avoid list item throttling for PowerApp views"))
		{
			sPView2.Scope = SPViewScope.Recursive;
		}
		ULS.SendTraceTag(18391446u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Updating the view.");
		sPView2.Update();
		return sPView2;
	}

	private static SPView FindAppView(SPViewCollection views, Guid appId)
	{
		return FindAppView(views, appId, isPrivate: false);
	}

	private static SPView FindAppView(SPViewCollection views, Guid appId, bool isPrivate)
	{
		SPView result = null;
		List<SPView> list = FindAppViews(views, appId);
		if (!SPKillSwitch.IsActivated(FindAppViewByVisibilityKillSwitchId, "12/14/2016", "Filter by public or private PowerApp views"))
		{
			foreach (SPView item in list)
			{
				if (item.PersonalView == isPrivate)
				{
					ULS.SendTraceTag(20992726u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "FindAppView() : Found {0} view with id {1}", isPrivate ? "private" : "public", item.ID.ToString("D").ToLower() + ".");
					result = item;
					break;
				}
			}
		}
		else if (list.Count > 0)
		{
			result = list[0];
		}
		return result;
	}

	private static List<SPView> FindAppViews(SPViewCollection views, Guid appId)
	{
		List<SPView> list = new List<SPView>();
		ULS.SendTraceTag(18391447u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Looking for appView with app id " + appId.ToString("D").ToLower() + ".");
		foreach (SPView view in views)
		{
			if (IsValidAppView(view) && view.VisualizationInfo.VisualizationAppInfo.Id == appId)
			{
				if (SPKillSwitch.IsActivated(FindAppViewByVisibilityKillSwitchId, "12/14/2016", "Filter by public or private PowerApp views"))
				{
					ULS.SendTraceTag(18391448u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "FindAppView() : Found view with id " + view.ID.ToString("D").ToLower() + ".");
					list.Add(view);
					break;
				}
				ULS.SendTraceTag(20992727u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "FindAppViews() : Found matching view (by appId) with view id {0}", view.ID.ToString("D").ToLower() + ".");
				list.Add(view);
			}
		}
		if (list == null)
		{
			ULS.SendTraceTag(18391449u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Did not find a corresponding view.");
		}
		return list;
	}

	private static bool IsValidAppView(SPView view)
	{
		if (view.VisualizationInfo != null && view.VisualizationInfo.VisualizationType == SPVisualizationType.VisualizationApp && view.VisualizationInfo.VisualizationAppInfo != null)
		{
			return view.VisualizationInfo.VisualizationAppInfo.Id != Guid.Empty;
		}
		return false;
	}

	private static string GetPowerAppDesignUrl(SPList list, SPView view, Guid appId, UrlOptions urlOptions)
	{
		ULS.SendTraceTag(22561251u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetPowerAppDesignUrl: view-id=" + view.ID.ToString("D").ToLower());
		ULS.SendTraceTag(22561280u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetPowerAppDesignUrl: app-id=" + appId.ToString("D").ToLower());
		string text = null;
		if (urlOptions.VisualizationAppTarget == SPVisualizationAppTarget.Browser)
		{
			if (urlOptions.TestEnvironment)
			{
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerAppsAndAndProcessSimpleDevEnvironment))
				{
					ULS.SendTraceTag(36767256u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetPowerAppDesignUrl: building browser development environment design URL for appId =" + appId.ToString("D").ToLower());
					text = "https://test.create.powerapps.com/api/start";
				}
				else
				{
					ULS.SendTraceTag(22561281u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetPowerAppDesignUrl: building browser test environment design URL for appId =" + appId.ToString("D").ToLower());
					text = "https://int.create.powerapps.com/api/start";
				}
			}
			else
			{
				ULS.SendTraceTag(22561282u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AppDesignUrl: building browser production environment design URL for appId =" + appId.ToString("D").ToLower());
				text = "https://create.powerapps.com/api/start";
			}
		}
		else
		{
			if (urlOptions.VisualizationAppTarget != SPVisualizationAppTarget.RichClient)
			{
				ULS.SendTraceTag(22561283u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AppDesignUrl: unknown Visualization App Target type, defaulting to RichClient. Passed in visualization type: " + urlOptions.VisualizationAppTarget);
			}
			ULS.SendTraceTag(22561284u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AppDesignUrl: building client app design URL for appId =" + appId.ToString("D").ToLower());
			text = "ms-apps:///app-from-sharepoint";
		}
		text += "?";
		StringBuilder stringBuilder = new StringBuilder(GetPowerAppsDesignUrlCommon(list, urlOptions, text, "sp-new-data"));
		stringBuilder.Append("&view-id=" + view.ID.ToString("D").ToLower());
		stringBuilder.Append("&app-name=" + HttpUtility.UrlEncode(view.Title));
		stringBuilder.Append("&app-id=" + HttpUtility.UrlEncode(appId.ToString("D").ToLower()));
		return stringBuilder.ToString();
	}

	private static string GetPowerAppsDesignUrlCommon(SPList list, UrlOptions urlOptions, string serviceUrl, string action)
	{
		ULS.SendTraceTag(22561285u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Crafting an App Design Url.");
		ULS.SendTraceTag(22561286u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "AppDesignUrl: tenant-id=" + urlOptions.TenantId.ToString("D").ToLower());
		ULS.SendTraceTag(22561287u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "AppDesignUrl: list-id=" + list.ID.ToString("D").ToLower());
		StringBuilder stringBuilder = new StringBuilder(serviceUrl);
		stringBuilder.Append("action=" + action);
		stringBuilder.Append("&tenant-id=" + urlOptions.TenantId.ToString("D").ToLower());
		stringBuilder.Append("&site-id=" + HttpUtility.UrlEncode(list.ParentWeb.Url.ToString()));
		stringBuilder.Append("&list-id=" + list.ID.ToString("D").ToLower());
		if ((!(action == CreateFormAction) || (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerAppsAndAndProcessSimpleDevEnvironment))) && urlOptions.TestEnvironment && urlOptions.VisualizationAppTarget == SPVisualizationAppTarget.Browser)
		{
			stringBuilder.Append("&portal=tip1");
		}
		return stringBuilder.ToString();
	}

	private static string GetPowerAppRuntimeUrl(Guid appId, UrlOptions urlOptions)
	{
		string text = null;
		ULS.SendTraceTag(18391455u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "AppRuntimeUrl: app-id=" + appId.ToString("D").ToLower());
		string text2 = null;
		if (urlOptions.VisualizationAppTarget == SPVisualizationAppTarget.Browser)
		{
			if (urlOptions.TestEnvironment)
			{
				ULS.SendTraceTag(18429404u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "AppRuntimeUrl: building browser test environment runtime URL for appId =" + appId.ToString("D").ToLower());
				text2 = "https://tip1.web.powerapps.com/apps/{0}?source=sharepoint";
			}
			else
			{
				ULS.SendTraceTag(18429405u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "AppRuntimeUrl: building browser production environment runtime URL for appId =" + appId.ToString("D").ToLower());
				text2 = "https://web.powerapps.com/apps/{0}?source=sharepoint";
			}
		}
		else
		{
			if (urlOptions.VisualizationAppTarget != SPVisualizationAppTarget.RichClient)
			{
				ULS.SendTraceTag(18748759u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "AppDesignUrl: unknown Visualization App Target type, defaulting to RichClient. Passed in visualization type: " + urlOptions.VisualizationAppTarget);
			}
			ULS.SendTraceTag(18429406u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "AppRuntimeUrl: building client app runtime URL for appId =" + appId.ToString("D").ToLower());
			text2 = "ms-apps:///providers/Microsoft.PowerApps/apps/{0}";
		}
		return string.Format(CultureInfo.InvariantCulture, text2, new object[1] { appId.ToString("D").ToLower() });
	}

	private static void GetMappedAppHelper(SPView appView, UrlOptions urlOptions)
	{
		ULS.SendTraceTag(18391456u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetMappedApp start for view " + appView.ID.ToString("D").ToLower());
		Guid id = appView.VisualizationInfo.VisualizationAppInfo.Id;
		ULS.SendTraceTag(18391457u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetMappedApp app-id=" + id.ToString("D").ToLower());
		string powerAppRuntimeUrl = GetPowerAppRuntimeUrl(id, urlOptions);
		ULS.SendTraceTag(18391459u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetMappedApp New RuntimeUrl for app-id=" + id.ToString("D").ToLower() + " is " + powerAppRuntimeUrl);
		string powerAppDesignUrl = GetPowerAppDesignUrl(appView.ParentList, appView, id, urlOptions);
		ULS.SendTraceTag(18391490u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetMappedApp New DesignUrl for app-id=" + id.ToString("D").ToLower() + " is " + powerAppDesignUrl);
		appView.VisualizationInfo = CreateVisualization(appView, appView.VisualizationInfo.VisualizationAppInfo.Id, urlOptions, CreateUri(powerAppDesignUrl), CreateUri(powerAppRuntimeUrl));
		ULS.SendTraceTag(18391494u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetMappedApp end for view " + appView.ID.ToString("D").ToLower());
	}

	private static SPView ChangeAppViewPublishedState(SPList list, Guid appId, bool shouldBePublished, UrlOptions urlOptions)
	{
		ULS.SendTraceTag(18391495u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ChangeAppViewPublishedState start for view with app-id=" + appId.ToString("D").ToLower());
		SPView sPView = null;
		SPView sPView2 = null;
		if (!SPKillSwitch.IsActivated(FindAppViewByVisibilityKillSwitchId, "12/14/2016", "Filter by public or private PowerApp views"))
		{
			SPView sPView3 = FindAppView(list.Views, appId, !shouldBePublished);
			if (sPView3 != null)
			{
				ULS.SendTraceTag(20992728u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ChangeAppViewPublishedState() : Found an already existing {0} view with id {1}. Another app view with the same level of visibility and appId cannot exist.", shouldBePublished ? "public" : "private", appId.ToString("D").ToLower());
				throw new InvalidOperationException();
			}
			sPView2 = FindAppView(list.Views, appId, shouldBePublished);
		}
		else
		{
			sPView2 = FindAppView(list.Views, appId);
		}
		if (sPView2 != null)
		{
			ULS.SendTraceTag(18391496u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ChangeAppViewPublishedState found view for app-id=" + appId.ToString("D").ToLower() + ". View id is " + sPView2.ID.ToString("D").ToLower());
			if (sPView2.PersonalView == shouldBePublished)
			{
				ULS.SendTraceTag(18391497u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ChangeAppViewPublishedState need to clone view for app-id=" + appId.ToString("D").ToLower());
				SPAppViewCreationInfo sPAppViewCreationInfo = new SPAppViewCreationInfo();
				sPAppViewCreationInfo.Title = sPView2.Title;
				if (!SPKillSwitch.IsActivated(CreateAppViewWithVisibilityKillSwitchId, "12/14/2016", "Create public or private PowerApp views"))
				{
					sPAppViewCreationInfo.IsPrivate = !shouldBePublished;
					sPView = CreateAppViewHelper(list, sPAppViewCreationInfo, urlOptions, sPView2.VisualizationInfo);
				}
				else
				{
					sPView = CreateAppViewHelper(list, sPAppViewCreationInfo, !shouldBePublished, urlOptions, sPView2.VisualizationInfo);
				}
				if (sPView == null)
				{
					ULS.SendTraceTag(18391499u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ChangeAppViewPublishedState couldn't create the new view for app-id=" + appId.ToString("D").ToLower() + ". Will not delete the old view.");
					throw new InvalidOperationException();
				}
				ULS.SendTraceTag(18391498u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ChangeAppViewPublishedState new view cloned for app-id=" + appId.ToString("D").ToLower() + ". New View id is " + sPView.ID);
				sPView2.Delete();
			}
			else
			{
				sPView = sPView2;
			}
		}
		ULS.SendTraceTag(18391500u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ChangeAppViewPublishedState end for view with app-id=" + appId.ToString("D").ToLower());
		return sPView;
	}

	private static SPVisualization CreateVisualization(SPView view, Guid id, UrlOptions urlOptions, Uri designUri = null, Uri runtimeUri = null)
	{
		SPVisualization sPVisualization = new SPVisualization();
		sPVisualization.VisualizationType = SPVisualizationType.VisualizationApp;
		sPVisualization.VisualizationAppInfo = new SPVisualizationAppInfo();
		sPVisualization.VisualizationAppInfo.Id = id;
		sPVisualization.VisualizationAppInfo.DesignUri = designUri ?? CreateUri(GetPowerAppDesignUrl(view.ParentList, view, id, urlOptions));
		sPVisualization.VisualizationAppInfo.RuntimeUri = runtimeUri;
		return sPVisualization;
	}

	private static Uri CreateUri(string url)
	{
		Uri uri = new Uri(url);
		if (!SPKillSwitch.IsActivated(ProperlyEncodeUrlInQueryString, "9/11/2017", "STS_Properly_Encode_Urls_In_QueryString_For_Uri_Output"))
		{
			UriBuilder uriBuilder = new UriBuilder(url);
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
			string[] allKeys = nameValueCollection.AllKeys;
			foreach (string name in allKeys)
			{
				nameValueCollection[name] = SPHttpUtility.UrlKeyValueEncode(nameValueCollection[name]);
			}
			uriBuilder.Query = nameValueCollection.ToString();
			uri = uriBuilder.Uri;
		}
		return uri;
	}

	private static string GetFormAppName(SPList list)
	{
		string text = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("PowerAppsForms_DefaultName"), new object[2]
		{
			list.Title,
			list.ParentWeb.Title
		});
		SPVisualizationAppSynchronizationResult sPVisualizationAppSynchronizationResult = new SPVisualizationAppSynchronizationResult();
		ResourceProviderSyncUtility.ValidateAppName(sPVisualizationAppSynchronizationResult, list, text);
		if (sPVisualizationAppSynchronizationResult.SynchronizationStatus != SPVisualizationAppSynchronizationStatus.Success)
		{
			ULS.SendTraceTag(24479375u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "PowerAppUtilities.GetFormAppName: Form name '", text, "'was invalid. Will generate one using ID instead.");
			text = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("PowerAppsForms_NameFromId"), new object[1] { list.ID });
		}
		return text;
	}
}
