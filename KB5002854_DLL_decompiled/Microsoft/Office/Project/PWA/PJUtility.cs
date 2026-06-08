using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.JScript;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class PJUtility
{
	private const string s_PWABrowserPinnedTileColor = "#31752f";

	private static HashSet<int> _spExceptionErrorCodesToIgnore = new HashSet<int> { -2130575252, 16908293 };

	public static string WssLayoutsFolder => "_layouts/15/";

	public static DateTime ProjectMinDate => WinConst.s_min_date;

	public static DateTime ProjectMaxDate
	{
		get
		{
			TimeSpan timeSpan = new TimeSpan(1, 0, 0, 0);
			return WinConst.s_max_date - timeSpan;
		}
	}

	internal static TimeSpan CurrentTimeZoneOffset
	{
		get
		{
			if (SPContext.Current != null && SPContext.Current.RegionalSettings != null && SPContext.Current.RegionalSettings.TimeZone != null)
			{
				return SPUtility.GetTimeSpanFromTimeZone(SPContext.Current.RegionalSettings.TimeZone);
			}
			ULS.SendTraceWithCallStackTag(17926345u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "Cannot obtain time zone offset from context.  Using default value of 0.");
			return new TimeSpan(0L);
		}
	}

	public static string GetControlHtml(Control control)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringWriter writer = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
		HtmlTextWriter writer2 = new HtmlTextWriter(writer);
		control.RenderControl(writer2);
		return stringBuilder.ToString();
	}

	public static string TruncateWithElipse(string text, int maxLength)
	{
		if (text == null)
		{
			throw new ArgumentNullException("text");
		}
		if (text.Length > maxLength)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(text.Substring(0, maxLength));
			stringBuilder.Append("…");
			return stringBuilder.ToString();
		}
		return text;
	}

	internal static string SafeTruncateStringWithElipse(string text, int maxLength)
	{
		if (text == null)
		{
			throw new ArgumentNullException("text");
		}
		if (maxLength == 0)
		{
			return string.Empty;
		}
		if (text.Length < maxLength)
		{
			return text;
		}
		if (char.IsHighSurrogate(text, maxLength - 1))
		{
			return text.Substring(0, maxLength - 1) + "...";
		}
		return text.Substring(0, maxLength) + "...";
	}

	public static string TruncateForTooltip(string text)
	{
		return TruncateWithElipse(text, 510);
	}

	public static string Quoted(string stringToQuote)
	{
		return FormatString("\"" + stringToQuote + "\"");
	}

	public static string PJEscape(string stringLiteralToEscape)
	{
		if (string.IsNullOrEmpty(stringLiteralToEscape))
		{
			return string.Empty;
		}
		return GlobalObject.escape(stringLiteralToEscape);
	}

	public static string PJUnescape(string stringLiteralToUnescape)
	{
		return GlobalObject.unescape(stringLiteralToUnescape);
	}

	public static string PJFormatPeriodString(string periodName, DateTime periodStart, DateTime periodFinish)
	{
		TextConverter textConverter = new TextConverter(PJContext.Current);
		textConverter.Date.RoundToMinute = false;
		return FormatString(GetLocalizedString("ADMIN_TIMEPERIOD_PERIOD_FORMAT"), periodName, textConverter.Date.ToString(periodStart, DateFormatType.ShortDate), textConverter.Date.ToString(periodFinish, DateFormatType.ShortDate));
	}

	internal static string PWAResxFile(IEnumerable<string> resxSections)
	{
		return BuildScriptLinkResxReference("../config/resources/PWA.resx", resxSections);
	}

	private static string BuildScriptLinkResxReference(string resxFilename, IEnumerable<string> resxSections)
	{
		if (resxSections == null || !resxSections.Any())
		{
			throw new ArgumentNullException("resxSections");
		}
		return resxFilename + "?" + PSDBUtility.EnumerableToString(resxSections, ",");
	}

	public static string PWAImagePath(string pwaImageFileName)
	{
		return "/" + WssLayoutsFolder + "inc/pwa/images/" + pwaImageFileName;
	}

	public static string WSSImagePath(string wssImageFileName)
	{
		return "/" + WssLayoutsFolder + "images/" + wssImageFileName;
	}

	public static string WSSLocalizedImagePath(string wssImageFileName)
	{
		return "/" + WssLayoutsFolder + PJContext.Current.PageLCID.ToString(CultureInfo.InvariantCulture) + "/images/" + wssImageFileName;
	}

	public static string PWALibraryPath(string pwaFileName)
	{
		return "inc/pwa/library/" + pwaFileName;
	}

	public static string PWALibraryPathFromRoot(string pwaFileName)
	{
		return "/" + WssLayoutsFolder + PWALibraryPath(pwaFileName);
	}

	public static string GetLocalizedString(string stringID, params object[] rgParams)
	{
		return GetLocalizedString(stringID, Thread.CurrentThread.CurrentUICulture, rgParams);
	}

	public static string GetLocalizedString(string stringID, CultureInfo culture, params object[] rgParams)
	{
		if (rgParams == null)
		{
			throw new ArgumentNullException("rgParams");
		}
		string text = (string)HttpContext.GetGlobalResourceObject("PWA", stringID, culture);
		if (rgParams.GetLength(0) == 0)
		{
			return text;
		}
		return FormatString(text, rgParams);
	}

	public static Guid GetQSGuid(HttpRequest request, string propertyName)
	{
		if (request == null || request.QueryString == null)
		{
			throw new ArgumentNullException("request");
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		if (string.IsNullOrEmpty(request.QueryString[propertyName]))
		{
			return Guid.Empty;
		}
		try
		{
			return new Guid(request.QueryString[propertyName]);
		}
		catch (FormatException)
		{
			return Guid.Empty;
		}
		catch (OverflowException)
		{
			return Guid.Empty;
		}
	}

	public static int GetQSNumber(HttpRequest request, string propertyName, int defaultValue)
	{
		if (request == null || request.QueryString == null)
		{
			throw new ArgumentNullException("request");
		}
		if (request.QueryString[propertyName] == null)
		{
			return defaultValue;
		}
		try
		{
			return System.Convert.ToInt32(request.QueryString[propertyName], CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			return defaultValue;
		}
		catch (OverflowException)
		{
			return defaultValue;
		}
	}

	public static int GetQSNumber(HttpRequest request, string propertyName)
	{
		return GetQSNumber(request, propertyName, -1);
	}

	public static string GetQS(HttpRequest request, string propertyName)
	{
		if (request == null || request.QueryString == null)
		{
			throw new ArgumentNullException("request");
		}
		if (request.QueryString[propertyName] != null)
		{
			return request.QueryString[propertyName];
		}
		return string.Empty;
	}

	public static int GetFormNumber(HttpRequest request, string propertyName, int defaultValue)
	{
		if (request == null || request.Form == null)
		{
			throw new ArgumentNullException("request");
		}
		if (request.Form[propertyName] == null)
		{
			return defaultValue;
		}
		try
		{
			return System.Convert.ToInt32(request.Form[propertyName], CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			return defaultValue;
		}
		catch (OverflowException)
		{
			return defaultValue;
		}
	}

	public static int GetFormNumber(HttpRequest request, string propertyName)
	{
		return GetFormNumber(request, propertyName, -1);
	}

	public static Guid ParseGuid(string sGuid)
	{
		try
		{
			return new Guid(sGuid);
		}
		catch (ArgumentNullException)
		{
			return Guid.Empty;
		}
		catch (FormatException)
		{
			return Guid.Empty;
		}
		catch (OverflowException)
		{
			return Guid.Empty;
		}
	}

	public static string GetForm(HttpRequest request, string propertyName)
	{
		if (request == null || request.Form == null)
		{
			throw new ArgumentNullException("request");
		}
		string text = request.Form[propertyName];
		if (text == null)
		{
			return string.Empty;
		}
		return text;
	}

	public static string SetRtlDirAttribute()
	{
		if (PJContext.Current.IsLanguageCultureRightToLeft)
		{
			return " DIR=\"RTL\" ";
		}
		return string.Empty;
	}

	public static string RtlImage(string imageName)
	{
		if (imageName == null)
		{
			throw new ArgumentNullException("imageName");
		}
		if (PJContext.Current.IsLanguageCultureRightToLeft)
		{
			string[] array = imageName.Split('.');
			array[0] += "_RTL";
			return string.Join(".", array);
		}
		return imageName;
	}

	public static string SetGB18030(PJContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.PageLCID == 2052)
		{
			return " STYLE=\"font-family:\\5B8B\\4F53-18030, \\5B8B\\4F53;\" LANG=\"ZH-CN\" ";
		}
		return string.Empty;
	}

	public static void SetGB18030(this HtmlControl control, PJContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.PageLCID == 2052)
		{
			control.Attributes.Add("lang", "ZH-CN");
			control.Attributes.CssStyle.Add("font-family", "\\5B8B\\4F53-18030, \\5B8B\\4F53;");
		}
	}

	public static object GetWebAdminSettings(WebAdminDataSet.WebAdminDataTable adminSettings, string fieldname)
	{
		return adminSettings.Rows[0][fieldname];
	}

	internal static void RegisterPWAClientGlobalVariables(Page page, PJContext context)
	{
		string text = FormatString("\r\n   var g_fIsNTLogon = {0};\r\n   var g_sUserName = unescape('{1}');\r\n   var g_nPageLCID = {2};\r\n", context.IsNTLogon ? "1" : "0", PJEscape(context.IsNTLogon ? context.UserName : context.UserName.Substring(context.UserName.IndexOf(':') + 1)), context.LanguageCulture.LCID);
		SPPageContentManager.RegisterClientScriptBlock(page, page.GetType(), "PWAGlobalVariables", text);
		if (SiteMap.Providers["PWASiteMapProvider"] is PwaSiteMapProvider { MetadataInitialized: not false })
		{
			SPPageContentManager.RegisterClientScriptBlock(page, page.GetType(), "PWAHelpID", FormatString("var navBarHelpOverrideKey = '{0}';", "PSEndUser"));
		}
	}

	internal static void RegisterWCAlertScript(Page page, PJContext context)
	{
		if (context.IsInAutomationTest)
		{
			string text = "\r\nfunction WCAlert(text, buttons)\r\n{\r\n   // Button constants\r\n   var vbOKOnly   = 0;\r\n   var vbOKCancel = 1;\r\n   var vbYesNo    = 4;\r\n   \r\n   // Clicked button (return value) constants\r\n   var vbOK     = 1;\r\n   var vbYes    = 6;\r\n\r\n   var nRetVal;\r\n\r\n   // If WCAlert is called without a button definition, default to vbOKOnly\r\n   if (typeof(buttons) == 'undefined')\r\n   {\r\n      buttons = vbOKOnly;\r\n   }\r\n   var nButton = buttons % 8;\r\n   switch (nButton)\r\n   {\r\n      case vbOKCancel:\r\n      case vbYesNo:\r\n         switch (nButton)\r\n         {\r\n            case vbOKCancel:\r\n               nRetVal = vbOK;\r\n               break;\r\n            case vbYesNo:\r\n               nRetVal = vbYes;\r\n               break;\r\n         }\r\n         break;\r\n      case vbOKOnly:\r\n      default:\r\n         nRetVal = vbOK;\r\n         break;\r\n   }\r\n   return nRetVal;\r\n}\r\n";
			SPPageContentManager.RegisterClientScriptBlock(page, page.GetType(), "WCAlertScript", text);
		}
	}

	internal static void RegisterCallbackScripts(Page page)
	{
		string callbackEventReference = page.ClientScript.GetCallbackEventReference(page, "arg", "PJ_ServerCallback_Complete", "context");
		string text = "function PJ_ServerCallback(arg, context){ " + callbackEventReference + "} ;";
		SPPageContentManager.RegisterClientScriptBlock(page, page.GetType(), "PJ_ServerCallback", text);
	}

	private static string GetStatusBarScript(string methodName, string message)
	{
		return FormatString("function {0}()\r\n{{\r\n  var statusId = addStatus('',{1}, false);\r\n  if (statusId == null)\r\n  {{\r\n     window.setTimeout({0}, 500);\r\n     return;\r\n  }}\r\n  setStatusPriColor(statusId, 'yellow');\r\n}} ExecuteOrDelayUntilScriptLoaded({0}, 'strings.js');", methodName, message);
	}

	internal static void RegisterDelegateScripts(Page page, PJContext pjContext)
	{
		if (pjContext.IsDelegate)
		{
			string text = SPHttpUtility.UrlPathEncode(PJEscape(pjContext.SitePath), true);
			string text2 = FormatString("<a href=\"javascript:PJ_NavigatePWAPage('UserDelegation/ManageDelegations.aspx?mgm=false', unescape('{1}'))\";><strong>{0}</strong></a>", GetLocalizedString("SHARED_DOWNLOAD_LINK_TEXT"), text);
			string text3 = FormatString(GetLocalizedString("BECOME_DELEGATE_PAGE_DELEGATE_LNK"), text2);
			string text4 = FormatString(GetLocalizedString("BECOME_DELEGATE_PAGE_DELEGATE_INFO"), "<strong>" + SPEncode.HtmlEncode(pjContext.DelegateName) + "</strong>");
			text4 += text3;
			string statusBarScript = GetStatusBarScript("Delegate_OnLoad", FormatString("unescape('{0}')", PJEscape(text4)));
			SPPageContentManager.RegisterClientScriptBlock(page, page.GetType(), "Delegate", statusBarScript);
		}
	}

	internal static void RegisterReadOnlyStatusBarScripts(Page page, PJContext pjContext)
	{
		if (pjContext != null && pjContext.IsReadOnly)
		{
			string statusBarScript = GetStatusBarScript("DisplayReadOnlyStatusBar", FormatString("'<strong>' + unescape('{0}') + '<strong>'", PJEscape(GetLocalizedString("DATABASE_IS_READONLY_STATUS_MESSAGE"))));
			SPPageContentManager.RegisterClientScriptBlock(page, page.GetType(), "ReadOnlyStatusBar", statusBarScript);
		}
	}

	internal static void RegisterRMBannerStatusBarScripts(Page page, PJContext pjContext)
	{
		ResourceManagementUtil resourceManagementUtil = new ResourceManagementUtil(pjContext);
		if (resourceManagementUtil.ShouldDisplayRMBanner())
		{
			string statusBarScript = GetStatusBarScript("DisplayRMBannerStatusBar", FormatString("'<strong>' + unescape('{0}') + '<strong>'", PJEscape(resourceManagementUtil.GetResourceManagementBanner())));
			SPPageContentManager.RegisterClientScriptBlock(page, page.GetType(), "RMBannerStatusBar", statusBarScript);
		}
	}

	public static void AddClientIDReference(Dictionary<string, Control> clientIDs, Control control)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		if (clientIDs == null)
		{
			throw new ArgumentNullException("clientIDs");
		}
		if (!clientIDs.ContainsKey(control.ClientID))
		{
			clientIDs.Add(control.ClientID, control);
		}
	}

	internal static void WriteClientIDMap(Page page, Dictionary<string, Control> clientIDs)
	{
		if (clientIDs.Count == 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder.Append("<script id=\"idClientIDs\" type=\"text/javascript\">\n");
		stringBuilder2.AppendFormat("function {0}()\n", "PJUpdatePrepareXmlGrids").AppendLine("{");
		stringBuilder.AppendLine("var g_clientIDs = {};");
		foreach (string key in clientIDs.Keys)
		{
			Control control = clientIDs[key];
			if (control is XmlGrid)
			{
				stringBuilder2.AppendFormat("if( {0} != null ) {0}.PreparePostback();\n", control.ID);
				stringBuilder.AppendFormat("var {0};\n", control.ID);
			}
			else
			{
				stringBuilder.AppendFormat("var {0} = g_clientIDs['{0}'] = document.all ? document.all.{1} : $get('{1}');\n", control.ID, key);
			}
		}
		stringBuilder2.AppendLine("}");
		stringBuilder.Append(stringBuilder2.ToString());
		stringBuilder.Append("</script>\n");
		page.ClientScript.RegisterStartupScript(page.GetType(), "ClientIDMap_Key", stringBuilder.ToString());
	}

	internal static string GetClientIDMapCallbackScript(Page page, Dictionary<string, Control> clientIDs)
	{
		if (clientIDs.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string key in clientIDs.Keys)
		{
			Control control = clientIDs[key];
			stringBuilder.AppendFormat("var {0} = document.all ? document.all.{1} : $get('{1}');\n", control.ID, key);
		}
		return stringBuilder.ToString();
	}

	public static void LeavePage(Page page)
	{
		string text = ((SiteMap.CurrentNode == null || SiteMap.CurrentNode.ParentNode == null) ? SiteMap.RootNode.Url : SiteMap.CurrentNode.ParentNode.Url);
		SPUtility.Redirect(text, (SPRedirectFlags)16, HttpContext.Current);
	}

	public static void LeavePage(string retUrl, PJContext pjContext)
	{
		if (pjContext == null)
		{
			pjContext = PJContext.Current;
		}
		SPUtility.Redirect(pjContext.GetPWAPageUrl(retUrl), (SPRedirectFlags)16, HttpContext.Current);
	}

	public static string StackupWebPartClientServerOnClick(string clientFunc, string serverFunc)
	{
		return FormatString("var _ret={0};if (_ret==true || typeof (_ret)=='undefined'){1}", clientFunc, serverFunc);
	}

	public static Unit GetLocalizedUnit(string locStrId)
	{
		return new Unit(GetLocalizedString(locStrId), CultureInfo.InvariantCulture);
	}

	public static string GenerateLocStringScript(string locStrId)
	{
		string localizedString = GetLocalizedString(locStrId);
		return FormatString("var L_{0} = unescape('{1}');", locStrId, PJEscape(localizedString));
	}

	public static string GenerateLocStringScript(string locStrId, string param0)
	{
		string stringLiteralToEscape = FormatString(GetLocalizedString(locStrId), GetLocalizedString(param0));
		return FormatString("var L_{0} = unescape('{1}');", locStrId, PJEscape(stringLiteralToEscape));
	}

	public static void GetLocStrings_SRReportSection(Page page)
	{
		if (page == null || page.ClientScript == null)
		{
			throw new ArgumentNullException("page");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine();
		stringBuilder.AppendLine(GenerateLocStringScript("LIBRARY_SRREPORTSECTION_TYPE_SECTION_NAME_TEXT"));
		page.ClientScript.RegisterStartupScript(page.GetType(), "GetLocStrings_SRReportSection", stringBuilder.ToString(), addScriptTags: true);
	}

	public static string FormatString(string format, params object[] args)
	{
		return string.Format(Thread.CurrentThread.CurrentCulture, format, args);
	}

	public static string StripLeadingLineWhitespace(string input)
	{
		return Regex.Replace(input, "^\\s+", "", RegexOptions.Multiline | RegexOptions.Compiled | RegexOptions.CultureInvariant);
	}

	public static string BitsToString(short bits, int len)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < len; i++)
		{
			stringBuilder.Insert(0, (((bits >> i) & 1) > 0) ? '1' : '0');
		}
		return stringBuilder.ToString();
	}

	public static Control FindControlRecursive(Control root, string id)
	{
		if (root == null)
		{
			throw new ArgumentNullException("root");
		}
		if (root.ID == id)
		{
			return root;
		}
		foreach (Control control2 in root.Controls)
		{
			Control control = FindControlRecursive(control2, id);
			if (control != null)
			{
				return control;
			}
		}
		return null;
	}

	public static string GetStaticColumnList()
	{
		StringBuilder stringBuilder = new StringBuilder();
		AppendColumn(stringBuilder, "++SELECTED", "", 17);
		AppendColumn(stringBuilder, "MSPJWCTaskIndicators", GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_REMARK_COLUMN"), 0);
		AppendColumn(stringBuilder, "#TASK_NAME", GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_TASK_NAME_COLUMN"), 30);
		AppendColumn(stringBuilder, "RES_NAME", GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_ASSIGNED_TO_COLUMN"), 21, GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_ASSIGNED_TO_COLUMN_SIZE"));
		AppendColumn(stringBuilder, "ASSN_TRANS_TYPE_ENUM", GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_TYPE_COLUMN"), 48);
		AppendColumn(stringBuilder, "ASSN_TRANS_SUBMIT_DATE", GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_SENT_COLUMN"), 4, GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_SENT_COLUMN_SIZE"));
		AppendColumn(stringBuilder, "WASSN_PCT_COMP", GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_WORK_COMPLETE_COLUMN"), 5, GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_WORK_COMPLETE_COLUMN_SIZE"));
		AppendColumn(stringBuilder, "ASSN_WORK", GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_WORK_COLUMN"), 8);
		AppendColumn(stringBuilder, "ASSN_ACT_WORK", GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_ACTUAL_WORK_COLUMN"), 8, GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_ACTUAL_WORK_COLUMN_SIZE"));
		AppendColumn(stringBuilder, "ASSN_REM_WORK", GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_REMAINING_WORK_COLUMN"), 8, GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_REMAINING_WORK_COLUMN_SIZE"));
		AppendColumn(stringBuilder, "ASSN_START_DATE", GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_START_COLUMN"), 4);
		AppendColumn(stringBuilder, "ASSN_FINISH_DATE", GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_FINISH_COLUMN"), 27);
		AppendColumn(stringBuilder, "TSenderName", GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_FROM_COLUMN"), 21);
		AppendColumn(stringBuilder, "RES_NAME_OWNER", GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_OWNER_COLUMN"), 21);
		AppendColumn(stringBuilder, "PROJ_NAME", GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_PROJECT_COLUMN"), 21);
		AppendColumn(stringBuilder, "TASK_HEALTH", GetLocalizedString("WEBPARTS_STATUSAPPROVALSPART_HEALTH_COLUMN"), 21);
		string text = stringBuilder.ToString();
		return text.Remove(text.LastIndexOf(",", StringComparison.Ordinal), 1);
	}

	private static void AppendColumn(StringBuilder sb, string name, string display, int type)
	{
		AppendColumn(sb, name, display, type, null);
	}

	private static void AppendColumn(StringBuilder sb, string name, string display, int type, string size)
	{
		sb.Append(FormatString("{0}[{1}]{2}{3},", name, display, (type > 0) ? FormatString("<{0}>", type) : string.Empty, (!string.IsNullOrEmpty(size)) ? FormatString("{{{0}}}", size) : string.Empty));
	}

	internal static void HandlePageError()
	{
		Exception error = HttpContext.Current.Error;
		if (error == null)
		{
			return;
		}
		if (error is ProjectServerUnauthorizedAccessException)
		{
			HandleFailedPwaAuth();
			return;
		}
		if (error is SoapException e)
		{
			PSClientError pSClientError = new PSClientError(e);
			if (pSClientError.HasGeneralErrors)
			{
				PSErrorInfo[] allGeneralErrors = pSClientError.GetAllGeneralErrors();
				for (int i = 0; i < allGeneralErrors.Length; i++)
				{
					switch (allGeneralErrors[i].ErrId)
					{
					case PSErrorID.GeneralSecurityAccessDenied:
						throw new ProjectServerUnauthorizedAccessException(GetLocalizedString("GENERAL_ERROR_GENERIC_ACCESS_DENIED_PAGE"));
					case PSErrorID.GeneralNotLicensed:
						throw new UserUnlicensedException();
					}
				}
			}
		}
		SPException ex = (SPException)(object)((error is SPException) ? error : null);
		if (ex == null || !_spExceptionErrorCodesToIgnore.Contains(ex.ErrorCode))
		{
			GeneralExceptionHandler.SendExceptionTag(1340867u, ULSCat.msoulscat_PS_ProjectWebAccess, error, null);
		}
	}

	internal static void SendTraceTag(uint ulsID, ULSCat catID, ULSTraceLevel traceLevel, string formatStr, params object[] attributeValues)
	{
		if (ULS.ShouldTrace(catID, traceLevel))
		{
			ULS.SendTraceTag(ulsID, catID, traceLevel, GetStdTraceInfo() + formatStr, attributeValues);
		}
	}

	private static string GetStdTraceInfo()
	{
		PJContext current = PJContext.Current;
		if (current != null)
		{
			return $"PWA:{current.Web.Url},User:{current.UserGuid}-";
		}
		return string.Empty;
	}

	internal static void SendAnalyticsTag(uint ulsID, ULSTraceLevel traceLevel, string message, params AnalyticParameters[] analyticValues)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectServerAnalytics, traceLevel))
		{
			if (message.Contains("{"))
			{
				message = message.Replace('{', '[').Replace('}', ']');
			}
			ULS.SendTraceTag(ulsID, ULSCat.msoulscat_PS_ProjectServerAnalytics, traceLevel, message + GetAnalyticsTraceInfo(analyticValues));
		}
	}

	private static string GetAnalyticsTraceInfo(AnalyticParameters[] analyticValues)
	{
		PJContext current = PJContext.Current;
		StringBuilder stringBuilder = new StringBuilder();
		if (current != null)
		{
			if (current.Site.SiteSubscription != null)
			{
				stringBuilder.AppendFormat("{{\"SiteID\":\"{0}\",\"SiteUrl\":\"{1}\",\"SiteSubscriptionID\":\"{2}\",\"UserId\":\"{3}\"", current.Site.ID, current.Site.Url, current.Site.SiteSubscription.Id, current.UserGuid);
			}
			else
			{
				stringBuilder.AppendFormat("{{\"SiteID\":\"{0}\",\"SiteUrl\":\"{1}\",\"SiteSubscriptionID\":\"{2}\",\"UserId\":\"{3}\"", current.Site.ID, current.Site.Url, "null", current.UserGuid);
			}
			stringBuilder.Append("," + string.Join(",", (IEnumerable<AnalyticParameters>)analyticValues) + "}");
		}
		return stringBuilder.ToString();
	}

	internal static SPList GetPDPListObject(PJContext pjContext)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		bool flag = false;
		if (pjContext.Web.WebTemplateId == 6221)
		{
			flag = true;
		}
		if (flag)
		{
			return PDPUtility.GetPDPListObject(pjContext.Web);
		}
		SPSite val = new SPSite(pjContext.Site.ID);
		try
		{
			return PDPUtility.GetPDPListObject(val);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static DateTime GetFirstDayOfWeekForDate(DateTime dt)
	{
		System.Globalization.Calendar calendar = Thread.CurrentThread.CurrentCulture.DateTimeFormat.Calendar;
		while (calendar.GetDayOfWeek(dt) != Thread.CurrentThread.CurrentCulture.DateTimeFormat.FirstDayOfWeek)
		{
			dt = dt.AddDays(-1.0);
		}
		return dt;
	}

	internal static DateTime GetTodaysLocalDate(TimeSpan? timeZoneOffset = null)
	{
		return GetCurrentLocalDateTime(timeZoneOffset).Date;
	}

	internal static DateTime GetCurrentLocalDateTime(TimeSpan? timeZoneOffset = null)
	{
		return ConvertUtcToLocal(DateTime.UtcNow, timeZoneOffset);
	}

	internal static DateTime ConvertLocalToUtc(DateTime localDate, TimeSpan? timeZoneOffset = null)
	{
		TimeSpan timeSpan = timeZoneOffset ?? CurrentTimeZoneOffset;
		if (!(localDate != DateTime.MinValue) || !(localDate != DateTime.MaxValue))
		{
			return localDate;
		}
		return DateTime.SpecifyKind(localDate - timeSpan, DateTimeKind.Utc);
	}

	internal static DateTime ConvertUtcToLocal(DateTime utcDate, TimeSpan? timeZoneOffset = null)
	{
		TimeSpan timeSpan = timeZoneOffset ?? CurrentTimeZoneOffset;
		if (!(utcDate != DateTime.MinValue) || !(utcDate != DateTime.MaxValue))
		{
			return utcDate;
		}
		return DateTime.SpecifyKind(utcDate + timeSpan, DateTimeKind.Local);
	}

	internal static void PerformGregorianCalendarCheck(PJContext context)
	{
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		if (context.RegionalSettings.CalendarType != 1)
		{
			string text = SPUtility.GetWebLayoutsFolder(context.Web) + "regionalsetng.aspx";
			string text2 = text + "?Type=User";
			string text3 = FormatString("{0}{1}", GetLocalizedString("GENERAL_ERROR_GREGORIAN_RECURRENT_CALENDAR_REQUIRED"), "<br><br>");
			string text4 = FormatString("{0}{1}", FormatString(GetLocalizedString("GENERAL_ERROR_GREGORIAN_RECURRENT_CALENDAR_REQUIRED_USER_CALENDAR"), FormatString("<br><u>{0}</u>", text2)), "<br><br>");
			string text5 = FormatString(GetLocalizedString("GENERAL_ERROR_GREGORIAN_RECURRENT_CALENDAR_REQUIRED_ADMIN_CALENDAR"), FormatString("<br><u>{0}</u>", text));
			throw new SPException(FormatString("{0}{1}{2}", text3, text4, text5));
		}
	}

	internal static Uri BuildSiteRelativeUrl(string siteRelativeUrl, NameValueCollection queryString, SPWeb web)
	{
		return BuildSiteRelativeUrl(siteRelativeUrl, queryString, web, encode: true);
	}

	internal static Uri BuildSiteRelativeUrl(string siteRelativeUrl, NameValueCollection queryString, SPWeb web, bool encode)
	{
		if (siteRelativeUrl == null)
		{
			throw new ArgumentNullException("siteRelativeUrl");
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		string text = web.ServerRelativeUrl;
		if (string.Compare(text, "/", StringComparison.OrdinalIgnoreCase) == 0)
		{
			text = string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}/{1}", new object[2]
		{
			text,
			encode ? HttpUtility.UrlPathEncode(siteRelativeUrl) : siteRelativeUrl
		});
		if (queryString != null)
		{
			bool flag = true;
			string[] allKeys = queryString.AllKeys;
			foreach (string text2 in allKeys)
			{
				string text3 = HttpUtility.UrlEncode(queryString[text2].ToString());
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}={2}", new object[3]
				{
					flag ? "?" : "&",
					text2,
					text3
				});
				flag = false;
			}
		}
		return new Uri(stringBuilder.ToString(), UriKind.Relative);
	}

	public static string RemoveUnsafeControlCharacters(string originalValue)
	{
		Regex regex = new Regex("[\0-\b\v\f\u000e-\u001f]+");
		return regex.Replace(originalValue, "");
	}

	internal static List<Control> GetAllControlsWithIdsInHierarchy(ControlCollection controls)
	{
		List<Control> list = new List<Control>();
		AddAllControlsWithIdsToList(list, controls);
		return list;
	}

	private static void AddAllControlsWithIdsToList(List<Control> allControls, ControlCollection controls)
	{
		foreach (Control control in controls)
		{
			if (control.Controls != null)
			{
				AddAllControlsWithIdsToList(allControls, control.Controls);
			}
			if (!string.IsNullOrEmpty(control.ID))
			{
				allControls.Add(control);
			}
		}
	}

	internal static bool ValidateFormDigest()
	{
		return SPUtility.ValidateFormDigest();
	}

	public static PSErrorInfo[] GetAllErrorsUnique(PSErrorInfo[] allPSErrors)
	{
		HashSet<PSErrorID> hashSet = new HashSet<PSErrorID>();
		List<PSErrorInfo> list = new List<PSErrorInfo>();
		if (allPSErrors != null)
		{
			foreach (PSErrorInfo pSErrorInfo in allPSErrors)
			{
				if (!hashSet.Contains(pSErrorInfo.ErrId))
				{
					hashSet.Add(pSErrorInfo.ErrId);
					list.Add(pSErrorInfo);
				}
			}
		}
		return list.ToArray();
	}

	private static bool IsContextForActiveBrowsing(HttpContext httpContext)
	{
		if (httpContext != null && httpContext.User != null)
		{
			return httpContext.Server != null;
		}
		return false;
	}

	internal static bool CheckLicense(IPJContext pjContext, string protectedEntityName)
	{
		LicenseSecurity licenseSecurity = new LicenseSecurity();
		return licenseSecurity.CheckLicense(pjContext, protectedEntityName);
	}

	internal static string GetMissingLicenseTitle(CultureInfo culture)
	{
		return string.Format(culture, SPUtility.GetLocalizedString("$Resources:core,RequiredUserLicenseMissingTitle", (string)null, (uint)culture.LCID), new object[1] { GetLocalizedString("PROJPRODUCT_PWA_SHORT_NAME") });
	}

	private static string GetMissingLicenseDetails(CultureInfo culture)
	{
		return SPUtility.GetLocalizedString("$Resources:core,RequiredUserLicenseMissingDetails", (string)null, (uint)culture.LCID);
	}

	internal static void RenderLicenseError(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Style, "padding:60px 20px 60px 20px;margin-left:auto;margin-right:auto;max-width:450px;");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-attractMode");
		writer.AddAttribute(HtmlTextWriterAttribute.Style, "padding-bottom:10px;line-height:1.1;");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.WriteLine(GetMissingLicenseTitle(CultureInfo.CurrentUICulture));
		writer.RenderEndTag();
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.WriteLine(GetMissingLicenseDetails(CultureInfo.CurrentUICulture));
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	internal static void HandleFailedProjectLicenseCheck()
	{
		HttpContext.Current.Items["Title"] = GetMissingLicenseTitle(CultureInfo.CurrentUICulture);
		HttpContext.Current.Items["strNoLinksOnErrPage"] = "TRUE";
		SPUtility.TransferToErrorPage(GetMissingLicenseDetails(CultureInfo.CurrentUICulture));
	}

	internal static void HandleFailedPwaAuth()
	{
		HttpContext.Current.Items["Title"] = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_SomeSiteAccess", new object[0]);
		SPUtility.TransferToErrorPage(GetLocalizedString("SHARED_ERROR_WEBPART_RESILIENCY_DEFAULT_ERROR_MESSAGE_ROW_3"));
	}

	internal static void HandleInstanceNotFound()
	{
		SPUtility.TransferToErrorPage(GetLocalizedString("GENERAL_ERROR_NO_PWA_INSTANCES"));
	}

	internal static string GetPWASiteUrl(HttpContext httpContext, bool rebaseForCurrentZone)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (IsContextForActiveBrowsing(httpContext))
		{
			SPWeb contextWeb = SPControl.GetContextWeb(httpContext);
			Uri contextUri = SPAlternateUrl.ContextUri;
			if (contextWeb.WebTemplateId == 6221)
			{
				if (!contextUri.IsLoopback)
				{
					return contextWeb.Url;
				}
				return SPUrlUtility.CombineUrl(contextUri.GetLeftPart(UriPartial.Authority), contextWeb.ServerRelativeUrl);
			}
			if (contextWeb.WebTemplateId >= 6000 && contextWeb.WebTemplateId <= 6220)
			{
				if (rebaseForCurrentZone)
				{
					if (!(contextWeb.AllProperties["PWAURL"] is string text))
					{
						return null;
					}
					try
					{
						Uri uri = new Uri(text, UriKind.Absolute);
						return SPFarm.Local.AlternateUrlCollections.RebaseUriWithAlternateUri(uri, (SPUrlZone?)SPContext.Current.Site.Zone).AbsoluteUri;
					}
					catch (UriFormatException ex)
					{
						ULS.ShipAssertTag(2762260u, ULSCat.msoulscat_PS_ProjectTimesheet, false, "Cannot rebase Uri with Alternate Uri. Falling back to the cached value. Exception was {0}", ex);
						return text;
					}
				}
				return contextWeb.AllProperties["PWAURL"] as string;
			}
		}
		return null;
	}

	internal static string GetPWASiteUrl(HttpContext httpContext)
	{
		return GetPWASiteUrl(httpContext, rebaseForCurrentZone: false);
	}

	internal static void SetShortcutIcon(Page page)
	{
		SPShortcutIcon current = SPShortcutIcon.GetCurrent(page);
		if (current != null)
		{
			current.IconUrl = new Uri(PWAImagePath("ProjectServer.ico"), UriKind.Relative);
		}
	}

	internal static void SetBrowserPinnedTiles(Page page)
	{
		SPPinnedSiteTile current = SPPinnedSiteTile.GetCurrent(page);
		if (current != null)
		{
			current.TileUrl = new Uri(PWAImagePath("PWABrowserPinnedTile.png"), UriKind.Relative);
			current.TileColor = "#31752f";
		}
	}

	internal static void SetNoCacheHttpResponse(HttpResponse response)
	{
		ULS.ShipAssertTag(17158743u, ULSCat.msoulscat_PS_ProjectWebAccess, response != null, "Cannot set CacheControl headers on a null response");
		ULS.ShipAssertTag(17158744u, ULSCat.msoulscat_PS_ProjectWebAccess, response.Cache != null, "Cannot set CacheControl headers on null response.Cache instance");
		HttpCachePolicy cache = response.Cache;
		cache.SetCacheability(HttpCacheability.NoCache);
		cache.SetNoStore();
	}

	internal static bool IsValidSPUrl(string urlToValidate)
	{
		try
		{
			new Uri(urlToValidate);
		}
		catch (Exception)
		{
			return false;
		}
		string pattern = "[\\\"#%\\*<>\\?\\\\|]";
		Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
		Match match = regex.Match(urlToValidate);
		if (match.Success)
		{
			return false;
		}
		return true;
	}

	internal static string UrlPathAndQueryStringEncode(string urlToEncode, bool allowHashParameter)
	{
		string text = SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter);
		int num = text.IndexOf('?');
		if (num > 0 && num < text.Length - 1)
		{
			string text2 = text.Substring(0, num - 1);
			string text3 = SPHttpUtility.UrlKeyValueEncode(text.Substring(num + 1));
			text = text2 + "?" + text3;
		}
		return text;
	}
}
