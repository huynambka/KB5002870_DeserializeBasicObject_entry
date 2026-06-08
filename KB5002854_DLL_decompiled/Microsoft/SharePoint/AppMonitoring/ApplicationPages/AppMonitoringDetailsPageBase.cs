using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.AppMonitoring.ApplicationPages;

public class AppMonitoringDetailsPageBase : AppMonitoringPageBase
{
	protected Guid appInstanceId;

	protected Guid appProductId;

	protected Guid tenantId;

	protected Guid siteId;

	protected Guid webId;

	protected Label appNameLabel;

	protected HyperLink appWebHyperLink;

	protected Label appPurchasedLicenses;

	protected Label appUsedLicenses;

	protected EncodedLiteral appErrorsSectionDuration;

	protected EncodedLiteral appErrorsSectionDurationRunTime;

	protected Label appInstallErrors72;

	protected Label appRuntimeErrors72;

	protected Label appUpgradeErrors72;

	protected Label appInstalledLocations;

	protected Label appInstalledEvents;

	protected Label appUninstalledEvents;

	protected Image launchesChartImage14Day;

	protected Image launchesChartImage1Year;

	protected Image launchesChartImage3Year;

	protected Image bcsCallsChartImage14Day;

	protected Image bcsCallsChartImage1Year;

	protected Image bcsCallsChartImage3Year;

	protected HyperLink appProfileHyperLink;

	protected Label appVersionProperties;

	protected Label appInstalledByProperties;

	protected Label appInstalledDateProperties;

	protected string installErrorTitle;

	protected string runtimeErrorTitle;

	protected string upgradeErrorTitle;

	internal AppMonPagesUtil.SearchServiceStatus servicesStatus;

	private bool shouldShowBCSGraphs;

	protected bool IsAnalyticsEnabled => servicesStatus == AppMonPagesUtil.SearchServiceStatus.SearchAndAnalytics;

	protected bool IsAppDetailsPage => !string.IsNullOrEmpty(((Page)(object)this).Request.QueryString["AppProductId"]);

	protected bool IsCCGApp => !string.IsNullOrEmpty(((Page)(object)this).Request.QueryString["isCCG"]);

	protected bool ShowGraphs { get; private set; }

	protected bool ShowBCSGraphs => shouldShowBCSGraphs;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (IsAppDetailsPage)
		{
			appProductId = AppMonPagesUtil.ProcessQueryStringGuidParameter(((Page)(object)this).Request, "AppProductId");
			ULS.SendTraceTag(18655372u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonitoringDetailsPageBase:OnLoad This is App Details Page");
			AppMonUtil.LogSQMData((SQMDP)10613);
		}
		else
		{
			appInstanceId = AppMonPagesUtil.ProcessQueryStringGuidParameter(((Page)(object)this).Request, "AppInstanceId");
			ULS.SendTraceTag(18655373u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonitoringDetailsPageBase:OnLoad This is AppInstance Details Page");
			AppMonUtil.LogSQMData((SQMDP)10614);
		}
		servicesStatus = AppMonPagesUtil.GetServicesStatus(((UnsecuredLayoutsPageBase)this).Site.ID);
		SetPageElements();
		SetPageStatusBar();
	}

	private static int GetThreeDaysCount(DateTime utcTimeNow, AnalyticsItemData appErrorsData)
	{
		int num = 0;
		if (appErrorsData != null)
		{
			for (int i = 0; i < 4; i++)
			{
				num += appErrorsData.GetHitCountForDay(utcTimeNow.AddDays(-i));
			}
		}
		return num;
	}

	private void SetPageElements()
	{
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Invalid comparison between Unknown and I4
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Invalid comparison between Unknown and I4
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Expected O, but got Unknown
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Invalid comparison between Unknown and I4
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Invalid comparison between Unknown and I4
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Invalid comparison between Unknown and I4
		DateTime utcNow = DateTime.UtcNow;
		AnalyticsItemData appLaunchesData = null;
		AnalyticsItemData val = null;
		bool isClientSideSolution = false;
		if (IsAppDetailsPage)
		{
			if (!IsAnalyticsEnabled)
			{
				return;
			}
			if (IsCCGApp)
			{
				ULS.SendTraceTag(18655374u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonitoringDetailsPageBase:SetPageElements This is CCGApp, set default License data");
				appNameLabel.Text = (string.IsNullOrEmpty(((Page)(object)this).Request.QueryString["appName"]) ? string.Empty : SPHttpUtility.HtmlEncode(SPHttpUtility.HtmlDecode(((Page)(object)this).Request.QueryString["appName"])));
				appPurchasedLicenses.Text = AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_licenseStrForCCGApps");
				appUsedLicenses.Text = AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_licenseStrForCCGApps");
			}
			else
			{
				ULS.SendTraceTag(18655375u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonitoringDetailsPageBase:SetPageElements this is non CCGApp, find License data");
				AggregateLicenseInfo appLiceseInfo = AppMonUtil.GetAppLiceseInfo(SPContext.Current.Web, tenantId, appProductId);
				if (appLiceseInfo != null)
				{
					appNameLabel.Text = SPHttpUtility.HtmlEncode(appLiceseInfo.AppName);
					appPurchasedLicenses.Text = ((appLiceseInfo.MaxUserCount != -1) ? SPHttpUtility.HtmlEncode(appLiceseInfo.MaxUserCount.ToString(CultureInfo.CurrentCulture)) : AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_licenseUnlimited"));
					appUsedLicenses.Text = ((appLiceseInfo.CurrentUserCount != -1) ? SPHttpUtility.HtmlEncode(appLiceseInfo.CurrentUserCount.ToString(CultureInfo.CurrentCulture)) : AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_licenseUnlimited"));
				}
			}
			List<Guid> list = new List<Guid>();
			list.Add(appProductId);
			((Literal)(object)appErrorsSectionDuration).Text = string.Format(CultureInfo.CurrentCulture, AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_errors_sectionduration"), new object[1] { 4 });
			ULS.SendTraceTag(18655376u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonitoringDetailsPageBase:SetPageElements Get ECM Errors data for App Product id");
			AnalyticsItemData appErrorsData = AppMonUtil.GetECMAnalyticsForApp(tenantId, (AppAnalyticsEventId)515, list)[0];
			AnalyticsItemData appErrorsData2 = AppMonUtil.GetECMAnalyticsForApp(tenantId, (AppAnalyticsEventId)516, list)[0];
			AnalyticsItemData appErrorsData3 = AppMonUtil.GetECMAnalyticsForApp(tenantId, (AppAnalyticsEventId)517, list)[0];
			appInstallErrors72.Text = GetThreeDaysCount(utcNow, appErrorsData).ToString(CultureInfo.CurrentCulture);
			appRuntimeErrors72.Text = GetThreeDaysCount(utcNow, appErrorsData2).ToString(CultureInfo.CurrentCulture);
			appUpgradeErrors72.Text = GetThreeDaysCount(utcNow, appErrorsData3).ToString(CultureInfo.CurrentCulture);
			ULS.SendTraceTag(18655377u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonitoringDetailsPageBase:SetPageElements Get ECM installed count data for App Product id");
			AnalyticsItemData val2 = AppMonUtil.GetECMAnalyticsForApp(tenantId, (AppAnalyticsEventId)512, list)[0];
			AnalyticsItemData val3 = AppMonUtil.GetECMAnalyticsForApp(tenantId, (AppAnalyticsEventId)513, list)[0];
			int num = ((val2 != null) ? val2.TotalHits : 0);
			int num2 = ((val3 != null) ? val3.TotalHits : 0);
			int num3 = ((num > num2) ? (num - num2) : 0);
			appInstalledEvents.Text = num.ToString(CultureInfo.CurrentCulture);
			appUninstalledEvents.Text = num2.ToString(CultureInfo.CurrentCulture);
			appInstalledLocations.Text = num3.ToString(CultureInfo.CurrentCulture);
			if (IsCCGApp && SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
			{
				SPAppMetadata corporateCatalogAppMetadata = AppMonUtil.GetCorporateCatalogAppMetadata(appProductId);
				isClientSideSolution = corporateCatalogAppMetadata != null && corporateCatalogAppMetadata.IsClientSideSolution;
			}
			if (!isClientSideSolution)
			{
				ULS.SendTraceTag(18655378u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonitoringDetailsPageBase:SetPageElements Get ECM Launches data for App Product id");
				appLaunchesData = AppMonUtil.GetECMAnalyticsForApp(tenantId, (AppAnalyticsEventId)514, list)[0];
				val = AppMonUtil.GetECMAnalyticsForApp(tenantId, (AppAnalyticsEventId)518, list)[0];
			}
		}
		else
		{
			SPAppInstance appInstance = AppMonPagesUtil.GetAppInstance(siteId, webId, appInstanceId);
			appNameLabel.Text = SPHttpUtility.HtmlEncode(appInstance.Title);
			if (((int)appInstance.App.Source == 2 && !AppMonUtil.IsCentralAdminContext) || (int)appInstance.App.Source == 1)
			{
				string appProfileUrl = AppMonPagesUtil.GetAppProfileUrl(appInstance);
				appProfileHyperLink.NavigateUrl = SPHttpUtility.UrlPathEncode(appProfileUrl, true, false);
			}
			else
			{
				appProfileHyperLink.Visible = false;
			}
			appVersionProperties.Text = appInstance.App.Version.ToString();
			string createdByName = string.Empty;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected O, but got Unknown
				//IL_0183: Unknown result type (might be due to invalid IL or missing references)
				//IL_011f: Unknown result type (might be due to invalid IL or missing references)
				SPSite val4 = new SPSite(siteId);
				try
				{
					SPWeb val5 = val4.OpenWeb(webId);
					try
					{
						if (!val5.Exists)
						{
							ULS.SendTraceTag(18655380u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)10, "AppMonitoringDetailsPageBase:SetPageElements AppWeb does not exists");
							throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppMonDetailsAppWebNotExists", new object[0]));
						}
						appWebHyperLink.Text = SPHttpUtility.HtmlEncode(val5.Title);
						appWebHyperLink.NavigateUrl = SPHttpUtility.UrlPathEncode(val5.Url, false, false);
						SPUser byIDNoThrow = val5.AllUsers.GetByIDNoThrow(appInstance.CreatorId);
						if (byIDNoThrow != null)
						{
							createdByName = SPHttpUtility.HtmlEncode(((SPPrincipal)byIDNoThrow).Name);
						}
						if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
						{
							try
							{
								isClientSideSolution = appInstance.GetAppDetails(val5).BasicDetails.IsClientSideSolution;
								return;
							}
							catch
							{
								ULS.SendTraceTag(18655379u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)10, "AppMonitoringDetailsPageBase:SetPageElements Can't access app metadata");
								isClientSideSolution = false;
								return;
							}
						}
					}
					finally
					{
						((IDisposable)val5)?.Dispose();
					}
				}
				catch (FileNotFoundException ex)
				{
					ULS.SendTraceTag(18655381u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)10, "AppMonitoringDetailsPageBase:SetPageElements AppWeb not found");
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppMonDetailsAppWebNotFound", new object[1] { webId.ToString() }), (Exception)ex);
				}
				finally
				{
					((IDisposable)val4)?.Dispose();
				}
			});
			appInstalledByProperties.Text = createdByName;
			appInstalledDateProperties.Text = SPUtility.FormatDateTime_Client(SPContext.Current.Web, appInstance.UtcCreationTime, (SPDateFormat)6);
			installErrorTitle = AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_appinstallerrors");
			upgradeErrorTitle = AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_appupgradeerrors");
			runtimeErrorTitle = AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_appruntimeerrors");
			ULS.SendTraceTag(18655382u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonitoringDetailsPageBase:SetPageElements Get Usage Errors data for App instance id");
			SPAppJobOperation lastJobOperation = appInstance.LastJobOperation;
			int num4 = 0;
			int num5 = 0;
			if ((int)lastJobOperation == 1 || (int)lastJobOperation == 2)
			{
				num4 = appInstance.GetErrorDetails().Count;
			}
			else if ((int)lastJobOperation == 3)
			{
				num5 = appInstance.GetErrorDetails().Count;
			}
			appInstallErrors72.Text = num4.ToString(CultureInfo.CurrentCulture);
			appUpgradeErrors72.Text = num5.ToString(CultureInfo.CurrentCulture);
			DateTime usageStartTime = AppMonPagesUtil.GetUsageStartTime(utcNow);
			appRuntimeErrors72.Text = AppMonUtil.CountAppInstanceUsageEntries(appInstanceId, (AppUsageEventId)4, usageStartTime, utcNow).ToString(CultureInfo.CurrentCulture);
			((Literal)(object)appErrorsSectionDurationRunTime).Text = string.Format(CultureInfo.CurrentCulture, AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_errors_sectionduration"), new object[1] { 4 });
			if (!IsAnalyticsEnabled)
			{
				return;
			}
			if (!isClientSideSolution)
			{
				List<Guid> list2 = new List<Guid>();
				list2.Add(appInstanceId);
				ULS.SendTraceTag(18655383u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonitoringDetailsPageBase:SetPageElements Get ECM launches data for App instance id");
				appLaunchesData = AppMonUtil.GetECMAnalyticsForAppInstance(siteId, (AppAnalyticsEventId)514, list2)[0];
				val = AppMonUtil.GetECMAnalyticsForAppInstance(siteId, (AppAnalyticsEventId)518, list2)[0];
			}
		}
		if (isClientSideSolution)
		{
			ShowGraphs = false;
			return;
		}
		ShowGraphs = true;
		PlotLaunchesGraph(appLaunchesData, utcNow);
		if (val != null)
		{
			PlotBCSCallsGraph(val, utcNow);
			shouldShowBCSGraphs = true;
		}
	}

	private void SetPageStatusBar()
	{
		if (IsAppDetailsPage)
		{
			if (servicesStatus == AppMonPagesUtil.SearchServiceStatus.None)
			{
				AppMonPagesUtil.RegisterStatusBarScript((Page)(object)this, isErrorStatus: true, AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "monitoredapps_search_error"));
			}
			else if (servicesStatus == AppMonPagesUtil.SearchServiceStatus.Search)
			{
				AppMonPagesUtil.RegisterStatusBarScript((Page)(object)this, isErrorStatus: true, AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "monitoredapps_analytics_error"));
			}
		}
		else if (servicesStatus == AppMonPagesUtil.SearchServiceStatus.None)
		{
			AppMonPagesUtil.RegisterStatusBarScript((Page)(object)this, isErrorStatus: false, AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appinstance_search_warning"));
		}
		else if (servicesStatus == AppMonPagesUtil.SearchServiceStatus.Search)
		{
			AppMonPagesUtil.RegisterStatusBarScript((Page)(object)this, isErrorStatus: false, AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appinstance_analytics_warning"));
		}
	}

	private void PlotLaunchesGraph(AnalyticsItemData appLaunchesData, DateTime utcTimeNow)
	{
		MakeChartData(appLaunchesData, utcTimeNow, isUniqueHits: false, out var data14Days, out var data1Year, out var data3Years);
		MakeChartData(appLaunchesData, utcTimeNow, isUniqueHits: true, out var data14Days2, out var data1Year2, out var data3Years2);
		string text = CombineData(data14Days);
		text = text + "|" + CombineData(data14Days2);
		launchesChartImage14Day.ImageUrl = SPHttpUtility.UrlPathEncode(SetChartImageUrl(AppMonPagesUtil.AppMonitoringChartType.Launches, AppMonPagesUtil.ChartDataViewRange.Days, text), false);
		string text2 = CombineData(data1Year);
		text2 = text2 + "|" + CombineData(data1Year2);
		launchesChartImage1Year.ImageUrl = SPHttpUtility.UrlPathEncode(SetChartImageUrl(AppMonPagesUtil.AppMonitoringChartType.Launches, AppMonPagesUtil.ChartDataViewRange.Months, text2), false);
		string text3 = CombineData(data3Years);
		text3 = text3 + "|" + CombineData(data3Years2);
		launchesChartImage3Year.ImageUrl = SPHttpUtility.UrlPathEncode(SetChartImageUrl(AppMonPagesUtil.AppMonitoringChartType.Launches, AppMonPagesUtil.ChartDataViewRange.Years, text3), false);
	}

	private void PlotBCSCallsGraph(AnalyticsItemData bcsCallsData, DateTime utcTimeNow)
	{
		MakeChartData(bcsCallsData, utcTimeNow, isUniqueHits: false, out var data14Days, out var data1Year, out var data3Years);
		string data = CombineData(data14Days);
		bcsCallsChartImage14Day.ImageUrl = SPHttpUtility.UrlPathEncode(SetChartImageUrl(AppMonPagesUtil.AppMonitoringChartType.BCSCalls, AppMonPagesUtil.ChartDataViewRange.Days, data), false);
		string data2 = CombineData(data1Year);
		bcsCallsChartImage1Year.ImageUrl = SPHttpUtility.UrlPathEncode(SetChartImageUrl(AppMonPagesUtil.AppMonitoringChartType.BCSCalls, AppMonPagesUtil.ChartDataViewRange.Months, data2), false);
		string data3 = CombineData(data3Years);
		bcsCallsChartImage3Year.ImageUrl = SPHttpUtility.UrlPathEncode(SetChartImageUrl(AppMonPagesUtil.AppMonitoringChartType.BCSCalls, AppMonPagesUtil.ChartDataViewRange.Years, data3), false);
	}

	private static void MakeChartData(AnalyticsItemData analyticsData, DateTime utcTimeNow, bool isUniqueHits, out int[] data14Days, out int[] data1Year, out int[] data3Years)
	{
		data14Days = new int[14];
		for (int i = 0; i < 14; i++)
		{
			data14Days[i] = ((analyticsData != null) ? ((!isUniqueHits) ? analyticsData.GetHitCountForDay(utcTimeNow.AddDays(i - 13)) : analyticsData.GetUniqueUsersCountForDay(utcTimeNow.AddDays(i - 13))) : 0);
		}
		data1Year = new int[12];
		for (int j = 0; j < 12; j++)
		{
			data1Year[j] = ((analyticsData != null) ? ((!isUniqueHits) ? analyticsData.GetHitCountForMonth(utcTimeNow.AddMonths(j - 11)) : analyticsData.GetUniqueUsersCountForMonth(utcTimeNow.AddMonths(j - 11))) : 0);
		}
		data3Years = new int[3];
		int month = utcTimeNow.Month;
		for (int k = 0; k < month; k++)
		{
			data3Years[2] += ((analyticsData != null) ? ((!isUniqueHits) ? analyticsData.GetHitCountForMonth(utcTimeNow.AddMonths(-k)) : analyticsData.GetUniqueUsersCountForMonth(utcTimeNow.AddMonths(-k))) : 0);
		}
		for (int l = 1; l < 3; l++)
		{
			for (int m = 0; m < 12; m++)
			{
				int months = -month - l * 12 + 12 - m;
				data3Years[2 - l] += ((analyticsData != null) ? ((!isUniqueHits) ? analyticsData.GetHitCountForMonth(utcTimeNow.AddMonths(months)) : analyticsData.GetUniqueUsersCountForMonth(utcTimeNow.AddMonths(months))) : 0);
			}
		}
	}

	private static string CombineData(int[] dataArray)
	{
		string text = string.Empty;
		for (int i = 0; i < dataArray.Length; i++)
		{
			text = text + dataArray[i] + "|";
		}
		return (!string.IsNullOrEmpty(text)) ? text.Remove(text.Length - 1, 1) : text;
	}

	private static string SetChartImageUrl(AppMonPagesUtil.AppMonitoringChartType chartType, AppMonPagesUtil.ChartDataViewRange range, string data)
	{
		return string.Format(CultureInfo.InvariantCulture, "~/{0}/AppMonitoringChart.aspx?{1}={2}&Data={3}", SPUtility.ContextLayoutsFolder, chartType.ToString(), range, data);
	}
}
