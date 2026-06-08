using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ErrorPage : DeltaPage
{
	internal static class QueryParameters
	{
		public const string ErrorId = "ErrorID";

		public const string Title = "Title";

		public const string Description = "ErrorText";

		public const string IsDetailsShown = "IsDetailsShown";

		public const string ErrorDetails = "ErrorDetails";

		public const string CorrelationId = "ErrorCorrelationId";

		public const string LinkText = "ErrorLinkTextID";

		public const string LinkUrl = "ErrorLinkNavigateUrl";

		public const string HelpLinkText = "ErrorHelpLinkText";

		public const string HelpLinkKey = "ErrorHelpKey";

		public const string IgnoreRedirectValidation = "IgnoreRedirectValidation";

		public const string ErrorCategory = "ErrorCategory";

		public const string ClientWorkload = "Workload";

		public const string ClientOperationName = "Name";
	}

	private static readonly Guid ErrorPageKillSwitch = new Guid("bd4a60e4-2e58-42b9-a4db-6eed7be5c76a");

	private static readonly Regex GenevaTrimmingRegex = new Regex("[\\\\;/,`#\\s]");

	private string m_strError;

	protected Panel WSSCentralAdmin_TroubleshootPanel;

	protected Panel WSSEndUser_troubleshootingPanel;

	protected FormattedString LabelMessage;

	protected Label ErrorDetailsText;

	protected Label RequestGuidText;

	protected Label DateTimeText;

	protected HyperLink LinkContainedInMessage;

	protected HyperLink AdditionalHelpLink;

	protected Panel FoldPanel;

	protected Panel ErrorPageTitlePanel;

	protected HyperLink MoreDetailsLink;

	protected FoldHyperLink FoldLink;

	protected PlaceHolder ErrorPageInfo;

	private bool m_bPageLoaded;

	internal string SharePointErrorHeader = SPConstants.SharePointErrorHeader;

	private string m_master;

	private ErrorAspxLogging m_errorLoggingObject;

	public string DynamicMasterPageFile
	{
		get
		{
			return m_master;
		}
		set
		{
			m_master = value;
		}
	}

	protected bool IsAdministrationSite
	{
		get
		{
			try
			{
				SPSite contextSite = SPControl.GetContextSite(((Control)(object)this).Context);
				return contextSite != null && contextSite.WebApplication is SPAdministrationWebApplication;
			}
			catch
			{
				return false;
			}
		}
	}

	protected void Page_Load(object sender, EventArgs e)
	{
		ErrorPageQosEvent qosEvent = null;
		try
		{
			((Page)this).Response.AddHeader(SharePointErrorHeader, "0");
		}
		catch (Exception)
		{
		}
		if (!SPKillSwitch.IsActivated(ErrorPageKillSwitch, "1/5/2018", "MI6_Monitoring"))
		{
			qosEvent = CreateErrorPageQosEventBasedOnQueryParameters();
		}
		string text;
		if (SPKillSwitch.IsActivated(ErrorPageKillSwitch, "1/5/2018", "MI6_Monitoring"))
		{
			text = GetStringCorrelationIdFromContextOrQueryString();
			if (string.IsNullOrEmpty(text))
			{
				SPMonitoredScope current = SPMonitoredScope.Current;
				text = current.Id.ToString();
				((Control)(object)this).Context.Items["ErrorCorrelationId"] = text;
			}
		}
		else
		{
			text = GetCorrelationId();
		}
		if (!string.IsNullOrEmpty(text))
		{
			RequestGuidText.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ErrorPageRequestGuid", new object[0]) + " " + text);
		}
		DateTimeText.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ErrorPageDateTime", new object[0]) + " " + DateTime.Now.ToString());
		string stringFromContextOrQueryString = GetStringFromContextOrQueryString("ErrorDetails");
		if (!string.IsNullOrEmpty(stringFromContextOrQueryString))
		{
			ErrorDetailsText.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ErrorPageErrorDetails", new object[1] { stringFromContextOrQueryString }));
			ErrorDetailsText.Visible = true;
		}
		string stringFromContextOrQueryString2 = GetStringFromContextOrQueryString("ErrorLinkTextID");
		string text2 = GetStringFromContextOrQueryString("ErrorLinkNavigateUrl");
		if (!string.IsNullOrEmpty(stringFromContextOrQueryString2) && !string.IsNullOrEmpty(text2))
		{
			GetStringFromContextOrQueryString("IgnoreRedirectValidation");
			if (0 == 0 && !SPUtility.RedirectValidate(text2, ((Control)(object)this).Context))
			{
				text2 = "/";
			}
			LinkContainedInMessage.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(stringFromContextOrQueryString2);
			LinkContainedInMessage.NavigateUrl = SPHttpUtility.UrlPathEncode(text2, true);
			if (DeltaPage.IsRenderingDelta((Page)(object)this))
			{
				LinkContainedInMessage.Attributes["onclick"] = "return STSNavigate(this.href);";
			}
		}
		string stringFromContextOrQueryString3 = GetStringFromContextOrQueryString("ErrorCategory");
		if (!string.IsNullOrEmpty(stringFromContextOrQueryString3))
		{
			SPUserEngagement.WriteLog("SPErrorPageCategory", new Dictionary<string, object>
			{
				{ "Category", stringFromContextOrQueryString3 },
				{ "Correlation", text }
			});
		}
		string stringFromContextOrQueryString4 = GetStringFromContextOrQueryString("ErrorHelpLinkText");
		string stringFromContextOrQueryString5 = GetStringFromContextOrQueryString("ErrorHelpKey");
		if (!string.IsNullOrEmpty(stringFromContextOrQueryString4) && !string.IsNullOrEmpty(stringFromContextOrQueryString5))
		{
			AdditionalHelpLink.Text = SPHttpUtility.HtmlEncode(stringFromContextOrQueryString4);
			AdditionalHelpLink.NavigateUrl = string.Format(CultureInfo.InvariantCulture, "javascript:HelpWindowKey('{0}')", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(stringFromContextOrQueryString5) });
			AdditionalHelpLink.Visible = true;
		}
		string stringFromContextOrQueryString6 = GetStringFromContextOrQueryString("strNoLinksOnErrPage");
		if (string.Compare(stringFromContextOrQueryString6, "TRUE", StringComparison.OrdinalIgnoreCase) == 0)
		{
			Control control = ((Page)this).Master.FindControl("PlaceHolderGoBackLink");
			if (control != null)
			{
				control.Visible = false;
			}
			Control control2 = ((Page)this).Master.FindControl("PlaceHolderSimpleCloseX");
			if (control2 != null)
			{
				control2.Visible = false;
			}
		}
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			if (IsAdministrationSite)
			{
				WSSEndUser_troubleshootingPanel.Visible = false;
			}
			else
			{
				WSSCentralAdmin_TroubleshootPanel.Visible = false;
			}
			MoreDetailsLink = FoldLink.MoreDetailsLink;
		}
		InitializeTitle();
		InitializeDescription();
		InitializeDetails();
		try
		{
			m_errorLoggingObject = SPUtility.InitializeErrorsLogging((string)null, (string)null, (string)null);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(6107917u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Runtime, (ULSTraceLevel)10, "Failed to log error details to SLAPI. In most cases this exception can be ignored as it happened while logging to SLAPI. Error Message : {0}", new object[1] { ex2.ToString() });
		}
		ULS.SendTraceTag(80033u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "{0}", new object[1] { m_strError });
		SPUserEngagement.WriteLog("SPErrorPageShown", (Dictionary<string, object>)null);
		if (!SPKillSwitch.IsActivated(ErrorPageKillSwitch, "1/5/2018", "MI6_Monitoring"))
		{
			LogErrorPageQosEvent(qosEvent, text, stringFromContextOrQueryString3, stringFromContextOrQueryString, m_errorLoggingObject);
		}
		m_bPageLoaded = true;
	}

	private string GetCorrelationId()
	{
		string text = null;
		try
		{
			text = GetStringCorrelationIdFromContextOrQueryString();
			if (string.IsNullOrEmpty(text))
			{
				SPMonitoredScope current = SPMonitoredScope.Current;
				text = current.Id.ToString();
				((Control)(object)this).Context.Items["ErrorCorrelationId"] = text;
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(35144021u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, ex, "Getting correlation id failed", new object[0]);
		}
		return text;
	}

	private string GetStringFromContextOrQueryStringForGenevaFields(string key)
	{
		HttpContext current = HttpContext.Current;
		string result = null;
		if (current == null)
		{
			return result;
		}
		if (current.Items[key] is string result2)
		{
			return result2;
		}
		return SPRequestParameterUtility.GetValue<string>(current.Request, key);
	}

	private ErrorPageQosEvent CreateErrorPageQosEventBasedOnQueryParameters()
	{
		try
		{
			string stringFromContextOrQueryStringForGenevaFields = GetStringFromContextOrQueryStringForGenevaFields("Workload");
			stringFromContextOrQueryStringForGenevaFields = DefaultGenevaQosEventFieldIfNecessary(stringFromContextOrQueryStringForGenevaFields);
			string stringFromContextOrQueryStringForGenevaFields2 = GetStringFromContextOrQueryStringForGenevaFields("Name");
			stringFromContextOrQueryStringForGenevaFields2 = DefaultGenevaQosEventFieldIfNecessary(stringFromContextOrQueryStringForGenevaFields2);
			return new ErrorPageQosEvent(stringFromContextOrQueryStringForGenevaFields, stringFromContextOrQueryStringForGenevaFields2, trackDuration: true);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(34436354u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, ex, "Creating ErrorPageQosEvent for Geneva failed", new object[0]);
		}
		return null;
	}

	private void LogErrorPageQosEvent(ErrorPageQosEvent qosEvent, string errorCorrelationId, string errorCategory, string errorDetails, ErrorAspxLogging errorLoggingObject)
	{
		try
		{
			if (qosEvent != null)
			{
				if (!Guid.TryParse(errorCorrelationId, out var result))
				{
					result = Guid.Empty;
				}
				((QosEventBase)qosEvent).CorrelationId = result;
				qosEvent.IsAuthenticated = (!SPUtility.IsUserAnonymous).ToString();
				if (!SPUtility.TryGetCurrentSiteSubscriptionId(HttpContext.Current, ref result))
				{
					result = Guid.Empty;
				}
				((QosEventBase)qosEvent).SiteSubscriptionId = result;
				((QosEventBase)qosEvent).CallerId = SPUserEngagement.GetUserKey();
				try
				{
					string contextErrorDescription = GetContextErrorDescription();
					errorDetails = "Error Details : " + errorDetails + " Re-direct Reason : " + contextErrorDescription;
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(35144022u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, ex, "Getting error description failed", new object[0]);
				}
				if (errorLoggingObject != null)
				{
					qosEvent.RequestUrl = errorLoggingObject.Url;
					qosEvent.CallingFunction = errorLoggingObject.CallingFunction;
					if (qosEvent.CallingFunction != null)
					{
						qosEvent.CallingFunction = GenevaTrimmingRegex.Replace(qosEvent.CallingFunction, "_");
					}
					qosEvent.CallStack = errorLoggingObject.CallStack;
					qosEvent.UserAgent = errorLoggingObject.UserAgent;
				}
				((QosEventBase)qosEvent).SetResult((QosErrorType)2, DefaultGenevaQosEventFieldIfNecessary(errorCategory), 0, DefaultGenevaQosEventFieldIfNecessary(errorDetails));
				SPLogger.LogEvent((object)qosEvent, (SPLogLevel)4, "LogErrorPageQosEvent", "d:\\dbs\\el\\zlt\\dev\\sts\\STSPost\\Error.aspx.cs", 406);
			}
			else
			{
				ULS.SendTraceTag(35144023u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Runtime, (ULSTraceLevel)10, "Geneva qos event is null");
			}
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(34436355u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, ex2, "Logging ErrorPageQosEvent to Geneva failed", new object[0]);
		}
	}

	private string DefaultGenevaQosEventFieldIfNecessary(string input)
	{
		if (string.IsNullOrWhiteSpace(input))
		{
			return "ErrorPageDefaultValue";
		}
		return input;
	}

	private void InitializeTitle()
	{
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			return;
		}
		SPWeb val = null;
		bool flag = false;
		try
		{
			val = SPControl.GetContextWeb(((Control)(object)this).Context);
			if (val != null && val.IsAppWeb)
			{
				flag = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3465242u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "error.aspx: There was an error trying to get the context web." + ex.ToString());
		}
		if (flag && ErrorPageInfo != null)
		{
			ErrorPageInfo.Controls.Add(new SPAppError(val, ErrorPageTitlePanel));
			return;
		}
		Literal literal = new Literal();
		string stringFromContextOrQueryString = GetStringFromContextOrQueryString("Title");
		if (!string.IsNullOrEmpty(stringFromContextOrQueryString))
		{
			literal.Text = SPHttpUtility.HtmlEncode(stringFromContextOrQueryString);
		}
		else
		{
			literal.Text = SPHttpUtility.NoEncode((string)((TemplateControl)this).GetGlobalResourceObject("wss", "error_pagetitle15"));
		}
		ErrorPageTitlePanel.Controls.Add(literal);
	}

	private void InitializeDescription()
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			string stringFromContextOrQueryString = GetStringFromContextOrQueryString("ErrorText");
			if (!string.IsNullOrEmpty(stringFromContextOrQueryString))
			{
				LabelMessage.FormatText = SPHttpUtility.NoEncode(stringFromContextOrQueryString);
				return;
			}
			m_strError = GetContextErrorDescription();
			LabelMessage.FormatText = SPHttpUtility.NoEncode(m_strError);
		}
		else
		{
			m_strError = GetContextErrorDescription();
			LabelMessage.FormatText = SPHttpUtility.NoEncode(m_strError);
		}
	}

	private void InitializeDetails()
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			bool result = false;
			string stringFromContextOrQueryString = GetStringFromContextOrQueryString("IsDetailsShown");
			if (bool.TryParse(stringFromContextOrQueryString, out result))
			{
				FoldPanel.Visible = result;
			}
			else
			{
				FoldPanel.Visible = true;
			}
		}
	}

	private static string GetContextErrorDescription()
	{
		string stringFromContextOrQueryString = GetStringFromContextOrQueryString("ErrorText");
		if (string.IsNullOrEmpty(stringFromContextOrQueryString))
		{
			string text = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ErrorID");
			if (string.IsNullOrEmpty(text))
			{
				text = "DefaultError";
			}
			return SPHttpUtility.NoEncode(SPResource.GetString(text, new object[0]));
		}
		return SPHttpUtility.NoEncode(stringFromContextOrQueryString);
	}

	public static void SetupInfoForMessageContainingLink(HttpContext context, string messageStringID, string linkTextStringID, string navigateUrl)
	{
		context.Items["ErrorID"] = messageStringID;
		context.Items["ErrorLinkTextID"] = linkTextStringID;
		context.Items["ErrorLinkNavigateUrl"] = navigateUrl;
	}

	public static void CleanupInfoForMessageContainingLink(HttpContext context)
	{
		context.Items["ErrorLinkTextID"] = null;
		context.Items["ErrorLinkNavigateUrl"] = null;
		context.Items["ErrorID"] = null;
	}

	public static void SetupInfoForAdditionalHelpLink(HttpContext context, string helpMessage, string helpKey)
	{
		context.Items["ErrorHelpLinkText"] = helpMessage;
		context.Items["ErrorHelpKey"] = helpKey;
	}

	public static void CleanupInfoForAdditionalHelpLink(HttpContext context)
	{
		context.Items["ErrorHelpLinkText"] = null;
		context.Items["ErrorHelpKey"] = null;
	}

	private static string GetStringFromContextOrQueryString(string key)
	{
		return SPUtility.GetStringFromContextOrQueryString(key);
	}

	private static string GetStringCorrelationIdFromContextOrQueryString()
	{
		string text = null;
		return GetStringFromContextOrQueryString("ErrorCorrelationId");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((DeltaPage)this).OnPreInit(e);
		if (((Control)(object)this).Context != null && ((Control)(object)this).Context.User != null && ((Page)(object)this).MasterPageFile != null)
		{
			if (((Page)(object)this).MasterPageFile[0] == '~')
			{
				((Page)(object)this).MasterPageFile = ((Page)(object)this).MasterPageFile.Substring(1);
			}
			if (((Page)(object)this).MasterPageFile.Equals("/" + SPUtility.ContextLayoutsFolder + "/APPLICATION.MASTER", StringComparison.OrdinalIgnoreCase))
			{
				((Page)(object)this).MasterPageFile = "/" + SPUtility.ContextLayoutsFolder + "/applicationv4.master";
			}
			else if (((Page)(object)this).MasterPageFile.Equals("/" + SPUtility.ContextLayoutsFolder + "/SIMPLE.MASTER", StringComparison.OrdinalIgnoreCase))
			{
				((Page)(object)this).MasterPageFile = "/" + SPUtility.ContextLayoutsFolder + "/simplev4.master";
			}
			if (SPContext.Current != null && SPContext.Current.IsPopUI)
			{
				CssRegistration.Register((Control)(object)this, "/" + SPUtility.ContextLayoutsFolder + "/styles/dlgframe.css");
			}
		}
	}

	private void LogPageErrorForGeneva(string lastExceptionString, ErrorAspxLogging errorLoggingObject)
	{
		try
		{
			ErrorPageQosEvent qosEvent = CreateErrorPageQosEventBasedOnQueryParameters();
			string text = null;
			try
			{
				text = GetStringFromContextOrQueryString("ErrorCategory");
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(35144024u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, ex);
			}
			text += "ErrorAspxPageLoadFailed";
			string text2 = null;
			try
			{
				text2 = GetStringFromContextOrQueryString("ErrorDetails");
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(35144025u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, ex2);
			}
			text2 = text2 + " Error Aspx's Internal Exception = " + lastExceptionString;
			string correlationId = GetCorrelationId();
			LogErrorPageQosEvent(qosEvent, correlationId, text, text2, errorLoggingObject);
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(34436356u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, ex3);
		}
	}

	protected void Page_Error(object sender, EventArgs e)
	{
		if (!SPKillSwitch.IsActivated(ErrorPageKillSwitch, "1/5/2018", "MI6_Monitoring"))
		{
			if (m_errorLoggingObject == null)
			{
				try
				{
					m_errorLoggingObject = SPUtility.InitializeErrorsLogging((string)null, (string)null, (string)null);
				}
				catch (Exception)
				{
				}
			}
			Exception ex2 = ((Page)this).Server.GetLastError();
			if (ex2 != null)
			{
				while (ex2.InnerException != null)
				{
					ex2 = ex2.InnerException;
				}
			}
			LogPageErrorForGeneva((ex2 == null) ? string.Empty : ex2.ToString(), m_errorLoggingObject);
		}
		if (!m_bPageLoaded)
		{
			try
			{
				SPUtilityInternal.Send500(((Control)(object)this).Context);
			}
			catch (Exception)
			{
			}
		}
		((Page)this).Server.ClearError();
		((Page)this).Response.Clear();
		try
		{
			((Page)this).Response.AddHeader(SharePointErrorHeader, "0");
		}
		catch (Exception)
		{
		}
		SPHttpUtility.NoEncode((object)"<html><head><META HTTP-EQUIV=\"Content-Type\" CONTENT=\"text/html; charset=utf-8\"><meta name=\"Robots\" content=\"NOINDEX \" /></head><body>", ((Page)this).Response.Output);
		if (m_strError != null && m_strError.Length > 0)
		{
			m_strError.Replace("{0}", string.Empty);
			SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(m_strError, ((Page)this).Response.Output);
		}
		SPHttpUtility.NoEncode((object)"</body>\r\n                <script type=\"text/javascript\">\r\n                 var gearPage = document.getElementById('GearPage');\r\n                 if(null != gearPage)\r\n                 {\r\n                     gearPage.parentNode.removeChild(gearPage);\r\n                     document.title = \"", ((Page)this).Response.Output);
		SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("wss", "error_pagetitle"), ((Page)this).Response.Output);
		SPHttpUtility.NoEncode((object)"\";\r\n                 }\r\n                 </script>\r\n                 </html>", ((Page)this).Response.Output);
		((Page)this).Response.Flush();
		((Page)this).Response.End();
	}
}
