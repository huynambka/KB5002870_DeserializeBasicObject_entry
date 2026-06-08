using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

internal class WOPIFrameHelper
{
	private const string o14script = "\r\n        function getWopiIFrameElement()\r\n        {\r\n            return document.querySelector('iframe[name=WebApplicationFrame]');\r\n        }\r\n";

	private const string ResizeWacFrameScript = "\r\n    window.onresize = ResizeWacFrame;\r\n    document.body.onload = ResizeWacFrame;\r\n\r\n    function ResizeWacFrame()\r\n    {\r\n        var wacFrame = getWopiIFrameElement();\r\n        if (wacFrame != null)\r\n        {\r\n            var iframeHeight = GetWindowHeight() - wacFrame.offsetTop;\r\n            if (iframeHeight > 0)\r\n            {\r\n                wacFrame.style.height = iframeHeight + 'px';\r\n            }\r\n            else\r\n            {\r\n                wacFrame.style.height = '0px';\r\n            }\r\n        }\r\n    }\r\n\r\n    function GetWindowHeight()\r\n    {\r\n        if (typeof(window.innerHeight) == 'number' &&\r\n            !(document.documentMode && document.documentMode >= 10) &&\r\n            navigator.userAgent.indexOf('iPad') == -1)\r\n        {\r\n            // Do not use in IE10 or iPad, as they report incorrect value when the on-screen keyboard is up\r\n            // We should probably just always use the 'else if' block, but minimizing risk at this point in the cycle.\r\n            return window.innerHeight;\r\n        }\r\n        else if (typeof(document.documentElement.clientHeight) == 'number')\r\n        {\r\n            // IE8, IE10 compatible, and iPad\r\n            return document.documentElement.clientHeight;\r\n        }\r\n\r\n        return(0);\r\n    }\r\n\r\n    // resize the WAC iframe as soon as we can\r\n    ResizeWacFrame();\r\n";

	private string m_name;

	private string m_progID = string.Empty;

	private bool m_isFolder;

	private string m_webUrl;

	private Guid m_listGuid;

	private int m_listItemID;

	private string m_wopiServerUrl;

	private string m_wopiTarget;

	private string m_wopiFavIconTarget;

	private SPWOPIAction m_action;

	private string m_accessToken;

	private long m_AccessTokenTtl;

	private HttpContext m_context;

	private HttpWebRequest m_proxyRequest;

	private string m_topStatusBarScript;

	private string m_webAppIframePosition;

	private string m_nonMobileScript;

	private string m_canonicalURL;

	private string[] m_allowedOrigins;

	private Guid m_correlationId;

	private bool m_isMySite;

	private bool m_isMySiteInited;

	private string m_wopiFrame2LayoutsPath;

	private string m_userId;

	private bool m_IsPreAuthWopiEmbedPageFeatureEnabled;

	private bool m_IsPreAuthWopiFeatureEnabled;

	private static Guid wopiRumOneKillSwitch = new Guid("C624F3DE-C3DA-41BF-883E-A240C9902942");

	private static Guid AddUserIdKillSwitch = new Guid("870905B4-171E-48D5-A0FD-27FC7DB3F519");

	internal static Guid ResetWopiFrameUrlKillSwitch = new Guid("085FC8FA-3C2E-4BAF-84D8-087F61BCF301");

	private static Guid ScriptChangeKillSwitch = new Guid("231299DB-0D50-4B47-91F8-1624E539A39A");

	private static Guid MicrophoneUrlKillSwitch = new Guid("4D7DB39B-9A86-4900-AA51-21F80613D370");

	private static Guid VirusRedirectKillSwitch = new Guid("4D7DB39B-9A86-4900-AA51-21F80613D370");

	private static List<SPWOPIAction> WopiActionsForSiteStatusBar = new List<SPWOPIAction>
	{
		(SPWOPIAction)0,
		(SPWOPIAction)1,
		(SPWOPIAction)2
	};

	private static List<SPWOPIAction> WopiActionsForAnalytics = new List<SPWOPIAction>
	{
		(SPWOPIAction)0,
		(SPWOPIAction)6,
		(SPWOPIAction)5,
		(SPWOPIAction)14,
		(SPWOPIAction)1,
		(SPWOPIAction)2,
		(SPWOPIAction)8
	};

	private static HashSet<SPWOPIAction> WopiActionsAuditedAsPreview = new HashSet<SPWOPIAction> { (SPWOPIAction)4 };

	public string WopiFrame2LayoutsPath
	{
		get
		{
			if (string.IsNullOrEmpty(m_wopiFrame2LayoutsPath))
			{
				m_wopiFrame2LayoutsPath = SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "WopiFrame2.aspx");
			}
			return m_wopiFrame2LayoutsPath;
		}
	}

	public SPWOPIAction WopiAction => m_action;

	public string EncodedWindowTitle => HttpUtility.HtmlEncode(m_name);

	public string WOPITarget => m_wopiTarget;

	public string WOPIFavIconTarget => m_wopiFavIconTarget;

	public string HtmlEncodedWOPIAccessToken => SPHttpUtility.HtmlEncode(m_accessToken);

	public string UserId => m_userId;

	public string HtmlEncodedWOPICorrelationId => SPHttpUtility.HtmlEncode(m_correlationId);

	public string WOPIAccessTokenName => "access_token";

	public long WOPIAccessTokenTtl => m_AccessTokenTtl;

	public string WopiServerUrl
	{
		get
		{
			if (SPKillSwitch.IsActivated(MicrophoneUrlKillSwitch, "01/22/2018", "killswitch for WOPIServerUrl Return."))
			{
				return "";
			}
			return HttpUtility.HtmlEncode(m_wopiServerUrl);
		}
	}

	public string WOPIAccessTokenTtlName => "access_token_ttl";

	public bool ScriptChangeKillSwitchActivated => SPKillSwitch.IsActivated(ScriptChangeKillSwitch, "10/22/2017", "killswitch for all page script change.");

	public bool RumOneOn => !SPKillSwitch.IsActivated(wopiRumOneKillSwitch, "4/26/2017", "WopiFrame uses RumOne for performance report.");

	public string OpenExtension => string.Empty;

	public bool IsMySite
	{
		get
		{
			if (!m_isMySiteInited)
			{
				m_isMySite = checkIsMySite();
				m_isMySiteInited = true;
			}
			return m_isMySite;
		}
	}

	public string MobileMetaTag
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			if ((int)m_action != 6)
			{
				return string.Empty;
			}
			string mobileViewportMetatTagContent = MobileWacUtility.GetMobileViewportMetatTagContent(HttpContext.Current);
			if (string.IsNullOrEmpty(mobileViewportMetatTagContent))
			{
				return string.Empty;
			}
			return "<meta name=\"viewport\" content=\"" + mobileViewportMetatTagContent + "\"/>";
		}
	}

	public string FavIconUrlLink => "<link rel=\"shortcut icon\" href=\"" + m_wopiFavIconTarget + "\" />";

	public string MobileScriptTag
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			if ((int)m_action != 6)
			{
				return string.Empty;
			}
			string text = "\r\n                    var appFrame = getWopiIFrameElement();\r\n                    if (appFrame != null && typeof appFrame.id == 'undefined')\r\n                        appFrame.id = 'WebApplicationFrame';\r\n                    ";
			string mobileInitScript = MobileWacUtility.GetMobileInitScript(HttpContext.Current, "WebApplicationFrame");
			if (string.IsNullOrEmpty(mobileInitScript))
			{
				return string.Empty;
			}
			return "<script type=\"text/javascript\">" + text + mobileInitScript + MessageHandlerScript + "</script>";
		}
	}

	public string TopStatusBarScriptTag
	{
		get
		{
			if (string.IsNullOrEmpty(m_topStatusBarScript))
			{
				return string.Empty;
			}
			return "<script type=\"text/javascript\">" + m_topStatusBarScript + "</script>";
		}
	}

	public string WebAppIframePosition => m_webAppIframePosition;

	public string NonMobileScriptTag
	{
		get
		{
			if (string.IsNullOrEmpty(m_nonMobileScript))
			{
				return string.Empty;
			}
			return "<script type=\"text/javascript\">" + m_nonMobileScript + MessageHandlerScript + "</script>";
		}
	}

	private bool IsShareByLinkGuestUser
	{
		get
		{
			if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null)
			{
				return SPContext.Current.Web.CurrentUser.IsShareByLinkGuestUser;
			}
			return false;
		}
	}

	private string MessageHandlerScript
	{
		get
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			string text = string.Empty;
			if (SPWOPIHostUtility.IsWOPIMessagingEnabled() && !string.IsNullOrEmpty(m_wopiServerUrl))
			{
				string text2 = ((m_listGuid != Guid.Empty) ? ("'" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_listGuid.ToString()) + "'") : "null");
				text = "\n    var webUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_webUrl) + "';\n    var wopiServerUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_wopiServerUrl) + "';\n    var listGuid = " + text2 + ";\n    var wopiAllowedOrigins = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(string.Join(";", m_allowedOrigins)) + "';\n    var listItemID = " + SPHttpUtility.EcmaScriptStringLiteralEncode(m_listItemID.ToString(CultureInfo.InvariantCulture)) + ";\n    var wopiAction = '" + ((object)m_action).ToString() + "';\n    var isShareByLinkGuestUser = " + (IsShareByLinkGuestUser ? "true" : "false") + ";\n    EnsureScriptFunc('SP.WOPIMessageHandler.js', 'SP.WOPIMessageHandler.WOPIMessageHandler', function () {\n        SP.WOPIMessageHandler.WOPIMessageHandler.initialize(webUrl, wopiServerUrl, listGuid, listItemID, wopiAllowedOrigins, isShareByLinkGuestUser, wopiAction);\n    });\n";
				if (IsWOPIInlineSharingEnabled())
				{
					text = text + "\r\n                          function LoadCoreCSS()\r\n                          {\r\n                              var head = document.getElementsByTagName('head')[0];\r\n                              var cssLink = '" + CssLink.MakeCssUrl(SPContext.Current.Web, "corev15.css", false) + "';\r\n                              var aLink = document.createElement('link');\r\n                              aLink.rel = 'stylesheet';\r\n                              aLink.type = 'text/css';\r\n                              aLink.href = cssLink;\r\n                              head.appendChild(aLink);\r\n                          }\r\n                          LoadCoreCSS();";
				}
			}
			return text;
		}
	}

	private void HandleOAuthChecks(SPReliabilityMonitor monitor, bool isWopiFrame2, bool isMySite)
	{
		string text = default(string);
		if (!SPWOPIHost.SuccessfulValidationsIfOAuthRequest(ref text))
		{
			ULS.SendTraceTag(35734029u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "Invalid OAuth call to WopiFrame.");
			LogOnLoadExpectedFailureTag(monitor, isWopiFrame2, isMySite, TaggingUtilities.ReserveTag(35734030u), TaggingUtilities.ReserveTag(35734031u), TaggingUtilities.ReserveTag(35734032u), TaggingUtilities.ReserveTag(35734033u), "Invalid OAuth call to WopiFrame.aspx");
			SPUtility.TransferToErrorPage(text);
		}
	}

	private void OnLoadHelper(WOPIFrame frame)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_110b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1111: Invalid comparison between Unknown and I4
		//IL_104b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd3: Invalid comparison between Unknown and I4
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Expected O, but got Unknown
		//IL_1075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		//IL_0710: Invalid comparison between Unknown and I4
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Invalid comparison between Unknown and I4
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Invalid comparison between Unknown and I4
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Invalid comparison between Unknown and I4
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Invalid comparison between Unknown and I4
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7c: Invalid comparison between I4 and Unknown
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Invalid comparison between Unknown and I4
		//IL_0d81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d86: Invalid comparison between I4 and Unknown
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Invalid comparison between Unknown and I4
		//IL_0d8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d90: Invalid comparison between I4 and Unknown
		//IL_0de0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de5: Invalid comparison between I4 and Unknown
		//IL_0dbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df9: Invalid comparison between I4 and Unknown
		m_name = string.Empty;
		m_webUrl = string.Empty;
		m_wopiServerUrl = string.Empty;
		m_listGuid = Guid.Empty;
		m_listItemID = 0;
		m_wopiTarget = string.Empty;
		m_wopiFavIconTarget = string.Empty;
		m_action = (SPWOPIAction)3;
		m_accessToken = string.Empty;
		m_AccessTokenTtl = 0L;
		m_topStatusBarScript = string.Empty;
		m_nonMobileScript = string.Empty;
		m_canonicalURL = string.Empty;
		m_webAppIframePosition = "relative";
		m_correlationId = ULS.CorrelationGet();
		m_IsPreAuthWopiFeatureEnabled = SPWOPIHost.IsPreAuthWopiFeatureEnabled;
		m_IsPreAuthWopiEmbedPageFeatureEnabled = SPWOPIHost.IsPreAuthWopiEmbedPageFeatureEnabled;
		m_userId = string.Empty;
		if (!SPKillSwitch.IsActivated(AddUserIdKillSwitch, "2/15/2017", "If FixProgId queryString presents, bypass folder wopi-supported check.") && SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null)
		{
			SPUser currentUser = SPContext.Current.Web.CurrentUser;
			if (currentUser.UserId != null && !currentUser.IsShareByLinkGuestUser)
			{
				m_userId = SPContext.Current.Web.CurrentUser.UserId.NameId;
			}
		}
		bool flag = frame == null;
		bool flag2 = false;
		bool flag3 = SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "FixProgId");
		if (m_IsPreAuthWopiFeatureEnabled)
		{
			flag2 = frame is WOPIEmbedFrame;
		}
		bool isMySite = IsMySite;
		string empty = string.Empty;
		uint num = 0u;
		uint num2 = 0u;
		uint num3 = 0u;
		if (!flag)
		{
			if (!isMySite)
			{
				empty = "TeamSiteWOPIFrameOnLoad";
				num = TaggingUtilities.ReserveTag(4532380u);
				num2 = TaggingUtilities.ReserveTag(4532381u);
				num3 = TaggingUtilities.ReserveTag(5251297u);
			}
			else
			{
				empty = "OneDriveWOPIFrameOnLoad";
				num = TaggingUtilities.ReserveTag(6326220u);
				num2 = TaggingUtilities.ReserveTag(6326221u);
				num3 = TaggingUtilities.ReserveTag(6326222u);
			}
		}
		else if (!isMySite)
		{
			empty = "TeamSiteWOPIFrame2OnLoad";
			num = TaggingUtilities.ReserveTag(4532386u);
			num2 = TaggingUtilities.ReserveTag(4532387u);
			num3 = TaggingUtilities.ReserveTag(5251298u);
		}
		else
		{
			empty = "OneDriveWOPIFrame2OnLoad";
			num = TaggingUtilities.ReserveTag(6326223u);
			num2 = TaggingUtilities.ReserveTag(6326224u);
			num3 = TaggingUtilities.ReserveTag(6326225u);
		}
		HttpContext.Current.Response.Cache.SetCacheability(HttpCacheability.NoCache);
		HttpContext.Current.Response.Cache.SetNoStore();
		HttpContext.Current.Response.AppendHeader("P3P", "CP=\"CAO DSP COR ADMa DEV CONi TELi CUR PSA PSD TAI IVDi OUR SAMi BUS DEM NAV STA UNI COM INT PHY ONL FIN PUR\"");
		SPReliabilityMonitor val = new SPReliabilityMonitor(empty, num, num2, num3, (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			SPWeb val2 = null;
			string uriString = HttpContext.Current.Request.QueryString["sourcedoc"];
			SPSharingLinkHandler val3 = ((val2 == null) ? SPSharingLinkHandler.Create(HttpContext.Current) : SPSharingLinkHandler.Create(new Uri(uriString), val2));
			try
			{
				HttpContext context = val3.Context;
				if (val3.IsShareByLinkRequest)
				{
					context = val3.Context;
					if (context == null)
					{
						ULS.SendTraceTag(2394002u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WopiFrame: Http context from share-by-link is NULL.");
						LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(5251299u), TaggingUtilities.ReserveTag(6326226u), TaggingUtilities.ReserveTag(5251328u), TaggingUtilities.ReserveTag(6326227u), "Anonymous sharing (share-by-link) httpContext variable is null.");
						SPUtility.TransferToErrorPage(string.Empty);
						return;
					}
				}
				m_action = SPWOPIHost.GetSPWopiAction(context);
				LogWOPIActionUsageTag(m_action);
				if (val3.IsShareByLinkRequest)
				{
					if (flag)
					{
						ULS.SendTraceTag(2394003u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WopiFrame: frame should not be empty for share-by-link.");
						LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(5251329u), TaggingUtilities.ReserveTag(6326228u), TaggingUtilities.ReserveTag(5251330u), TaggingUtilities.ReserveTag(6326229u), "Anonymous sharing (share-by-link) should not be using WOPIFrame2 since authentication isn't necessary for anonymous sharing.");
						SPUtility.TransferToErrorPage(string.Empty);
						return;
					}
				}
				else if (!flag && !flag2 && !ISWebAnonymousEnabled())
				{
					HandleOAuthChecks(val, flag, isMySite);
					if (!SPUtilityInternal.IsUserAuthenticated)
					{
						if ((int)m_action == 10)
						{
							ULS.SendTraceTag(2651162u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WopiFrame: User does not have access to document. Action is REST.");
							LogOnLoadExpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(5251333u), TaggingUtilities.ReserveTag(6326232u), TaggingUtilities.ReserveTag(5251334u), TaggingUtilities.ReserveTag(6326233u), "User does not have access to the document in REST mode.");
							SPUtility.HandleAccessDenied(context, false);
							return;
						}
						bool flag4 = false;
						bool flag5 = false;
						if ((int)m_action == 9 || (int)m_action == 5 || (int)m_action == 14)
						{
							ULS.SendTraceTag(2482946u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WopiFrame: User does not have access to document. Mode is InteractivePreview.");
							SPIisSettings iisSettings = SPContext.Current.Site.IisSettings;
							flag4 = iisSettings.ClaimsAuthenticationEnabled && iisSettings.OnlyUseWindowsClaimsAuthenticationProvider && !iisSettings.WindowsClaimsAuthenticationProvider.UseBasicAuthentication && iisSettings.WindowsClaimsAuthenticationProvider.UseWindowsIntegratedAuthentication && (!SPGlobal.IsSPO || iisSettings.WindowsClaimsAuthenticationProvider.DisableKerberos);
							if (!flag4 && (int)m_action != 5 && (int)m_action != 14)
							{
								string wopiUrlForAction = SPWOPIHost.GetWopiUrlForAction((SPWOPIAction)0);
								if (!string.IsNullOrEmpty(wopiUrlForAction))
								{
									ULS.SendTraceTag(2482947u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WopiFrame: Displaying link to '{0}' instead.", new object[1] { wopiUrlForAction });
									if (HttpContext.Current != null)
									{
										HttpResponse response = HttpContext.Current.Response;
										if (response != null)
										{
											LogOnLoadExpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(5251335u), TaggingUtilities.ReserveTag(6326234u), TaggingUtilities.ReserveTag(5251336u), TaggingUtilities.ReserveTag(6326235u), "User does not have access to the document in InteractivePreview mode; showing link to log in.");
											HttpContext.Current.Items[SPRequestModule.AllowFramingFlag] = true;
											string s = string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentCulture, "InteractivePreview_UserNotAuthenticated_Message", new object[0])), new object[2]
											{
												"<a id='opendoc' target='_parent' href='" + SPHttpUtility.HtmlUrlAttributeEncode(wopiUrlForAction) + "'>",
												"</a>"
											});
											response.ClearContent();
											response.Write("<!DOCTYPE html PUBLIC \"-//W3C//DTD HTML 4.01//EN\" \"http://www.w3.org/TR/html4/strict.dtd\">");
											response.Write("<html xmlns=\"http://www.w3.org/1999/xhtml\"><head><meta http-equiv=\"X-UA-Compatible\" content=\"IE=10\"/></head><body>");
											response.Write(s);
											response.Write("</body></html>");
											response.Flush();
											response.End();
											return;
										}
									}
								}
							}
						}
						string text = RenderWopiFrame2RedirectUrl(flag4, m_action);
						ULS.SendTraceTag(2394004u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WopiFrame: should redirect to {0} for authentication.", new object[1] { text });
						if (flag4)
						{
							SPReliabilityMonitorBase.WriteUsageTag(5906572u, "SilentAuth for Interactive Preview/embedView: number of redirects from WOPIFrame.aspx to WOPIFrame2.aspx authentication.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
						}
						else
						{
							SPReliabilityMonitorBase.WriteUsageTag(5251337u, "Number of redirects from WOPIFrame.aspx to WOPIFrame2.aspx for authentication.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
						}
						((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
						context.Response.Redirect(text);
						return;
					}
				}
				if (val3.IsShareByLinkRequest)
				{
					((DeltaPage)frame).SuppressDelta = true;
					bool flag6 = val3.ValidateForOpen(flag3);
					if ((int)val3.Error == 31)
					{
						SPShareByLinkHelper.HandlePasswordRequiredResponse(context);
						return;
					}
					bool flag7 = flag6 && (flag3 || val3.IsWOPISupported);
					if (!flag6 || !flag7)
					{
						ULS.SendTraceTag(2143374u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WopiFrame: failed to validate the request for share-by-link. [ValidateForOpen: {0}, IsWOPISupported: {1}]", new object[2] { flag6, flag7 });
						LogOnLoadExpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(5251338u), TaggingUtilities.ReserveTag(6326236u), TaggingUtilities.ReserveTag(5251339u), TaggingUtilities.ReserveTag(6326237u), "Anonymous sharing (share-by-link) is disabled for the file or the file has been deleted. [ValidateForOpen: " + flag6 + ", IsWOPISupported: " + flag7 + "]");
						SPUtility.TransferToErrorPage(val3.ErrorTitle, val3.ErrorMessage);
						return;
					}
				}
				bool wopiTargetInfo;
				SPWeb val4 = default(SPWeb);
				object obj = default(object);
				SPRegionalSettings val5 = default(SPRegionalSettings);
				string text2 = default(string);
				try
				{
					wopiTargetInfo = SPWOPIHost.GetWopiTargetInfo(val3, context, ref val4, ref obj, ref val5, ref text2, ref m_listGuid, ref m_listItemID, val2, flag3);
				}
				catch (FileNotFoundException ex)
				{
					ULS.SendTraceTag(4564864u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WopiFrame: File not found from GetWopiTargetInfo. [URL: {0}, Exception: {1}]", new object[2]
					{
						SPAlternateUrl.ContextUri,
						ex
					});
					LogOnLoadExpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(5251342u), TaggingUtilities.ReserveTag(6326238u), TaggingUtilities.ReserveTag(5251343u), TaggingUtilities.ReserveTag(6326239u), string.Concat("File does not exist error. [URL: ", SPAlternateUrl.ContextUri, ", Exception: ", ex, "]"));
					SPUtility.TransferToErrorPage(SPResource.GetString("ItemGone", new object[0]));
					return;
				}
				catch (InvalidOperationException ex2)
				{
					ULS.SendTraceTag(5865792u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WopiFrame: InvalidOperation from GetWopiTargetInfo. [URL: {0}, Exception: {1}]", new object[2]
					{
						SPAlternateUrl.ContextUri,
						ex2
					});
					LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(5251344u), TaggingUtilities.ReserveTag(6326240u), TaggingUtilities.ReserveTag(5251345u), TaggingUtilities.ReserveTag(6326241u), string.Concat("Anonymous sharing (share-by-link) does not support WOPI. [URL: ", SPAlternateUrl.ContextUri, ", Exception: ", ex2, "]"));
					throw;
				}
				catch (ThreadAbortException ex3)
				{
					LogOnLoadExpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(5636623u), TaggingUtilities.ReserveTag(6326242u), TaggingUtilities.ReserveTag(5636624u), TaggingUtilities.ReserveTag(6326243u), string.Concat("GetWopiTargetInfo threw a ThreadAbortException. [URL: ", SPAlternateUrl.ContextUri, ", Exception: ", ex3, "]"));
					throw;
				}
				if (!wopiTargetInfo)
				{
					ULS.SendTraceTag(2394005u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WopiFrame: failed to get target information. [URL: {0}]", new object[1] { SPAlternateUrl.ContextUri });
					LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(5251340u), TaggingUtilities.ReserveTag(6326272u), TaggingUtilities.ReserveTag(5251341u), TaggingUtilities.ReserveTag(6326273u), string.Concat("Failed to get WOPI target information due to either errors in parsing the ID or getting the object of a file or folder.[URL: ", SPAlternateUrl.ContextUri, "]"));
					SPUtility.TransferToErrorPage(text2);
					return;
				}
				bool flag8;
				string text4 = default(string);
				try
				{
					string text3 = ((val2 == null) ? null : val2.Url);
					flag8 = ((!m_IsPreAuthWopiFeatureEnabled) ? SPWOPIHost.GetWOPITargetInternalEx(context, val4, ref obj, ref m_action, val5, (string)null, (string)null, 0L, ref m_wopiTarget, ref m_wopiFavIconTarget, ref m_accessToken, ref m_AccessTokenTtl, ref text2, ref text4, ref m_allowedOrigins, text3) : ((!flag2) ? SPWOPIHost.GetWOPITargetInternalEx(context, val4, ref obj, ref m_action, val5, (string)null, (string)null, 0L, ref m_wopiTarget, ref m_wopiFavIconTarget, ref m_accessToken, ref m_AccessTokenTtl, ref text2, ref text4, ref m_allowedOrigins, text3) : SPWOPIHost.GetWOPITargetInternalExForEmbed(context, val4, ref obj, ref m_action, val5, (string)null, ref m_wopiTarget, ref m_wopiFavIconTarget, ref m_accessToken, ref m_AccessTokenTtl, ref text2, ref text4, ref m_allowedOrigins, text3)));
				}
				catch (Exception ex4)
				{
					if (ex4 is ThreadAbortException)
					{
						LogOnLoadExpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(5636625u), TaggingUtilities.ReserveTag(6326274u), TaggingUtilities.ReserveTag(5636626u), TaggingUtilities.ReserveTag(6326275u), "GetWOPITargetInternalEx threw a ThreadAbortException. [Exception: " + ex4.ToString() + "]");
					}
					else
					{
						ULS.SendTraceTag(5865793u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WopiFrame: GetWOPITargetInternalEx failed. [URL: {0}, Exception: {1}]", new object[2]
						{
							SPAlternateUrl.ContextUri,
							ex4
						});
						LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(5636627u), TaggingUtilities.ReserveTag(6326276u), TaggingUtilities.ReserveTag(5636628u), TaggingUtilities.ReserveTag(6326277u), "GetWOPITargetInternalEx threw an exception. [Exception: " + ex4.ToString() + "]");
					}
					throw;
				}
				if (!flag8)
				{
					if (!string.IsNullOrEmpty(text4))
					{
						ULS.SendTraceTag(2394006u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WopiFrame: need to redirect to url {0}.", new object[1] { text4 });
						LogOnLoadUsageTag(flag, isMySite, TaggingUtilities.ReserveTag(5251346u), TaggingUtilities.ReserveTag(6326278u), TaggingUtilities.ReserveTag(5251347u), TaggingUtilities.ReserveTag(6326279u), "Number of redirects caused by GetWOPITargetInternalEx().");
						((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
						SPUtility.Redirect(text4, (SPRedirectFlags)1, context);
					}
					else
					{
						ULS.SendTraceTag(1914595u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WopiFrame: failed to generate iframe URL.");
						LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(5251348u), TaggingUtilities.ReserveTag(6326280u), TaggingUtilities.ReserveTag(5251349u), TaggingUtilities.ReserveTag(6326281u), "GetWOPITargetInternalEx returned false (no iframe URL generated) with no redirect URL.");
						SPUtility.TransferToErrorPage(text2);
					}
					return;
				}
				if (string.IsNullOrEmpty(m_wopiTarget))
				{
					ULS.SendTraceTag(2394007u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WopiFrame: GetWOPITargetInternal return success but WopiTarget is empty. [URL: {0}]", new object[1] { SPAlternateUrl.ContextUri });
					LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(5251350u), TaggingUtilities.ReserveTag(6326282u), TaggingUtilities.ReserveTag(5251351u), TaggingUtilities.ReserveTag(6326283u), string.Concat("GetWOPITargetInternal returned true but the WopiTarget URL is null or empty. [URL: ", SPAlternateUrl.ContextUri, "]"));
					SPUtility.TransferToErrorPage(string.Empty);
					return;
				}
				if (5 == (int)m_action || 14 == (int)m_action || 9 == (int)m_action)
				{
					HttpContext.Current.Items[SPRequestModule.AllowFramingFlag] = true;
				}
				if (!val3.IsShareByLinkRequest && WopiActionsForSiteStatusBar.Contains(m_action))
				{
					m_topStatusBarScript = SiteStatusBar.GetSiteStatusBarScript(val4, "wopi", "ResizeWacFrame()");
				}
				if (6 == (int)m_action)
				{
					m_webAppIframePosition = "absolute";
				}
				if (6 != (int)m_action)
				{
					if (SPUtility.IsCompatibilityLevel15Up)
					{
						m_nonMobileScript = "\r\n    window.onresize = ResizeWacFrame;\r\n    document.body.onload = ResizeWacFrame;\r\n\r\n    function ResizeWacFrame()\r\n    {\r\n        var wacFrame = getWopiIFrameElement();\r\n        if (wacFrame != null)\r\n        {\r\n            var iframeHeight = GetWindowHeight() - wacFrame.offsetTop;\r\n            if (iframeHeight > 0)\r\n            {\r\n                wacFrame.style.height = iframeHeight + 'px';\r\n            }\r\n            else\r\n            {\r\n                wacFrame.style.height = '0px';\r\n            }\r\n        }\r\n    }\r\n\r\n    function GetWindowHeight()\r\n    {\r\n        if (typeof(window.innerHeight) == 'number' &&\r\n            !(document.documentMode && document.documentMode >= 10) &&\r\n            navigator.userAgent.indexOf('iPad') == -1)\r\n        {\r\n            // Do not use in IE10 or iPad, as they report incorrect value when the on-screen keyboard is up\r\n            // We should probably just always use the 'else if' block, but minimizing risk at this point in the cycle.\r\n            return window.innerHeight;\r\n        }\r\n        else if (typeof(document.documentElement.clientHeight) == 'number')\r\n        {\r\n            // IE8, IE10 compatible, and iPad\r\n            return document.documentElement.clientHeight;\r\n        }\r\n\r\n        return(0);\r\n    }\r\n\r\n    // resize the WAC iframe as soon as we can\r\n    ResizeWacFrame();\r\n";
					}
					else
					{
						m_nonMobileScript = "\r\n        function getWopiIFrameElement()\r\n        {\r\n            return document.querySelector('iframe[name=WebApplicationFrame]');\r\n        }\r\n\r\n    window.onresize = ResizeWacFrame;\r\n    document.body.onload = ResizeWacFrame;\r\n\r\n    function ResizeWacFrame()\r\n    {\r\n        var wacFrame = getWopiIFrameElement();\r\n        if (wacFrame != null)\r\n        {\r\n            var iframeHeight = GetWindowHeight() - wacFrame.offsetTop;\r\n            if (iframeHeight > 0)\r\n            {\r\n                wacFrame.style.height = iframeHeight + 'px';\r\n            }\r\n            else\r\n            {\r\n                wacFrame.style.height = '0px';\r\n            }\r\n        }\r\n    }\r\n\r\n    function GetWindowHeight()\r\n    {\r\n        if (typeof(window.innerHeight) == 'number' &&\r\n            !(document.documentMode && document.documentMode >= 10) &&\r\n            navigator.userAgent.indexOf('iPad') == -1)\r\n        {\r\n            // Do not use in IE10 or iPad, as they report incorrect value when the on-screen keyboard is up\r\n            // We should probably just always use the 'else if' block, but minimizing risk at this point in the cycle.\r\n            return window.innerHeight;\r\n        }\r\n        else if (typeof(document.documentElement.clientHeight) == 'number')\r\n        {\r\n            // IE8, IE10 compatible, and iPad\r\n            return document.documentElement.clientHeight;\r\n        }\r\n\r\n        return(0);\r\n    }\r\n\r\n    // resize the WAC iframe as soon as we can\r\n    ResizeWacFrame();\r\n";
					}
				}
				m_isFolder = obj is SPFolder;
				string text5 = default(string);
				if (!SPWOPIHost.TryGetObjectInfo(obj, ref val4, ref text5, ref m_name, ref m_progID))
				{
					ULS.SendTraceTag(2394008u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WopiFrame: failed to get object information for request {0}.", new object[1] { SPAlternateUrl.ContextUri });
					LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(5251352u), TaggingUtilities.ReserveTag(6326284u), TaggingUtilities.ReserveTag(5251353u), TaggingUtilities.ReserveTag(6326285u), string.Concat("Failed to get object information because file and folder objects are null. [URL: ", SPAlternateUrl.ContextUri, "]"));
					return;
				}
				try
				{
					m_webUrl = val4.Url;
					m_wopiServerUrl = new Uri(m_wopiTarget).GetComponents(UriComponents.SchemeAndServer, UriFormat.Unescaped);
					ULS.SendTraceTag(24512099u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WopiTarget Url is: {0}", new object[1] { m_wopiTarget });
				}
				catch (Exception ex5)
				{
					m_webUrl = (m_wopiServerUrl = null);
					ULS.SendExceptionTag(4532420u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, ex5);
					LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(5251354u), TaggingUtilities.ReserveTag(6326286u), TaggingUtilities.ReserveTag(5251355u), TaggingUtilities.ReserveTag(6326287u), string.Concat("Failed to get a proper URL to the WOPI app server. [WOPITarget: ", m_wopiTarget, ", Ex: ", ex5, "]"));
				}
				SPFile val6 = (SPFile)((obj is SPFile) ? obj : null);
				if (!SPKillSwitch.IsActivated(VirusRedirectKillSwitch, "01/25/2019", "File with Virus Redirected to OneUp View") && val6 != null && (int)val6.VirusStatus != 0 && (int)val6.VirusStatus != 3)
				{
					WopiDocHelper.RedirectToOneUpView(val6);
				}
				if (val6 != null)
				{
					if (WopiActionsAuditedAsPreview.Contains(m_action))
					{
						SPFile.WriteFileActivityLog(val6, (SharePointAuditOperation)108, (SPResourcePath)null, (string)null, (string)null, default(Guid), default(Guid), false, 0L);
					}
					else
					{
						SPFile.WriteFileActivityLog(val6, (SharePointAuditOperation)107, (SPResourcePath)null, (string)null, (string)null, default(Guid), default(Guid), false, 0L);
					}
				}
				else
				{
					SPFolder val7 = (SPFolder)((obj is SPFolder) ? obj : null);
					if (WopiActionsAuditedAsPreview.Contains(m_action))
					{
						SPFile.WriteFolderActivityLog(val7, (SharePointAuditOperation)108, (string)null, (string)null);
					}
					else
					{
						SPFile.WriteFolderActivityLog(val7, (SharePointAuditOperation)107, (string)null, (string)null);
					}
				}
				if (WopiActionsForAnalytics.Contains(m_action))
				{
					try
					{
						SPAnalyticsUsageEntry.LogAnalyticsEvent(1, SPUrlUtility.CombineUrl(m_webUrl, text5));
					}
					catch (Exception ex6)
					{
						ULS.SendExceptionTag(1622749u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, ex6);
						LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(5251356u), TaggingUtilities.ReserveTag(6326288u), TaggingUtilities.ReserveTag(5251357u), TaggingUtilities.ReserveTag(6326289u), string.Concat("General exception thrown when logging analytics information. [Ex: ", ex6, "]"));
					}
				}
				if (SPWOPIHost.IsWopiAppOverrideEnabled())
				{
					string wopiTarget = default(string);
					SPWOPIHost.DoWopiAppOverride(m_wopiTarget, ref wopiTarget);
					m_wopiTarget = wopiTarget;
				}
				if ((int)m_action == 4)
				{
					LogOnLoadUsageTag(flag, isMySite, TaggingUtilities.ReserveTag(5251358u), TaggingUtilities.ReserveTag(6326290u), TaggingUtilities.ReserveTag(5251359u), TaggingUtilities.ReserveTag(6326291u), "Number of redirects due to SPWOPIAction = ImagePreview.");
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					RedirectImagePreview();
					return;
				}
				if (!flag && SPWOPIHost.TryCreateProxyRequest(HttpContext.Current, m_wopiTarget, m_accessToken, m_AccessTokenTtl, ref m_proxyRequest))
				{
					SPReliabilityMonitorBase.WriteUsageTag(5251360u, "Number of successes via ExcelREST.aspx.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					ULS.SendTraceTag(5865794u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WopiFrame: OnLoad Succeeded with TargetUrl: {0}, fileUrl: {1}, AccessToken: {2}", new object[3]
					{
						m_wopiTarget,
						SPUrlUtility.CombineUrl(m_webUrl, text5),
						m_accessToken
					});
					((Page)(object)frame).AddOnPreRenderCompleteAsync((BeginEventHandler)BeginAsyncProxy, (EndEventHandler)EndAsyncProxy);
					return;
				}
				ULS.SendTraceTag(5865795u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WopiFrame: OnLoad Succeeded with TargetUrl: {0}, fileUrl: {1}, AccessToken: {2}", new object[3]
				{
					m_wopiTarget,
					SPUrlUtility.CombineUrl(m_webUrl, text5),
					m_accessToken
				});
				LogOnLoadUsageTag(flag, isMySite, TaggingUtilities.ReserveTag(5865796u), TaggingUtilities.ReserveTag(6326292u), TaggingUtilities.ReserveTag(5865797u), TaggingUtilities.ReserveTag(6326293u), "Number of times WOPIFrame has successfully reached the end of the function.");
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		catch (Exception ex7)
		{
			if (!(ex7 is ThreadAbortException))
			{
				((SPReliabilityMonitorBase)val).UnexpectedFailure(ex7.ToString(), (Dictionary<string, object>)null);
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void OnLoad(WOPIFrame frame)
	{
		try
		{
			if (!SPKillSwitch.IsActivated(WopiDocHelper.NoEmitNavigationInfoKillSwitch, "09/15/2017", "Set WOPI save Flag to ignore requried property"))
			{
				SPThreadContext.Items["WOPINoEmitNavInfo"] = true;
			}
			OnLoadHelper(frame);
		}
		catch (Exception ex)
		{
			if (SPUtility.FIsFatalException(ex))
			{
				throw;
			}
			ULS.SendTraceTag(2369379u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WOPIFrame - Unhandled exception: {0}", new object[1] { ex });
			SPUtility.TransferToErrorPage(string.Empty);
		}
	}

	private void RedirectImagePreview()
	{
		string text = m_wopiTarget;
		if (!string.IsNullOrEmpty(m_accessToken))
		{
			text = string.Format(CultureInfo.InvariantCulture, "{0}&{1}={2}&{3}={4}", text, WOPIAccessTokenName, SPHttpUtility.UrlKeyValueEncode(m_accessToken), WOPIAccessTokenTtlName, WOPIAccessTokenTtl);
		}
		HttpContext.Current.Response.Redirect(text);
	}

	private IAsyncResult BeginAsyncProxy(object sender, EventArgs e, AsyncCallback cb, object extraData)
	{
		m_context = HttpContext.Current;
		return m_proxyRequest.BeginGetResponse(cb, extraData);
	}

	private void EndAsyncProxy(IAsyncResult ar)
	{
		HttpContext.Current = m_context;
		try
		{
			WopiOM.SendProxyResponse(m_context, m_proxyRequest, ar);
		}
		catch (Exception ex)
		{
			if (SPUtility.FIsFatalException(ex))
			{
				throw;
			}
			ULS.SendTraceTag(4333789u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WOPIFrame - Unhandled exception sending the proxy response: {0}", new object[1] { ex });
			try
			{
				m_context.Response.ClearHeaders();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(6625034u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPIFrame - HttpResponse.ClearHeader() {0}", new object[1] { ex2 });
			}
			m_context.Response.StatusCode = 500;
			m_context.Response.End();
		}
	}

	private string RenderWopiFrame2RedirectUrl(bool bCanSilentAuth, SPWOPIAction action)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Invalid comparison between Unknown and I4
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SPContext.Current.Web.Url);
		if (stringBuilder[stringBuilder.Length - 1] != '/')
		{
			stringBuilder.Append('/');
		}
		stringBuilder.Append(WopiFrame2LayoutsPath);
		stringBuilder.Append("?");
		stringBuilder.Append(HttpContext.Current.Request.Params["QUERY_STRING"]);
		if (!bCanSilentAuth && ((int)action == 5 || (int)action == 14))
		{
			stringBuilder.Append(SPWOPIHost.WopiQueryClientRenderString());
		}
		return stringBuilder.ToString();
	}

	private bool ISWebAnonymousEnabled()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)65536);
		try
		{
			return SPContext.Current.Site.IISAllowsAnonymous && (int)SPContext.Current.Web.AnonymousState != 0;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void AddScriptManagerTag(Page page)
	{
		if (SPWOPIHostUtility.IsWOPIMessagingEnabled() && ScriptManager.GetCurrent(page) == null)
		{
			ScriptManager scriptManager = new ScriptManager();
			scriptManager.EnablePageMethods = false;
			scriptManager.EnablePartialRendering = true;
			scriptManager.EnableScriptGlobalization = false;
			scriptManager.EnableScriptLocalization = true;
			page.Form.Controls.AddAt(0, scriptManager);
		}
	}

	internal static bool checkIsMySite()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)65536);
		try
		{
			return SPContext.Current.Web != null && SPContext.Current.Web.WebTemplate == "SPSPERS";
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal bool IsWOPIInlineSharingEnabled()
	{
		return SPUtility.IsCompatibilityLevel15Up;
	}

	private static void LogOnLoadExpectedFailureTag(SPReliabilityMonitor m, bool isWOPIFrame2, bool isMySite, uint teamSiteWopiFrameTag, uint oneDriveWopiFrameTag, uint teamSiteWopiFrame2Tag, uint oneDriveWopiFrame2Tag, string failureMessage)
	{
		if (!isWOPIFrame2)
		{
			if (!isMySite)
			{
				((SPReliabilityMonitorBase)m).ExpectedFailure(teamSiteWopiFrameTag, failureMessage, (Dictionary<string, object>)null);
			}
			else
			{
				((SPReliabilityMonitorBase)m).ExpectedFailure(oneDriveWopiFrameTag, failureMessage, (Dictionary<string, object>)null);
			}
		}
		else if (!isMySite)
		{
			((SPReliabilityMonitorBase)m).ExpectedFailure(teamSiteWopiFrame2Tag, failureMessage, (Dictionary<string, object>)null);
		}
		else
		{
			((SPReliabilityMonitorBase)m).ExpectedFailure(oneDriveWopiFrame2Tag, failureMessage, (Dictionary<string, object>)null);
		}
	}

	private static void LogOnLoadUnexpectedFailureTag(SPReliabilityMonitor m, bool isWOPIFrame2, bool isMySite, uint teamSiteWopiFrameTag, uint oneDriveWopiFrameTag, uint teamSiteWopiFrame2Tag, uint oneDriveWopiFrame2Tag, string failureMessage)
	{
		if (!isWOPIFrame2)
		{
			if (!isMySite)
			{
				((SPReliabilityMonitorBase)m).UnexpectedFailure(teamSiteWopiFrameTag, failureMessage, (Dictionary<string, object>)null);
			}
			else
			{
				((SPReliabilityMonitorBase)m).UnexpectedFailure(oneDriveWopiFrameTag, failureMessage, (Dictionary<string, object>)null);
			}
		}
		else if (!isMySite)
		{
			((SPReliabilityMonitorBase)m).UnexpectedFailure(teamSiteWopiFrame2Tag, failureMessage, (Dictionary<string, object>)null);
		}
		else
		{
			((SPReliabilityMonitorBase)m).UnexpectedFailure(oneDriveWopiFrame2Tag, failureMessage, (Dictionary<string, object>)null);
		}
	}

	private static void LogOnLoadUsageTag(bool isWOPIFrame2, bool isMySite, uint teamSiteWopiFrameTag, uint oneDriveWopiFrameTag, uint teamSiteWopiFrame2Tag, uint oneDriveWopiFrame2Tag, string devComment)
	{
		if (!isWOPIFrame2)
		{
			if (!isMySite)
			{
				SPReliabilityMonitorBase.WriteUsageTag(teamSiteWopiFrameTag, devComment, (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			}
			else
			{
				SPReliabilityMonitorBase.WriteUsageTag(oneDriveWopiFrameTag, devComment, (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			}
		}
		else if (!isMySite)
		{
			SPReliabilityMonitorBase.WriteUsageTag(teamSiteWopiFrame2Tag, devComment, (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
		}
		else
		{
			SPReliabilityMonitorBase.WriteUsageTag(oneDriveWopiFrame2Tag, devComment, (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
		}
	}

	private static void LogWOPIActionUsageTag(SPWOPIAction wopiAction)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected I4, but got Unknown
		switch ((int)wopiAction)
		{
		case 0:
			SPReliabilityMonitorBase.WriteUsageTag(5273819u, "Action parameter is View.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 1:
			SPReliabilityMonitorBase.WriteUsageTag(5273820u, "Action parameter is Edit.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 2:
			SPReliabilityMonitorBase.WriteUsageTag(5273821u, "Action parameter is EditNew.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 3:
			SPReliabilityMonitorBase.WriteUsageTag(5273822u, "Action parameter is Default.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 4:
			SPReliabilityMonitorBase.WriteUsageTag(5273823u, "Action parameter is ImagePreview.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 5:
			SPReliabilityMonitorBase.WriteUsageTag(5273824u, "Action parameter is EmbedView.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 14:
			SPReliabilityMonitorBase.WriteUsageTag(9258757u, "Action parameter is EmbedEdit.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 6:
			SPReliabilityMonitorBase.WriteUsageTag(5273825u, "Action parameter is MobileView.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 7:
			SPReliabilityMonitorBase.WriteUsageTag(5273826u, "Action parameter is FormSubmit.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 8:
			SPReliabilityMonitorBase.WriteUsageTag(5273827u, "Action parameter is FormEdit.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 9:
			SPReliabilityMonitorBase.WriteUsageTag(5275648u, "Action parameter is InteractivePreview.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 10:
			SPReliabilityMonitorBase.WriteUsageTag(5275649u, "Action parameter is Rest.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 11:
			SPReliabilityMonitorBase.WriteUsageTag(5275650u, "Action parameter is Syndicate.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 12:
			SPReliabilityMonitorBase.WriteUsageTag(5275651u, "Action parameter is LegacyWebService.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		default:
			SPReliabilityMonitorBase.WriteUsageTag(5275652u, "Action parameter was empty.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		}
	}
}
