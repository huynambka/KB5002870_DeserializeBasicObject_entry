using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.PageInstrumentation;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PageImpressionManager
{
	private const string piSessionIdCookie = "piSessionId";

	internal const int SchemaVersion = 0;

	internal const string BasePageCorrelationIdParameterName = "BpId";

	private PageImpression pi;

	private int webPartIndex;

	private int listIndex;

	private Dictionary<Tuple<string, Guid>, PageImpressionList> listMap;

	internal static readonly string[] o14ListItemFields = new string[3] { "FileRef", "FileLeafRef", "ID" };

	private bool pageCreated;

	public PageImpression Page
	{
		get
		{
			if (!pageCreated)
			{
				CreatePage();
				pageCreated = true;
			}
			return pi;
		}
	}

	public PageImpressionManager()
	{
		listMap = new Dictionary<Tuple<string, Guid>, PageImpressionList>();
	}

	public static PageImpressionManager GetCurrent(Page page)
	{
		if (page == null)
		{
			return null;
		}
		return null;
	}

	public static bool IsLoggingEnabled()
	{
		return false;
	}

	private void CreatePage()
	{
	}

	public PageImpressionWebPart AddWebPart(WebPart webPart)
	{
		PageImpressionWebPart pageImpressionWebPart = null;
		try
		{
			if (Page != null)
			{
				string name = webPart.GetType().Name;
				pageImpressionWebPart = Page.AddWebPart(webPart.UniqueID, name);
				if (webPart.Zone != null)
				{
					pageImpressionWebPart.ZoneId = webPart.Zone.ID;
					pageImpressionWebPart.ZoneIndex = webPart.ZoneIndex;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3287248u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "PageImpression: Failed to log page impressions for Web Page: {0}. Exception: {1}", (SPContext.Current != null && SPContext.Current.Web != null) ? SPContext.Current.Web.Url : "", ex.ToString());
		}
		return pageImpressionWebPart;
	}

	public void WriteData(Page page)
	{
		if (page != null)
		{
			SetSessionId(page.Request, page.Response);
		}
		WriteUsage();
	}

	public PageImpressionList ListLookup(string webPartId, Guid listId)
	{
		Tuple<string, Guid> key = new Tuple<string, Guid>(webPartId, listId);
		if (listMap.ContainsKey(key))
		{
			return listMap[key];
		}
		return null;
	}

	internal PageImpressionWebPart CreateWebPart(string Id, string webPartType)
	{
		return new PageImpressionWebPart(this, Id, webPartType, webPartIndex++);
	}

	internal PageImpressionList CreateList(string webPartId, Guid listId)
	{
		PageImpressionList pageImpressionList = new PageImpressionList(this, listId, listIndex++);
		Tuple<string, Guid> key = new Tuple<string, Guid>(webPartId, listId);
		if (!listMap.ContainsKey(key))
		{
			listMap.Add(key, pageImpressionList);
		}
		return pageImpressionList;
	}

	internal PageImpressionListItem CreateListItem(int lstIndex, int pos)
	{
		return new PageImpressionListItem(lstIndex, pos);
	}

	internal static void RecordClick(string pageCorrelationId, string clickType, string clickData, DateTime clickUTCTime)
	{
	}

	internal void RegisterClientScripts(Page uiPage)
	{
		if (uiPage == null)
		{
			throw new ArgumentNullException("uiPage");
		}
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			ScriptLink.RegisterOnDemand(uiPage, "SP.PageInstrumentation.js", localizable: false);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "if(g_spPreFetchKeys) {{ g_spPreFetchKeys.push(NormalizeSodKey('{0}'));}}", new object[1] { "SP.PageInstrumentation.js" });
			SPPageContentManager.RegisterStartupScript(uiPage, uiPage.GetType(), "PageInstrumentationWarmUp", stringBuilder.ToString());
		}
		else
		{
			string key = "__PageInstrumentation_14_5__";
			if (!SPPageContentManager.IsClientScriptBlockRegistered(uiPage, key))
			{
				SPPageContentManager.RegisterClientScriptBlock(uiPage, uiPage.GetType(), key, GetO14ModeScripts());
			}
		}
	}

	private static string GetO14ModeScripts()
	{
		return "\r\nvar g_BasePageImpressionId = undefined;\r\nfunction EnsurePageImpression() {\r\n    if (typeof g_BasePageImpression == \"undefined\") {\r\n        var initialData = document.getElementById('pageimpressioninfo');\r\n        if (initialData) {\r\n            g_BasePageImpressionId = initialData.value;\r\n        }\r\n        else {\r\n            g_BasePageImpressionId = '';\r\n        }\r\n    }\r\n}\r\nfunction RecordClick(strClickType, strClickData) {\r\n    EnsurePageImpression();\r\n    if (g_BasePageImpressionId != '') {\r\n        SendClickJSON(strClickType, strClickData, g_BasePageImpressionId);\r\n    }\r\n}\r\nfunction RecordClickForPaging(strClickType, strClickData, strPageId) {\r\n    SendClickJSON(strClickType, strClickData, strPageId);\r\n}\r\nfunction GetUtcClickTime(date) {\r\n    return String.format('{0:D4}-{1:D2}-{2:D2}T{3:D2}:{4:D2}:{5:D2}.{6:D3}Z', date.getUTCFullYear(), date.getUTCMonth()+1, date.getUTCDate(), date.getUTCHours(), date.getUTCMinutes(), date.getUTCSeconds(), date.getUTCMilliseconds());\r\n}\r\n\r\nfunction SendClickJSON(strClickType, strClickData, strPageId) {\r\n    var clickTime = new Date();\r\n    var utcClickTimeStr = GetUtcClickTime(clickTime);\r\n    var xh = (window.XMLHttpRequest) ? (new XMLHttpRequest())\r\n            : (window.ActiveXObject) ? (new ActiveXObject('Msxml2.XMLHTTP')) : null;\r\n    if (xh == null)\r\n        return false;\r\n\r\n    var serverRelativeUrl;\r\n    if ((typeof window._spPageContextInfo != 'undefined') && (typeof window._spFormDigestRefreshInterval != 'undefined') && (typeof window.UpdateFormDigest != 'undefined')) {\r\n        var pageContextInfo = window._spPageContextInfo;\r\n        serverRelativeUrl = pageContextInfo.webServerRelativeUrl;\r\n        var digestRefreshInterval = window._spFormDigestRefreshInterval;\r\n\r\n        UpdateFormDigest(serverRelativeUrl, digestRefreshInterval);\r\n    }\r\n    else\r\n    {\r\n        System.Diagnostics.Debugtrace('[RecordClick] Warning. serverRelativeUrl is not available');\r\n        return;\r\n    }\r\n\r\n    var serviceUrl = serverRelativeUrl;\r\n    if (serviceUrl.endsWith('/')) {\r\n        serviceUrl = serviceUrl.substring(0, serviceUrl.length - 1);\r\n    }\r\n    serviceUrl += '/_api/SP.PageInstrumentation.ClickManager.RecordClick';\r\n\r\n    xh.open(\"POST\", serviceUrl, true);\r\n\r\n    xh.setRequestHeader(\"Content-Type\", \"application/json;odata=verbose\");\r\n    xh.setRequestHeader(\"X-RequestDigest\", document.forms[MSOWebPartPageFormName][\"__REQUESTDIGEST\"].value);\r\n    var jsonData = '{' +\r\n        '\"pageCorrelationId\":\"'+ strPageId +'\",' +\r\n        '\"clickType\":\"'+ strClickType +'\",' +\r\n        '\"clickData\":\"'+ strClickData +'\",' +\r\n        '\"clickUTCTime\":\"'+ utcClickTimeStr +'\"' +\r\n        '}';\r\n\r\n    xh.onreadystatechange = function ()\r\n    {\r\n        if (xh.readyState != 4) // Loaded\r\n            return;\r\n        if (xh.status == 200)\r\n        {\r\n            System.Diagnostics.Debugtrace('[RecordClick] Success');\r\n        }\r\n        else\r\n        {\r\n            System.Diagnostics.Debugtrace('[RecordClick] Failure');\r\n        }\r\n    }\r\n\r\n    xh.send(jsonData);\r\n}\r\n";
	}

	internal void AddMapAndWriteData(Page page, HtmlTextWriter htmlWriter)
	{
	}

	private void SetSessionId(HttpRequest request, HttpResponse response)
	{
		if (Page == null)
		{
			return;
		}
		HttpCookie httpCookie = request.Cookies["piSessionId"];
		Guid empty = Guid.Empty;
		if (httpCookie == null)
		{
			empty = Guid.NewGuid();
			httpCookie = new HttpCookie("piSessionId");
			httpCookie.HttpOnly = true;
			if (!SPFarm.CheckFlag((ServerDebugFlags)114))
			{
				Uri contextUri = SPAlternateUrl.ContextUri;
				if (contextUri != null && string.Equals(Uri.UriSchemeHttps, contextUri.Scheme, StringComparison.OrdinalIgnoreCase))
				{
					httpCookie.Secure = true;
				}
			}
			httpCookie.Value = empty.ToString();
			response.Cookies.Add(httpCookie);
		}
		else
		{
			empty = Guid.Parse(httpCookie.Value);
		}
		Page.SessionId = empty;
	}

	private void WriteUsage()
	{
		SPUsageManager local = SPUsageManager.Local;
		if (!(local == null) && local.LoggingEnabled && pi != null)
		{
			pi.WriteUsage();
		}
	}
}
