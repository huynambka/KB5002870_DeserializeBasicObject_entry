using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.MicroService.Internal;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

internal class WopiDocHelper
{
	private const string c_sourceDocParam = "sourcedoc";

	private const string c_docLibUrlParam = "docliburl";

	private const string c_docTypeParam = "doctype";

	private const string c_folderParam = "folder";

	private const string c_fileNameParam = "fn";

	private const string c_fileSizeParam = "size";

	private const string c_extParam = "ext";

	private const string c_progIdParam = "progId";

	private const string c_envParam = "env";

	private const string c_uidParam = "uid";

	private const string c_listIdParam = "ListId";

	private const string c_listItemIdParam = "ListItemId";

	private const string c_clickTime = "CT";

	private const string c_origin = "OR";

	private const string c_slrid = "slrid";

	private SPWOPIAction m_action;

	private string m_accessToken;

	private long m_accessTokenTtl;

	private string[] m_allowedOrigins;

	private string m_appName;

	private string m_bundleGetFragmentUrl;

	private string m_canonicalURL;

	private Guid m_correlationId;

	private string m_env;

	private string m_fileGetUrl;

	private string m_fileName;

	private long m_fileSize;

	private bool m_isMySite;

	private bool m_isMySiteInited;

	private Guid m_listGuid;

	private int m_listItemID;

	private Guid m_itemUid;

	private string m_nonMobileScript;

	private string m_webUrl;

	private string m_wopiServerUrl;

	private string m_wopiTarget;

	private string m_wopiTargetSrcUrl;

	private string m_wopiFavIconTarget;

	private string m_wopiBootstrapperUrl;

	private string m_wopiDoc2LayoutsPath;

	private WopiDocContextInfo m_WopiDocContext;

	private HttpContext httpContext;

	private SPWeb m_web;

	private string m_ext;

	private string m_progId;

	private bool m_isFolder;

	private object m_fileOrFolderObject;

	private int m_docType;

	private bool m_isCreateNew;

	private string m_sourceDoc;

	private double m_clickTime;

	private string m_origin;

	private string m_slrid;

	private string m_predictedOfficeAppEndPoint;

	private DateTime m_FirstFlushTime;

	private DateTime? m_officeBundleGenerationTime = null;

	private DateTime? m_officeBundleLastUpdateTime = null;

	private DateTime? m_documentCreatedTime = null;

	private SPFileLevel m_documentLevel;

	private string m_officeBundleCacheMissInfo = string.Empty;

	private string m_officeBundleCacheHitInfo = string.Empty;

	private string m_cTag = string.Empty;

	private string m_eTag = string.Empty;

	private string[] m_docTypeToExt = new string[6] { "Invalid", "docx", "xlsx", "pptx", "notebook", "vsdx" };

	private static Guid FileGetFileKillSwitch = new Guid("CCAFEF09-7EEE-4D24-BF8F-F3F716718E7F");

	private static Guid NoErrorRedirectKillSwitch = new Guid("0128FE45-AAF6-443F-A1FA-68281760949C");

	internal static Guid NoEmitNavigationInfoKillSwitch = new Guid("222D1F4B-D256-43EB-AB37-BA2F28B3E605");

	private static Guid ScriptChangeKillSwitch = new Guid("231299DB-0D50-4B47-91F8-1624E539A39A");

	private static Guid LoggingKillSwitch = new Guid("9FA7C8A8-3AD3-46B5-86CD-701518BE41DC");

	private static Guid CreateNewKillSwitch = new Guid("1DE8BD33-CDB1-4627-B032-17A7F6160453");

	private static Guid WopiDocKillSwitch = new Guid("B6620D41-445F-4C40-8CC8-8F6A033FD254");

	private static Guid RumOneUpdateKillSwitch = new Guid("5CE4D9E6-505F-4B5A-A563-2843C9A65670");

	private static Guid DelayLoadResourcesKillSwitch = new Guid("6D79CA6A-932E-4679-9B93-C7BD14B2C055");

	private static Guid ThrowNoRedirectKillSwitch = new Guid("F21E2B2B-AFAE-4D11-BD3E-B9B63E4580F1");

	private static Guid BootstrapperUrlKillSwitch = new Guid("95EF77F4-1389-4D56-859C-F7BF3A8A0F39");

	private static Guid CheckEnvKillSwitch = new Guid("0AE47163-8122-49AA-8EC3-F1DE90CBD0CE");

	private static Guid OfficeBundleTelemetryKillSwitch = new Guid("3a341dbb-8e8e-4aed-a891-0bfda3fcd266");

	private static Guid SendHostGeoKillSwitch = new Guid("254d2c0d-3b6c-4b74-bb53-d73cabe29a40");

	private static Guid VisioRedirectKillSwitch = new Guid("F16940E4-18CC-4C36-9D33-7ADEC9C47E5F");

	private static Guid AddOfficeBundleCacheHitStatusKillSwitch = new Guid("0C89704E-EAEF-41CF-873D-9F49B3866B4E");

	private static Guid CollectOfficeBundleQosForAllFileTypesKillSwitch = new Guid("C9D74672-FA6D-43BA-A26B-DF043C5690AB");

	private static Guid CreateNewSubFolderKillSwitch = new Guid("7C305D5A-C5B8-498D-B361-8A2529163554");

	private static Guid StartWacEarlySessionKillSwitch = new Guid("8DBBB361-C899-4CEC-979A-0189B1985F75");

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
		(SPWOPIAction)8,
		(SPWOPIAction)9
	};

	private static HashSet<SPWOPIAction> WopiActionsAuditedAsPreview = new HashSet<SPWOPIAction> { (SPWOPIAction)4 };

	private static string[] visioMetroExtensions = new string[3] { ".vsdx", ".vsdm", ".vsd" };

	public string WopiDoc2LayoutsPath
	{
		get
		{
			if (string.IsNullOrEmpty(m_wopiDoc2LayoutsPath))
			{
				m_wopiDoc2LayoutsPath = SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "doc2.aspx");
			}
			return m_wopiDoc2LayoutsPath;
		}
	}

	public string WopiDocContextInfoJson => GetWopiContextInfoJson(m_WopiDocContext);

	public SPWOPIAction WopiAction => m_action;

	public string EncodedWindowTitle => HttpUtility.HtmlEncode(m_fileName);

	public string WOPISrcUrl => m_wopiTargetSrcUrl;

	public string WOPITarget => m_wopiTarget;

	public string Origin => m_origin;

	public string SharingLinkRid => m_slrid;

	public double UserClickTime => m_clickTime;

	public string PredictedOfficeAppEndPoint => m_predictedOfficeAppEndPoint;

	public string WOPIFavIconTarget => m_wopiFavIconTarget;

	public string WACBootJsUrl
	{
		get
		{
			if (!SPKillSwitch.IsActivated(BootstrapperUrlKillSwitch, "2/20/2017", "New Guid for Switch to WAC CDN killswitch."))
			{
				if (m_appName.Equals("PowerPoint", StringComparison.InvariantCultureIgnoreCase))
				{
					m_wopiBootstrapperUrl = "https://contentstorage.osi.office.net/boot/ppt.boot.js";
				}
				else if (m_env.Equals("none", StringComparison.InvariantCultureIgnoreCase) || string.IsNullOrEmpty(m_wopiBootstrapperUrl))
				{
					m_wopiBootstrapperUrl = SPWOPIHost.GetDefaultBootstrapperUrl(m_env, m_appName);
				}
				return m_wopiBootstrapperUrl;
			}
			string result;
			if (m_appName.Equals("Word", StringComparison.InvariantCultureIgnoreCase))
			{
				result = ((!m_env.Equals("edog", StringComparison.InvariantCultureIgnoreCase)) ? "https://contentstorage.osi.office.net/boot/wordinstantviewer.boot.prod.js" : "https://contentstorage.osi.office.net/boot/wordinstantviewer.boot.js");
			}
			else if (m_appName.Equals("PowerPoint", StringComparison.InvariantCultureIgnoreCase))
			{
				result = "https://contentstorage.osi.office.net/boot/ppt.boot.js";
			}
			else if (m_appName.Equals("Visio", StringComparison.InvariantCultureIgnoreCase))
			{
				result = ((!SPKillSwitch.IsActivated(new Guid("C7E6E910-D74E-4E7B-B1F7-36F19215F8A1"), "11/22/2017", "Visio Bootstrapper from CDN")) ? ((!m_env.Equals("edog", StringComparison.InvariantCultureIgnoreCase)) ? "https://c1-visio-15.cdn.office.net/v/s/App_Scripts/visio.boot.js" : "https://c2-visio-df.cdn.office.net/v/s/App_Scripts/visio.boot.js") : ((!m_env.Equals("edog", StringComparison.InvariantCultureIgnoreCase)) ? "https://visio.officeapps.live.com/v/s/App_Scripts/visio.boot.js" : "https://visio.officeapps-df.live.com/v/s/App_Scripts/visio.boot.js"));
			}
			else if (m_appName.Equals("Excel", StringComparison.InvariantCultureIgnoreCase))
			{
				result = (m_env.Equals("prod", StringComparison.InvariantCultureIgnoreCase) ? "https://c1-excel-15.cdn.office.net/x/s/_layouts/App_Scripts/excel-boot.min.js" : ((!m_env.Equals("prodbubble", StringComparison.InvariantCultureIgnoreCase)) ? "https://c2-excel-df.cdn.office.net/x/s/_layouts/app_scripts/excel-boot.min.js" : "https://c4-excel-15.cdn.office.net/x/s/_layouts/App_Scripts/excel-boot.min.js"));
			}
			else
			{
				result = string.Empty;
				ULS.SendTraceTag(23169167u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WopiDoc - Unspecifined boot js url for app: {0} on env {1}", new object[2] { m_appName, m_env });
			}
			return result;
		}
	}

	public string HtmlEncodedWOPIAccessToken => SPHttpUtility.HtmlEncode(m_accessToken);

	public string WOPIAccessTokenName => "access_token";

	public long WOPIAccessTokenTtl => m_accessTokenTtl;

	public string WOPIAccessTokenTtlName => "access_token_ttl";

	public string FileGetUrl
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null && !local.ServerDebugFlags.Contains(53010))
			{
				return string.Empty;
			}
			return m_fileGetUrl;
		}
	}

	public string BundleGetFileFramgmentUrl
	{
		get
		{
			if (!string.IsNullOrEmpty(m_bundleGetFragmentUrl))
			{
				return m_bundleGetFragmentUrl;
			}
			return null;
		}
	}

	public string HtmlEncodedWOPICorrelationId => SPHttpUtility.HtmlEncode(m_correlationId);

	public string appName => m_appName;

	public bool IsCreateNew => m_isCreateNew;

	public string env => m_env;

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

	public bool ScriptChangeKillSwitchActivated => SPKillSwitch.IsActivated(ScriptChangeKillSwitch, "9/22/2017", "killswitch for all page script change.");

	public bool StartWacEarlySessionKillSwitchActivated => SPKillSwitch.IsActivated(StartWacEarlySessionKillSwitch, "03/27/2018", "KillSwitch for Wac session early start.");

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

	public string OpenExtension => string.Empty;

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

	public string MessageHandlerScriptTag => "<script type=\"text/javascript\">" + MessageHandlerScript + "</script>";

	public string HostGeo
	{
		get
		{
			if (!SPKillSwitch.IsActivated(SendHostGeoKillSwitch, "01/23/2018", "Send host geo to WAC.") && (SPPersistedObject)null != (SPPersistedObject)(object)SPFarm.Local)
			{
				return SPFarm.Local.InitializationSettings.GetValue<string>("GridNetworkGeo") ?? "NotAvailable";
			}
			return "NotAvailable";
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

	internal string CurrentUserId
	{
		get
		{
			if (SPContext.Current == null || SPContext.Current.Web == null || SPContext.Current.Web.CurrentUser == null)
			{
				return "";
			}
			return SPContext.Current.Web.CurrentUser.UserId.NameId;
		}
	}

	private string MessageHandlerScript
	{
		get
		{
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			string text = ((m_listGuid != Guid.Empty) ? ("'" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_listGuid.ToString()) + "'") : "null");
			if (!SPKillSwitch.IsActivated(DelayLoadResourcesKillSwitch, "11/5/2017", "Postpone scriptlinks switch."))
			{
				return "\r\n                        var webUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_webUrl) + "';\r\n                        var wopiServerUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_wopiServerUrl) + "';\r\n                        var listGuid = " + text + ";\r\n                        var listItemID = " + SPHttpUtility.EcmaScriptStringLiteralEncode(m_listItemID.ToString(CultureInfo.InvariantCulture)) + ";\r\n                        var wopiAction = '" + ((object)m_action).ToString() + "';\r\n                        var isShareByLinkGuestUser = " + (IsShareByLinkGuestUser ? "true" : "false") + ";\r\n\r\n                        function LoadCoreCSS()\r\n                        {\r\n                            var head = document.getElementsByTagName('head')[0];\r\n                            var cssLink = '" + CssLink.MakeCssUrl(SPContext.Current.Web, "corev15.css", false) + "';\r\n                            var aLink = document.createElement('link');\r\n                            aLink.rel = 'stylesheet';\r\n                            aLink.type = 'text/css';\r\n                            aLink.href = cssLink;\r\n                            head.appendChild(aLink);\r\n                        }\r\n\r\n                        function DelayLoadResources() \r\n                        {\r\n                            EnsureScriptFunc('SP.WOPIMessageHandler.js', 'SP.WOPIMessageHandler.WOPIMessageHandler', function () \r\n                                {\r\n                                    SP.WOPIMessageHandler.WOPIMessageHandler.initialize(webUrl, wopiServerUrl, listGuid, listItemID, null, isShareByLinkGuestUser, wopiAction);\r\n                                    isReadyToUploadLogs = true;\r\n                                });\r\n\r\n                            LoadCoreCSS();\r\n                        }";
			}
			string text2 = "\n    var webUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_webUrl) + "';\n    var wopiServerUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_wopiServerUrl) + "';\n    var listGuid = " + text + ";\n    var listItemID = " + SPHttpUtility.EcmaScriptStringLiteralEncode(m_listItemID.ToString(CultureInfo.InvariantCulture)) + ";\n    var wopiAction = '" + ((object)m_action).ToString() + "';\n    var isShareByLinkGuestUser = " + (IsShareByLinkGuestUser ? "true" : "false") + ";\n    EnsureScriptFunc('SP.WOPIMessageHandler.js', 'SP.WOPIMessageHandler.WOPIMessageHandler', function () {\n        SP.WOPIMessageHandler.WOPIMessageHandler.initialize(webUrl, wopiServerUrl, listGuid, listItemID, null, isShareByLinkGuestUser, wopiAction);\n    });\n";
			return text2 + "\r\n                    function LoadCoreCSS()\r\n                    {\r\n                        var head = document.getElementsByTagName('head')[0];\r\n                        var cssLink = '" + CssLink.MakeCssUrl(SPContext.Current.Web, "corev15.css", false) + "';\r\n                        var aLink = document.createElement('link');\r\n                        aLink.rel = 'stylesheet';\r\n                        aLink.type = 'text/css';\r\n                        aLink.href = cssLink;\r\n                        head.appendChild(aLink);\r\n                    }\r\n                    LoadCoreCSS();";
		}
	}

	private void InitializeWithQueryStrings()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		m_action = (SPWOPIAction)3;
		m_accessToken = string.Empty;
		m_accessTokenTtl = 0L;
		m_bundleGetFragmentUrl = string.Empty;
		m_canonicalURL = string.Empty;
		m_canonicalURL = string.Empty;
		m_correlationId = ULS.CorrelationGet();
		m_fileName = string.Empty;
		m_fileGetUrl = string.Empty;
		m_listGuid = Guid.Empty;
		m_listItemID = -1;
		m_nonMobileScript = string.Empty;
		m_webUrl = string.Empty;
		m_wopiTarget = string.Empty;
		m_wopiTargetSrcUrl = string.Empty;
		m_wopiFavIconTarget = string.Empty;
		m_wopiServerUrl = string.Empty;
		m_sourceDoc = HttpContext.Current.Request.QueryString["sourcedoc"] ?? string.Empty;
		string text = HttpContext.Current.Request.QueryString["doctype"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text))
		{
			m_docType = int.Parse(text);
		}
		m_clickTime = (string.IsNullOrEmpty(HttpContext.Current.Request.QueryString["CT"]) ? 0.0 : double.Parse(HttpContext.Current.Request.QueryString["CT"]));
		m_origin = HttpContext.Current.Request.QueryString["OR"] ?? string.Empty;
		m_slrid = HttpContext.Current.Request.QueryString["slrid"] ?? string.Empty;
		if (!string.IsNullOrEmpty(m_slrid) && string.IsNullOrEmpty(m_origin))
		{
			m_origin = "Sharing";
		}
		m_isCreateNew = string.IsNullOrEmpty(m_sourceDoc) && !string.IsNullOrEmpty(text);
		if (!SPKillSwitch.IsActivated(CheckEnvKillSwitch, "12/05/2017", "Check environment from server killswitch."))
		{
			m_env = SPWOPIHost.GetEnvironment();
		}
		else
		{
			m_env = HttpContext.Current.Request.QueryString["env"] ?? "prod";
		}
		m_ext = HttpContext.Current.Request.QueryString["ext"] ?? string.Empty;
		m_fileName = HttpContext.Current.Request.QueryString["fn"] ?? string.Empty;
		string text2 = HttpContext.Current.Request.QueryString["size"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text2))
		{
			m_fileSize = long.Parse(text2);
		}
		m_progId = HttpContext.Current.Request.QueryString["progId"] ?? string.Empty;
		try
		{
			if (!string.IsNullOrEmpty(HttpContext.Current.Request.QueryString["uid"]))
			{
				m_itemUid = new Guid(HttpContext.Current.Request.QueryString["uid"]);
			}
			if (!string.IsNullOrEmpty(HttpContext.Current.Request.QueryString["ListId"]))
			{
				m_listGuid = new Guid(HttpContext.Current.Request.QueryString["ListId"]);
			}
			if (!string.IsNullOrEmpty(HttpContext.Current.Request.QueryString["ListItemId"]))
			{
				m_listItemID = int.Parse(HttpContext.Current.Request.QueryString["ListItemId"]);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23385868u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WopiDocFrame - Guid format issue: uniqueId: {0}, listId: {1} itemId: {2} exception {3}", new object[4]
			{
				HttpContext.Current.Request.QueryString["uid"],
				HttpContext.Current.Request.QueryString["ListId"],
				HttpContext.Current.Request.QueryString["ListItemId"],
				ex
			});
		}
	}

	private void InitializeWithCookies()
	{
		m_predictedOfficeAppEndPoint = string.Empty;
		if (HttpContext.Current != null && HttpContext.Current.Request != null && HttpContext.Current.Request.Cookies != null)
		{
			HttpCookie httpCookie = HttpContext.Current.Request.Cookies["WacDataCenter"];
			if (httpCookie != null)
			{
				m_predictedOfficeAppEndPoint = httpCookie.Value.ToString();
			}
		}
	}

	public void OnLoad(WopiDoc frame)
	{
		try
		{
			InitializeWithQueryStrings();
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CreateWacSessionForPowerPoint) && !SPKillSwitch.IsActivated(StartWacEarlySessionKillSwitch, "03/27/2018", "KillSwitch for Wac session early start."))
			{
				InitializeWithCookies();
			}
			if (!SPKillSwitch.IsActivated(NoEmitNavigationInfoKillSwitch, "09/15/2017", "Set WOPI save Flag to ignore requried property"))
			{
				SPThreadContext.Items["WOPINoEmitNavInfo"] = true;
			}
			if (m_isCreateNew)
			{
				OnLoadHelperCreateNew(frame);
			}
			else
			{
				OnLoadHelper(frame);
			}
		}
		catch (Exception ex)
		{
			if (SPUtility.FIsFatalException(ex))
			{
				throw;
			}
			ULS.SendTraceTag(22688728u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WopiDoc - Unhandled exception: {0}", new object[1] { ex });
			SPUtility.TransferToErrorPage(string.Empty);
		}
	}

	private string GetMediaTAGenerateSSRUrl(string prefetchAndCacheSSRCorrelationId)
	{
		return GetMediaTAGenerateSSRUrl(prefetchAndCacheSSRCorrelationId, reProcess: false);
	}

	private string GetMediaTAGenerateSSRUrl(string prefetchAndCacheSSRCorrelationId, bool reProcess)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		try
		{
			ULS.SendTraceTag(33568030u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "GetMediaTAGenerateSSRUrl: Starting... (prefetchAndCacheSSRCorrelationId = {0}) , (reProcess = {1})", new object[2] { prefetchAndCacheSSRCorrelationId, reProcess });
			MediaTAUrlGenerator val = new MediaTAUrlGenerator(m_web, m_web.Url, m_listGuid, m_itemUid, m_ext, m_documentLevel, false, prefetchAndCacheSSRCorrelationId);
			string text = val.GenerateOfficeBundleGenerateUrl(false);
			ULS.SendTraceTag(33568031u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "GetMediaTAGenerateSSRUrl: successfully got the url... (prefetchAndCacheSSRCorrelationId = {0}), (url = {1}), (reProcess = {2})", new object[3] { prefetchAndCacheSSRCorrelationId, text, reProcess });
			if (reProcess)
			{
				text += "&reprocess=true";
			}
			if (SPUnifiedAppsDistributedCacheUtils.SendCAndETagsForForceRegenerateBundle)
			{
				text = text + "&eTag=" + (string.IsNullOrWhiteSpace(m_eTag) ? string.Empty : HttpUtility.UrlEncode(m_eTag)) + "&cTag=" + (string.IsNullOrWhiteSpace(m_cTag) ? string.Empty : HttpUtility.UrlEncode(m_cTag));
			}
			return text;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(33568032u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "GetMediaTAGenerateSSRUrl: failed for (prefetchAndCacheSSRCorrelationId = {0}), (reProcess = {1}) with error:{2}", new object[3] { prefetchAndCacheSSRCorrelationId, reProcess, ex });
		}
		return string.Empty;
	}

	private string GenerateExtendSSRExpirationUrl(string prefetchAndCacheSSRCorrelationId)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		try
		{
			ULS.SendTraceTag(35143843u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "GenerateExtendSSRExpirationUrl: Starting... (prefetchAndCacheSSRCorrelationId = {0})", new object[1] { prefetchAndCacheSSRCorrelationId });
			MediaTAUrlGenerator val = new MediaTAUrlGenerator(m_web, m_web.Url, m_listGuid, m_itemUid, m_ext, m_documentLevel, false, prefetchAndCacheSSRCorrelationId);
			string text = val.GenerateExtendCacheExpirationUrl(false);
			ULS.SendTraceTag(35143872u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "GenerateExtendSSRExpirationUrl: successfully got the url... (prefetchAndCacheSSRCorrelationId = {0}, url {1} )", new object[2] { prefetchAndCacheSSRCorrelationId, text });
			return text;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35143873u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "GenerateExtendSSRExpirationUrl: failed for (prefetchAndCacheSSRCorrelationId = {0}) with error:{1}", new object[2] { prefetchAndCacheSSRCorrelationId, ex });
		}
		return string.Empty;
	}

	private bool? DoesOfficeBundleExist(SPFile file, string prefetchAndCacheSSRCorrelationId)
	{
		//IL_0a11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0902: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		SPUnifiedAppsOfficeBundleQosEvent val = null;
		try
		{
			val = new SPUnifiedAppsOfficeBundleQosEvent();
			((SPUnifiedAppsOfficeBundleQosEventBase)val).UlsPrefetchCorrelationId = prefetchAndCacheSSRCorrelationId;
			((SPUnifiedAppsOfficeBundleQosEventBase)val).DocId = m_itemUid.ToString();
			((SPUnifiedAppsOfficeBundleQosEventBase)val).DocExt = m_ext;
			((SPUnifiedAppsOfficeBundleQosEventBase)val).DocLevel = ((object)m_documentLevel).ToString();
			if (m_documentCreatedTime.HasValue)
			{
				((SPUnifiedAppsOfficeBundleQosEventBase)val).DocCreatedTimeUTC = m_documentCreatedTime.Value.ToString("o", CultureInfo.InvariantCulture);
			}
			_ = file.TimeLastModified;
			((SPUnifiedAppsOfficeBundleQosEventBase)val).DocLastModifiedTimeUTC = file.TimeLastModified.ToString("o", CultureInfo.InvariantCulture);
			_ = file.SiteId;
			val.SPSiteId = file.SiteId.ToString();
			string text = file.Properties["vti_mediaservicemetadata"] as string;
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(34182478u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "Not generating bundle url: MediaServiceMetaData is null/empty. (prefetchAndCacheSSRCorrelationId = {0}), (DocCreatedTime = {1}), (DocLastModified = {2}), (DocLevel = {3}), (DocId = {4}), (DocExtn = {5})", new object[6] { prefetchAndCacheSSRCorrelationId, m_documentCreatedTime, file.TimeLastModified, m_documentLevel, m_itemUid, m_ext });
				m_officeBundleCacheMissInfo = "OfficeBundleTagsNullOrEmptyInMeta";
				((SPUnifiedAppsOfficeBundleQosEventBase)val).Status = "EmptyOrMissingMediaServiceMetaDataTag";
				SPLogger.LogEvent((object)val, (SPLogLevel)4, "DoesOfficeBundleExist", "d:\\dbs\\el\\zlt\\dev\\sts\\STSPost\\wopidoc.aspx.cs", 1819);
				return false;
			}
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			Dictionary<string, object> dictionary = javaScriptSerializer.Deserialize<Dictionary<string, object>>(text);
			if (dictionary == null || !dictionary.ContainsKey("officeBundle"))
			{
				ULS.SendTraceTag(34182479u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "Not generating bundle url: OfficeBundle is missing. (prefetchAndCacheSSRCorrelationId = {0}), (DocCreatedTime = {1}), (DocLastModified = {2}), (DocLevel = {3}) (DocId = {4}), (DocExtn = {5})", new object[6] { prefetchAndCacheSSRCorrelationId, m_documentCreatedTime, file.TimeLastModified, m_documentLevel, m_itemUid, m_ext });
				m_officeBundleCacheMissInfo = "OfficeBundleTagsNullOrEmptyInMeta";
				((SPUnifiedAppsOfficeBundleQosEventBase)val).Status = "MissingOfficeBundleTag";
				SPLogger.LogEvent((object)val, (SPLogLevel)4, "DoesOfficeBundleExist", "d:\\dbs\\el\\zlt\\dev\\sts\\STSPost\\wopidoc.aspx.cs", 1840);
				return false;
			}
			if (!(dictionary["officeBundle"] is Dictionary<string, object> dictionary2))
			{
				ULS.SendTraceTag(34182480u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "Not generating bundle url: OfficeBundle is null. (prefetchAndCacheSSRCorrelationId = {0}), (DocCreatedTime = {1}), (DocLastModified = {2}), (DocLevel = {3}) (DocId = {4}), (DocExtn = {5})", new object[6] { prefetchAndCacheSSRCorrelationId, m_documentCreatedTime, file.TimeLastModified, m_documentLevel, m_itemUid, m_ext });
				m_officeBundleCacheMissInfo = "OfficeBundleTagsNullOrEmptyInMeta";
				((SPUnifiedAppsOfficeBundleQosEventBase)val).Status = "EmptyOrNullOfficeBundleTag";
				SPLogger.LogEvent((object)val, (SPLogLevel)4, "DoesOfficeBundleExist", "d:\\dbs\\el\\zlt\\dev\\sts\\STSPost\\wopidoc.aspx.cs", 1859);
				return false;
			}
			if (SPUnifiedAppsDistributedCacheUtils.RecordBundleGenerationReason)
			{
				object value = null;
				if (dictionary2.TryGetValue("generationReason", out value) && value != null && !string.IsNullOrWhiteSpace(value.ToString()))
				{
					((SPUnifiedAppsOfficeBundleQosEventBase)val).GenerationReason = value.ToString();
				}
			}
			object value2 = null;
			if (dictionary2.TryGetValue("fatalError", out value2) && value2.Equals(true))
			{
				ULS.SendTraceTag(34182481u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "Not generating bundle url: OfficeBundle has a fatalError indicating a failure. (prefetchAndCacheSSRCorrelationId = {0}), (DocCreatedTime = {1}), (DocLastModified = {2}), (DocLevel = {3}) (DocId = {4}), (DocExtn = {5})", new object[6] { prefetchAndCacheSSRCorrelationId, m_documentCreatedTime, file.TimeLastModified, m_documentLevel, m_itemUid, m_ext });
				m_officeBundleCacheMissInfo = "FatalError";
				object value3 = null;
				if (dictionary2.TryGetValue("errorInfo", out value3) && value3 != null && !string.IsNullOrWhiteSpace(value3.ToString()))
				{
					m_officeBundleCacheMissInfo = value3.ToString();
				}
				((SPUnifiedAppsOfficeBundleQosEventBase)val).Status = m_officeBundleCacheMissInfo;
				SPLogger.LogEvent((object)val, (SPLogLevel)4, "DoesOfficeBundleExist", "d:\\dbs\\el\\zlt\\dev\\sts\\STSPost\\wopidoc.aspx.cs", 1899);
				return false;
			}
			string format = "o";
			object value4 = null;
			DateTime result = DateTime.MaxValue;
			if (dictionary2.TryGetValue("generationTime", out value4) || dictionary.TryGetValue("generationTime", out value4) || dictionary.TryGetValue("timestamp", out value4))
			{
				if (DateTime.TryParseExact(value4.ToString(), format, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out result))
				{
					m_officeBundleGenerationTime = result;
				}
				else
				{
					m_officeBundleGenerationTime = DateTime.MinValue;
				}
			}
			object value5 = null;
			DateTime result2 = DateTime.MaxValue;
			if (dictionary.TryGetValue("lastStreamUpdateTime", out value5))
			{
				if (DateTime.TryParseExact(value5.ToString(), format, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out result2))
				{
					m_officeBundleLastUpdateTime = result2;
				}
				else
				{
					m_officeBundleLastUpdateTime = DateTime.MinValue;
				}
			}
			TimeSpan? lifeTime = PartitionDefinition.Preview.LifeTime;
			bool? flag = null;
			double num = double.MinValue;
			if (m_officeBundleGenerationTime.HasValue && m_officeBundleGenerationTime.Value != DateTime.MinValue)
			{
				num = (DateTime.UtcNow - m_officeBundleGenerationTime.Value).TotalDays;
				flag = num >= lifeTime.Value.TotalDays;
			}
			double num2 = double.MinValue;
			if ((!flag.HasValue || flag.Value) && m_officeBundleLastUpdateTime.HasValue && m_officeBundleLastUpdateTime.Value != DateTime.MinValue)
			{
				num2 = (DateTime.UtcNow - m_officeBundleLastUpdateTime.Value).TotalDays;
				flag = num2 >= lifeTime.Value.TotalDays;
			}
			if (flag.HasValue && flag.Value)
			{
				ULS.SendTraceTag(33899607u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "Not generating bundle url: OfficeBundle is expired. (BundleGenerationTime = {0}), (BundleGeneration Age = {1}) days, (BundleLastUpdateTime = {2}) (BundleLastupdate Age = {3}) days, (DocLastModified = {4}), (prefetchAndCacheSSRCorrelationId = {5}), (DocCreatedTime = {6}), (DocLevel = {7}), (DocId = {8}), (DocExtn = {9})", new object[10] { m_officeBundleGenerationTime, num, m_officeBundleLastUpdateTime, num2, file.TimeLastModified, prefetchAndCacheSSRCorrelationId, m_documentCreatedTime, m_documentLevel, m_itemUid, m_ext });
				m_officeBundleCacheMissInfo = "BundleExpired";
				if (m_officeBundleGenerationTime.HasValue)
				{
					val.BundleGenerationTimeUTC = m_officeBundleGenerationTime.Value.ToString("o", CultureInfo.InvariantCulture);
				}
				if (m_officeBundleLastUpdateTime.HasValue)
				{
					val.BundleLastUpdatedTimeUTC = m_officeBundleLastUpdateTime.Value.ToString("o", CultureInfo.InvariantCulture);
				}
				((SPUnifiedAppsOfficeBundleQosEventBase)val).Status = "Expired";
				SPLogger.LogEvent((object)val, (SPLogLevel)4, "DoesOfficeBundleExist", "d:\\dbs\\el\\zlt\\dev\\sts\\STSPost\\wopidoc.aspx.cs", 1989);
				return false;
			}
			if (SPUnifiedAppsDistributedCacheUtils.ForceRegenerateBundle && (lifeTime.Value.TotalDays - num <= 5.0 || lifeTime.Value.TotalDays - num2 <= 5.0))
			{
				try
				{
					ULS.SendTraceTag(36549836u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "OfficeBundle is about to expire : kicking off GenerateSSROnDemand to force regenerate (prefetchAndCacheSSRCorrelationId = {0})", new object[1] { prefetchAndCacheSSRCorrelationId });
					string webUrl = m_web.Url;
					string mediaTAGenerateSSRUrl = GetMediaTAGenerateSSRUrl(prefetchAndCacheSSRCorrelationId, reProcess: true);
					Task.Factory.StartNew(delegate
					{
						SPUnifiedAppsDistributedCacheUtils.GenerateSSROnDemand(webUrl, mediaTAGenerateSSRUrl, prefetchAndCacheSSRCorrelationId);
					});
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36549837u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "Failed to kick off GenerateSSROnDemand task for (prefetchAndCacheSSRCorrelationId = {0}) with error {1}", new object[2] { prefetchAndCacheSSRCorrelationId, ex });
				}
			}
			ULS.SendTraceTag(33899608u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "OfficeBundle is valid. (BundleGenerationTime = {0}), (BundleGeneration Age = {1}) days, (BundleLastUpdateTime = {2}) (BundleLastupdate Age = {3}) days, (DocLastModified = {4}), (prefetchAndCacheSSRCorrelationId = {5}) , (DocCreatedTime = {6}), (DocLevel = {7}), (DocId = {8}), (DocExtn = {9})", new object[10] { result, num, result2, num2, file.TimeLastModified, prefetchAndCacheSSRCorrelationId, m_documentCreatedTime, m_documentLevel, m_itemUid, m_ext });
			m_officeBundleCacheHitInfo = "ValidBundle";
			if (m_officeBundleGenerationTime.HasValue)
			{
				val.BundleGenerationTimeUTC = m_officeBundleGenerationTime.Value.ToString("o", CultureInfo.InvariantCulture);
			}
			if (m_officeBundleLastUpdateTime.HasValue)
			{
				val.BundleLastUpdatedTimeUTC = m_officeBundleLastUpdateTime.Value.ToString("o", CultureInfo.InvariantCulture);
			}
			((SPUnifiedAppsOfficeBundleQosEventBase)val).Status = "Valid";
			SPLogger.LogEvent((object)val, (SPLogLevel)4, "DoesOfficeBundleExist", "d:\\dbs\\el\\zlt\\dev\\sts\\STSPost\\wopidoc.aspx.cs", 2045);
			return true;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(34182482u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "Unable to parse media service fast meta data (prefetchAndCacheSSRCorrelationId = {0}), (DocCreatedTime = {1}), (DocLastModified = {2}), (DocLevel = {3}), (DocId = {4}), (DocExtn = {5}), (Error = {6})", new object[7] { prefetchAndCacheSSRCorrelationId, m_documentCreatedTime, file.TimeLastModified, m_documentLevel, m_itemUid, m_ext, ex2 });
			m_officeBundleCacheMissInfo = "UnexpectedError";
			((SPUnifiedAppsOfficeBundleQosEventBase)val).Status = "Unknown";
			SPLogger.LogEvent((object)val, (SPLogLevel)4, "DoesOfficeBundleExist", "d:\\dbs\\el\\zlt\\dev\\sts\\STSPost\\wopidoc.aspx.cs", 2063);
			return false;
		}
	}

	private string GetPreAuthorizedFileDownloadUrl(SPFile file, Guid uniqueId, SPWeb web, bool isShareByLinkRequest)
	{
		try
		{
			DateTime dateTime = DateTime.UtcNow.Add(TimeSpan.FromHours(10.0));
			string uri = SPUtility.DetermineLayoutsUrl(web, HttpContext.Current, false, true) + "download.aspx";
			UriBuilder uriBuilder = new UriBuilder(uri);
			uriBuilder.Query = $"UniqueId={uniqueId}&Translate=false";
			bool flag = isShareByLinkRequest && web.CurrentUser != null && web.CurrentUser.IsShareByLinkGuestUser;
			Uri uri2 = ProofTokenUtility.AddHashedProofTokenToUri(web, uriBuilder.Uri, dateTime, true, flag);
			return uri2.AbsoluteUri;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23992386u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "Error generating pre authorized file download url: {0}", new object[1] { ex });
			throw;
		}
	}

	internal static void RedirectToOneUpView(SPFile file)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!SPKillSwitch.IsActivated(VisioRedirectKillSwitch, "01/25/2018", "No Visio Mobile Redirect"))
			{
				string extension = Path.GetExtension(file.Name);
				string[] array = visioMetroExtensions;
				foreach (string value in array)
				{
					if (extension.Equals(value, StringComparison.OrdinalIgnoreCase))
					{
						return;
					}
				}
			}
			SPList containingList = file.GetContainingList();
			if (containingList != null && containingList.DefaultView != null)
			{
				SPRedirectFlags val = (SPRedirectFlags)0;
				NameValueCollection nameValueCollection = new NameValueCollection();
				nameValueCollection.Add("id", file.ServerRelativePath.DecodedUrl);
				nameValueCollection.Add("parent", file.ParentFolder.ServerRelativePath.DecodedUrl);
				NameValueCollection nameValueCollection2 = nameValueCollection;
				string text;
				if (SPUtility.IsMySiteDocumentLibrary(containingList.BaseTemplate))
				{
					SPWeb parentWeb = containingList.ParentWeb;
					text = SPUrlUtility.CombineUrl(parentWeb.Path.DecodedUrl, SPUtility.GetLayoutsFolder(parentWeb) + "/onedrive.aspx");
				}
				else
				{
					text = containingList.DefaultView.ServerRelativePath.DecodedUrl;
				}
				SPUtility.Redirect(text, val, HttpContext.Current, SPUtility.BuildQueryString(nameValueCollection2));
			}
		}
		catch (ThreadAbortException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(24450059u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "Unable to redirect for mobile pages to OneUp view with error: {0}", new object[1] { ex2 });
		}
	}

	private void HandleOAuthChecks(SPReliabilityMonitor monitor, bool isWopiDoc2, bool isMySite)
	{
		string text = default(string);
		if (!SPWOPIHost.SuccessfulValidationsIfOAuthRequest(ref text))
		{
			ULS.SendTraceTag(35734024u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "Invalid OAuth call to WopiDoc.");
			LogOnLoadExpectedFailureTag(monitor, isWopiDoc2, isMySite, TaggingUtilities.ReserveTag(35734025u), TaggingUtilities.ReserveTag(35734026u), TaggingUtilities.ReserveTag(35734027u), TaggingUtilities.ReserveTag(35734028u), "Invalid OAuth call to WopiDoc.aspx");
			SPUtility.TransferToErrorPage(text);
		}
	}

	private void RedirectMobileIfNecessary(SPFile file)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		if (!SPKillSwitch.IsActivated(SPWOPIHost.MoveToDocAspxKillSwitch, "08/13/2017", "Reirect For Mobile") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WebEqualOneRedirectToDocAspx) && HttpContext.Current != null && file != null && (SPMobileUtility.IsMobileRequest(HttpContext.Current, SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "ExcludeIPadFromMobile")) || ((int)file.VirusStatus != 0 && (int)file.VirusStatus != 3)))
		{
			RedirectToOneUpView(file);
		}
	}

	private void OnLoadHelper(WopiDoc frame)
	{
		//IL_0fd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd7: Invalid comparison between I4 and Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_0fdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe1: Invalid comparison between I4 and Unknown
		//IL_0fe6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0feb: Invalid comparison between I4 and Unknown
		//IL_1024: Unknown result type (might be due to invalid IL or missing references)
		//IL_102a: Invalid comparison between Unknown and I4
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a10: Invalid comparison between Unknown and I4
		//IL_09bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b13: Expected O, but got Unknown
		//IL_0adf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae6: Expected O, but got Unknown
		//IL_0aa9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aae: Unknown result type (might be due to invalid IL or missing references)
		bool flag = frame == null;
		bool flag2 = false;
		bool isMySite = false;
		bool flag3 = SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "FixProgId");
		string scenarioName = string.Empty;
		uint startTag = 0u;
		uint successTag = 0u;
		uint unexpectedFailureTag = 0u;
		GetScenarioTags(flag, isLoadHelper: true, out scenarioName, out startTag, out successTag, out unexpectedFailureTag);
		HttpContext.Current.Response.Cache.SetCacheability(HttpCacheability.NoCache);
		HttpContext.Current.Response.Cache.SetNoStore();
		HttpContext.Current.Response.AppendHeader("P3P", "CP=\"CAO DSP COR ADMa DEV CONi TELi CUR PSA PSD TAI IVDi OUR SAMi BUS DEM NAV STA UNI COM INT PHY ONL FIN PUR\"");
		SPReliabilityMonitor val = new SPReliabilityMonitor(scenarioName, startTag, successTag, unexpectedFailureTag, (Enum)(object)(SPComponentId)48, (Enum)(object)(SPFeatureId)137, (Enum)(object)(SPOperationId)(flag ? 1199 : 1204), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			SPWeb val2 = null;
			SPRegionalSettings val3 = null;
			string empty = string.Empty;
			SPSharingLinkHandler val4 = ((val2 == null) ? SPSharingLinkHandler.Create(HttpContext.Current) : SPSharingLinkHandler.Create(new Uri(m_sourceDoc), val2));
			try
			{
				HttpContext context = val4.Context;
				if (val4.IsShareByLinkRequest)
				{
					context = val4.Context;
					if (context == null)
					{
						ULS.SendTraceTag(22688729u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WopiDocHelper: Http context from share-by-link is NULL.");
						LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22824710u), TaggingUtilities.ReserveTag(22824711u), TaggingUtilities.ReserveTag(22824712u), TaggingUtilities.ReserveTag(22824713u), "Anonymous sharing (share-by-link) httpContext variable is null.");
						SPUtility.TransferToErrorPage(string.Empty);
						return;
					}
				}
				m_action = SPWOPIHost.GetSPWopiAction(context);
				if (val4.IsShareByLinkRequest)
				{
					if (flag)
					{
						ULS.SendTraceTag(22688734u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WopiFrame: frame should not be empty for share-by-link.");
						LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22824714u), TaggingUtilities.ReserveTag(22824715u), TaggingUtilities.ReserveTag(22824716u), TaggingUtilities.ReserveTag(22824717u), "Anonymous sharing (share-by-link) should not be using WOPIFrame2 since authentication isn't necessary for anonymous sharing.");
						SPUtility.TransferToErrorPage(string.Empty);
						return;
					}
				}
				else if (!flag && !flag2 && !ISWebAnonymousEnabled())
				{
					HandleOAuthChecks(val, flag, isMySite);
					if (!SPUtilityInternal.IsUserAuthenticated)
					{
						bool bCanSilentlyAuthenticate = false;
						if (IsSilientAuthentication(val, flag, isMySite, m_action, out bCanSilentlyAuthenticate))
						{
							string text = RenderDoc2RedirectUrl(bCanSilentlyAuthenticate, m_action, frame);
							ULS.SendTraceTag(22913432u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WopiDoc: should redirect to {0} for authentication.", new object[1] { text });
							if (bCanSilentlyAuthenticate)
							{
								SPReliabilityMonitorBase.WriteUsageTag(22824719u, "SilentAuth for Interactive Preview/embedView: number of redirects from WOPIDoc.aspx to WOPIDoc2.aspx authentication.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
							}
							else
							{
								SPReliabilityMonitorBase.WriteUsageTag(22913433u, "Number of redirects from doc.aspx to doc2.aspx for authentication.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
							}
							((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
							context.Response.Redirect(text);
						}
						return;
					}
				}
				string empty2 = string.Empty;
				if (val4.IsShareByLinkRequest)
				{
					((DeltaPage)frame).SuppressDelta = true;
					if (!ValidateShareByLink(val, flag, isMySite, flag3, val4))
					{
						return;
					}
				}
				SPFile val5 = null;
				bool wopiTargetInfo;
				string text2 = default(string);
				try
				{
					wopiTargetInfo = SPWOPIHost.GetWopiTargetInfo(val4, context, ref m_web, ref m_fileOrFolderObject, ref val3, ref text2, ref m_listGuid, ref m_listItemID, val2, flag3);
				}
				catch (FileNotFoundException ex)
				{
					ULS.SendTraceTag(22688770u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WopiDoc: File not found from GetWopiTargetInfo. [URL: {0}, Exception: {1}]", new object[2]
					{
						SPAlternateUrl.ContextUri,
						ex
					});
					LogOnLoadExpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22913434u), TaggingUtilities.ReserveTag(22913435u), TaggingUtilities.ReserveTag(22913436u), TaggingUtilities.ReserveTag(22913437u), string.Concat("File does not exist error. [URL: ", SPAlternateUrl.ContextUri, ", Exception: ", ex, "]"));
					SPUtility.TransferToErrorPage(SPResource.GetString("ItemGone", new object[0]));
					return;
				}
				catch (InvalidOperationException ex2)
				{
					ULS.SendTraceTag(22688775u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WopiDoc: InvalidOperation from GetWopiTargetInfo. [URL: {0}, Exception: {1}]", new object[2]
					{
						SPAlternateUrl.ContextUri,
						ex2
					});
					LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22913438u), TaggingUtilities.ReserveTag(22913439u), TaggingUtilities.ReserveTag(22913440u), TaggingUtilities.ReserveTag(22913441u), string.Concat("Anonymous sharing (share-by-link) does not support WOPI. [URL: ", SPAlternateUrl.ContextUri, ", Exception: ", ex2, "]"));
					throw;
				}
				catch (ThreadAbortException ex3)
				{
					LogOnLoadExpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22913442u), TaggingUtilities.ReserveTag(22913443u), TaggingUtilities.ReserveTag(22913472u), TaggingUtilities.ReserveTag(22913473u), string.Concat("GetWopiTargetInfo threw a ThreadAbortException. [URL: ", SPAlternateUrl.ContextUri, ", Exception: ", ex3, "]"));
					throw;
				}
				if (!wopiTargetInfo)
				{
					ULS.SendTraceTag(22688784u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WopiDoc: failed to get target information. [URL: {0}]", new object[1] { SPAlternateUrl.ContextUri });
					LogOnLoadExpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22913474u), TaggingUtilities.ReserveTag(22913475u), TaggingUtilities.ReserveTag(22913476u), TaggingUtilities.ReserveTag(22913477u), string.Concat("Failed to get WOPI target information due to either errors in parsing the ID or getting the object of a file or folder.[URL: ", SPAlternateUrl.ContextUri, "]"));
					SPUtility.TransferToErrorPage(text2);
					return;
				}
				try
				{
					object fileOrFolderObject = m_fileOrFolderObject;
					val5 = (SPFile)((fileOrFolderObject is SPFile) ? fileOrFolderObject : null);
					RedirectMobileIfNecessary(val5);
					if (!((!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocAspxSingleFlush)) ? SPWOPIHost.GetDocWebAppUrl(context, m_web, ref m_fileOrFolderObject, ref m_action, val3, ref m_wopiTarget, ref m_wopiFavIconTarget, ref m_wopiBootstrapperUrl, ref m_ext, ref m_progId, ref m_appName, ref text2, ref empty2) : SPWOPIHost.GetWOPITargetInternalForDocAspx(context, m_web, ref m_fileOrFolderObject, ref m_action, val3, (string)null, (string)null, 0L, ref m_wopiTarget, ref m_wopiFavIconTarget, ref m_wopiBootstrapperUrl, ref m_accessToken, ref m_accessTokenTtl, ref text2, ref empty2, ref m_allowedOrigins, ref m_ext, ref m_progId, ref m_appName, ref m_wopiTargetSrcUrl, (string)null)))
					{
						if (!string.IsNullOrEmpty(empty2))
						{
							ULS.SendTraceTag(22688789u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WopiDoc: GetDocWebAppUrl need to redirect to url {0}.", new object[1] { empty2 });
							LogOnLoadUsageTag(flag, isMySite, TaggingUtilities.ReserveTag(22913478u), TaggingUtilities.ReserveTag(22913479u), TaggingUtilities.ReserveTag(22913480u), TaggingUtilities.ReserveTag(22913481u), "Number of redirects caused by GetDocWebAppUrl().");
							((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
							SPUtility.Redirect(empty2, (SPRedirectFlags)1, context);
						}
						else
						{
							ULS.SendTraceTag(22688794u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "GetDocWebAppUrl failed to get WebApp Url.");
							LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22913482u), TaggingUtilities.ReserveTag(22913483u), TaggingUtilities.ReserveTag(22913484u), TaggingUtilities.ReserveTag(22913485u), "GetDocWebAppUrl returned false (no iframe URL generated) with no redirect URL.");
							SPUtility.TransferToErrorPage(text2);
						}
						return;
					}
					if (string.IsNullOrEmpty(m_wopiTarget))
					{
						ULS.SendTraceTag(22688799u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "GetDocWebAppUrl return success but WopiTarget is empty. [URL: {0}]", new object[1] { SPAlternateUrl.ContextUri });
						LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22913486u), TaggingUtilities.ReserveTag(22913487u), TaggingUtilities.ReserveTag(22913488u), TaggingUtilities.ReserveTag(22913489u), string.Concat("GetDocWebAppUrl returned true but the WopiTarget URL is null or empty. [URL: ", SPAlternateUrl.ContextUri, "]"));
						SPUtility.TransferToErrorPage(string.Empty);
						return;
					}
					m_isFolder = m_fileOrFolderObject is SPFolder;
					if (m_fileOrFolderObject != null && !SPWOPIHost.TryGetObjectInfo(m_fileOrFolderObject, ref m_web, ref empty, ref m_fileName, ref m_progId))
					{
						ULS.SendTraceTag(22688832u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WopiDoc: failed to get object information for request {0}.", new object[1] { SPAlternateUrl.ContextUri });
						LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22913490u), TaggingUtilities.ReserveTag(22913491u), TaggingUtilities.ReserveTag(22913492u), TaggingUtilities.ReserveTag(22913493u), string.Concat("Failed to get object information because file and folder objects are null. [URL: ", SPAlternateUrl.ContextUri, "]"));
						return;
					}
				}
				catch (Exception ex4)
				{
					if (ex4 is ThreadAbortException)
					{
						LogOnLoadExpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22913494u), TaggingUtilities.ReserveTag(22913495u), TaggingUtilities.ReserveTag(22913496u), TaggingUtilities.ReserveTag(22913497u), "GetDocWebAppUrl threw a ThreadAbortException. [Exception: " + ex4.ToString() + "]");
					}
					else
					{
						ULS.SendTraceTag(22688842u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "GetDocWebAppUrl failed. [URL: {0}, Exception: {1}]", new object[2]
						{
							SPAlternateUrl.ContextUri,
							ex4
						});
						LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22913498u), TaggingUtilities.ReserveTag(22913499u), TaggingUtilities.ReserveTag(22913500u), TaggingUtilities.ReserveTag(22913501u), "GetDocWebAppUrl threw an exception. [Exception: " + ex4.ToString() + "]");
					}
					throw;
				}
				m_itemUid = ((val5 != null) ? val5.UniqueId : m_itemUid);
				if (SPUnifiedAppsDistributedCacheUtils.SendCAndETagsForForceRegenerateBundle && val5 != null)
				{
					m_cTag = val5.ContentTag;
					m_eTag = val5.ETag;
				}
				bool flag4 = false;
				flag4 = ((!SPUnifiedAppsDistributedCacheUtils.MakePrefetchCapableForAllDocTypes) ? (!string.IsNullOrWhiteSpace(m_ext) && m_ext.Equals(".docx", StringComparison.InvariantCultureIgnoreCase)) : SPUnifiedAppsDistributedCacheUtils.IsPrefetchSupportedDocType(m_ext));
				string prefetchAndCacheSSRCorrelationId = string.Empty;
				if (!SPKillSwitch.IsActivated(CollectOfficeBundleQosForAllFileTypesKillSwitch, "02/05/2018", "CollectOfficeBundleQosForAllFileTypes"))
				{
					if (val5 != null)
					{
						m_documentCreatedTime = val5.TimeCreated;
						m_documentLevel = val5.Level;
					}
					prefetchAndCacheSSRCorrelationId = ((ULS.CorrelationGetVisibleID() != Guid.Empty) ? ULS.CorrelationGetVisibleID().ToString() : Guid.NewGuid().ToString());
				}
				if ((int)m_action != 2 || SPKillSwitch.IsActivated(CreateNewKillSwitch, "1/19/2018", "killswitch for CreateNew change."))
				{
					MediaTAUrlGenerator val6 = null;
					if (val5 != null && flag4)
					{
						if (SPKillSwitch.IsActivated(CollectOfficeBundleQosForAllFileTypesKillSwitch, "02/05/2018", "CollectOfficeBundleQosForAllFileTypes"))
						{
							prefetchAndCacheSSRCorrelationId = ((ULS.CorrelationGetVisibleID() != Guid.Empty) ? ULS.CorrelationGetVisibleID().ToString() : Guid.NewGuid().ToString());
							m_documentCreatedTime = val5.TimeCreated;
							m_documentLevel = val5.Level;
						}
						val6 = new MediaTAUrlGenerator(m_web, m_web.Url, m_listGuid, m_itemUid, m_ext, (SPFileLevel)1, true, prefetchAndCacheSSRCorrelationId);
					}
					else
					{
						val6 = new MediaTAUrlGenerator(m_web, m_web.Url, m_listGuid, m_itemUid, m_ext, (SPFileLevel)1);
					}
					if (val5 != null)
					{
						m_fileGetUrl = GetPreAuthorizedFileDownloadUrl(val5, m_itemUid, m_web, val4.IsShareByLinkRequest);
					}
					else
					{
						ULS.SendTraceTag(23738464u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "Unable to generate download.aspx file get URL because spFile is null. Fallback to VROOM endpoint.");
					}
					if (string.IsNullOrEmpty(m_fileGetUrl))
					{
						bool flag5 = val4.IsShareByLinkRequest && m_web.CurrentUser != null && m_web.CurrentUser.IsShareByLinkGuestUser;
						UriBuilder uriBuilder = new UriBuilder(val6.GetSpResourceUrlWithProofToken(flag5));
						if (!SPKillSwitch.IsActivated(FileGetFileKillSwitch, "07/10/2017", "MediaTA GetFileUrl."))
						{
							uriBuilder.Path += "/content";
						}
						else
						{
							uriBuilder.Path += "/versions/Published/streams/content/streamContent";
						}
						m_fileGetUrl = uriBuilder.Uri.AbsoluteUri;
					}
					bool? flag6 = DoesOfficeBundleExist(val5, prefetchAndCacheSSRCorrelationId);
					if (val5 != null && flag6.HasValue && !flag6.Value)
					{
						m_bundleGetFragmentUrl = string.Empty;
						if (val5 != null && m_web != null)
						{
							if (flag4)
							{
								try
								{
									ULS.SendTraceTag(26023504u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "PrefetchAndCacheSSRForUnifiedApps: kicking off GenerateSSROnDemand (prefetchAndCacheSSRCorrelationId = {0})", new object[1] { prefetchAndCacheSSRCorrelationId });
									string webUrl = m_web.Url;
									string mediaTAGenerateSSRUrl = GetMediaTAGenerateSSRUrl(prefetchAndCacheSSRCorrelationId);
									Task.Factory.StartNew(delegate
									{
										SPUnifiedAppsDistributedCacheUtils.GenerateSSROnDemand(webUrl, mediaTAGenerateSSRUrl, prefetchAndCacheSSRCorrelationId);
									});
								}
								catch (Exception ex5)
								{
									ULS.SendTraceTag(26023505u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "PrefetchAndCacheSSRForUnifiedApps: Failed to kick off GenerateSSROnDemand task for (prefetchAndCacheSSRCorrelationId = {0}) with error {1}", new object[2] { prefetchAndCacheSSRCorrelationId, ex5 });
								}
							}
							else
							{
								ULS.SendTraceTag(26023506u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "PrefetchAndCacheSSRForUnifiedApps: (prefetchAndCacheSSRCorrelationId = {0}) document type {0} is not supported!", new object[2] { prefetchAndCacheSSRCorrelationId, m_ext });
							}
						}
						else
						{
							ULS.SendTraceTag(26023507u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "PrefetchAndCacheSSRForUnifiedApps: SpFile is null, skipping signal to generate SSR. (prefetchAndCacheSSRCorrelationId = {0})", new object[1] { prefetchAndCacheSSRCorrelationId });
						}
					}
					else
					{
						m_bundleGetFragmentUrl = GetOfficeBundleFragmentUrl(val6.SpResourceUrl);
						if (val5 != null && m_web != null)
						{
							if (flag4)
							{
								try
								{
									ULS.SendTraceTag(24261972u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "PrefetchAndCacheSSRForUnifiedApps: kicking off TryPrefetchAndCacheSSRForUnifiedApps");
									string webUrl2 = m_web.Url;
									Guid fileUniqueId = val5.UniqueId;
									string mediaTAGenerateSSRUrl2 = GetMediaTAGenerateSSRUrl(prefetchAndCacheSSRCorrelationId);
									Task.Factory.StartNew(() => SPUnifiedAppsDistributedCacheUtils.TryPrefetchAndCacheSSRForUnifiedApps(webUrl2, fileUniqueId, SPUnifiedAppsDistributedCacheUtils.MakePrefetchCapableForAllDocTypes ? SPUnifiedAppsDistributedCacheUtils.GetStreamIdGuidByDocType(m_ext) : SPConstants.StreamIdGuidForWordSSR, SPUnifiedAppsDistributedCacheUtils.MakePrefetchCapableForAllDocTypes ? SPUnifiedAppsDistributedCacheUtils.GetStreamIdIndexByDocType(m_ext) : 0u, prefetchAndCacheSSRCorrelationId, m_listGuid, m_itemUid, m_ext, (SPFileLevel)1, mediaTAGenerateSSRUrl2));
								}
								catch (Exception ex6)
								{
									ULS.SendTraceTag(24261973u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "PrefetchAndCacheSSRForUnifiedApps: Failed to kick off TryPrefetchAndCacheSSRForUnifiedApps task with error {0}", new object[1] { ex6 });
								}
							}
							else
							{
								ULS.SendTraceTag(24261974u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "PrefetchAndCacheSSRForUnifiedApps: document type {0} is not supported!", new object[1] { m_ext });
							}
						}
						else
						{
							ULS.SendTraceTag(24261975u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "PrefetchAndCacheSSRForUnifiedApps: SpFile is null, skipping the pre-fetch and caching of SSR");
						}
					}
				}
				m_WopiDocContext = new WopiDocContextInfo();
				if (val5 == null)
				{
					return;
				}
				m_WopiDocContext.InitWopiDocContextInfo(val5, this);
				try
				{
					if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CreateWacSessionForPowerPoint) && !SPKillSwitch.IsActivated(StartWacEarlySessionKillSwitch, "03/27/2018", "KillSwitch for Wac session early start.") && m_appName.Equals("PowerPoint") && !val5.IsIRMed)
					{
						CreateWacSession();
					}
				}
				catch (Exception ex7)
				{
					ULS.SendTraceTag(36811405u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "Failed to kick off CreateWacSession() with error {0}", new object[1] { ex7 });
				}
				try
				{
					m_webUrl = m_web.Url;
					m_wopiServerUrl = new Uri(m_wopiTarget).GetComponents(UriComponents.SchemeAndServer, UriFormat.Unescaped);
				}
				catch (Exception ex8)
				{
					m_webUrl = (m_wopiServerUrl = null);
					ULS.SendExceptionTag(22913502u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, ex8);
					LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22913503u), TaggingUtilities.ReserveTag(22913504u), TaggingUtilities.ReserveTag(22913505u), TaggingUtilities.ReserveTag(22913506u), string.Concat("Failed to get a proper URL to the WOPI app server. [WOPITarget: ", m_wopiTarget, ", Ex: ", ex8, "]"));
				}
				if (5 == (int)m_action || 14 == (int)m_action || 9 == (int)m_action)
				{
					HttpContext.Current.Items[SPRequestModule.AllowFramingFlag] = true;
				}
				if (SPWOPIHost.IsWopiAppOverrideEnabled())
				{
					string wopiTarget = default(string);
					SPWOPIHost.DoWopiAppOverride(m_wopiTarget, ref wopiTarget);
					m_wopiTarget = wopiTarget;
				}
				if ((int)m_action == 4)
				{
					LogOnLoadUsageTag(flag, isMySite, TaggingUtilities.ReserveTag(22913507u), TaggingUtilities.ReserveTag(22913536u), TaggingUtilities.ReserveTag(22913537u), TaggingUtilities.ReserveTag(22913538u), "Number of redirects due to SPWOPIAction = ImagePreview.");
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					RedirectImagePreview();
					return;
				}
				ULS.SendTraceTag(22913539u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WopiDoc: OnLoad Succeeded with TargetUrl: {0}, fileUrl: {1}, AccessToken: {2}", new object[3]
				{
					m_wopiTarget,
					SPUrlUtility.CombineUrl(m_webUrl, empty),
					m_accessToken
				});
				LogOnLoadUsageTag(flag, isMySite, TaggingUtilities.ReserveTag(22913540u), TaggingUtilities.ReserveTag(22913541u), TaggingUtilities.ReserveTag(22913542u), TaggingUtilities.ReserveTag(22913543u), "Number of times WOPIDoc has successfully reached the end of the function.");
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocAspxSingleFlush))
				{
					AddAudit(val5);
					m_WopiDocContext.ServerCompleteTime = WopiDocContextInfo.ToClientTime(DateTime.UtcNow);
				}
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
		}
		catch (Exception ex9)
		{
			if (!(ex9 is ThreadAbortException))
			{
				((SPReliabilityMonitorBase)val).UnexpectedFailure(ex9.ToString(), (Dictionary<string, object>)null);
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void OnLoadHelperCreateNew(WopiDoc frame)
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Invalid comparison between Unknown and I4
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Expected O, but got Unknown
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		bool flag = frame == null;
		bool flag2 = false;
		bool isMySite = false;
		string scenarioName = string.Empty;
		uint startTag = 0u;
		uint successTag = 0u;
		uint unexpectedFailureTag = 0u;
		string text = HttpContext.Current.Request.QueryString["docliburl"];
		if (string.IsNullOrEmpty(text) || m_docType <= 0)
		{
			ULS.SendTraceTag(22913544u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "OnLoadHelperCreateNew: required arguments are null: {0}, {1}, {2}", new object[3] { text, m_ext, m_docType });
			SPUtility.TransferToErrorPage(string.Empty);
			return;
		}
		m_ext = m_docTypeToExt[m_docType];
		GetScenarioTags(flag, isLoadHelper: true, out scenarioName, out startTag, out successTag, out unexpectedFailureTag);
		HttpContext.Current.Response.Cache.SetCacheability(HttpCacheability.NoCache);
		HttpContext.Current.Response.Cache.SetNoStore();
		httpContext = HttpContext.Current;
		HttpContext.Current.Response.AppendHeader("P3P", "CP=\"CAO DSP COR ADMa DEV CONi TELi CUR PSA PSD TAI IVDi OUR SAMi BUS DEM NAV STA UNI COM INT PHY ONL FIN PUR\"");
		SPReliabilityMonitor val = new SPReliabilityMonitor(scenarioName, startTag, successTag, unexpectedFailureTag, (Enum)(object)(SPComponentId)48, (Enum)(object)(SPFeatureId)137, (Enum)(object)(SPOperationId)(flag ? 1200 : 1205), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			m_action = SPWOPIHost.GetSPWopiAction(httpContext);
			if ((int)m_action != 2)
			{
				ULS.SendTraceTag(22913545u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "OnLoadHelperCreateNew: action is not editnew {0}.", new object[1] { m_action });
				SPUtility.TransferToErrorPage(string.Empty);
				return;
			}
			if (SPKillSwitch.IsActivated(LoggingKillSwitch, "9/28/2017", "killswitch for logging scenario name change."))
			{
				LogWOPIActionUsageTag(m_action);
			}
			if (!flag && !flag2 && !ISWebAnonymousEnabled())
			{
				HandleOAuthChecks(val, flag, isMySite);
				if (!SPUtilityInternal.IsUserAuthenticated)
				{
					bool bCanSilentlyAuthenticate = false;
					if (IsSilientAuthentication(val, flag, isMySite, m_action, out bCanSilentlyAuthenticate))
					{
						string text2 = RenderDoc2RedirectUrl(bCanSilentlyAuthenticate, m_action, frame);
						ULS.SendTraceTag(22913546u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WopiFrame: should redirect to {0} for authentication.", new object[1] { text2 });
						if (bCanSilentlyAuthenticate)
						{
							SPReliabilityMonitorBase.WriteUsageTag(22913547u, "SilentAuth for Interactive Preview/embedView: number of redirects from WOPIFrame.aspx to WOPIFrame2.aspx authentication.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
						}
						else
						{
							SPReliabilityMonitorBase.WriteUsageTag(22913548u, "Number of redirects from doc.aspx to doc2.aspx for authentication.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
						}
						((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
						httpContext.Response.Redirect(text2);
					}
					return;
				}
			}
			SPSite val2 = new SPSite(text);
			try
			{
				SPWeb val3 = (m_web = val2.OpenWeb());
				try
				{
					string text3 = default(string);
					if (!SPWOPIHost.GetWebAppUrlSimple(httpContext, m_web, ref m_action, (SPRegionalSettings)null, m_ext, m_progId, ref m_wopiTarget, ref m_wopiFavIconTarget, ref m_wopiBootstrapperUrl, ref m_appName, ref text3))
					{
						ULS.SendTraceTag(22913549u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "GetWebAppUrlSimple failed to get WebApp Url.");
						LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22913550u), TaggingUtilities.ReserveTag(22913551u), TaggingUtilities.ReserveTag(22913552u), TaggingUtilities.ReserveTag(22913553u), "GetWebAppUrlSimple returned false (no iframe URL generated) with no redirect URL.");
						SPUtility.TransferToErrorPage(text3);
						return;
					}
					if (string.IsNullOrEmpty(m_wopiTarget))
					{
						ULS.SendTraceTag(22913554u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "GetWebAppUrlSimple return success but WopiTarget is empty. [URL: {0}]", new object[1] { SPAlternateUrl.ContextUri });
						LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22913555u), TaggingUtilities.ReserveTag(22913556u), TaggingUtilities.ReserveTag(22913557u), TaggingUtilities.ReserveTag(22913558u), string.Concat("GetWebAppUrlSimple returned true but the WopiTarget URL is null or empty. [URL: ", SPAlternateUrl.ContextUri, "]"));
						SPUtility.TransferToErrorPage(string.Empty);
						return;
					}
					m_WopiDocContext = new WopiDocContextInfo();
					m_WopiDocContext.InitWopiDocContextInfo(null, this);
					try
					{
						m_webUrl = m_web.Url;
						m_wopiServerUrl = new Uri(m_wopiTarget).GetComponents(UriComponents.SchemeAndServer, UriFormat.Unescaped);
					}
					catch (Exception ex)
					{
						m_webUrl = (m_wopiServerUrl = null);
						ULS.SendExceptionTag(22913559u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, ex);
						LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22913560u), TaggingUtilities.ReserveTag(22913561u), TaggingUtilities.ReserveTag(22913562u), TaggingUtilities.ReserveTag(22913563u), string.Concat("Failed to get a proper URL to the WOPI app server. [WOPITarget: ", m_wopiTarget, ", Ex: ", ex, "]"));
					}
					ULS.SendTraceTag(22913564u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WopiDoc: OnLoadHelperCreateNew Succeeded with TargetUrl: {0}", new object[1] { m_wopiTarget });
					LogOnLoadUsageTag(flag, isMySite, TaggingUtilities.ReserveTag(22913565u), TaggingUtilities.ReserveTag(22913566u), TaggingUtilities.ReserveTag(22913567u), TaggingUtilities.ReserveTag(22913568u), "Number of times WopiDoc has successfully reached the end of the function.");
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				}
				catch (Exception ex2)
				{
					if (ex2 is ThreadAbortException)
					{
						LogOnLoadExpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22913569u), TaggingUtilities.ReserveTag(22913570u), TaggingUtilities.ReserveTag(22913571u), TaggingUtilities.ReserveTag(22913600u), "GetWebAppUrlSimple threw a ThreadAbortException. [Exception: " + ex2.ToString() + "]");
					}
					else
					{
						ULS.SendTraceTag(22913601u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WopiDoc: GetDocWebAppUrl failed. [URL: {0}, Exception: {1}]", new object[2]
						{
							SPAlternateUrl.ContextUri,
							ex2
						});
						LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22913602u), TaggingUtilities.ReserveTag(22913603u), TaggingUtilities.ReserveTag(22913604u), TaggingUtilities.ReserveTag(22913605u), "GetDocWebAppUrl threw an exception. [Exception: " + ex2.ToString() + "]");
					}
					SPUtility.TransferToErrorPage(ex2.Message);
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception ex3)
		{
			if (!(ex3 is ThreadAbortException))
			{
				((SPReliabilityMonitorBase)val).UnexpectedFailure(ex3.ToString(), (Dictionary<string, object>)null);
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void RenderDeferredHelper(HtmlTextWriter writer, WopiDoc frame, WopiDoc2 frame2)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		bool flag = frame2 != null;
		bool isMySite = false;
		string scenarioName = string.Empty;
		uint startTag = 0u;
		uint successTag = 0u;
		uint unexpectedFailureTag = 0u;
		if (frame != null)
		{
			((Control)(object)frame).Page.Response.Flush();
		}
		else
		{
			((Control)(object)frame2).Page.Response.Flush();
		}
		m_FirstFlushTime = DateTime.UtcNow;
		if (SPKillSwitch.IsActivated(LoggingKillSwitch, "9/28/2017", "killswitch for logging scenario name change."))
		{
			LogWOPIActionUsageTag(m_action);
		}
		GetScenarioTags(flag, isLoadHelper: false, out scenarioName, out startTag, out successTag, out unexpectedFailureTag);
		SPReliabilityMonitor val = new SPReliabilityMonitor(scenarioName, startTag, successTag, unexpectedFailureTag, (Enum)(object)(SPComponentId)48, (Enum)(object)(SPFeatureId)137, (Enum)(object)(SPOperationId)(flag ? 1197 : 1202), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			if (m_isCreateNew)
			{
				string text = HttpContext.Current.Request.QueryString["docliburl"];
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(22913606u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WopiDoc: RenderDeferredHelper failed to create a new file.");
					throw new ArgumentNullException("doclibUrl");
				}
				SPList list = m_web.GetList(SPHttpUtility.UrlKeyValueEncode(text));
				if (list != null)
				{
					string text2 = HttpContext.Current.Request.QueryString["folder"];
					SPListItem val2 = null;
					if (!SPKillSwitch.IsActivated(CreateNewSubFolderKillSwitch, "02/12/2018", "support createNew in DocLib SubFolder."))
					{
						bool flag2 = false;
						try
						{
							if (string.IsNullOrEmpty(text2))
							{
								text2 = text;
								flag2 = true;
							}
							val2 = list.CreateDocumentWithDefaultNameEx(text2, m_ext, flag2);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(36230595u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WopiDoc: CreateNew invalid folder: {0} doclib: {1} : err: {2}.", new object[3] { text2, text, ex.Message });
						}
					}
					else
					{
						val2 = list.CreateDocumentWithDefaultNameEx(text2, m_ext, false);
					}
					if (val2 == null)
					{
						ULS.SendTraceTag(22913607u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WopiDoc: DeferredRender failed to create a new file.");
						LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22913608u), TaggingUtilities.ReserveTag(22913609u), TaggingUtilities.ReserveTag(22913610u), TaggingUtilities.ReserveTag(22913611u), "CreateDocumentWithDefaultNameEx returned null object.");
						if (!SPKillSwitch.IsActivated(NoErrorRedirectKillSwitch, "08/19/2017", "Call UnifiedApp Fail instead of server redirect."))
						{
							RenderFailToJsApi(writer, "Failed to create a new file.");
						}
						else
						{
							SPUtility.TransferToErrorPage("Failed to create a new file.");
						}
						return;
					}
					m_fileName = val2.File.Name;
					m_listItemID = ((SPItem)val2).ID;
					m_listGuid = list.ID;
					m_fileOrFolderObject = val2.File;
				}
			}
			try
			{
				SPRegionalSettings val3 = default(SPRegionalSettings);
				string text3 = default(string);
				if (m_fileOrFolderObject == null && !SPWOPIHost.GetWopiTargetInfo((SPSharingLinkHandler)null, HttpContext.Current, ref m_web, ref m_fileOrFolderObject, ref val3, ref text3, ref m_listGuid, ref m_listItemID, (SPWeb)null, false))
				{
					ULS.SendTraceTag(22913612u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WopiFrame: failed to get target information. [URL: {0}]", new object[1] { SPAlternateUrl.ContextUri });
					LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22913613u), TaggingUtilities.ReserveTag(22913614u), TaggingUtilities.ReserveTag(22913615u), TaggingUtilities.ReserveTag(22913616u), string.Concat("Failed to get WOPI target information due to either errors in parsing the ID or getting the object of a file or folder.[URL: ", SPAlternateUrl.ContextUri, "]"));
					if (!SPKillSwitch.IsActivated(NoErrorRedirectKillSwitch, "08/19/2017", "Call UnifiedApp Fail instead of server redirect."))
					{
						RenderFailToJsApi(writer, text3);
					}
					else
					{
						SPUtility.TransferToErrorPage(text3);
					}
					return;
				}
				if (!SPWOPIHost.GetDocTarget(httpContext, m_web, m_ext, m_progId, ref m_fileOrFolderObject, (string)null, (string)null, 0L, ref m_wopiTargetSrcUrl, ref m_accessToken, ref m_accessTokenTtl, ref text3))
				{
					ULS.SendTraceTag(22913617u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WopiDoc: GetDocTarget failed to get target accessToken.");
					LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22913618u), TaggingUtilities.ReserveTag(22913619u), TaggingUtilities.ReserveTag(22913620u), TaggingUtilities.ReserveTag(22913621u), "GetDocTarget returned false (no acess) with no redirect URL.");
					if (!SPKillSwitch.IsActivated(NoErrorRedirectKillSwitch, "08/19/2017", "Call UnifiedApp Fail instead of server redirect."))
					{
						RenderFailToJsApi(writer, text3);
					}
					else
					{
						SPUtility.TransferToErrorPage(text3);
					}
					return;
				}
				StringBuilder stringBuilder = new StringBuilder();
				string text4 = string.Empty;
				stringBuilder.AppendLine("<script type=\"text/javascript\">");
				if (m_isCreateNew)
				{
					stringBuilder.AppendLine(string.Concat("var ListGuid=\"", m_listGuid, "\";"));
					stringBuilder.AppendLine("var ListItemID=\"" + m_listItemID + "\";");
					object fileOrFolderObject = m_fileOrFolderObject;
					SPFile val4 = (SPFile)((fileOrFolderObject is SPFile) ? fileOrFolderObject : null);
					if (val4 != null)
					{
						string frameUrl = SPWOPIHost.GetFrameUrl(m_web.Url, val4.UniqueId, (SPWOPIAction)1, (string)null, (string)null, (string)null);
						m_fileName = (string.IsNullOrEmpty(val4.Title) ? val4.Name : val4.Title);
						text4 = frameUrl.Replace("/WopiFrame.aspx", "/doc.aspx");
					}
				}
				stringBuilder.AppendLine("if (wopiPendingApp) {");
				stringBuilder.AppendLine("wopiPendingApp.Complete({");
				stringBuilder.AppendLine("WopiSrc: \"" + WOPISrcUrl + "\",");
				stringBuilder.AppendLine("AccessToken: \"" + HtmlEncodedWOPIAccessToken + "\",");
				stringBuilder.AppendLine("AccessTokenExpiry: new Date(" + WOPIAccessTokenTtl + ")}");
				if (m_isCreateNew)
				{
					stringBuilder.AppendLine(", {NewFilePath:\"" + text4 + "\", UpdatedPageTitle:\"" + m_fileName + "\"}");
				}
				stringBuilder.AppendLine(");}");
				RenderDocAspxServerTimes(stringBuilder);
				RenderSsrOfficeBundleTimes(stringBuilder);
				RenderOfficeBundleCacheHitStatus(stringBuilder);
				stringBuilder.AppendLine("</script>");
				writer.Write(stringBuilder.ToString());
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(22913622u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "GetWOPIDocTarget: {0}", new object[1] { ex2.Message });
				if (!SPKillSwitch.IsActivated(NoErrorRedirectKillSwitch, "08/19/2017", "Call UnifiedApp Fail instead of server redirect."))
				{
					RenderFailToJsApi(writer, ex2.Message);
					return;
				}
				SPUtility.TransferToErrorPage(ex2.Message);
				throw;
			}
			object fileOrFolderObject2 = m_fileOrFolderObject;
			SPFile fileObject = (SPFile)((fileOrFolderObject2 is SPFile) ? fileOrFolderObject2 : null);
			try
			{
				AddAudit(fileObject);
			}
			catch (Exception ex3)
			{
				ULS.SendExceptionTag(22913623u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, ex3);
				LogOnLoadUnexpectedFailureTag(val, flag, isMySite, TaggingUtilities.ReserveTag(22913624u), TaggingUtilities.ReserveTag(22913625u), TaggingUtilities.ReserveTag(22913626u), TaggingUtilities.ReserveTag(22913627u), string.Concat("General exception thrown when logging analytics information. [Ex: ", ex3, "]"));
			}
		}
		catch (Exception ex4)
		{
			if (!(ex4 is ThreadAbortException))
			{
				((SPReliabilityMonitorBase)val).UnexpectedFailure(ex4.ToString(), (Dictionary<string, object>)null);
			}
			if (!SPKillSwitch.IsActivated(NoErrorRedirectKillSwitch, "08/19/2017", "Call UnifiedApp Fail instead of server redirect."))
			{
				RenderFailToJsApi(writer, ex4.Message);
				return;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void AddAudit(SPFile fileObject)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		string url;
		if (fileObject != null)
		{
			if (WopiActionsAuditedAsPreview.Contains(m_action))
			{
				SPFile.WriteFileActivityLog(fileObject, (SharePointAuditOperation)108, (SPResourcePath)null, (string)null, (string)null, default(Guid), default(Guid), false, 0L);
			}
			else
			{
				SPFile.WriteFileActivityLog(fileObject, (SharePointAuditOperation)107, (SPResourcePath)null, (string)null, (string)null, default(Guid), default(Guid), false, 0L);
			}
			url = fileObject.Url;
		}
		else
		{
			object fileOrFolderObject = m_fileOrFolderObject;
			SPFolder val = (SPFolder)((fileOrFolderObject is SPFolder) ? fileOrFolderObject : null);
			if (WopiActionsAuditedAsPreview.Contains(m_action))
			{
				SPFile.WriteFolderActivityLog(val, (SharePointAuditOperation)108, (string)null, (string)null);
			}
			else
			{
				SPFile.WriteFolderActivityLog(val, (SharePointAuditOperation)107, (string)null, (string)null);
			}
			url = val.Url;
		}
		if (WopiActionsForAnalytics.Contains(m_action))
		{
			SPAnalyticsUsageEntry.LogAnalyticsEvent(1, SPUrlUtility.CombineUrl(m_webUrl, url));
		}
	}

	private void RenderDocAspxServerTimes(StringBuilder wopiScriptStr)
	{
		if (!SPKillSwitch.IsActivated(RumOneUpdateKillSwitch, "10/17/2017", "killswitch for Servertime to client Jscript time."))
		{
			wopiScriptStr.AppendLine("g_serverStartTime=" + WopiDocContextInfo.ToClientTime(SPUtility.GetRequestStartTimeUtc()) + ";");
			wopiScriptStr.AppendLine("g_serverFirstFlushTime=" + WopiDocContextInfo.ToClientTime(m_FirstFlushTime) + ";");
			wopiScriptStr.AppendLine("g_serverCompleteTime=" + WopiDocContextInfo.ToClientTime(DateTime.UtcNow) + ";");
		}
	}

	private void RenderSsrOfficeBundleTimes(StringBuilder wopiScriptStr)
	{
		if (SPKillSwitch.IsActivated(OfficeBundleTelemetryKillSwitch, "12/12/2017", "Disable Telemetry for OfficeBundle."))
		{
			return;
		}
		bool flag = false;
		if (m_officeBundleLastUpdateTime.HasValue)
		{
			DateTime value = m_officeBundleLastUpdateTime.Value;
			wopiScriptStr.AppendLine("g_officeBundleLastUpdateTime=" + WopiDocContextInfo.ToClientTime(value) + ";");
			if (!DateTime.Equals(value, DateTime.MinValue))
			{
				wopiScriptStr.AppendLine("g_ssrExpirationTime=" + WopiDocContextInfo.ToClientTime(value.Add(PartitionDefinition.Preview.LifeTime.Value)) + ";");
				flag = true;
			}
		}
		if (m_officeBundleGenerationTime.HasValue)
		{
			DateTime value2 = m_officeBundleGenerationTime.Value;
			wopiScriptStr.AppendLine("g_officeBundleGenerationTime=" + WopiDocContextInfo.ToClientTime(value2) + ";");
			if (!flag && !DateTime.Equals(value2, DateTime.MinValue))
			{
				wopiScriptStr.AppendLine("g_ssrExpirationTime=" + WopiDocContextInfo.ToClientTime(value2.Add(PartitionDefinition.Preview.LifeTime.Value)) + ";");
			}
		}
	}

	private void RenderOfficeBundleCacheHitStatus(StringBuilder wopiScriptStr)
	{
		if (!SPKillSwitch.IsActivated(AddOfficeBundleCacheHitStatusKillSwitch, "01/29/2017", "killswitch for adding office bundle cache status in rumone"))
		{
			if (!string.IsNullOrWhiteSpace(m_officeBundleCacheMissInfo))
			{
				wopiScriptStr.AppendLine("g_officeBundleCacheMissInfo=\"" + m_officeBundleCacheMissInfo + "\";");
			}
			if (!string.IsNullOrWhiteSpace(m_officeBundleCacheHitInfo))
			{
				wopiScriptStr.AppendLine("g_officeBundleCacheHitInfo=\"" + m_officeBundleCacheHitInfo + "\";");
			}
		}
	}

	private void RenderFailToJsApi(HtmlTextWriter writer, string errorMsg)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<script type=\"text/javascript\">");
		stringBuilder.AppendLine("if (wopiPendingApp) {");
		stringBuilder.AppendLine("wopiPendingApp.Fail({");
		stringBuilder.AppendLine("Error: \"" + errorMsg + "\")});}");
		RenderDocAspxServerTimes(stringBuilder);
		stringBuilder.AppendLine("WopiPerfTelemetry();");
		stringBuilder.AppendLine("</script>");
		writer.Write(stringBuilder.ToString());
	}

	private void GetScenarioTags(bool isWopiDoc2, bool isLoadHelper, out string scenarioName, out uint startTag, out uint successTag, out uint unexpectedFailureTag)
	{
		if (isLoadHelper)
		{
			if (m_isCreateNew && !SPKillSwitch.IsActivated(LoggingKillSwitch, "9/28/2017", "killswitch for logging scenario name change."))
			{
				if (isWopiDoc2)
				{
					scenarioName = "StsDoc2CreateNewOnLoad";
					startTag = TaggingUtilities.ReserveTag(24963220u);
					successTag = TaggingUtilities.ReserveTag(24963221u);
					unexpectedFailureTag = TaggingUtilities.ReserveTag(24963222u);
				}
				else
				{
					scenarioName = "StsDocCreateNewOnLoad";
					startTag = TaggingUtilities.ReserveTag(24963226u);
					successTag = TaggingUtilities.ReserveTag(24963227u);
					unexpectedFailureTag = TaggingUtilities.ReserveTag(24963228u);
				}
			}
			else if (isWopiDoc2)
			{
				scenarioName = "TeamSiteWopiDoc2OnLoad";
				startTag = TaggingUtilities.ReserveTag(22824840u);
				successTag = TaggingUtilities.ReserveTag(22824841u);
				unexpectedFailureTag = TaggingUtilities.ReserveTag(22824842u);
			}
			else
			{
				scenarioName = "TeamSiteWopiDocFrameOnLoad";
				startTag = TaggingUtilities.ReserveTag(22824846u);
				successTag = TaggingUtilities.ReserveTag(22824847u);
				unexpectedFailureTag = TaggingUtilities.ReserveTag(22824848u);
			}
		}
		else if (!isWopiDoc2)
		{
			scenarioName = "TeamSiteWopiDocDeferredRender";
			startTag = TaggingUtilities.ReserveTag(22688912u);
			successTag = TaggingUtilities.ReserveTag(22688913u);
			unexpectedFailureTag = TaggingUtilities.ReserveTag(22688914u);
		}
		else
		{
			scenarioName = "TeamSiteWopiDoc2DeferredRender";
			startTag = TaggingUtilities.ReserveTag(22688918u);
			successTag = TaggingUtilities.ReserveTag(22688919u);
			unexpectedFailureTag = TaggingUtilities.ReserveTag(22688920u);
		}
	}

	private bool IsSilientAuthentication(SPReliabilityMonitor monitor, bool isWopiDoc2, bool isMySite, SPWOPIAction action, out bool bCanSilentlyAuthenticate)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I4
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Invalid comparison between Unknown and I4
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Invalid comparison between Unknown and I4
		bCanSilentlyAuthenticate = false;
		if ((int)action == 10)
		{
			ULS.SendTraceTag(22688924u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WopiFrame: User does not have access to document. Action is REST.");
			LogOnLoadExpectedFailureTag(monitor, isWopiDoc2, isMySite, TaggingUtilities.ReserveTag(22688925u), TaggingUtilities.ReserveTag(22688926u), TaggingUtilities.ReserveTag(22688927u), TaggingUtilities.ReserveTag(22688928u), "User does not have access to the document in REST mode.");
			SPUtility.HandleAccessDenied(HttpContext.Current, false);
			return false;
		}
		if ((int)action == 9 || (int)action == 5 || (int)action == 14)
		{
			ULS.SendTraceTag(22688929u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WopiFrame: User does not have access to document. Mode is InteractivePreview.");
			SPIisSettings iisSettings = SPContext.Current.Site.IisSettings;
			bCanSilentlyAuthenticate = iisSettings.ClaimsAuthenticationEnabled && iisSettings.OnlyUseWindowsClaimsAuthenticationProvider && !iisSettings.WindowsClaimsAuthenticationProvider.UseBasicAuthentication && iisSettings.WindowsClaimsAuthenticationProvider.UseWindowsIntegratedAuthentication && (!SPGlobal.IsSPO || iisSettings.WindowsClaimsAuthenticationProvider.DisableKerberos);
			if (!bCanSilentlyAuthenticate && (int)action != 5 && (int)action != 14)
			{
				string wopiUrlForAction = SPWOPIHost.GetWopiUrlForAction((SPWOPIAction)0);
				if (!string.IsNullOrEmpty(wopiUrlForAction))
				{
					ULS.SendTraceTag(22688930u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WopiFrame: Displaying link to '{0}' instead.", new object[1] { wopiUrlForAction });
					if (HttpContext.Current != null)
					{
						HttpResponse response = HttpContext.Current.Response;
						if (response != null)
						{
							LogOnLoadExpectedFailureTag(monitor, isWopiDoc2, isMySite, TaggingUtilities.ReserveTag(22688931u), TaggingUtilities.ReserveTag(22688960u), TaggingUtilities.ReserveTag(22688961u), TaggingUtilities.ReserveTag(22688962u), "User does not have access to the document in InteractivePreview mode; showing link to log in.");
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
							return false;
						}
					}
				}
			}
		}
		return true;
	}

	private bool ValidateShareByLink(SPReliabilityMonitor monitor, bool isWopiDoc2, bool isMySite, bool hasFixProgIdQueryString, SPSharingLinkHandler shareByLinkHandler)
	{
		bool flag = shareByLinkHandler.ValidateForOpen(hasFixProgIdQueryString);
		bool flag2 = flag && (hasFixProgIdQueryString || shareByLinkHandler.IsWOPISupported);
		if (!flag || !flag2)
		{
			ULS.SendTraceTag(22688963u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WopiFrame: failed to validate the request for share-by-link. [ValidateForOpen: {0}, IsWOPISupported: {1}]", new object[2] { flag, flag2 });
			LogOnLoadExpectedFailureTag(monitor, isWopiDoc2, isMySite, TaggingUtilities.ReserveTag(22688964u), TaggingUtilities.ReserveTag(22688965u), TaggingUtilities.ReserveTag(22688966u), TaggingUtilities.ReserveTag(22688967u), "Anonymous sharing (share-by-link) is disabled for the file or the file has been deleted. [ValidateForOpen: " + flag + ", IsWOPISupported: " + flag2 + "]");
			SPUtility.TransferToErrorPage(shareByLinkHandler.ErrorTitle, shareByLinkHandler.ErrorMessage);
			return false;
		}
		return true;
	}

	internal static string GetWopiContextInfoJson(WopiDocContextInfo contextInfo)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder("var _wopiContextJson =", 2048);
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			if (javaScriptSerializer != null)
			{
				javaScriptSerializer.Serialize(contextInfo, stringBuilder);
				stringBuilder.Append(";");
				ULS.SendTraceTag(22688968u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "GetWopiContextInfoJson: wopiContext: {0}", new object[1] { stringBuilder.ToString() });
				return stringBuilder.ToString();
			}
			ULS.SendTraceTag(22688969u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "GetWopiContextInfoJson: JavaScriptSerializer is null");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22688970u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "GetWopiContextInfoJson: unexpected error message {0}", new object[1] { ex.Message });
			throw;
		}
		return string.Empty;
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

	private string RenderDoc2RedirectUrl(bool bCanSilentAuth, SPWOPIAction action, WopiDoc frame)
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
		stringBuilder.Append(WopiDoc2LayoutsPath);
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

	private static void LogOnLoadExpectedFailureTag(SPReliabilityMonitor m, bool isWopiDoc2, bool isMySite, uint teamSiteWopiDocTag, uint oneDriveWopiDocTag, uint teamSiteWopiDoc2Tag, uint oneDriveWopiDoc2Tag, string failureMessage)
	{
		if (!isWopiDoc2)
		{
			if (!isMySite)
			{
				((SPReliabilityMonitorBase)m).ExpectedFailure(teamSiteWopiDocTag, failureMessage, (Dictionary<string, object>)null);
			}
			else
			{
				((SPReliabilityMonitorBase)m).ExpectedFailure(oneDriveWopiDocTag, failureMessage, (Dictionary<string, object>)null);
			}
		}
		else if (!isMySite)
		{
			((SPReliabilityMonitorBase)m).ExpectedFailure(teamSiteWopiDoc2Tag, failureMessage, (Dictionary<string, object>)null);
		}
		else
		{
			((SPReliabilityMonitorBase)m).ExpectedFailure(oneDriveWopiDoc2Tag, failureMessage, (Dictionary<string, object>)null);
		}
	}

	private static void LogOnLoadUnexpectedFailureTag(SPReliabilityMonitor m, bool isWOPIDoc2, bool isMySite, uint teamSiteWopiDocTag, uint oneDriveWopiDocTag, uint teamSiteWopiDoc2Tag, uint oneDriveWopiDoc2Tag, string failureMessage)
	{
		if (!isWOPIDoc2)
		{
			if (!isMySite)
			{
				((SPReliabilityMonitorBase)m).UnexpectedFailure(teamSiteWopiDocTag, failureMessage, (Dictionary<string, object>)null);
			}
			else
			{
				((SPReliabilityMonitorBase)m).UnexpectedFailure(oneDriveWopiDocTag, failureMessage, (Dictionary<string, object>)null);
			}
		}
		else if (!isMySite)
		{
			((SPReliabilityMonitorBase)m).UnexpectedFailure(teamSiteWopiDoc2Tag, failureMessage, (Dictionary<string, object>)null);
		}
		else
		{
			((SPReliabilityMonitorBase)m).UnexpectedFailure(oneDriveWopiDoc2Tag, failureMessage, (Dictionary<string, object>)null);
		}
	}

	private static void LogOnLoadUsageTag(bool isWOPIDoc2, bool isMySite, uint teamSiteWopiDocTag, uint oneDriveWopiDocTag, uint teamSiteWopiDoc2Tag, uint oneDriveWopiDoc2Tag, string devComment)
	{
		if (!isWOPIDoc2)
		{
			if (!isMySite)
			{
				SPReliabilityMonitorBase.WriteUsageTag(teamSiteWopiDocTag, devComment, (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			}
			else
			{
				SPReliabilityMonitorBase.WriteUsageTag(oneDriveWopiDocTag, devComment, (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			}
		}
		else if (!isMySite)
		{
			SPReliabilityMonitorBase.WriteUsageTag(teamSiteWopiDoc2Tag, devComment, (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
		}
		else
		{
			SPReliabilityMonitorBase.WriteUsageTag(oneDriveWopiDoc2Tag, devComment, (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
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
			SPReliabilityMonitorBase.WriteUsageTag(22688971u, "Action parameter is View.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 1:
			SPReliabilityMonitorBase.WriteUsageTag(22688972u, "Action parameter is Edit.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 2:
			SPReliabilityMonitorBase.WriteUsageTag(22688973u, "Action parameter is EditNew.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 3:
			SPReliabilityMonitorBase.WriteUsageTag(22688974u, "Action parameter is Default.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 4:
			SPReliabilityMonitorBase.WriteUsageTag(22688975u, "Action parameter is ImagePreview.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 5:
			SPReliabilityMonitorBase.WriteUsageTag(22688976u, "Action parameter is EmbedView.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 14:
			SPReliabilityMonitorBase.WriteUsageTag(22688977u, "Action parameter is EmbedEdit.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 6:
			SPReliabilityMonitorBase.WriteUsageTag(22688978u, "Action parameter is MobileView.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 7:
			SPReliabilityMonitorBase.WriteUsageTag(22688979u, "Action parameter is FormSubmit.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 8:
			SPReliabilityMonitorBase.WriteUsageTag(22688980u, "Action parameter is FormEdit.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 9:
			SPReliabilityMonitorBase.WriteUsageTag(22688981u, "Action parameter is InteractivePreview.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 10:
			SPReliabilityMonitorBase.WriteUsageTag(22688982u, "Action parameter is Rest.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 11:
			SPReliabilityMonitorBase.WriteUsageTag(22688983u, "Action parameter is Syndicate.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		case 12:
			SPReliabilityMonitorBase.WriteUsageTag(22688984u, "Action parameter is LegacyWebService.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		default:
			SPReliabilityMonitorBase.WriteUsageTag(22688985u, "Action parameter was empty.", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			break;
		}
	}

	private string GetOfficeBundleFragmentUrl(string spResourceUrl)
	{
		UriBuilder uriBuilder = new UriBuilder(spResourceUrl);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uriBuilder.Query);
		nameValueCollection.Remove("version");
		return uriBuilder.Uri.GetLeftPart(UriPartial.Path) + "/versions/Published/streams/content_preview_O{0}/streamContent?" + nameValueCollection.ToString();
	}

	private void CreateWacSession()
	{
		if (string.IsNullOrEmpty(m_predictedOfficeAppEndPoint) || string.IsNullOrEmpty(m_wopiTarget))
		{
			return;
		}
		try
		{
			int num = m_wopiTarget.IndexOf("/p", 10, StringComparison.OrdinalIgnoreCase);
			if (num != -1)
			{
				ULS.SendTraceTag(36966541u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)100, "CreateWacSession:: Start securely generating a pre-seeded session key using RNGCryptoServiceProvider");
				RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
				byte[] array = new byte[16];
				rNGCryptoServiceProvider.GetBytes(array);
				string text = new Guid(array).ToString();
				m_WopiDocContext.PreseededSessionKey = text;
				ULS.SendTraceTag(36966542u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)100, "CreateWacSession:: Finished securely generating a pre-seeded session key using RNGCryptoServiceProvider");
				string wacUrl = string.Format(CultureInfo.InvariantCulture, "{0}/pods/PodHandler.ashx?action=CreateSession&PodSID={1}&fn={2}&fu={3}&ro={4}&fileLengthHint={5}&ETag={6}&DocID={7}&usid={8}&isHostPrefetch=true&waccluster={9}&wrsBundleUrl={10}", m_wopiTarget.Substring(0, num), HttpUtility.UrlEncode(text), HttpUtility.UrlEncode(m_WopiDocContext.FileName), HttpUtility.UrlEncode(m_WopiDocContext.FileGetUrl), m_WopiDocContext.ReadOnly, m_WopiDocContext.FileSize, HttpUtility.UrlEncode(m_WopiDocContext.ETag), HttpUtility.UrlEncode(m_WopiDocContext.DocUniqueId), HttpUtility.UrlEncode(m_WopiDocContext.SessionId), HttpUtility.UrlEncode(m_predictedOfficeAppEndPoint), HttpUtility.UrlEncode(m_bundleGetFragmentUrl));
				ULS.SendTraceTag(36783325u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "CreateWacSession:: Kick off task");
				Task.Factory.StartNew(delegate
				{
					CreateWacSessionHelper(wacUrl);
				});
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36783326u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "CreateWacSession:: Failed to kick off task with error {0}", new object[1] { ex });
		}
	}

	private static void CreateWacSessionHelper(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return;
		}
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
		if (httpWebRequest == null)
		{
			return;
		}
		using WebResponse webResponse = httpWebRequest.GetResponse();
		HttpStatusCode statusCode = ((HttpWebResponse)webResponse).StatusCode;
		if (statusCode == HttpStatusCode.OK || statusCode == HttpStatusCode.NoContent)
		{
			ULS.SendTraceTag(36783327u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "CreateWacSessionHelper:: request to WAC service succeeded with (StatusCode = {0})", new object[1] { statusCode.ToString() });
		}
		else
		{
			ULS.SendTraceTag(36783328u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "CreateWacSessionHelper:: request to WAC service failed with (StatusCode = {0})", new object[1] { statusCode.ToString() });
		}
	}
}
