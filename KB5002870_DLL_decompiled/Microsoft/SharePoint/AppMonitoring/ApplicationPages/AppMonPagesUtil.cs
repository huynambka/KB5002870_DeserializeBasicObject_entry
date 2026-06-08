using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.AppMonitoring.ApplicationPages;

public sealed class AppMonPagesUtil
{
	internal enum AppMonitoringChartType
	{
		Launches,
		BCSCalls
	}

	internal enum ChartDataViewRange
	{
		Days,
		Months,
		Years,
		None
	}

	internal enum SearchServiceStatus
	{
		None,
		Search,
		SearchAndAnalytics
	}

	internal const int ErrorsDurationDays = 4;

	internal const string dataDelimStr = "|";

	internal const string locationElement = "appLocation";

	private AppMonPagesUtil()
	{
	}

	internal static SearchServiceStatus GetServicesStatus(Guid siteId)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		SearchServiceStatus result = SearchServiceStatus.None;
		SPSite val = new SPSite(siteId);
		try
		{
			SPServiceContext context = SPServiceContext.GetContext(val);
			SearchServiceApplicationProxy val2 = (SearchServiceApplicationProxy)context.GetDefaultProxy(typeof(SearchServiceApplicationProxy));
			if ((SPPersistedObject)(object)val2 != (SPPersistedObject)null)
			{
				result = SearchServiceStatus.Search;
				result = SearchServiceStatus.SearchAndAnalytics;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}

	internal static void RegisterStatusBarScript(Page page, bool isErrorStatus, string message)
	{
		if (isErrorStatus)
		{
			SPPageContentManager.RegisterStartupScript(page.Page, page.GetType(), "errorStatusBar", "AddErrorStatus('" + message + "');");
		}
		else
		{
			SPPageContentManager.RegisterStartupScript(page.Page, page.GetType(), "warningStatusBar", "AddWarningStatus('" + message + "');");
		}
	}

	internal static Guid ProcessQueryStringGuidParameter(HttpRequest request, string parameter)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (request == null || request.QueryString == null)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)10, "AppMonPagesUtil:ProcessQueryStringGuidParameter httprequest is null");
			throw new ArgumentException("Utility method not intended to be called outside HTTP request.");
		}
		if (string.IsNullOrEmpty(request.QueryString[parameter]))
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "Query String parameter {0} is empty", new object[1] { parameter });
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppMonDetailsQueryStringParamEmpty", new object[1] { parameter }));
		}
		try
		{
			return new Guid(request.QueryString[parameter]);
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "Query String parameter Key({0}) = Value ({1}) is invalid", new object[2]
			{
				parameter,
				request.QueryString[parameter]
			});
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppMonDetailsQueryStringParamInvalid", new object[1] { parameter }), (Exception)ex);
		}
	}

	internal static int ProcessQueryStringIntegerParameter(HttpRequest request, string parameter, int defaultValue = 0)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (request == null || request.QueryString == null)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)10, "AppMonPagesUtil:ProcessQueryStringIntegerParameter httprequest is null");
			throw new ArgumentException("Utility method not intended to be called outside HTTP request.");
		}
		string text = request.QueryString[parameter];
		if (string.IsNullOrEmpty(text))
		{
			if (defaultValue == 0)
			{
				ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "Query String parameter {0} is empty", new object[1] { parameter });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppMonDetailsQueryStringParamEmpty", new object[1] { parameter }));
			}
			return defaultValue;
		}
		if (!int.TryParse(text, out var result))
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "Query String parameter Key({0}) = Value ({1}) is invalid", new object[2] { parameter, text });
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppMonDetailsQueryStringParamInvalid", new object[1] { parameter }));
		}
		return result;
	}

	internal static void SetThreadCulture(string lcidStr)
	{
		if (!string.IsNullOrEmpty(lcidStr) && int.TryParse(lcidStr, out var result))
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonPagesUtil:SetThreadCulture set CurrentThread Culture to LCID {0}", new object[1] { lcidStr });
			Thread.CurrentThread.CurrentCulture = new CultureInfo(result);
			Thread.CurrentThread.CurrentUICulture = new CultureInfo(result);
		}
	}

	internal static SPAppInstance GetAppInstance(Guid appSiteId, Guid appWebId, Guid appInstanceId)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return SPAppInstance.GetById(appSiteId, appWebId, appInstanceId);
		}
		catch (Exception ex)
		{
			if (ex is InvalidOperationException || ex is FileNotFoundException)
			{
				ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonPagesUtil:GetAppInstance wrong site id or app is not installed under given web");
				throw new SPException(ex.Message, ex);
			}
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)10, "AppMonPagesUtil:GetAppInstance Unexpceted Error occured while retrieving AppInstance");
			throw;
		}
	}

	internal static AppUsageEventId GetAppUsageEventId(int entryType)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		return (AppUsageEventId)(entryType switch
		{
			1 => 4, 
			2 => 3, 
			3 => 2, 
			_ => 0, 
		});
	}

	internal static string GetAppErrorTable(Guid siteSubscriptionId, Guid appProductId, DateTime toTime, DateTime fromTime, AppUsageEventId eventId, uint noofRecords, PersonaType persona)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected I4, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		string text = "<div class='container'>";
		text += "<table class='errorsTable'>";
		text += "<tr class='ms-viewheadertr' >";
		text = text + "<th class='ms-vh2 errorCell'>" + GetHtmlEncodedResourceString("wss", "appmonitoringdetails_calloutColumnError") + "</th>";
		text = text + "<th class='ms-vh2 timeCell'>" + GetHtmlEncodedResourceString("wss", "appmonitoringdetails_calloutColumnTimeStamp") + "</th>";
		text = text + "<th class='ms-vh2 locationCell'>" + GetHtmlEncodedResourceString("wss", "appmonitoringdetails_calloutColumnAppLocation") + "</th>";
		text = text + "<th class='ms-vh2 correlationCell'>" + GetHtmlEncodedResourceString("wss", "appmonitoringdetails_calloutColumnCorrId") + "</th>";
		text += "</tr>";
		ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonPagesUtil:GetAppErrorTable get AppUsage errors for given Product id");
		IEnumerable<SPAppUsageEntry> appEvents = SPAppUsageReader.GetAppEvents(appProductId, siteSubscriptionId, eventId, fromTime, toTime, noofRecords, (uint)(int)AppMonUtil.CurrentAdminType);
		if (appEvents.Count() == 0)
		{
			text += "<tr>";
			text = text + "<td colspan='4'>" + GetHtmlEncodedResourceString("wss", "appmonitoringdetails_noerrors") + "</td>";
			text += "</tr>";
		}
		else
		{
			foreach (SPAppUsageEntry item in appEvents)
			{
				text += "<tr>";
				text = text + "<td>" + SPHttpUtility.HtmlEncode(item.Value) + "</td>";
				text = text + "<td>" + SPUtility.FormatDateTime_Client(SPContext.Current.Web, ((SPUsageEntry)item).TimestampUtc, (SPDateFormat)0) + "</td>";
				text = text + "<td  dir='ltr' >" + GetAppLocationAnchor(persona, item.AppInstanceId, item.SiteId, item.WebId, SPHttpUtility.HtmlEncode(item.InstallLocation)) + "</td>";
				text = text + "<td>" + ((SPUsageEntry)item).CorrelationId.ToString() + "</td>";
				text += "</tr>";
			}
		}
		text += "</table>";
		return text + "</div>";
	}

	private static string GetAppLocationAnchor(PersonaType persona, Guid appInstanceId, Guid siteId, Guid webId, string installLocation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected I4, but got Unknown
		string text = "<a name='appLocation' href='";
		switch ((int)persona)
		{
		case 1:
			text += "/_admin/CA_AppMonitoringDetails.aspx";
			break;
		case 0:
			text = text + SPUtility.LAYOUTS_LATESTVERSION + "TA_AppMonitoringDetails.aspx";
			break;
		}
		text += "?AppInstanceId={0}&SiteId={1}&WebId={2}'>{3}</a>";
		return string.Format(CultureInfo.InvariantCulture, text, appInstanceId, siteId, webId, installLocation);
	}

	internal static string GetAppInstanceErrorTable(Guid appInstanceId, DateTime toTime, DateTime fromTime, AppUsageEventId eventId, uint noofRecords, Guid siteId, Guid webId, PersonaType persona)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Invalid comparison between Unknown and I4
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Invalid comparison between Unknown and I4
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Expected I4, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected I4, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Invalid comparison between Unknown and I4
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Invalid comparison between Unknown and I4
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Expected I4, but got Unknown
		string text = "<div class='container'>";
		text += "<table class='errorsTable'>";
		text += "<tr class='ms-viewheadertr' >";
		if ((int)eventId == 2 || (int)eventId == 3)
		{
			text = text + "<th class='ms-vh2 typeCell'>" + GetHtmlEncodedResourceString("wss", "appmonitoringdetails_calloutColumnType") + "</th>";
			text = text + "<th class='ms-vh2 componentCell'>" + GetHtmlEncodedResourceString("wss", "appmonitoringdetails_calloutColumnComponent") + "</th>";
			text = text + "<th class='ms-vh2 errorCell'>" + GetHtmlEncodedResourceString("wss", "appmonitoringdetails_calloutColumnError") + "</th>";
			text = text + "<th class='ms-vh2 correlationCell'>" + GetHtmlEncodedResourceString("wss", "appmonitoringdetails_calloutColumnCorrId") + "</th>";
			text += "</tr>";
			SPAppInstance appInstance = GetAppInstance(siteId, webId, appInstanceId);
			IList<SPAppInstanceErrorDetails> list = null;
			SPAppJobOperation lastJobOperation = appInstance.LastJobOperation;
			if ((((int)lastJobOperation == 1 || (int)lastJobOperation == 2) && (int)eventId == 2) || ((int)lastJobOperation == 3 && (int)eventId == 3))
			{
				list = appInstance.GetErrorDetails();
				uint[] array = new uint[2]
				{
					(uint)(int)persona,
					Convert.ToUInt16(value: true)
				};
				SQM.AddToStream((SQMDP)10615, ref array);
			}
			if (list == null || list.Count == 0)
			{
				text += "<tr>";
				text = text + "<td colspan='4'>" + GetHtmlEncodedResourceString("wss", "appmonitoringdetails_noerrors") + "</td>";
				text += "</tr>";
			}
			else
			{
				foreach (SPAppInstanceErrorDetails item in list)
				{
					text += "<tr>";
					string text2 = null;
					SPAppInstanceErrorType errorType = item.ErrorType;
					text2 = (int)errorType switch
					{
						1 => GetHtmlEncodedResourceString("wss", "appmonitoringdetails_contactadmin"), 
						2 => GetHtmlEncodedResourceString("wss", "appmonitoringdetails_contactdev"), 
						_ => GetHtmlEncodedResourceString("wss", "appmonitoringdetails_retry"), 
					};
					string text3 = text;
					text = text3 + "<td><div>" + SPHttpUtility.HtmlEncode(item.ErrorTypeName) + "</div><div>" + text2 + "</div></td>";
					text = text + "<td>" + SPHttpUtility.HtmlEncode(item.SourceName) + "</td>";
					string text4 = string.Empty;
					if (!string.IsNullOrEmpty(item.ExceptionMessageShort))
					{
						text4 = "<div>" + string.Format(CultureInfo.CurrentUICulture, GetHtmlEncodedResourceString("wss", "appmonitoringdetails_errorexception"), new object[1] { item.ExceptionMessageShort }) + "</div>";
					}
					string text5 = text;
					text = text5 + "<td><div>" + SPHttpUtility.HtmlEncode(item.ErrorDetail) + "</div>" + text4 + "</td>";
					text = text + "<td>" + item.CorrelationId.ToString() + "</td>";
					text += "</tr>";
				}
			}
		}
		else
		{
			text = text + "<th class='ms-vh2 errorCell'>" + GetHtmlEncodedResourceString("wss", "appmonitoringdetails_calloutColumnError") + "</th>";
			text = text + "<th class='ms-vh2 timeCell'>" + GetHtmlEncodedResourceString("wss", "appmonitoringdetails_calloutColumnTimeStamp") + "</th>";
			text = text + "<th class='ms-vh2 correlationCell'>" + GetHtmlEncodedResourceString("wss", "appmonitoringdetails_calloutColumnCorrId") + "</th>";
			text += "</tr>";
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonPagesUtil:GetAppInstanceErrorTable get AppUsage errors for given Instance id");
			IEnumerable<SPAppUsageEntry> instanceEvents = SPAppUsageReader.GetInstanceEvents(appInstanceId, eventId, fromTime, toTime, noofRecords, (uint)(int)AppMonUtil.CurrentAdminType);
			if (instanceEvents.Count() == 0)
			{
				text += "<tr>";
				text = text + "<td colspan='3'>" + GetHtmlEncodedResourceString("wss", "appmonitoringdetails_noerrors") + "</td>";
				text += "</tr>";
			}
			else
			{
				foreach (SPAppUsageEntry item2 in instanceEvents)
				{
					text += "<tr>";
					text = text + "<td>" + SPHttpUtility.HtmlEncode(item2.Value) + "</td>";
					text = text + "<td>" + SPUtility.FormatDateTime_Client(SPContext.Current.Web, ((SPUsageEntry)item2).TimestampUtc, (SPDateFormat)0) + "</td>";
					text = text + "<td>" + ((SPUsageEntry)item2).CorrelationId.ToString() + "</td>";
					text += "</tr>";
				}
			}
		}
		text += "</table>";
		return text + "</div>";
	}

	internal static string GetAppProfileUrl(SPAppInstance appInstance)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (appInstance == null)
		{
			return string.Empty;
		}
		string text = StorefrontUrl.ConstructWebRelativeBaseUrl();
		string text2 = default(string);
		string sourcePageUrl = SPUtility.GetSourcePageUrl(ref text2);
		string text3;
		SPAppMetadataCatalogType val;
		if ((int)appInstance.App.Source == 2)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonPagesUtil:GetAppProfileUrl get app's list item id for CCG App");
			text3 = appInstance.App.ProductId.ToString();
			val = (SPAppMetadataCatalogType)1;
		}
		else
		{
			if ((int)appInstance.App.Source != 1)
			{
				return string.Empty;
			}
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonPagesUtil:GetAppProfileUrl it is marketplace app");
			text3 = appInstance.App.AssetId;
			val = (SPAppMetadataCatalogType)0;
		}
		ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonPagesUtil:GetAppProfileUrl Construct QueryString for Profile Url using Storefront");
		string text4 = StorefrontUrl.ConstructDetailsQueryString(sourcePageUrl, text2, text3, val, string.Empty, appInstance.App.ContentMarket);
		return text + "?" + text4;
	}

	internal static DateTime GetUsageStartTime(DateTime utcTimeNow)
	{
		DateTime date = utcTimeNow.Date;
		int num = 3;
		return date.AddDays(-num);
	}

	internal static string GetHtmlEncodedResourceString(string resourceFile, string resourceId)
	{
		return SPHttpUtility.HtmlEncode((string)HttpContext.GetGlobalResourceObject(resourceFile, resourceId, Thread.CurrentThread.CurrentUICulture));
	}
}
