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
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.PageInstrumentation
{
	// Token: 0x020038D2 RID: 14546
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class PageImpressionManager
	{
		// Token: 0x06021B2D RID: 138029 RVA: 0x00BBE75C File Offset: 0x00BBC95C
		public PageImpressionManager()
		{
			this.listMap = new Dictionary<Tuple<string, Guid>, PageImpressionList>();
		}

		// Token: 0x06021B2E RID: 138030 RVA: 0x00BBE76F File Offset: 0x00BBC96F
		public static PageImpressionManager GetCurrent(Page page)
		{
			if (page == null)
			{
				return null;
			}
			return null;
		}

		// Token: 0x06021B2F RID: 138031 RVA: 0x00BBE777 File Offset: 0x00BBC977
		public static bool IsLoggingEnabled()
		{
			return false;
		}

		// Token: 0x1700A94F RID: 43343
		// (get) Token: 0x06021B30 RID: 138032 RVA: 0x00BBE77A File Offset: 0x00BBC97A
		public PageImpression Page
		{
			get
			{
				if (!this.pageCreated)
				{
					this.CreatePage();
					this.pageCreated = true;
				}
				return this.pi;
			}
		}

		// Token: 0x06021B31 RID: 138033 RVA: 0x00BBE797 File Offset: 0x00BBC997
		private void CreatePage()
		{
		}

		// Token: 0x06021B32 RID: 138034 RVA: 0x00BBE79C File Offset: 0x00BBC99C
		public PageImpressionWebPart AddWebPart(WebPart webPart)
		{
			PageImpressionWebPart pageImpressionWebPart = null;
			try
			{
				if (this.Page != null)
				{
					string name = webPart.GetType().Name;
					pageImpressionWebPart = this.Page.AddWebPart(webPart.UniqueID, name);
					if (webPart.Zone != null)
					{
						pageImpressionWebPart.ZoneId = webPart.Zone.ID;
						pageImpressionWebPart.ZoneIndex = webPart.ZoneIndex;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3287248U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "PageImpression: Failed to log page impressions for Web Page: {0}. Exception: {1}", new object[]
				{
					(SPContext.Current != null && SPContext.Current.Web != null) ? SPContext.Current.Web.Url : "",
					ex.ToString()
				});
			}
			return pageImpressionWebPart;
		}

		// Token: 0x06021B33 RID: 138035 RVA: 0x00BBE860 File Offset: 0x00BBCA60
		public void WriteData(Page page)
		{
			if (page != null)
			{
				this.SetSessionId(page.Request, page.Response);
			}
			this.WriteUsage();
		}

		// Token: 0x06021B34 RID: 138036 RVA: 0x00BBE880 File Offset: 0x00BBCA80
		public PageImpressionList ListLookup(string webPartId, Guid listId)
		{
			Tuple<string, Guid> tuple = new Tuple<string, Guid>(webPartId, listId);
			if (this.listMap.ContainsKey(tuple))
			{
				return this.listMap[tuple];
			}
			return null;
		}

		// Token: 0x06021B35 RID: 138037 RVA: 0x00BBE8B4 File Offset: 0x00BBCAB4
		internal PageImpressionWebPart CreateWebPart(string Id, string webPartType)
		{
			return new PageImpressionWebPart(this, Id, webPartType, this.webPartIndex++);
		}

		// Token: 0x06021B36 RID: 138038 RVA: 0x00BBE8DC File Offset: 0x00BBCADC
		internal PageImpressionList CreateList(string webPartId, Guid listId)
		{
			PageImpressionList pageImpressionList = new PageImpressionList(this, listId, this.listIndex++);
			Tuple<string, Guid> tuple = new Tuple<string, Guid>(webPartId, listId);
			if (!this.listMap.ContainsKey(tuple))
			{
				this.listMap.Add(tuple, pageImpressionList);
			}
			return pageImpressionList;
		}

		// Token: 0x06021B37 RID: 138039 RVA: 0x00BBE928 File Offset: 0x00BBCB28
		internal PageImpressionListItem CreateListItem(int lstIndex, int pos)
		{
			return new PageImpressionListItem(lstIndex, pos);
		}

		// Token: 0x06021B38 RID: 138040 RVA: 0x00BBE93E File Offset: 0x00BBCB3E
		internal static void RecordClick(string pageCorrelationId, string clickType, string clickData, DateTime clickUTCTime)
		{
		}

		// Token: 0x06021B39 RID: 138041 RVA: 0x00BBE940 File Offset: 0x00BBCB40
		internal void RegisterClientScripts(Page uiPage)
		{
			if (uiPage == null)
			{
				throw new ArgumentNullException("uiPage");
			}
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				ScriptLink.RegisterOnDemand(uiPage, "SP.PageInstrumentation.js", false);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "if(g_spPreFetchKeys) {{ g_spPreFetchKeys.push(NormalizeSodKey('{0}'));}}", new object[] { "SP.PageInstrumentation.js" });
				SPPageContentManager.RegisterStartupScript(uiPage, uiPage.GetType(), "PageInstrumentationWarmUp", stringBuilder.ToString());
				return;
			}
			string text = "__PageInstrumentation_14_5__";
			if (!SPPageContentManager.IsClientScriptBlockRegistered(uiPage, text))
			{
				SPPageContentManager.RegisterClientScriptBlock(uiPage, uiPage.GetType(), text, PageImpressionManager.GetO14ModeScripts());
			}
		}

		// Token: 0x06021B3A RID: 138042 RVA: 0x00BBE9D0 File Offset: 0x00BBCBD0
		private static string GetO14ModeScripts()
		{
			return "\r\nvar g_BasePageImpressionId = undefined;\r\nfunction EnsurePageImpression() {\r\n    if (typeof g_BasePageImpression == \"undefined\") {\r\n        var initialData = document.getElementById('pageimpressioninfo');\r\n        if (initialData) {\r\n            g_BasePageImpressionId = initialData.value;\r\n        }\r\n        else {\r\n            g_BasePageImpressionId = '';\r\n        }\r\n    }\r\n}\r\nfunction RecordClick(strClickType, strClickData) {\r\n    EnsurePageImpression();\r\n    if (g_BasePageImpressionId != '') {\r\n        SendClickJSON(strClickType, strClickData, g_BasePageImpressionId);\r\n    }\r\n}\r\nfunction RecordClickForPaging(strClickType, strClickData, strPageId) {\r\n    SendClickJSON(strClickType, strClickData, strPageId);\r\n}\r\nfunction GetUtcClickTime(date) {\r\n    return String.format('{0:D4}-{1:D2}-{2:D2}T{3:D2}:{4:D2}:{5:D2}.{6:D3}Z', date.getUTCFullYear(), date.getUTCMonth()+1, date.getUTCDate(), date.getUTCHours(), date.getUTCMinutes(), date.getUTCSeconds(), date.getUTCMilliseconds());\r\n}\r\n\r\nfunction SendClickJSON(strClickType, strClickData, strPageId) {\r\n    var clickTime = new Date();\r\n    var utcClickTimeStr = GetUtcClickTime(clickTime);\r\n    var xh = (window.XMLHttpRequest) ? (new XMLHttpRequest())\r\n            : (window.ActiveXObject) ? (new ActiveXObject('Msxml2.XMLHTTP')) : null;\r\n    if (xh == null)\r\n        return false;\r\n\r\n    var serverRelativeUrl;\r\n    if ((typeof window._spPageContextInfo != 'undefined') && (typeof window._spFormDigestRefreshInterval != 'undefined') && (typeof window.UpdateFormDigest != 'undefined')) {\r\n        var pageContextInfo = window._spPageContextInfo;\r\n        serverRelativeUrl = pageContextInfo.webServerRelativeUrl;\r\n        var digestRefreshInterval = window._spFormDigestRefreshInterval;\r\n\r\n        UpdateFormDigest(serverRelativeUrl, digestRefreshInterval);\r\n    }\r\n    else\r\n    {\r\n        System.Diagnostics.Debugtrace('[RecordClick] Warning. serverRelativeUrl is not available');\r\n        return;\r\n    }\r\n\r\n    var serviceUrl = serverRelativeUrl;\r\n    if (serviceUrl.endsWith('/')) {\r\n        serviceUrl = serviceUrl.substring(0, serviceUrl.length - 1);\r\n    }\r\n    serviceUrl += '/_api/SP.PageInstrumentation.ClickManager.RecordClick';\r\n\r\n    xh.open(\"POST\", serviceUrl, true);\r\n\r\n    xh.setRequestHeader(\"Content-Type\", \"application/json;odata=verbose\");\r\n    xh.setRequestHeader(\"X-RequestDigest\", document.forms[MSOWebPartPageFormName][\"__REQUESTDIGEST\"].value);\r\n    var jsonData = '{' +\r\n        '\"pageCorrelationId\":\"'+ strPageId +'\",' +\r\n        '\"clickType\":\"'+ strClickType +'\",' +\r\n        '\"clickData\":\"'+ strClickData +'\",' +\r\n        '\"clickUTCTime\":\"'+ utcClickTimeStr +'\"' +\r\n        '}';\r\n\r\n    xh.onreadystatechange = function ()\r\n    {\r\n        if (xh.readyState != 4) // Loaded\r\n            return;\r\n        if (xh.status == 200)\r\n        {\r\n            System.Diagnostics.Debugtrace('[RecordClick] Success');\r\n        }\r\n        else\r\n        {\r\n            System.Diagnostics.Debugtrace('[RecordClick] Failure');\r\n        }\r\n    }\r\n\r\n    xh.send(jsonData);\r\n}\r\n";
		}

		// Token: 0x06021B3B RID: 138043 RVA: 0x00BBE9D7 File Offset: 0x00BBCBD7
		internal void AddMapAndWriteData(Page page, HtmlTextWriter htmlWriter)
		{
		}

		// Token: 0x06021B3C RID: 138044 RVA: 0x00BBE9DC File Offset: 0x00BBCBDC
		private void SetSessionId(HttpRequest request, HttpResponse response)
		{
			if (this.Page != null)
			{
				HttpCookie httpCookie = request.Cookies["piSessionId"];
				Guid guid = Guid.Empty;
				if (httpCookie == null)
				{
					guid = Guid.NewGuid();
					httpCookie = new HttpCookie("piSessionId");
					httpCookie.Value = guid.ToString();
					response.Cookies.Add(httpCookie);
				}
				else
				{
					guid = Guid.Parse(httpCookie.Value);
				}
				this.Page.SessionId = guid;
			}
		}

		// Token: 0x06021B3D RID: 138045 RVA: 0x00BBEA58 File Offset: 0x00BBCC58
		private void WriteUsage()
		{
			SPUsageManager local = SPUsageManager.Local;
			if (local == null || !local.LoggingEnabled)
			{
				return;
			}
			if (this.pi != null)
			{
				this.pi.WriteUsage();
			}
		}

		// Token: 0x0401B199 RID: 111001
		private const string piSessionIdCookie = "piSessionId";

		// Token: 0x0401B19A RID: 111002
		internal const int SchemaVersion = 0;

		// Token: 0x0401B19B RID: 111003
		internal const string BasePageCorrelationIdParameterName = "BpId";

		// Token: 0x0401B19C RID: 111004
		private PageImpression pi;

		// Token: 0x0401B19D RID: 111005
		private int webPartIndex;

		// Token: 0x0401B19E RID: 111006
		private int listIndex;

		// Token: 0x0401B19F RID: 111007
		private Dictionary<Tuple<string, Guid>, PageImpressionList> listMap;

		// Token: 0x0401B1A0 RID: 111008
		internal static readonly string[] o14ListItemFields = new string[] { "FileRef", "FileLeafRef", "ID" };

		// Token: 0x0401B1A1 RID: 111009
		private bool pageCreated;
	}
}
