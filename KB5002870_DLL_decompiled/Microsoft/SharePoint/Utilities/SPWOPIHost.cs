using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class SPWOPIHost
{
	private const string WopiSessionContextCookieName = "WOPISessionContext";

	private const string CorrelationIdHeaderName = "X-CorrelationId";

	private const int ActionEntryCacheSizeLoggingThreshold = 20000;

	internal const string WOPIFramePage = "WopiFrame.aspx";

	internal const string DocAspxPage = "Doc.aspx";

	internal const string WOPIEmbedFramePage = "WopiEmbedFrame.aspx";

	internal const string PreAuthPage = "PreAuth.aspx";

	internal const string WOPIFrameSecurePage = "WopiFrame2.aspx";

	internal const string CreateNewDocumentPage = "CreateNewDocument.aspx";

	internal const string WOPISignInPage = "SignInRedirector.aspx";

	internal const string WOPISignInPageUrlParam = "RedirectUrl";

	internal const string FormsSignInPage = "/_forms/default.aspx";

	internal const string FormsSignInPageUrlParam = "ReturnUrl";

	internal const string OneNoteNotebookProgId = "OneNote.Notebook";

	internal const string ExcelLegacyWebServiceProgId = "Excel.LegacyWebService";

	internal const string ExcelLegacyWebServiceRestriction = "LEGACYWEBSERVICE";

	internal const string SyndicationRestriction = "SYNDICATE";

	internal const string c_strNoUniqueIdRedirect = "NoUniqueIdRedirect";

	private const string _wopiPath = "/_vti_bin/wopi.ashx";

	private const string _wopiFileSubpath = "files/";

	private const string _wopiFolderSubpath = "folders/";

	private const string _documentTemplateIdName = "id";

	internal const string _frameItemIdName = "sourcedoc";

	private const string _frameActionName = "action";

	private const string _frameSourceFieldForECB = "source={Source}";

	private const string _progIdName = "progid";

	private const string _frameModeName = "framemode";

	private const string _frameModeProxy = "proxy";

	private const string _enableRoamingParamName = "wdEnableRoaming";

	private const string _firstReleaseParamName = "wdFR";

	private const string _odbParamName = "wdODB";

	private const string _msccParamName = "mscc";

	private const string FileAbbr = "F";

	private const string FolderAbbr = "O";

	private const char FileRepDelimeter = 'm';

	internal const string MainFileAttribute = "d";

	private static List<ActionEntry> _discoveryActions = null;

	private static long _discoveryVersion = SPConstants.InvalidRowVersion;

	private static char ApplicationContextSeparator = ';';

	private static ConcurrentDictionary<string, ActionEntry> s_ActionEntryCache = new ConcurrentDictionary<string, ActionEntry>();

	private static long s_ActionEntryCacheTimer = DateTime.UtcNow.AddMinutes(60.0).Ticks;

	private static int s_ActionEntryCacheHit = 0;

	private static int s_ActionEntryCacheMiss = 0;

	private static object s_ActionEntryCacheLockObj = new object();

	private static bool s_ActionEntryCacheOverflowLogged = false;

	private static Guid UseItemPathKillSwitchId = new Guid("FDB6A316-259C-442F-9036-D67E9124FEE8");

	private static Guid ReturnFirstReleaseSwitchId = new Guid("66947112-6460-42D0-82DC-93AC54900AAB");

	private static Guid ReturnENGBKillSwitch = new Guid("35F581C2-C4F9-4382-A449-24B68E569B25");

	private static Guid ReturnLocaleKillSwitch = new Guid("11DE26D8-B056-49A2-B77F-D8353A550F7F");

	private static readonly Guid AddMsccQueryStrKillSwitchId = new Guid("67A384BD-EC49-4E1E-8963-717ACAA3E80D");

	internal static readonly Guid MoveToDocAspxKillSwitch = new Guid("3F2F451C-2088-4641-9F16-AA494FD03BC5");

	internal static readonly Guid WopiTokenConsolidationFeature = new Guid("0fed5c79-8fa1-4dd8-a971-932aaf896c14");

	internal static readonly Guid WopiTokenCreationForConsolidationFeature = new Guid("f3a9e837-4528-44dd-adb9-3820896ec3e7");

	internal static readonly Guid WopiAppOnlyTokenFeature = new Guid("3bd21e08-3575-4f58-ad11-a4ab085237af");

	internal static readonly Guid QueryStringUpdateKillSwitch = new Guid("336B37E0-5815-4E86-B5BD-F01A40CD646C");

	internal static readonly Guid DebugOnlyWACTokenBypassKillSwitch = new Guid("0EBC7F8E-F754-4585-89AE-61087F0E7690");

	internal static readonly Guid BlockAcessPolicyKillSwitch = new Guid("25b3f4a8-63f8-4977-aa7f-cecc068d3c89");

	internal static readonly Guid UseDiscoveryBootstrapperUrlKillSwitch = new Guid("15EDDEDF-F04D-4086-9629-61D811332876");

	internal static readonly Guid DoNotCheckTenantIdKillSwitch = new Guid("D2C1C2FF-E3D7-4CB7-8DA3-D8B903A3123A");

	internal static readonly Guid AllowEmbedViewEditKillSwitch = new Guid("4AB8CC95-CE5F-42E3-8408-91FC5A58FBD0");

	internal static readonly Guid Doc2PageKillSwitch = new Guid("418817EF-C93F-4909-BB60-4FED7C94988D");

	internal static readonly Guid AppNameCheckKillSwitch = new Guid("8055006D-8A10-4900-8317-201A30405B39");

	internal static readonly Guid WordToDocAspxKillSwitch = new Guid("88E16BF7-E8BC-4ABA-ABE7-001818C101E8");

	internal static readonly Guid PPTXToDocAspxKillSwitch = new Guid("77A21EA2-30E7-45D1-B0AF-A2D077987565");

	internal static readonly Guid ExcelToDocAspxKillSwitch = new Guid("57F7A161-5FE9-4E3C-A822-58F45D1EE64F");

	internal static readonly Guid VisioToDocAspxKillSwitch = new Guid("672514A8-4390-4DBF-A607-104A86DC22BE");

	internal static readonly Guid FixShareLinkActionKillSwitch = new Guid("7B44E772-EFA0-443A-A87A-7117B519546C");

	internal static readonly Guid AddHidKillSwitch = new Guid("2F5B83AB-DA09-4FC3-A2F0-E4CC93F5DC59");

	private static readonly string[] s_TrustedEmbeddingPageOrigins = new string[18]
	{
		"https://app.powerbi.de", "https://app.powerbigov.us", "https://app.powerbi.cn", "https://app.powerbi.com", "https://dxt.powerbi.com", "https://msit.powerbi.com", "https://portal.analysis.windows-int.net", "https://powerbi-df.analysis-df.windows.net", "https://powerbi-wow-int3.analysis-df.windows.net", "https://embedded.powerbi.com",
		"https://embedded.powerbigov.us", "https://embedded.powerbi.cn", "https://embedded.powerbi.de", "https://app.L4.powerbigov.us", "https://app.L5.powerbigov.us", "https://embedded.L4.powerbigov.us", "https://embedded.L5.powerbigov.us", "ms-pbi://pbi.microsoft.com"
	};

	private static Dictionary<string, SPWOPIAction> _actionMap = LoadActionMap();

	private static Dictionary<SPWOPIAction, string> _actionReverseMap = LoadActionReverseMap();

	private static readonly Guid KillSwitchVisioEditLicense = new Guid("75d2f2a7-baaa-4fe4-a315-d9c10a9f33ae");

	internal static Guid UseDecodedUrrlKillSwitchId = new Guid("FE5966F0-6D88-45EC-9009-DDF52A411820");

	private static readonly Guid ABExprimentKillSwitch = new Guid("4BB8101C-31DB-4928-81C4-6E9A4E3F49FA");

	private static readonly string s_wopiAppUrlFormatString = "{0}&{1}={2}";

	internal static Guid UseDocAspxKillSwitch = new Guid("D8D402DA-D1D9-4385-8122-53F9FEB1270A");

	private static string WOPIQUERY_ClientRender = "&ClientRender=1";

	private static string WOPIQUERY_PreAuth = "preauth=1";

	private static readonly Guid s_CacheActionEntriesKillSwitch = new Guid("9716EB8D-18D8-413D-B736-0AADA03DEA64");

	private static readonly Guid FixDocsetUrlKillSwitch = new Guid("016B4C85-27E6-4D20-B824-4B97C85096F4");

	private static readonly Guid NoCheckSIteAssetLibraryKillSwitch = new Guid("45389797-B869-485B-A03A-F88536862B9A");

	internal static readonly Guid PerfImprovementKillSwitch = new Guid("45389797-B869-485B-A03A-F88536862B9A");

	internal static bool AttemptedGetWopiRedirectXml = false;

	internal static string s_MobileRedirect = "mobileredirect";

	internal static List<ActionEntry> DiscoveryActionEntries
	{
		get
		{
			if (SPFileUrlRedirectManager.Local == null)
			{
				return null;
			}
			if (_discoveryVersion != SPFileUrlRedirectManager.Local.Version)
			{
				_discoveryVersion = SPFileUrlRedirectManager.Local.Version;
				_discoveryActions = SPFileUrlRedirectManager.Local.DiscoveryServerToActionsMap.ToDiscoveryActions();
			}
			return _discoveryActions;
		}
	}

	internal static Dictionary<string, SPWOPIAction> ActionMap => _actionMap;

	internal static bool IsPreAuthWopiRequest => SPThreadContext.GetWithoutCreating<SPSharedRequestContext>()?.IsPreAuthWopiRequest ?? false;

	internal static bool IsAppPlusUserWopiRequest => SPThreadContext.GetWithoutCreating<SPSharedRequestContext>()?.IsAppPlusUserWopiRequest ?? false;

	internal static bool IsAppOnlyWopiRequest => SPThreadContext.GetWithoutCreating<SPSharedRequestContext>()?.IsAppOnlyWopiRequest ?? false;

	internal static bool IsPreAuthWopiFeatureEnabled => VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AppNoAuthFlow);

	internal static bool IsDefaultToDocAspxForWordEnabled => VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DefaultToDocAspxForWord);

	internal static bool IsDocAspxForWordEnabled => VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocAspxForWord);

	internal static bool IsDocAspxForPowerpointEnabled => VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocAspxForPowerpoint);

	internal static bool IsWebEqualOneRedirectForPPTXEnabled => VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WebEqualOneRedirectToDocAspx);

	internal static bool IsDocAspxForVisioEnabled => VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocAspxForVisio);

	internal static bool IsDocAspxForExcelEnabled => VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocAspxForExcel);

	internal static bool IsPreAuthWopiEmbedPageFeatureEnabled
	{
		get
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AppNoAuthEmbedPageFileCheck))
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AppNoAuthEmbedPage);
			}
			return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AppNoAuthEmbedPage);
		}
	}

	internal static bool ReadSecureStore(SPSite site, string applicationId, out SecureString username, out SecureString password, out bool isGroup, out bool isWindows, out string failReason)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected I4, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		username = null;
		password = null;
		isGroup = false;
		isWindows = false;
		bool flag = false;
		failReason = string.Empty;
		try
		{
			SecureStoreHelper secureStoreHelper = new SecureStoreHelper(site);
			SecureStoreCredentialCollection restrictedCredentials = secureStoreHelper.GetRestrictedCredentials(applicationId);
			bool flag2 = false;
			foreach (ISecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)restrictedCredentials)
			{
				if (flag || item == null)
				{
					continue;
				}
				SecureStoreCredentialType credentialType = item.CredentialType;
				switch ((int)credentialType)
				{
				case 0:
					if (username != null || (flag2 && isWindows))
					{
						flag = true;
						break;
					}
					flag2 = true;
					username = item.Credential.Copy();
					break;
				case 1:
					if (password != null || (flag2 && isWindows))
					{
						flag = true;
						break;
					}
					flag2 = true;
					password = item.Credential.Copy();
					break;
				case 5:
					if (username != null || (flag2 && !isWindows))
					{
						flag = true;
						break;
					}
					flag2 = true;
					isWindows = true;
					username = item.Credential.Copy();
					break;
				case 6:
					if (password != null || (flag2 && !isWindows))
					{
						flag = true;
						break;
					}
					flag2 = true;
					isWindows = true;
					password = item.Credential.Copy();
					break;
				default:
					flag = true;
					break;
				}
			}
			if (username == null || password == null)
			{
				flag = true;
				failReason = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
				{
					(username == null) ? "Username is absent. " : string.Empty,
					(password == null) ? "Password is absent. " : string.Empty
				});
			}
			if (!flag)
			{
				ISecureStoreProvider secureStoreProvider = SecureStoreHelper.GetSecureStoreProvider();
				ISecureStoreProviderExtended val = (ISecureStoreProviderExtended)(object)((secureStoreProvider is ISecureStoreProviderExtended) ? secureStoreProvider : null);
				if (val != null)
				{
					ULS.SendTraceTag(1917085u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.VerboseEx, "SPWOPIHost.ReadSecureStore - found extended store");
					ITargetApplicationDefinition targetApplication = val.GetTargetApplication(applicationId);
					if (targetApplication != null && (targetApplication.Type & 1) != 0)
					{
						isGroup = true;
					}
				}
			}
		}
		catch (Exception ex)
		{
			if (SPUtility.FIsFatalException(ex))
			{
				throw;
			}
			flag = true;
			failReason = (string.IsNullOrEmpty(failReason) ? ex.Message : failReason);
			ULS.SendTraceTag(1917086u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPWOPIHost.ReadSecureStore unexpected exception [e: {0}]", ex);
		}
		if (flag)
		{
			ULS.SendTraceTag(1917087u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "SPWOPIHost.ReadSecureStore - read inconsistent data");
			return false;
		}
		return true;
	}

	[Conditional("DEBUG")]
	private static void ValidateCacheConsistency()
	{
		if (!SPFileUrlRedirectManager.Local.HasDiscoveryXml)
		{
			if (_discoveryActions != null && _discoveryActions.Count > 0)
			{
				throw new InvalidDataException("XMl in config DB is empty but cached discovery data is not.");
			}
			return;
		}
		List<ActionEntry> list = SPFileUrlRedirectManager.Local.DiscoveryServerToActionsMap.ToDiscoveryActions();
		if (list.Count != _discoveryActions.Count)
		{
			throw new InvalidDataException("Cached discovery data is not consistent with XMl in config DB.");
		}
		foreach (ActionEntry item in list)
		{
			if (!_discoveryActions.Contains(item))
			{
				throw new InvalidDataException("Cached discovery data is not consistent with XMl in config DB.");
			}
		}
	}

	private static Dictionary<string, SPWOPIAction> LoadActionMap()
	{
		Dictionary<string, SPWOPIAction> dictionary = new Dictionary<string, SPWOPIAction>(StringComparer.OrdinalIgnoreCase);
		dictionary["edit"] = SPWOPIAction.Edit;
		dictionary["editnew"] = SPWOPIAction.EditNew;
		dictionary["view"] = SPWOPIAction.View;
		dictionary["embedview"] = SPWOPIAction.EmbedView;
		dictionary["embededit"] = SPWOPIAction.EmbedEdit;
		dictionary["default"] = SPWOPIAction.Default;
		dictionary["mobileview"] = SPWOPIAction.MobileView;
		dictionary["imagepreview"] = SPWOPIAction.ImagePreview;
		dictionary["formsubmit"] = SPWOPIAction.FormSubmit;
		dictionary["formedit"] = SPWOPIAction.FormEdit;
		dictionary["interactivepreview"] = SPWOPIAction.InteractivePreview;
		dictionary["rest"] = SPWOPIAction.Rest;
		dictionary["syndicate"] = SPWOPIAction.Syndicate;
		dictionary["legacywebservice"] = SPWOPIAction.LegacyWebService;
		dictionary["rtc"] = SPWOPIAction.RealTimeService;
		dictionary["preloadview"] = SPWOPIAction.PreloadView;
		dictionary["preloadedit"] = SPWOPIAction.PreloadEdit;
		dictionary["collab"] = SPWOPIAction.Collab;
		dictionary["documentchat"] = SPWOPIAction.DocumentChat;
		dictionary["preloadunifiedapp"] = SPWOPIAction.PreloadUnifiedApp;
		dictionary["open"] = SPWOPIAction.Open;
		return dictionary;
	}

	private static Dictionary<SPWOPIAction, string> LoadActionReverseMap()
	{
		Dictionary<SPWOPIAction, string> dictionary = new Dictionary<SPWOPIAction, string>();
		foreach (string key in _actionMap.Keys)
		{
			dictionary[_actionMap[key]] = key;
		}
		return dictionary;
	}

	internal static string GetAccessToken(SPFile file, string proofKeyId, SPUrlZone zone, string restriction, out long ttl)
	{
		SPWeb web = file.Web;
		bool hasEditLicense = true;
		if (web.CurrentUser != null && !IsShareByLinkGuestUser(web) && !IsEmailAuthenticationGuestUser(web))
		{
			hasEditLicense = web.Site.WebApplication.IsUserLicensedForEntity("OfficeWebAppsEdit");
		}
		if (!SPKillSwitch.IsActivated(KillSwitchVisioEditLicense, "08/10/2017", "KillSwitchVisioEditLicense") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioEditLicenseCheck))
		{
			string extension = Path.GetExtension(file.Name);
			if (extension.Equals(".vsdx", StringComparison.OrdinalIgnoreCase))
			{
				hasEditLicense = true;
			}
		}
		return GetAccessToken(web, file.UniqueId, proofKeyId, zone, file.EffectiveRawPermissions, hasEditLicense, restriction, out ttl);
	}

	internal static string GetAccessToken(SPFolder folder, string proofKeyId, SPUrlZone zone, string restriction, out long ttl)
	{
		SPWeb parentWeb = folder.ParentWeb;
		bool hasEditLicense = true;
		if (parentWeb.CurrentUser != null && !IsShareByLinkGuestUser(parentWeb) && !IsEmailAuthenticationGuestUser(parentWeb))
		{
			hasEditLicense = parentWeb.Site.WebApplication.IsUserLicensedForEntity("OfficeWebAppsEdit");
		}
		return GetAccessToken(parentWeb, folder.UniqueId, proofKeyId, zone, folder.EffectiveRawPermissions, hasEditLicense, restriction, out ttl);
	}

	internal static string GetAccessToken(SPFile file, WopiTokenContext tokenContext, out long ttl)
	{
		SPBasePermissions perms = (file.Exists ? file.EffectiveRawPermissions : file.ParentFolder.EffectiveRawPermissions);
		return GetAccessToken(file.Web, file.UniqueIdOrNew, tokenContext.ProofKeyId, tokenContext.Zone, perms, tokenContext.HasEditLicense, tokenContext.Restriction, out ttl);
	}

	internal static string GetAccessTokenForAuthenticatedWopi(SPFile file, WopiTokenContext tokenContext)
	{
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		if (tokenContext == null)
		{
			throw new ArgumentNullException("tokenContext");
		}
		if (file.Web == null)
		{
			return string.Empty;
		}
		DateTime validTo;
		return SPOAuth2SecurityTokenManager.IssueVerificationLoopbackTokenString(new Uri(GetWOPIEndpoint(file.Web)), file.Web.CurrentUser, GetApplicationContext(file.Web.CurrentUser, file.UniqueId, tokenContext.ProofKeyId, tokenContext.Zone, tokenContext.HasEditLicense, file.EffectiveRawPermissions, tokenContext.Restriction, tokenContext.ApplicationId), isAppRequest: false, null, null, null, shortLived: false, out validTo);
	}

	private static bool FileSupportsNoAuthEmbed(SPFile file)
	{
		string extension = Path.GetExtension(file.Name);
		bool flag = extension.Equals(".docx", StringComparison.OrdinalIgnoreCase) || extension.Equals(".xlsx", StringComparison.OrdinalIgnoreCase) || extension.Equals(".pptx", StringComparison.OrdinalIgnoreCase) || extension.Equals(".one", StringComparison.OrdinalIgnoreCase);
		if (!flag)
		{
			ULS.SendTraceTag(16819419u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Noauth tokens are not supported for this file extension: {0}", extension);
		}
		return flag;
	}

	internal static bool IsDocAspxRequest(HttpContext context)
	{
		bool result = false;
		if (context != null && context.Request != null && context.Request.Url != null)
		{
			string absolutePath = context.Request.Url.AbsolutePath;
			if (!SPKillSwitch.IsActivated(Doc2PageKillSwitch, "04/27/2018", "missing doc2.aspx from being as docaspx request"))
			{
				if (absolutePath.ToLower().IndexOf("/doc.aspx") != -1 && absolutePath.ToLower().IndexOf("/doc2.aspx") != -1)
				{
					result = true;
				}
			}
			else if (absolutePath.ToLower().IndexOf("/doc.aspx") != -1)
			{
				result = true;
			}
		}
		return result;
	}

	internal static string GetPreAuthTokenForWopi(SPFile file, out long ttl)
	{
		ttl = 0L;
		SPWOPIAction wopiAction = SPWOPIAction.View;
		return GetAppPlusUserTokenForWopi(file, shortLived: true, wopiAction, out ttl);
	}

	internal static string GetAppPlusUserTokenForWopi(SPFile file, bool shortLived, SPWOPIAction wopiAction, out long ttl)
	{
		ttl = 0L;
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		if (file.Web == null)
		{
			return string.Empty;
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.OldExtensionForWebEmbed))
		{
			ULS.SendTraceTag(18948512u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "OldExtensionForWebEmbed feature is enabled");
			if (!IsWOPIEnabled(file, wopiAction))
			{
				ULS.SendTraceTag(18948513u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "NoAuth tokens are not supported for this file {0}", file.Url);
				throw new NotSupportedException("NoAuth tokens are not supported for this file.");
			}
		}
		else if (!FileSupportsNoAuthEmbed(file))
		{
			ULS.SendTraceTag(16783441u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "NoAuth tokens are not supported for this filetype {0}", file.Url);
			throw new NotSupportedException("NoAuth tokens are not supported for this filetype.");
		}
		if (SPAppRequestContext.Current == null || SPAppRequestContext.Current.ClientId == null)
		{
			ULS.SendTraceTag(16783442u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "GetNoAuthTokenForWopi can only be called when there is a valid app context {0}", file.Url);
			throw new NotSupportedException("GetNoAuthTokenForWopi can only be called when there is a valid app context");
		}
		SPBasePermissions effectiveRawPermissions = file.EffectiveRawPermissions;
		if (!PermsValidForRead(effectiveRawPermissions))
		{
			ULS.SendTraceTag(16783443u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "No read permissions for document: {0}", file.Url);
			throw new UnauthorizedAccessException();
		}
		WopiTokenContext wopiTokenContext = new WopiTokenContext();
		string extension = Path.GetExtension(file.Name);
		wopiTokenContext.ProofKeyId = SPFileUrlRedirectManager.Local.GetProofKeyIdForFile(WopiOM.FixupExtension(extension));
		wopiTokenContext.Zone = file.Web.Site.Zone;
		wopiTokenContext.HasEditLicense = PermsValidForWrite(effectiveRawPermissions);
		wopiTokenContext.Restriction = null;
		wopiTokenContext.ApplicationId = SPAppRequestContext.Current.ClientId;
		SPSharedRequestContext withoutCreating = SPThreadContext.GetWithoutCreating<SPSharedRequestContext>();
		if (withoutCreating == null)
		{
			ULS.SendTraceTag(16783444u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "No SPSharedRequestContext set.");
			throw new SPException("No SPSharedRequestContext set.");
		}
		if (string.IsNullOrEmpty(withoutCreating.TidClaim))
		{
			ULS.SendTraceTag(16783445u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "tid claim not present in incoming evosts token");
			throw new SPException("tid claim not present in incoming evosts token");
		}
		if (string.IsNullOrEmpty(withoutCreating.PermClaim))
		{
			ULS.SendTraceTag(16783446u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "wopi_ap claim not present in incoming evosts token");
			throw new SPException("wopi_ap claim not present in incoming evosts token");
		}
		if (!Guid.TryParse(withoutCreating.TidClaim, out var result))
		{
			ULS.SendTraceTag(16783447u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "tid claim is not a well-formed guid: {0}", (withoutCreating.TidClaim == null) ? "null" : withoutCreating.TidClaim);
			throw new SPException("tid claim is not a well-formed guid");
		}
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AppNoAuthEmbedPageFileCheck) && IsPreAuthWopiRequest)
		{
			ULS.SendTraceTag(25274335u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Doing additional PreAuthWopiChecks");
			WopiTokenContext wopiTokenContext2 = ParseApplicationContext(withoutCreating.AppCtxClaim);
			string text = file.UniqueId.ToString("N");
			if (!text.Equals(wopiTokenContext2.ItemUniqueId, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(25274336u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "The fileId of the incoming preauth token does not match the file id of the requested token's file: {0}, {1}", wopiTokenContext2.ItemUniqueId, text);
				throw new UnauthorizedAccessException();
			}
			if (SPKillSwitch.IsActivated(DoNotCheckTenantIdKillSwitch, "3/30/2018", "DoNotCheckTenantIdKillSwitch"))
			{
				if (file.Web.Site.SiteSubscription != null && !(file.Web.Site.SiteSubscription.Id == null))
				{
					_ = file.Web.Site.SiteSubscription.Id.Id;
					if (file.Web.Site.SiteSubscription.Id.Id.Equals(result))
					{
						goto IL_03de;
					}
				}
				ULS.SendTraceTag(25274337u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "The tid of the incoming preauth token does not match the current tenancy: {0} fileId: {1}", result, text);
				throw new UnauthorizedAccessException();
			}
			goto IL_03de;
		}
		goto IL_04fb;
		IL_03de:
		if (!SPKillSwitch.IsActivated(AllowEmbedViewEditKillSwitch, "3/30/2018", "AllowEmbedViewEditKillSwitch"))
		{
			if (wopiAction != SPWOPIAction.Edit && wopiAction != SPWOPIAction.View && wopiAction != SPWOPIAction.EmbedEdit && wopiAction != SPWOPIAction.EmbedView)
			{
				ULS.SendTraceTag(36739222u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Preauth tokens are only supported for wopi  [embed]edit and [embed]view actions.  Action requested: {0}", wopiAction.ToString());
				throw new UnauthorizedAccessException();
			}
			if ((wopiAction == SPWOPIAction.Edit || wopiAction == SPWOPIAction.EmbedEdit) && !PermsValidForWrite(effectiveRawPermissions))
			{
				ULS.SendTraceTag(36739223u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "WopiAction.[Embed]Edit requested but authed app+user has no write permissions for document: {0}", file.Url);
				throw new UnauthorizedAccessException();
			}
		}
		else
		{
			if (wopiAction != SPWOPIAction.Edit && wopiAction != SPWOPIAction.View)
			{
				ULS.SendTraceTag(25274338u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Preauth tokens are only supported for wopi edit and view actions.  Action requested: {0}", wopiAction.ToString());
				throw new UnauthorizedAccessException();
			}
			if (wopiAction == SPWOPIAction.Edit && !PermsValidForWrite(effectiveRawPermissions))
			{
				ULS.SendTraceTag(25274339u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "WopiAction.Edit requested but authed app+user has no write permissions for document: {0}", file.Url);
				throw new UnauthorizedAccessException();
			}
		}
		goto IL_04fb;
		IL_04fb:
		DateTime validTo;
		string result2 = SPOAuth2SecurityTokenManager.IssueVerificationLoopbackTokenString(new Uri(GetWOPIEndpoint(file.Web)), file.Web.CurrentUser, GetApplicationContext(file.Web.CurrentUser, file.UniqueId, wopiTokenContext.ProofKeyId, wopiTokenContext.Zone, wopiTokenContext.HasEditLicense, file.EffectiveRawPermissions, wopiTokenContext.Restriction, wopiTokenContext.ApplicationId), isAppRequest: true, wopiTokenContext.ApplicationId, result.ToString("D"), withoutCreating.PermClaim, shortLived, out validTo);
		ttl = SPUtility.ConvertDateTimeToJavaScriptTimeStamp(validTo);
		return result2;
	}

	internal static string GetAccessToken(SPFolder folder, WopiTokenContext tokenContext, out long ttl)
	{
		return GetAccessToken(folder.ParentWeb, folder.UniqueId, tokenContext.ProofKeyId, tokenContext.Zone, folder.EffectiveRawPermissions, tokenContext.HasEditLicense, tokenContext.Restriction, out ttl);
	}

	private static string GetAccessToken(SPWeb web, Guid uniqueId, string proofKeyId, SPUrlZone zone, SPBasePermissions perms, bool hasEditLicense, string restriction, out long ttl)
	{
		ttl = 0L;
		if (web == null)
		{
			return string.Empty;
		}
		DateTime validTo;
		string result = (((!SPIdentityContext.Current.IsAnonymous || (web.CurrentUser != null && web.CurrentUser.IsShareByLinkGuestUser)) && (!IsExcelLegacyWebService(restriction) || SPContext.Current != null || !(SPServiceContext.Current != null))) ? SPOAuth2SecurityTokenManager.IssueLoopbackTokenString(new Uri(GetWOPIEndpoint(web)), web.CurrentUser, GetApplicationContext(web.CurrentUser, uniqueId, proofKeyId, zone, hasEditLicense, perms, restriction), SPOAuthTokenScenario.Wopi, out validTo) : SPOAuth2SecurityTokenManager.IssueLoopbackTokenString(new Uri(GetWOPIEndpoint(web)), SPIdentityContext.Current, GetApplicationContext(null, uniqueId, proofKeyId, zone, hasEditLicense, perms, restriction), SPOAuthTokenScenario.Wopi, out validTo));
		if (DateTime.MinValue == validTo)
		{
			ttl = 0L;
		}
		else
		{
			ttl = SPUtility.ConvertDateTimeToJavaScriptTimeStamp(validTo);
		}
		return result;
	}

	private static bool IsExcelLegacyWebService(string restriction)
	{
		return "LEGACYWEBSERVICE".Equals(restriction);
	}

	internal static bool FPermsMatchTokenContext(SPBasePermissions perms, WopiTokenContext context, SPSite site)
	{
		if (!string.IsNullOrEmpty(context.UserUniqueId))
		{
			return true;
		}
		return perms == context.Permissions;
	}

	private static string GetApplicationContext(SPUser currentUser, Guid uniqueId, string proofKeyId, SPUrlZone zone, bool hasEditLicense, SPBasePermissions perms, string restriction, string applicationId = null)
	{
		StringBuilder stringBuilder = new StringBuilder(uniqueId.ToString("N"));
		stringBuilder.Append(ApplicationContextSeparator);
		stringBuilder.Append(proofKeyId);
		stringBuilder.Append(ApplicationContextSeparator);
		stringBuilder.Append(zone.ToString());
		stringBuilder.Append(ApplicationContextSeparator);
		if (currentUser != null && currentUser.IsShareByLinkGuestUser)
		{
			stringBuilder.Append(Guid.NewGuid().ToString("N"));
			stringBuilder.Append(ApplicationContextSeparator);
			stringBuilder.Append(ApplicationContextSeparator);
			stringBuilder.Append(bool.TrueString);
		}
		else
		{
			stringBuilder.Append(ApplicationContextSeparator);
			ulong num = (ulong)perms;
			stringBuilder.Append(num.ToString("X", CultureInfo.InvariantCulture));
			stringBuilder.Append(ApplicationContextSeparator);
			stringBuilder.Append(hasEditLicense.ToString());
		}
		stringBuilder.Append(ApplicationContextSeparator);
		stringBuilder.Append(restriction);
		if (SPGlobal.IsSPO)
		{
			string value = applicationId ?? string.Empty;
			stringBuilder.Append(ApplicationContextSeparator);
			stringBuilder.Append(value);
			stringBuilder.Append(ApplicationContextSeparator);
			AppendPolicyBehavior(stringBuilder);
		}
		return stringBuilder.ToString();
	}

	private static void AppendPolicyBehavior(StringBuilder sb)
	{
		if (sb == null)
		{
			ULS.SendTraceTag(22299101u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "AppendPolicyBehavior: String builder is null.");
		}
	}

	internal static WopiTokenContext ParseApplicationContext(string applicationContext)
	{
		if (string.IsNullOrEmpty(applicationContext))
		{
			throw new ArgumentNullException("applicationContext");
		}
		string empty = string.Empty;
		string[] array = applicationContext.Split(ApplicationContextSeparator);
		WopiTokenContext wopiTokenContext = new WopiTokenContext();
		wopiTokenContext.ItemUniqueId = ((array.Length >= 1) ? array[0] : string.Empty);
		wopiTokenContext.ProofKeyId = ((array.Length >= 2) ? array[1] : string.Empty);
		empty = ((array.Length >= 3) ? array[2] : string.Empty);
		wopiTokenContext.UserUniqueId = ((array.Length >= 4) ? array[3] : string.Empty);
		string s = ((array.Length >= 5) ? array[4] : string.Empty);
		string value = ((array.Length >= 6) ? array[5] : string.Empty);
		wopiTokenContext.Restriction = ((array.Length >= 7) ? array[6] : string.Empty);
		if (SPGlobal.IsSPO)
		{
			wopiTokenContext.ApplicationId = ((array.Length >= 8) ? array[7] : string.Empty);
			if (array.Length < 9)
			{
				_ = string.Empty;
			}
			else
			{
				_ = array[8];
			}
		}
		wopiTokenContext.Zone = SPUrlZone.Default;
		if (!string.IsNullOrEmpty(empty))
		{
			if (!Enum.TryParse<SPUrlZone>(empty, ignoreCase: true, out var result))
			{
				wopiTokenContext.Zone = SPUrlZone.Default;
			}
			else
			{
				wopiTokenContext.Zone = result;
			}
		}
		if (string.IsNullOrEmpty(wopiTokenContext.UserUniqueId) && ulong.TryParse(s, NumberStyles.HexNumber, NumberFormatInfo.InvariantInfo, out var result2))
		{
			wopiTokenContext.Permissions = (SPBasePermissions)result2;
		}
		wopiTokenContext.HasEditLicense = true;
		if (!string.IsNullOrEmpty(value) && bool.TryParse(value, out var result3))
		{
			wopiTokenContext.HasEditLicense = result3;
		}
		return wopiTokenContext;
	}

	private static void PruneTrailingSlash(StringBuilder sb)
	{
		if (sb.Length > 0 && sb[sb.Length - 1] == '/')
		{
			sb.Remove(sb.Length - 1, 1);
		}
	}

	private static string GetWOPIEndpoint(SPWeb web)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(web.Site.PrimaryUri.Scheme);
		stringBuilder.Append("://");
		stringBuilder.Append(web.Site.PrimaryUri.Host);
		if (!web.Site.PrimaryUri.IsDefaultPort)
		{
			stringBuilder.Append(":");
			stringBuilder.Append(web.Site.PrimaryUri.Port);
		}
		stringBuilder.Append(web.ServerRelativeUrl);
		PruneTrailingSlash(stringBuilder);
		string text = stringBuilder.ToString();
		ULS.SendTraceTag(4023747u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "WOPI endpoint before encoding: {0}", text);
		text = SPHttpUtility.UrlPathEncode(text, allowHashParameter: false, encodeUnicodeCharacters: true, rfcCompliant: true) + "/_vti_bin/wopi.ashx";
		ULS.SendTraceTag(4023748u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "WOPI endpoint after encoding: {0}", text);
		return text;
	}

	internal static string GetWOPISrc(SPFile file)
	{
		if (SPFarm.Local.ServerDebugFlags.Contains(53510))
		{
			ULS.SendTraceTag(504235858u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPISrc: DisableWopiTagForFile flag enabled, Returning WOPI src without wopi tag.");
			return GetWOPISrc(file.Web, file.UniqueIdOrNew, isFolder: false);
		}
		try
		{
			if (file.Web.CurrentUser == null)
			{
				ULS.SendTraceTag(504226055u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPISrc: File Current user is null, Returning WOPI src without wopi tag.");
				return GetWOPISrc(file.Web, file.UniqueIdOrNew, isFolder: false);
			}
			DraftVisibilityType draftVisibility = GetDraftVisibility(file);
			string wopiTag = constructWopiTag(draftVisibility, file.EffectiveRawPermissions, file.Web.CurrentUser.ID);
			return GetWOPISrc(file.Web, file.UniqueIdOrNew, isFolder: false, wopiTag);
		}
		catch (SPException)
		{
			ULS.SendTraceTag(504226054u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPISrc: Could not determine draft visibility for file {0}. Returning WOPI src without wopi tag.", file.ServerRelativeUrl);
		}
		return GetWOPISrc(file.Web, file.UniqueIdOrNew, isFolder: false);
	}

	internal static string GetWOPISrc(SPFolder folder)
	{
		if (SPFarm.Local.ServerDebugFlags.Contains(53511))
		{
			ULS.SendTraceTag(504235857u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPISrc: DisableWopiTagForFolder flag enabled, Returning WOPI src without wopi tag.");
			return GetWOPISrc(folder.ParentWeb, folder.UniqueId, isFolder: true);
		}
		try
		{
			if (folder.ParentWeb.CurrentUser == null)
			{
				ULS.SendTraceTag(504227214u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPISrc: Folder Current user is null, Returning WOPI src without wopi tag.");
				return GetWOPISrc(folder.ParentWeb, folder.UniqueId, isFolder: true);
			}
			DraftVisibilityType draftVisibility = GetDraftVisibility(folder);
			string wopiTag = constructWopiTag(draftVisibility, folder.EffectiveRawPermissions, folder.ParentWeb.CurrentUser.ID);
			return GetWOPISrc(folder.ParentWeb, folder.UniqueId, isFolder: true, wopiTag);
		}
		catch (ArgumentNullException ex)
		{
			ULS.SendTraceTag(504235856u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPISrc: Could not determine draft visibility for folder {0}. ArgumentNullException: {1}. Returning WOPI src without wopi tag.", folder.ServerRelativeUrl, ex);
			return GetWOPISrc(folder.ParentWeb, folder.UniqueId, isFolder: true);
		}
		catch (SPException ex2)
		{
			ULS.SendTraceTag(504235856u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPISrc: Could not determine draft visibility for folder {0}. SPException: {1}. Returning WOPI src without wopi tag.", folder.ServerRelativeUrl, ex2);
			return GetWOPISrc(folder.ParentWeb, folder.UniqueId, isFolder: true);
		}
	}

	private static string GetWOPISrc(SPWeb web, Guid uniqueId, bool isFolder, string wopiTag = "")
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(GetWOPIEndpoint(web));
		stringBuilder.Append('/');
		stringBuilder.Append(isFolder ? "folders/" : "files/");
		stringBuilder.Append(uniqueId.ToString("N"));
		if (!string.IsNullOrEmpty(wopiTag))
		{
			stringBuilder.Append(wopiTag);
		}
		return stringBuilder.ToString();
	}

	internal static string constructWopiTag(DraftVisibilityType draftVisibilityType, SPBasePermissions permissions, int userId)
	{
		string result = string.Empty;
		switch (draftVisibilityType)
		{
		case DraftVisibilityType.Approver:
			ULS.SendTraceTag(504235855u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.VerboseEx, "constructWopiTag: Draft visibility enabled for Approver");
			result = ((!permissions.HasFlag(SPBasePermissions.ApproveItems)) ? ((!permissions.HasFlag(SPBasePermissions.EditListItems)) ? ("_V" + userId) : ("_E" + userId)) : "_A");
			break;
		case DraftVisibilityType.Author:
			ULS.SendTraceTag(504235854u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.VerboseEx, "constructWopiTag: Draft visibility enabled for Author");
			result = ((!permissions.HasFlag(SPBasePermissions.EditListItems)) ? ("_V" + userId) : "_E");
			break;
		}
		return result;
	}

	internal static DraftVisibilityType GetDraftVisibility(SPFile file)
	{
		if (file.Item == null)
		{
			ULS.SendTraceTag(504226053u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "GetDraftVisibility: File item is null, Returning WOPI src without wopi tag.");
			throw new SPException("GetDraftVisibility: file item is null");
		}
		SPList parentList = file.Item.ParentList;
		return parentList.DraftVersionVisibility;
	}

	internal static DraftVisibilityType GetDraftVisibility(SPFolder folder)
	{
		if (folder == null)
		{
			ULS.SendTraceTag(504226052u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetDraftVisibility: folder is null");
			throw new ArgumentNullException("GetDraftVisibility: folder is null");
		}
		SPList sPList = null;
		if (folder.Item != null)
		{
			sPList = folder.Item.ParentList;
		}
		else
		{
			try
			{
				sPList = folder.ParentWeb.GetList(folder.ServerRelativeUrl);
			}
			catch (SPException)
			{
				ULS.SendTraceTag(504226051u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetDraftVisibility: SPException caught while resolving list from folder path");
				throw;
			}
		}
		if (sPList == null)
		{
			ULS.SendTraceTag(504226050u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetDraftVisibility: list is null");
			throw new SPException("GetDraftVisibility: list is null for folder path");
		}
		return sPList.DraftVersionVisibility;
	}

	private static string CultureStringFromLCID(int lcid)
	{
		try
		{
			CultureInfo cultureInfo = new CultureInfo(lcid);
			return cultureInfo.Name;
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(2393985u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "CultureStringFromLCID: failed to get culture string from lcid. [lcid: {0}, exception: {1}]", lcid, ex);
			return "en-us";
		}
	}

	internal static bool IsFileBlocked(HttpContext context, SPFile file)
	{
		string extension = Path.GetExtension(file.Name);
		SPWebApplication sPWebApplication = ((context != null) ? SPControl.GetContextWebApplication(context) : file.Web.Site.WebApplication);
		foreach (string blockedFileExtension in sPWebApplication.BlockedFileExtensions)
		{
			if (string.Equals(WopiOM.FixupExtension(extension), WopiOM.FixupExtension(blockedFileExtension)))
			{
				return true;
			}
		}
		return false;
	}

	internal static SPResourcePath ProcessItemUrl(SPWeb web, string itemUrl, bool bDecodedItemUrl = false)
	{
		SPResourcePath sPResourcePath = null;
		if (itemUrl.Length > 0)
		{
			if (itemUrl.Substring(0, 1) == "{")
			{
				try
				{
					Guid uniqueId = new Guid(itemUrl);
					SPResourcePath serverRelativePathFromUniqueId = web.GetServerRelativePathFromUniqueId(uniqueId);
					if (serverRelativePathFromUniqueId != null)
					{
						sPResourcePath = serverRelativePathFromUniqueId;
					}
				}
				catch (FormatException)
				{
				}
			}
			else
			{
				Guid uniqueIdFromLinkingUrl = SPUtility.GetUniqueIdFromLinkingUrl(itemUrl);
				if (uniqueIdFromLinkingUrl != Guid.Empty)
				{
					SPResourcePath serverRelativePathFromUniqueId2 = web.GetServerRelativePathFromUniqueId(uniqueIdFromLinkingUrl);
					if (serverRelativePathFromUniqueId2 != null)
					{
						sPResourcePath = serverRelativePathFromUniqueId2;
					}
				}
				if (sPResourcePath == null)
				{
					bool flag = false;
					Uri uri = null;
					try
					{
						uri = new Uri(itemUrl);
					}
					catch (UriFormatException)
					{
						flag = true;
					}
					if (flag || (uri != null && string.IsNullOrEmpty(uri.Scheme)))
					{
						sPResourcePath = ((!bDecodedItemUrl || SPKillSwitch.IsActivated(UseDecodedUrrlKillSwitchId, "9/30/2016", "SPUtility.UseDecodedUrrlKillSwitchId") || SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportPoundHash)) ? SPResourcePath.FromNonCanonicalUrl(web.GetServerRelativeUrlFromUrl(itemUrl)) : web.GetServerRelativeUrlFromUrl(SPResourcePath.FromDecodedUrl(itemUrl), includeQueryString: true, canonicalizeUrl: false));
					}
					else
					{
						int num = -1;
						num = itemUrl.IndexOf("?Web=1", StringComparison.OrdinalIgnoreCase);
						if (num != -1)
						{
							sPResourcePath = ((!bDecodedItemUrl || SPKillSwitch.IsActivated(UseDecodedUrrlKillSwitchId, "9/30/2016", "SPUtility.UseDecodedUrrlKillSwitchId")) ? SPResourcePath.FromNonCanonicalUrl(itemUrl.Substring(0, num)) : SPResourcePath.FromDecodedUrl(itemUrl.Substring(0, num)));
						}
					}
				}
			}
		}
		if (bDecodedItemUrl && !SPKillSwitch.IsActivated(UseDecodedUrrlKillSwitchId, "9/30/2016", "SPUtility.UseDecodedUrrlKillSwitchId"))
		{
			if (itemUrl.Contains("%"))
			{
				ULS.SendTraceTag(20279829u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "DecodedUrl unexpected contains % char for itemUrl " + itemUrl);
			}
			if (!(sPResourcePath != null))
			{
				return SPResourcePath.FromDecodedUrl(itemUrl);
			}
			return sPResourcePath;
		}
		if (!(sPResourcePath != null))
		{
			return SPResourcePath.FromNonCanonicalUrl(itemUrl);
		}
		return sPResourcePath;
	}

	internal static string UnifiedAppTreatment(string ext, string progId, string app, SPFile spFile)
	{
		if ((string.IsNullOrEmpty(ext) && string.IsNullOrEmpty(progId) && string.IsNullOrEmpty(app)) || spFile == null)
		{
			return string.Empty;
		}
		if (string.IsNullOrEmpty(app))
		{
			app = GetAppName(ext, progId);
		}
		if (!SPKillSwitch.IsActivated(AppNameCheckKillSwitch, "04/30/2018", "killswitch for Application Name check."))
		{
			if (string.IsNullOrEmpty(app) || (string.Compare(app, "Word", ignoreCase: true) != 0 && string.Compare(app, "ms-word", ignoreCase: true) != 0))
			{
				return string.Empty;
			}
		}
		else if (string.IsNullOrEmpty(app) || string.Compare(app, "Word", ignoreCase: true) != 0)
		{
			return string.Empty;
		}
		string text = ((spFile.Web != null && spFile.Web.CurrentUser != null && spFile.Web.CurrentUser.UserId != null) ? spFile.Web.CurrentUser.UserId.NameId : "");
		if (!string.IsNullOrEmpty(text) && !IsDocAspxForWordEnabled && IsDefaultToDocAspxForWordEnabled)
		{
			if ((text + "UnifiedAppWordExperiment").GetHashCode() % 2 == 0)
			{
				return "Treatment";
			}
			return "Control";
		}
		return string.Empty;
	}

	internal static string GetUnifiedAppAAExperiment(string ext, string progId, string app)
	{
		if (string.IsNullOrEmpty(ext) && string.IsNullOrEmpty(progId) && string.IsNullOrEmpty(app))
		{
			return string.Empty;
		}
		if (string.IsNullOrEmpty(app))
		{
			app = GetAppName(ext, progId);
		}
		if (!SPKillSwitch.IsActivated(AppNameCheckKillSwitch, "04/30/2018", "killswitch for Application Name check."))
		{
			if (string.IsNullOrEmpty(app) || (string.Compare(app, "Word", ignoreCase: true) != 0 && string.Compare(app, "ms-word", ignoreCase: true) != 0))
			{
				return string.Empty;
			}
		}
		else if (string.IsNullOrEmpty(app) || string.Compare(app, "Word", ignoreCase: true) != 0)
		{
			return string.Empty;
		}
		if (!IsDocAspxForWordEnabled && IsDefaultToDocAspxForWordEnabled)
		{
			if (!SPKillSwitch.IsActivated(ABExprimentKillSwitch, "03/30/2018", "killswitch for AA test or AB test when activated."))
			{
				return "WordMode_AA";
			}
			return "WordMode_AB";
		}
		return string.Empty;
	}

	internal static bool GetDocWebAppUrl(HttpContext httpContext, SPWeb web, ref object spPrimeObject, ref SPWOPIAction requestedAction, SPRegionalSettings spSettings, out string wopiAppUrl, out string wopiFavIconUrl, out string wopiBootstrapperUrl, out string ext, out string progId, out string appName, out string errorMessageToDisplay, out string redirectUrl)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWOPIHost.GetWopiDocWebAppUrl()", TaggingUtilities.ReserveTag(22413893u), TaggingUtilities.ReserveTag(22413894u), TaggingUtilities.ReserveTag(22413895u));
		try
		{
			if (web == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413896u), "SPWeb was null.");
				throw new ArgumentNullException("web");
			}
			wopiAppUrl = string.Empty;
			wopiFavIconUrl = string.Empty;
			wopiBootstrapperUrl = string.Empty;
			ext = string.Empty;
			progId = string.Empty;
			errorMessageToDisplay = string.Empty;
			redirectUrl = string.Empty;
			appName = string.Empty;
			SPFile file = spPrimeObject as SPFile;
			SPFolder folder = spPrimeObject as SPFolder;
			if (file == null && folder == null)
			{
				ULS.SendTraceTag(22413897u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetDocWebAppUrl: file and folder cannot be both null. [Action: {0}, Url {1}]", requestedAction, SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413898u), "SPFile and SPFolder object was null.");
				return false;
			}
			if (file != null)
			{
				ext = Path.GetExtension(file.Name);
			}
			else
			{
				progId = (SPSharingUtility.IsOneNoteClassNotebookSectionGroup(folder) ? "OneNote.Notebook" : folder.ProgID);
				if (requestedAction == SPWOPIAction.LegacyWebService || SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "FixProgId"))
				{
					FixUpProgId(ref progId, requestedAction);
				}
			}
			AdjustSPWOPIActionIfNeeded(httpContext, web, file, folder, ext, progId, ref requestedAction);
			if (!ShouldProcessWopiTarget(httpContext, web, file, folder, requestedAction, out errorMessageToDisplay, out redirectUrl))
			{
				if (string.IsNullOrEmpty(redirectUrl))
				{
					SPReliabilityMonitorBase.WriteStartTag(22413900u, "Number of times ShouldProcessWopiTarget() returns false, but doesn't need a redirect.");
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413901u), "ShouldProcessWopiTarget() failed, but didn't have a redirect URL. [Filename: " + ((file != null) ? file.Name : "") + ", Folder: " + ((folder != null) ? folder.Name : ""));
				}
				else
				{
					SPReliabilityMonitorBase.WriteStartTag(22413902u, "Number of times WOPI needs to redirect due to ShouldProcessWopiTarget() function.");
					sPReliabilityMonitor.Success();
				}
				return false;
			}
			if (ShouldRedirectToUniqueId(httpContext, file, folder, out redirectUrl))
			{
				if (string.IsNullOrEmpty(redirectUrl))
				{
					SPReliabilityMonitorBase.WriteStartTag(22413903u, "Number of times ShouldRedirectToUniqueId() returns false, but doesn't need a redirect.");
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413904u), "ShouldRedirectToUniqueId() failed, but didn't have a redirect URL. [Filename: " + ((file != null) ? file.Name : "") + ", Folder: " + ((folder != null) ? folder.Name : ""));
				}
				else
				{
					SPReliabilityMonitorBase.WriteStartTag(22413905u, "Number of times WOPI needs to redirect due to ShouldRedirectToUniqueId() function.");
					sPReliabilityMonitor.Success();
				}
				return false;
			}
			WopiAction wopiAction = GetWopiAction(ext, progId, requestedAction);
			if (AdjustWopiTargetIfNeeded(web, ref file, ref folder, ext, wopiAction))
			{
				ext = string.Empty;
				progId = string.Empty;
				if (file != null)
				{
					ext = Path.GetExtension(file.Name);
				}
				else
				{
					if (folder == null)
					{
						ULS.SendTraceTag(22413907u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "GetWopiDoc: file and folder are both null after adjusting target. [Action: {0}, Url {1}]", wopiAction, SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413908u), string.Concat("SPFile or SPFolder are both null after adjusting the WOPI target. [Action: ", wopiAction, ", URL: ", SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri)));
						return false;
					}
					progId = (SPSharingUtility.IsOneNoteClassNotebookSectionGroup(folder) ? "OneNote.Notebook" : folder.ProgID);
					FixUpProgId(ref progId, requestedAction);
				}
			}
			SPBasePermissions effectiveRawPermissions;
			if (file != null)
			{
				try
				{
					effectiveRawPermissions = file.EffectiveRawPermissions;
				}
				catch (Exception ex)
				{
					if (ex is ThreadAbortException)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413909u), "SPFile.EffectiveRawPermissions threw a TheadAbortException because GetSecurityInfo() got an access denied. [Exception: " + ex.ToString() + "]");
					}
					else
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22413910u), "SPFile.EffectiveRawPermissions threw an exception. [Exception: " + ex.ToString() + "]");
					}
					throw;
				}
			}
			else
			{
				try
				{
					effectiveRawPermissions = folder.EffectiveRawPermissions;
				}
				catch (Exception ex2)
				{
					if (ex2 is ThreadAbortException)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413911u), "SPFolder.EffectiveRawPermissions threw a TheadAbortException because GetSecurityInfo() got an access denied. [Exception: " + ex2.ToString() + "]");
					}
					else
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22413912u), "SPFolder.EffectiveRawPermissions threw an exception. [Exception: " + ex2.ToString() + "]");
					}
					throw;
				}
			}
			if (!PermsValidForRead(effectiveRawPermissions))
			{
				ULS.SendTraceTag(22413913u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetDocWebAppUrl: no read permission, so handle UnauthorizedAccessException");
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413914u), "No read permissions. Redirecting to Access Denied page.");
				SPUtility.HandleAccessDenied(httpContext);
				return false;
			}
			GetWebAppUrlSimple(httpContext, web, ref requestedAction, spSettings, ext, progId, out wopiAppUrl, out wopiFavIconUrl, out wopiBootstrapperUrl, out appName, out errorMessageToDisplay);
			sPReliabilityMonitor.Success();
			return true;
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex3);
			throw;
		}
	}

	internal static void AddEmbedPageInfoToSessionContext(HttpContext httpContext, WopiUrlData wopiData, string webUrl)
	{
		string text = httpContext.Request.Params["EmbeddingPageOrigin"];
		string text2 = httpContext.Request.Params["EmbeddingPageSessionInfo"];
		if (IsValidEmbeddingPageOriginAndSessionInfo(text, text2, webUrl))
		{
			SPWOPIHostUtility.AppendToSessionContext(wopiData, "EmbeddingPageOrigin", text);
			SPWOPIHostUtility.AppendToSessionContext(wopiData, "EmbeddingPageSessionInfo", text2);
		}
	}

	internal static bool GetWebAppUrlSimple(HttpContext httpContext, SPWeb web, ref SPWOPIAction requestedAction, SPRegionalSettings spRegionalSettings, string ext, string progId, out string wopiAppUrl, out string wopiFavIconUrl, out string wopiBootstrapperUrl, out string appName, out string errorMessageToDisplay)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWOPIHost.GetWebAppUrlSimple()", TaggingUtilities.ReserveTag(22913425u), TaggingUtilities.ReserveTag(22913426u), TaggingUtilities.ReserveTag(22913427u));
		try
		{
			if (web == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22913428u), "SPWeb was null.");
				throw new ArgumentNullException("web");
			}
			if (string.IsNullOrEmpty(ext) && string.IsNullOrEmpty(progId))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22913429u), "ext and progId were null.");
				throw new ArgumentNullException("extension and progId");
			}
			wopiAppUrl = string.Empty;
			wopiFavIconUrl = string.Empty;
			wopiBootstrapperUrl = string.Empty;
			errorMessageToDisplay = string.Empty;
			appName = string.Empty;
			WopiAction wopiAction = GetWopiAction(ext, progId, requestedAction);
			SPUtility.SetThreadCulture(web);
			int num = FetchUILcid(web);
			int lcid = num;
			if (spRegionalSettings != null)
			{
				lcid = (int)spRegionalSettings.LocaleId;
			}
			WopiUrlData wopiUrlData = new WopiUrlData();
			wopiUrlData.UiCulture = CultureStringFromLCID(num);
			wopiUrlData.DataCulture = CultureStringFromLCID(lcid);
			wopiUrlData.Extension = ext;
			wopiUrlData.ProgId = progId;
			wopiUrlData.Zone = GetWOPIZone();
			wopiUrlData.Action = wopiAction;
			wopiUrlData.SessionContext = GetSessionContext(httpContext, web.Site);
			AddTurnInParam(httpContext, wopiUrlData);
			AddEmbedPageInfoToSessionContext(httpContext, wopiUrlData, web.Url);
			if (httpContext != null)
			{
				wopiUrlData.WacDataList = WopiOM.ParseWacDataList(httpContext.Request.QueryString);
				if (!string.IsNullOrEmpty(wopiUrlData.WacDataList["wdAppCrid"]))
				{
					ULS.SendTraceWithCallStackTag(22913430u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Partner App correlationId: {0}", wopiUrlData.WacDataList["wdAppCrid"]);
				}
				if (!SPKillSwitch.IsActivated(QueryStringUpdateKillSwitch, "10/24/2017", "Add new queryStrings to host request url") && httpContext.Request != null)
				{
					wopiUrlData.ActivityNavId = SPRequestParameterUtility.TryGetValue<string>(httpContext.Request, "nav");
				}
			}
			wopiAppUrl = WopiOM.GenerateWacUrl(DiscoveryActionEntries, wopiUrlData, out var actionEntry, withAccessToken: false);
			if (string.IsNullOrEmpty(wopiAppUrl) || actionEntry == null)
			{
				ULS.SendTraceWithCallStackTag(22413916u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Exiting GetWebAppUrlSimple Early - GenerateWacUrl failed to produce a URL/actionEntry for ext: {0} progId: {1} action: {2}", ext, progId, wopiUrlData.Action.ToString());
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22913431u), "GenerateWacUrl() failed to generate a URL or action entry.");
				return false;
			}
			if (web.Site.CompatibilityLevel >= 15)
			{
				wopiAppUrl = string.Format(CultureInfo.InvariantCulture, s_wopiAppUrlFormatString, new object[3] { wopiAppUrl, "wdEnableRoaming", "1" });
			}
			wopiAppUrl = AddWopiAppUrlQueryString(httpContext, web, wopiAppUrl);
			wopiFavIconUrl = actionEntry.FavIconUrl;
			wopiBootstrapperUrl = actionEntry.BootstrapperUrl;
			appName = actionEntry.App;
			sPReliabilityMonitor.Success();
			return true;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	private static string AddWopiAppUrlQueryString(HttpContext httpContext, SPWeb web, string wopiAppUrl)
	{
		if (SPKillSwitch.IsActivated(ReturnFirstReleaseSwitchId, "05/10/2017", "Return FirstRelease"))
		{
			return wopiAppUrl;
		}
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WACFirstReleaseTracking))
		{
			wopiAppUrl = string.Format(CultureInfo.InvariantCulture, s_wopiAppUrlFormatString, new object[3] { wopiAppUrl, "wdFR", "1" });
		}
		if (!SPKillSwitch.IsActivated(AddMsccQueryStrKillSwitchId, "08/18/2017", "Add cookie complience parm mscc=? to WAC"))
		{
			string text = "1";
			if (IsShareByLinkGuestUser(web) || IsEmailAuthenticationGuestUser(web))
			{
				text = "0";
			}
			wopiAppUrl = string.Format(CultureInfo.InvariantCulture, s_wopiAppUrlFormatString, new object[3] { wopiAppUrl, "mscc", text });
		}
		if (web.WebTemplateId == 21)
		{
			wopiAppUrl = string.Format(CultureInfo.InvariantCulture, s_wopiAppUrlFormatString, new object[3] { wopiAppUrl, "wdODB", "1" });
		}
		if (!SPKillSwitch.IsActivated(AddHidKillSwitch, "04/02/2018", "Add host session id to wac url."))
		{
			wopiAppUrl = string.Format(CultureInfo.InvariantCulture, s_wopiAppUrlFormatString, new object[3]
			{
				wopiAppUrl,
				"hid",
				ULS.CorrelationGet()
			});
		}
		return wopiAppUrl;
	}

	private static void AddTurnInParam(HttpContext httpContext, WopiUrlData wopiData)
	{
		if (!SPKillSwitch.IsActivated(ReturnFirstReleaseSwitchId, "05/10/2017", "Return FirstRelease"))
		{
			string value = httpContext.Request.Params["TurnIn"];
			if (!string.IsNullOrEmpty(value))
			{
				SPWOPIHostUtility.AppendToSessionContext(wopiData, "TurnIn", value);
			}
		}
	}

	internal static bool GetDocTarget(HttpContext httpContext, SPWeb web, string ext, string progId, ref object spPrimeObject, string restriction, string substituteAccessToken, long substituteAccessTokenTtl, out string wopiTargetSrcUrl, out string wopiAccessToken, out long wopiAccessTokenTtl, out string errorMessageToDisplay)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWOPIHost.GetWopiDocTarget()", TaggingUtilities.ReserveTag(22413919u), TaggingUtilities.ReserveTag(22413920u), TaggingUtilities.ReserveTag(22413921u));
		try
		{
			if (web == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413922u), "SPWeb was null.");
				throw new ArgumentNullException("web");
			}
			wopiAccessToken = string.Empty;
			wopiAccessTokenTtl = 0L;
			errorMessageToDisplay = string.Empty;
			wopiTargetSrcUrl = string.Empty;
			SPFile sPFile = spPrimeObject as SPFile;
			SPFolder sPFolder = spPrimeObject as SPFolder;
			if (sPFile == null && sPFolder == null)
			{
				ULS.SendTraceTag(22413923u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetDocTarget: file and folder cannot be both null. [Url {0}]", SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413952u), "SPFile and SPFolder object was null.");
				return false;
			}
			if (sPFile != null)
			{
				wopiTargetSrcUrl = GetWOPISrc(sPFile);
			}
			else
			{
				wopiTargetSrcUrl = GetWOPISrc(sPFolder);
			}
			bool flag = sPFolder != null;
			string text = (flag ? SPFileUrlRedirectManager.Local.GetProofKeyIdForFolder(progId) : SPFileUrlRedirectManager.Local.GetProofKeyIdForFile(WopiOM.FixupExtension(ext)));
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceWithCallStackTag(22413953u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Exiting GetDocTarget Early - Could not find ProofKeyId for {0} with {1} '{2}'", flag ? ("folder " + sPFolder.Name) : ("file " + sPFile.Name), flag ? "progId" : "extension", flag ? progId : WopiOM.FixupExtension(ext));
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413954u), "proofKeyId is null or empty.");
				return false;
			}
			if (sPFile != null)
			{
				if (IsPreAuthWopiFeatureEnabled && !string.IsNullOrEmpty(substituteAccessToken))
				{
					wopiAccessToken = substituteAccessToken;
					wopiAccessTokenTtl = substituteAccessTokenTtl;
				}
				else
				{
					wopiAccessToken = GetAccessToken(sPFile, text, web.Site.Zone, restriction, out wopiAccessTokenTtl);
				}
			}
			else
			{
				wopiAccessToken = GetAccessToken(sPFolder, text, web.Site.Zone, restriction, out wopiAccessTokenTtl);
			}
			sPReliabilityMonitor.Success();
			return true;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	internal static bool GetWopiTarget(HttpContext httpContext, out SPWeb web, out object fileOrFolderObject, out SPRegionalSettings spSettings, string itemUrl = null, SPWeb elevatedWeb = null)
	{
		Guid listGuid;
		int listItemId;
		string errorMsgToDisplay;
		return GetWopiTarget(httpContext, out web, out fileOrFolderObject, out spSettings, out listGuid, out listItemId, out errorMsgToDisplay, itemUrl, elevatedWeb);
	}

	internal static bool GetWopiTarget(HttpContext httpContext, out SPWeb web, out object fileOrFolderObject, out SPRegionalSettings spSettings, out Guid listGuid, out int listItemId, out string errorMsgToDisplay, string itemUrl = null, SPWeb elevatedWeb = null)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWOPIHost.GetWopiTarget()", TaggingUtilities.ReserveTag(5636571u), TaggingUtilities.ReserveTag(5636572u), TaggingUtilities.ReserveTag(5636573u));
		listGuid = Guid.Empty;
		listItemId = 0;
		errorMsgToDisplay = null;
		try
		{
			web = null;
			fileOrFolderObject = null;
			SPWeb sPWeb = elevatedWeb ?? SPContext.GetContext(httpContext).Web;
			spSettings = sPWeb.RegionalSettings;
			SPFile sPFile = null;
			SPFolder sPFolder = null;
			bool bDecodedItemUrl = false;
			if (string.IsNullOrEmpty(itemUrl))
			{
				itemUrl = httpContext.Request.Params["sourcedoc"];
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportPoundHash))
				{
					bDecodedItemUrl = true;
				}
			}
			if (string.IsNullOrEmpty(itemUrl))
			{
				bool isFolder = false;
				if (!TryParseFileRep(httpContext.Request.Params["d"], out var _, out var webId, out var fileId, out var folderId, out isFolder))
				{
					ULS.ShipAssertTag(1643917u, ULSCat.msoulscat_WSS_WOPI, sPWeb.ID.Equals(webId), string.Format(CultureInfo.InvariantCulture, "Failed to parse file representation {0}. Current site: {1}", new object[2]
					{
						httpContext.Request.Params["d"],
						sPWeb.Url
					}));
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636574u), "TryParseFileRep() failed. [Representation: " + httpContext.Request.Params["d"] + "]");
					return false;
				}
				if (isFolder)
				{
					sPFolder = sPWeb.GetFolder(folderId);
					fileOrFolderObject = sPFolder;
				}
				else
				{
					sPFile = sPWeb.GetFile(fileId);
					fileOrFolderObject = sPFile;
				}
			}
			else
			{
				bool flag = true;
				bool flag2 = !SPKillSwitch.IsActivated(UseItemPathKillSwitchId, "09/30/2016", "Use ItemPath");
				SPResourcePath path = null;
				if (flag2)
				{
					path = ProcessItemUrl(sPWeb, itemUrl, bDecodedItemUrl);
				}
				else
				{
					itemUrl = SPResourcePath.GetDecodedUrlOrDefault(ProcessItemUrl(sPWeb, itemUrl, bDecodedItemUrl));
				}
				if (flag)
				{
					try
					{
						listGuid = SPRequestParameterUtility.TryGetValue<Guid>(HttpContext.Current.Request, "ListId");
						listItemId = SPRequestParameterUtility.TryGetValue<int>(HttpContext.Current.Request, "ListItemId");
					}
					catch (Exception)
					{
						ULS.SendTraceTag(20018385u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetWopiTarget: QueryString for ListId and ListItemId are bad, url = " + HttpContext.Current.Request.RawUrl);
					}
					if (listGuid == Guid.Empty || listItemId <= 0)
					{
						flag = false;
					}
				}
				if (flag && SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "IsList") && ((!SPResourcePath.IsNullOrEmpty(path) && flag2) || (!string.IsNullOrEmpty(itemUrl) && !flag2)))
				{
					SPFile sPFile2 = ((!flag2) ? sPWeb.GetFile(itemUrl) : sPWeb.GetFile(path));
					if (sPFile2 != null && sPFile2.Exists)
					{
						fileOrFolderObject = sPFile2;
					}
				}
				else if (flag && SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "IsFolder") && ((!SPResourcePath.IsNullOrEmpty(path) && flag2) || (!string.IsNullOrEmpty(itemUrl) && !flag2)))
				{
					SPFolder sPFolder2 = ((!flag2) ? sPWeb.GetFolder(itemUrl) : sPWeb.GetFolder(path));
					if (sPFolder2 != null && sPFolder2.Exists)
					{
						fileOrFolderObject = sPFolder2;
					}
				}
				if (fileOrFolderObject == null)
				{
					sPWeb.IsWOPIFrameRequest = true;
					if (flag2)
					{
						fileOrFolderObject = sPWeb.GetFileOrFolderObjectEx(path, out listGuid, out listItemId);
					}
					else
					{
						fileOrFolderObject = sPWeb.GetFileOrFolderObjectEx(itemUrl, out listGuid, out listItemId);
					}
				}
				sPFile = fileOrFolderObject as SPFile;
				sPFolder = fileOrFolderObject as SPFolder;
				if (sPFile == null && sPFolder == null)
				{
					ULS.SendTraceTag(2393986u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetWopiTarget: file and folder cannot be both empty.");
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636575u), "SPFile and SPFolder object cannot both be null.");
					return false;
				}
				if (sPFile != null)
				{
					web = sPFile.Web;
				}
				else
				{
					web = sPFolder.ParentWeb;
				}
			}
			sPReliabilityMonitor.Success();
			return true;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex2);
			throw;
		}
	}

	internal static bool GetWopiTargetInfo(SPSharingLinkHandler shareByLinkHandler, HttpContext httpContext, out SPWeb web, out object fileOrFolderObject, out SPRegionalSettings spSettings, out string errorMsgToDisplay, SPWeb targetWeb = null)
	{
		Guid listGuid;
		int listItemId;
		return GetWopiTargetInfo(shareByLinkHandler, httpContext, out web, out fileOrFolderObject, out spSettings, out errorMsgToDisplay, out listGuid, out listItemId, targetWeb);
	}

	internal static bool GetWopiTargetInfo(SPSharingLinkHandler shareByLinkHandler, HttpContext httpContext, out SPWeb web, out object fileOrFolderObject, out SPRegionalSettings spSettings, out string errorMsgToDisplay, out Guid listGuid, out int listItemId, SPWeb targetWeb = null, bool bHasFixProgIdQueryString = false)
	{
		listGuid = Guid.Empty;
		listItemId = 0;
		web = null;
		fileOrFolderObject = null;
		spSettings = null;
		errorMsgToDisplay = string.Empty;
		if (shareByLinkHandler != null && shareByLinkHandler.IsShareByLinkRequest)
		{
			if (!shareByLinkHandler.IsWOPISupported && !bHasFixProgIdQueryString)
			{
				throw new InvalidOperationException();
			}
			web = shareByLinkHandler.WebAsUser;
			fileOrFolderObject = shareByLinkHandler.FileOrFolderObjectAsUser;
			return true;
		}
		return GetWopiTarget(httpContext, out web, out fileOrFolderObject, out spSettings, out listGuid, out listItemId, out errorMsgToDisplay, null, targetWeb);
	}

	private static bool ShouldRedirectToUniqueId(HttpContext httpContext, SPFile file, SPFolder folder, out string redirectUrl, string baseUrl = null)
	{
		redirectUrl = string.Empty;
		if (httpContext == null)
		{
			return false;
		}
		string text = httpContext.Request.Params["sourcedoc"];
		if (string.IsNullOrEmpty(text) || IsUniqueIdRedirectSuppressed())
		{
			return false;
		}
		if (text.Length > 0 && text.Substring(0, 1) == "{")
		{
			return false;
		}
		if (file == null && folder == null)
		{
			return false;
		}
		Guid uniqueId;
		SPWeb sPWeb;
		if (file != null)
		{
			uniqueId = file.UniqueId;
			sPWeb = file.Web;
		}
		else
		{
			uniqueId = folder.UniqueId;
			sPWeb = folder.ParentWeb;
		}
		redirectUrl = httpContext.Request.Path;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("?");
		foreach (string key in httpContext.Request.QueryString.Keys)
		{
			if (key == "sourcedoc")
			{
				stringBuilder.Append(key);
				stringBuilder.Append("=");
				stringBuilder.Append(uniqueId.ToString("B"));
			}
			else
			{
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(key, httpContext.Request.Params[key]));
			}
			stringBuilder.Append("&");
		}
		stringBuilder.Remove(stringBuilder.Length - 1, 1);
		if (baseUrl == null)
		{
			redirectUrl = SPUrlUtility.CombineUrl(sPWeb.ServerRelativeUrl, redirectUrl);
		}
		else
		{
			redirectUrl = SPUrlUtility.CombineUrl(baseUrl, redirectUrl);
		}
		redirectUrl += stringBuilder.ToString();
		return true;
	}

	private static bool ShouldProcessWopiTarget(HttpContext httpContext, SPWeb web, SPFile file, SPFolder folder, SPWOPIAction spWopiAction, out string errorMessageToDisplay, out string redirectUrl)
	{
		errorMessageToDisplay = string.Empty;
		redirectUrl = string.Empty;
		if (file == null && folder == null)
		{
			ULS.SendTraceTag(2393987u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "ShouldProcessWopiTarget: file and folder cannot both be null.");
			return false;
		}
		if (file != null && folder != null)
		{
			ULS.SendTraceTag(2393988u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "ShouldProcessWopiTarget: file and folder cannot both be set.");
			return false;
		}
		bool flag = ((file != null) ? (!IsWOPIEnabled(file, spWopiAction)) : (!IsWOPIEnabled(folder.DocumentLibrary, spWopiAction)));
		if (flag)
		{
			ULS.SendTraceTag(2369376u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "ShouldProcessWopiTarget: WOPI is not enabled for the file or list.");
			if (spWopiAction == SPWOPIAction.EmbedView || spWopiAction == SPWOPIAction.InteractivePreview || web.CurrentUser == null || web.CurrentUser.IsShareByLinkGuestUser)
			{
				ULS.SendTraceTag(2393989u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "ShouldProcessWopiTarget: WOPI is disable and will fail.");
			}
			else
			{
				if (file != null)
				{
					bool pbIsAttachment = false;
					web.Request.IsAttachment(file.ServerRelativeUrl, out pbIsAttachment);
					redirectUrl = GetHomeUrlForFile(file, pbIsAttachment);
				}
				else
				{
					redirectUrl = GetHomeUrlForFolder(folder, flag);
				}
				ULS.SendTraceTag(2430026u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "ShouldProcessWopiTarget: WOPI is disabled and the request will be redirected to home url.");
			}
			return false;
		}
		if (file != null && IsFileBlocked(httpContext, file))
		{
			ULS.SendTraceTag(2393990u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "ShouldProcessWopiTarget: file type is blocked. [filename: {0}]", file.Name);
			return false;
		}
		return true;
	}

	private static bool AdjustWopiTargetIfNeeded(SPWeb web, ref SPFile file, ref SPFolder folder, string ext, WopiAction wopiAction)
	{
		bool result = false;
		if (!string.IsNullOrEmpty(ext) && file != null)
		{
			ActionEntry actionEntryForDocType = WopiOM.GetActionEntryForDocType(DiscoveryActionEntries, GetWOPIZone(), wopiAction, ext, string.Empty);
			if (actionEntryForDocType != null && actionEntryForDocType.UseParent)
			{
				if (file.ParentFolder == null)
				{
					ULS.SendTraceTag(2393991u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "TryAdjustWopiTarget: discovery data said to use parent folder, but parent folder is null. [Action: {0}, Url: {1}]", wopiAction, SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
					return result;
				}
				bool pbIsAttachment = false;
				web.Request.IsAttachment(file.ServerRelativeUrl, out pbIsAttachment);
				if (pbIsAttachment)
				{
					ULS.SendTraceTag(2393992u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "TryAdjustWopiTarget: discovery data said to use parent folder, but we cannot do it for attachment files. [Action: {0}, Url: {1}]", wopiAction, SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
					return result;
				}
				folder = file.ParentFolder;
				file = null;
				result = true;
			}
		}
		return result;
	}

	private static bool AdjustSPWOPIActionIfNeeded(HttpContext httpContext, SPWeb web, SPFile file, SPFolder folder, string ext, string progId, ref SPWOPIAction requestedAction)
	{
		bool result = false;
		if (file == null && folder == null)
		{
			ULS.SendTraceTag(19761238u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "AdjustSPWOPIActionIfNeeded: file and folder are both null. [Url {0}]", SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
			return result;
		}
		if (file != null && folder != null)
		{
			ULS.SendTraceTag(19761239u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "AdjustSPWOPIActionIfNeeded: file and folder are both set. [Url {0}]", SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
		}
		if (string.IsNullOrEmpty(ext) && string.IsNullOrEmpty(progId))
		{
			ULS.SendTraceTag(19761240u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "AdjustSPWOPIActionIfNeeded: extension and prog id are both empty. [Url {0}]", SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
			return result;
		}
		string appName = GetAppName(ext, progId);
		bool flag;
		bool flag2;
		if (!SPKillSwitch.IsActivated(AppNameCheckKillSwitch, "04/30/2018", "killswitch for Application Name check."))
		{
			flag = UnifiedAppTreatment(ext, progId, appName, file) == "Treatment";
			flag2 = GetUnifiedAppAAExperiment(ext, progId, appName) == "WordMode_AB";
		}
		else
		{
			flag = UnifiedAppTreatment(ext, progId, null, file) == "Treatment";
			flag2 = GetUnifiedAppAAExperiment(ext, progId, null) == "WordMode_AB";
		}
		if (IsDocAspxRequest(httpContext) && requestedAction == SPWOPIAction.Default && IsUnifiedAppUpsell(ext, progId, appName, flag && flag2) && string.Compare(appName, "ms-excel", ignoreCase: true) != 0 && string.Compare(appName, "ms-visio", ignoreCase: true) != 0)
		{
			requestedAction = SPWOPIAction.Edit;
		}
		if (!IsWOPIEnabled(ext, progId, requestedAction))
		{
			requestedAction = SPWOPIAction.View;
			return true;
		}
		bool isViewOnlyEnforcedByPolicy = false;
		SPBasePermissions perms = ((file == null) ? SPWOPIHostUtility.ApplyPolicyToEffectiveRawPermissions(folder.EffectiveRawPermissions, out isViewOnlyEnforcedByPolicy, web.Site) : SPWOPIHostUtility.ApplyPolicyToEffectiveRawPermissions(file.EffectiveRawPermissions, out isViewOnlyEnforcedByPolicy, web.Site));
		bool flag3 = PermsValidForWrite(perms);
		bool flag4 = web.Site.ReadOnly || !flag3;
		bool flag5 = file?.IsIRMed ?? folder.DocumentLibrary.IrmEnabled;
		if (flag4 || flag5)
		{
			switch (requestedAction)
			{
			case SPWOPIAction.Edit:
			case SPWOPIAction.EditNew:
			{
				SPWOPIAction sPWOPIAction = requestedAction;
				requestedAction = SPWOPIAction.View;
				result = true;
				ULS.SendTraceTag(19761241u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "AdjustSPWOPIActionIfNeeded: Change action from {0} to {1} because of read-only. [site read-only: {2}, user write permission: {3}, IrmEnabled {4}, Url {5} ]", sPWOPIAction, requestedAction, web.Site.ReadOnly, flag3, flag5, SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
				break;
			}
			default:
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenViewOnlyEditModeSwitchForBlockDownloadPolicy) && isViewOnlyEnforcedByPolicy)
				{
					ULS.SendTraceTag(24949710u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "AdjustSPWOPIActionIfNeeded: Changing action from '{0}' to 'View' due to the currently enforced policy. Url: '{1}'.", requestedAction, SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
					requestedAction = SPWOPIAction.View;
					result = true;
				}
				else
				{
					ULS.SendTraceTag(19761242u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "AdjustSPWOPIActionIfNeeded: Do not know how to handle non-view action when site collection is read-only or IrmEnabled. [Action: {0}, Url {1}]", requestedAction, SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
				}
				break;
			case SPWOPIAction.View:
			case SPWOPIAction.ImagePreview:
			case SPWOPIAction.EmbedView:
			case SPWOPIAction.MobileView:
				break;
			}
		}
		if (requestedAction == SPWOPIAction.View && SPMobileUtility.IsMobilePageRequest(httpContext, httpContext.Request.Browser) && IsWOPIEnabled(ext, progId, SPWOPIAction.MobileView))
		{
			requestedAction = SPWOPIAction.MobileView;
			result = true;
		}
		return result;
	}

	private static bool AdjustActionIfNeeded(HttpContext httpContext, SPWeb web, SPFile file, SPFolder folder, string ext, string progId, ref WopiAction requestedAction)
	{
		bool result = false;
		if (file == null && folder == null)
		{
			ULS.SendTraceTag(2402130u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "TryAdjustAction: file and folder are both null. [Url {0}]", SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
			return result;
		}
		if (file != null && folder != null)
		{
			ULS.SendTraceTag(2402131u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "TryAdjustAction: file and folder are both set. [Url {0}]", SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
		}
		if (string.IsNullOrEmpty(ext) && string.IsNullOrEmpty(progId))
		{
			ULS.SendTraceTag(2393993u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "TryAdjustAction: extension and prog id are both empty. [Url {0}]", SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
			return result;
		}
		if (!IsWOPIEnabled(ext, progId, requestedAction))
		{
			requestedAction = WopiAction.View;
			return true;
		}
		SPBasePermissions perms = file?.EffectiveRawPermissions ?? folder.EffectiveRawPermissions;
		bool flag = PermsValidForWrite(perms);
		bool flag2 = web.Site.ReadOnly || !flag;
		bool flag3 = file?.IsIRMed ?? folder.DocumentLibrary.IrmEnabled;
		if (flag2 || flag3)
		{
			switch (requestedAction)
			{
			case WopiAction.Edit:
			case WopiAction.EditNew:
			{
				WopiAction wopiAction = requestedAction;
				requestedAction = WopiAction.View;
				result = true;
				ULS.SendTraceTag(2402132u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "AdjustActionIfNeeded: Change action from {0} to {1} because of read-only. [site read-only: {2}, user write permission: {3}, IrmEnabled {4}, Url {5} ]", wopiAction, requestedAction, web.Site.ReadOnly, flag, flag3, SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
				break;
			}
			default:
				ULS.SendTraceTag(2212308u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "AdjustActionIfNeeded: Do not know how to handle non-view action when site collection is read-only or IrmEnabled. [Action: {0}, Url {1}]", requestedAction, SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
				break;
			case WopiAction.View:
			case WopiAction.ImagePreview:
			case WopiAction.MobileView:
			case WopiAction.EmbedView:
				break;
			}
		}
		if (requestedAction == WopiAction.View && SPMobileUtility.IsMobilePageRequest(httpContext, httpContext.Request.Browser) && IsWOPIEnabled(ext, progId, SPWOPIAction.MobileView))
		{
			requestedAction = WopiAction.MobileView;
			result = true;
		}
		return result;
	}

	private static int FetchUILcid(SPWeb spWeb)
	{
		int result = Thread.CurrentThread.CurrentUICulture.LCID;
		if (!SPKillSwitch.IsActivated(ReturnLocaleKillSwitch, "09/02/2017", "Return server locale if possible for WAC"))
		{
			if (Utility.GetUICultureForMUIWeb(spWeb, out var lcid))
			{
				result = lcid;
			}
		}
		else if (!SPKillSwitch.IsActivated(ReturnENGBKillSwitch, "06/02/2017", "Return en-gb is possible for WAC") && Utility.IsUICultureForMUIWebENGB(spWeb))
		{
			result = Utility.ENGBLCID;
		}
		return result;
	}

	internal static string GetWOPIPreloadTargetUrl(HttpContext httpContext, SPWeb web, SPWOPIAction requestedAction, SPRegionalSettings spSettings, string ext, string progId)
	{
		SPUtility.SetThreadCulture(web);
		int num = FetchUILcid(web);
		int lcid = num;
		if (spSettings != null)
		{
			lcid = (int)spSettings.LocaleId;
		}
		WopiAction wopiAction = GetWopiAction(ext, progId, requestedAction);
		WopiUrlData wopiUrlData = new WopiUrlData();
		wopiUrlData.Extension = ext;
		wopiUrlData.ProgId = progId;
		wopiUrlData.UiCulture = CultureStringFromLCID(num);
		wopiUrlData.DataCulture = CultureStringFromLCID(lcid);
		wopiUrlData.Zone = GetWOPIZone();
		wopiUrlData.Action = wopiAction;
		wopiUrlData.SessionContext = GetSessionContext(httpContext, web.Site);
		ActionEntry actionEntry;
		string text = WopiOM.GenerateWacUrl(DiscoveryActionEntries, wopiUrlData, out actionEntry, withAccessToken: false);
		if (string.IsNullOrEmpty(text) || actionEntry == null)
		{
			ULS.SendTraceWithCallStackTag(19527768u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Exiting GetWOPIPreloadTargetUrl Early - GenerateWacUrl failed to produce a URL/actionEntry for {0}, {1}, {2}, {3}, {4} DiscoveryActionEntries: {5}", wopiUrlData.Extension, wopiUrlData.ProgId, wopiUrlData.UiCulture, wopiUrlData.Zone.ToString(), wopiUrlData.Action, DiscoveryActionEntries.Count);
			return string.Empty;
		}
		ULS.SendTraceWithCallStackTag(19527769u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Exiting GetWOPIPreloadTargetUrl success - to produce a URL/actionEntry: {0} '", text);
		return text;
	}

	internal static bool GetWOPITargetInternal(HttpContext httpContext, SPWeb web, ref object spPrimeObject, ref SPWOPIAction requestedAction, SPRegionalSettings spSettings, string restriction, out string wopiAppUrl, out string wopiFavIconUrl, out string wopiAccessToken, out long wopiAccessTokenTtl, out string errorMessageToDisplay, out string redirectUrl)
	{
		string[] allowedOrigins;
		return GetWOPITargetInternalEx(httpContext, web, ref spPrimeObject, ref requestedAction, spSettings, restriction, null, 0L, out wopiAppUrl, out wopiFavIconUrl, out wopiAccessToken, out wopiAccessTokenTtl, out errorMessageToDisplay, out redirectUrl, out allowedOrigins);
	}

	internal static bool GetWOPITargetInternalExForEmbed(HttpContext httpContext, SPWeb web, ref object spPrimeObject, ref SPWOPIAction requestedAction, SPRegionalSettings spSettings, string restriction, out string wopiAppUrl, out string wopiFavIconUrl, out string wopiAccessToken, out long wopiAccessTokenTtl, out string errorMessageToDisplay, out string redirectUrl, out string[] allowedOrigins, string baseUrl)
	{
		wopiAppUrl = string.Empty;
		wopiFavIconUrl = string.Empty;
		_ = string.Empty;
		_ = string.Empty;
		wopiAccessToken = string.Empty;
		wopiAccessTokenTtl = 0L;
		errorMessageToDisplay = string.Empty;
		redirectUrl = string.Empty;
		allowedOrigins = null;
		string text = null;
		long ttl = 0L;
		if (!(spPrimeObject is SPFile file))
		{
			ULS.SendTraceTag(16783449u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetWOPITargetInternal: file cannot be null. [Action: {0}, Url {1}]", requestedAction, SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
			return false;
		}
		text = GetAppPlusUserTokenForWopi(file, shortLived: false, SPWOPIAction.View, out ttl);
		if (string.IsNullOrWhiteSpace(text))
		{
			ULS.SendTraceTag(16783448u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetWOPITargetInternalExForNoAuthEmbed: Unable to get wopi token. [Action: {0}, Url {1}]", requestedAction, SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
			return false;
		}
		return GetWOPITargetInternalEx(httpContext, web, ref spPrimeObject, ref requestedAction, spSettings, restriction, text, ttl, out wopiAppUrl, out wopiFavIconUrl, out wopiAccessToken, out wopiAccessTokenTtl, out errorMessageToDisplay, out redirectUrl, out allowedOrigins, baseUrl);
	}

	internal static bool GetWOPITargetInternalExForGraph(HttpContext httpContext, SPWeb web, ref object spPrimeObject, ref SPWOPIAction requestedAction, SPRegionalSettings spSettings, string restriction, out string wopiAppUrl, out string wopiFavIconUrl, out string wopiAccessToken, out long wopiAccessTokenTtl, out string errorMessageToDisplay, out string redirectUrl, out string[] allowedOrigins, string baseUrl)
	{
		wopiAppUrl = string.Empty;
		wopiFavIconUrl = string.Empty;
		_ = string.Empty;
		_ = string.Empty;
		wopiAccessToken = string.Empty;
		wopiAccessTokenTtl = 0L;
		errorMessageToDisplay = string.Empty;
		redirectUrl = string.Empty;
		allowedOrigins = null;
		if (!(spPrimeObject is SPFile file))
		{
			ULS.SendTraceTag(17950020u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetWOPITargetInternal: file cannot be null. [Action: {0}, Url {1}]", requestedAction, SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
			return false;
		}
		long ttl = 0L;
		string appPlusUserTokenForWopi = GetAppPlusUserTokenForWopi(file, shortLived: false, SPWOPIAction.Rest, out ttl);
		if (string.IsNullOrEmpty(appPlusUserTokenForWopi))
		{
			ULS.SendTraceTag(16783450u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetWOPITargetInternalExForGraph: Unable to get wopi token. [Action: {0}, Url {1}]", requestedAction, SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
			return false;
		}
		return GetWOPITargetInternalEx(httpContext, web, ref spPrimeObject, ref requestedAction, spSettings, restriction, appPlusUserTokenForWopi, ttl, out wopiAppUrl, out wopiFavIconUrl, out wopiAccessToken, out wopiAccessTokenTtl, out errorMessageToDisplay, out redirectUrl, out allowedOrigins, baseUrl);
	}

	internal static bool GetWOPITargetInternalEx(HttpContext httpContext, SPWeb web, ref object spPrimeObject, ref SPWOPIAction requestedAction, SPRegionalSettings spSettings, string restriction, string substituteAccessToken, long substituteAccessTokenTtl, out string wopiAppUrl, out string wopiFavIconUrl, out string wopiAccessToken, out long wopiAccessTokenTtl, out string errorMessageToDisplay, out string redirectUrl, out string[] allowedOrigins, string baseUrl = null)
	{
		string wopiBootstrapperUrl;
		string ext;
		string progId;
		string appName;
		string wopiSrcUrl;
		return GetWOPITargetInternalForDocAspx(httpContext, web, ref spPrimeObject, ref requestedAction, spSettings, restriction, substituteAccessToken, substituteAccessTokenTtl, out wopiAppUrl, out wopiFavIconUrl, out wopiBootstrapperUrl, out wopiAccessToken, out wopiAccessTokenTtl, out errorMessageToDisplay, out redirectUrl, out allowedOrigins, out ext, out progId, out appName, out wopiSrcUrl, baseUrl);
	}

	internal static bool GetWOPITargetInternalForDocAspx(HttpContext httpContext, SPWeb web, ref object spPrimeObject, ref SPWOPIAction requestedAction, SPRegionalSettings spSettings, string restriction, string substituteAccessToken, long substituteAccessTokenTtl, out string wopiAppUrl, out string wopiFavIconUrl, out string wopiBootstrapperUrl, out string wopiAccessToken, out long wopiAccessTokenTtl, out string errorMessageToDisplay, out string redirectUrl, out string[] allowedOrigins, out string ext, out string progId, out string appName, out string wopiSrcUrl, string baseUrl = null)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWOPIHost.GetWOPITargetInternalForDocAspx()", TaggingUtilities.ReserveTag(5636576u), TaggingUtilities.ReserveTag(5636577u), TaggingUtilities.ReserveTag(5636578u));
		try
		{
			if (web == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636579u), "SPWeb was null.");
				throw new ArgumentNullException("web");
			}
			wopiAppUrl = string.Empty;
			wopiFavIconUrl = string.Empty;
			wopiBootstrapperUrl = string.Empty;
			wopiAccessToken = string.Empty;
			wopiAccessTokenTtl = 0L;
			errorMessageToDisplay = string.Empty;
			redirectUrl = string.Empty;
			allowedOrigins = null;
			ext = string.Empty;
			progId = string.Empty;
			appName = string.Empty;
			wopiSrcUrl = string.Empty;
			SPFile file = spPrimeObject as SPFile;
			SPFolder folder = spPrimeObject as SPFolder;
			if (file == null && folder == null)
			{
				ULS.SendTraceTag(2393994u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetWOPITargetInternal: file and folder cannot be both null. [Action: {0}, Url {1}]", requestedAction, SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636608u), "SPFile and SPFolder object was null.");
				return false;
			}
			if (file != null)
			{
				ext = Path.GetExtension(file.Name);
			}
			else
			{
				progId = (SPSharingUtility.IsOneNoteClassNotebookSectionGroup(folder) ? "OneNote.Notebook" : folder.ProgID);
				if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "FixProgId") || requestedAction == SPWOPIAction.LegacyWebService)
				{
					FixUpProgId(ref progId, requestedAction);
				}
			}
			AdjustSPWOPIActionIfNeeded(httpContext, web, file, folder, ext, progId, ref requestedAction);
			if (!ShouldProcessWopiTarget(httpContext, web, file, folder, requestedAction, out errorMessageToDisplay, out redirectUrl))
			{
				if (string.IsNullOrEmpty(redirectUrl))
				{
					SPReliabilityMonitorBase.WriteStartTag(5251293u, "Number of times ShouldProcessWopiTarget() returns false, but doesn't need a redirect.");
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636609u), "ShouldProcessWopiTarget() failed, but didn't have a redirect URL. [Filename: " + file.Name + ", Folder: " + folder.Name);
				}
				else
				{
					SPReliabilityMonitorBase.WriteStartTag(5251294u, "Number of times WOPI needs to redirect due to ShouldProcessWopiTarget() function.");
					sPReliabilityMonitor.Success();
				}
				return false;
			}
			if (ShouldRedirectToUniqueId(httpContext, file, folder, out redirectUrl, baseUrl))
			{
				if (string.IsNullOrEmpty(redirectUrl))
				{
					SPReliabilityMonitorBase.WriteStartTag(5251295u, "Number of times ShouldRedirectToUniqueId() returns false, but doesn't need a redirect.");
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636610u), "ShouldRedirectToUniqueId() failed, but didn't have a redirect URL. [Filename: " + file.Name + ", Folder: " + folder.Name);
				}
				else
				{
					SPReliabilityMonitorBase.WriteStartTag(5251296u, "Number of times WOPI needs to redirect due to ShouldRedirectToUniqueId() function.");
					sPReliabilityMonitor.Success();
				}
				return false;
			}
			WopiAction wopiAction = GetWopiAction(ext, progId, requestedAction);
			if (AdjustWopiTargetIfNeeded(web, ref file, ref folder, ext, wopiAction))
			{
				ext = string.Empty;
				progId = string.Empty;
				if (file != null)
				{
					ext = Path.GetExtension(file.Name);
				}
				else
				{
					if (folder == null)
					{
						ULS.SendTraceTag(2393996u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "GetWOPITargetInternal: file and folder are both null after adjusting target. [Action: {0}, Url {1}]", wopiAction, SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636611u), string.Concat("SPFile or SPFolder are both null after adjusting the WOPI target. [Action: ", wopiAction, ", URL: ", SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri)));
						return false;
					}
					progId = (SPSharingUtility.IsOneNoteClassNotebookSectionGroup(folder) ? "OneNote.Notebook" : folder.ProgID);
					FixUpProgId(ref progId, requestedAction);
				}
			}
			SPBasePermissions effectiveRawPermissions;
			if (file != null)
			{
				try
				{
					effectiveRawPermissions = file.EffectiveRawPermissions;
				}
				catch (Exception ex)
				{
					if (ex is ThreadAbortException)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5846601u), "SPFile.EffectiveRawPermissions threw a TheadAbortException because GetSecurityInfo() got an access denied. [Exception: " + ex.ToString() + "]");
					}
					else
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5846602u), "SPFile.EffectiveRawPermissions threw an exception. [Exception: " + ex.ToString() + "]");
					}
					throw;
				}
			}
			else
			{
				try
				{
					effectiveRawPermissions = folder.EffectiveRawPermissions;
				}
				catch (Exception ex2)
				{
					if (ex2 is ThreadAbortException)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5846603u), "SPFolder.EffectiveRawPermissions threw a TheadAbortException because GetSecurityInfo() got an access denied. [Exception: " + ex2.ToString() + "]");
					}
					else
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5846604u), "SPFolder.EffectiveRawPermissions threw an exception. [Exception: " + ex2.ToString() + "]");
					}
					throw;
				}
			}
			if (!PermsValidForRead(effectiveRawPermissions))
			{
				ULS.SendTraceTag(2483476u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPITargetInternal: no read permission, so handle UnauthorizedAccessException");
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636612u), "No read permissions. Redirecting to Access Denied page.");
				SPUtility.HandleAccessDenied(httpContext);
				return false;
			}
			if (file != null && !IsWOPIEnabled(Path.GetExtension(file.Name), string.Empty, wopiAction, IsShareByLinkGuestUser(file.Web) || IsEmailAuthenticationGuestUser(file.Web)))
			{
				ULS.SendTraceTag(19527770u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPITargetInternal: WOPI is not enabled for {0}-{1}", file.Name, wopiAction);
				sPReliabilityMonitor.Success();
				return false;
			}
			TryGetSPWopiAction(wopiAction, out requestedAction);
			SPUtility.SetThreadCulture(web);
			int num = FetchUILcid(web);
			int lcid = num;
			if (spSettings != null)
			{
				lcid = (int)spSettings.LocaleId;
			}
			WopiUrlData wopiUrlData = new WopiUrlData();
			wopiUrlData.Extension = ext;
			wopiUrlData.ProgId = progId;
			wopiUrlData.UiCulture = CultureStringFromLCID(num);
			wopiUrlData.DataCulture = CultureStringFromLCID(lcid);
			wopiUrlData.Zone = GetWOPIZone();
			wopiUrlData.Action = wopiAction;
			wopiUrlData.SessionContext = GetSessionContext(httpContext, web.Site);
			AddTurnInParam(httpContext, wopiUrlData);
			AddEmbedPageInfoToSessionContext(httpContext, wopiUrlData, web.Url);
			if (file != null)
			{
				wopiUrlData.WopiSrc = GetWOPISrc(file);
			}
			else
			{
				wopiUrlData.WopiSrc = GetWOPISrc(folder);
			}
			bool flag = folder != null;
			string text = (flag ? SPFileUrlRedirectManager.Local.GetProofKeyIdForFolder(progId) : SPFileUrlRedirectManager.Local.GetProofKeyIdForFile(WopiOM.FixupExtension(ext)));
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceWithCallStackTag(1967362u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Exiting GetWOPITargetInternal Early - Could not find ProofKeyId for {0} with {1} '{2}'", flag ? ("folder " + folder.Name) : ("file " + file.Name), flag ? "progId" : "extension", flag ? progId : WopiOM.FixupExtension(ext));
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636613u), "proofKeyId is null or empty.");
				return false;
			}
			if (file != null)
			{
				if (IsPreAuthWopiFeatureEnabled && !string.IsNullOrEmpty(substituteAccessToken))
				{
					wopiUrlData.AccessToken = substituteAccessToken;
					wopiAccessTokenTtl = substituteAccessTokenTtl;
				}
				else
				{
					wopiUrlData.AccessToken = GetAccessToken(file, text, web.Site.Zone, restriction, out wopiAccessTokenTtl);
				}
			}
			else
			{
				wopiUrlData.AccessToken = GetAccessToken(folder, text, web.Site.Zone, restriction, out wopiAccessTokenTtl);
			}
			wopiUrlData.AccessTokenTtl = wopiAccessTokenTtl;
			wopiAccessToken = wopiUrlData.AccessToken;
			if (httpContext != null)
			{
				wopiUrlData.WacDataList = WopiOM.ParseWacDataList(httpContext.Request.QueryString);
				if (!string.IsNullOrEmpty(wopiUrlData.WacDataList["wdAppCrid"]))
				{
					ULS.SendTraceWithCallStackTag(9192004u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Partner App correlationId: {0}", wopiUrlData.WacDataList["wdAppCrid"]);
				}
				if (!SPKillSwitch.IsActivated(QueryStringUpdateKillSwitch, "10/24/2017", "Add new queryStrings to host request url") && httpContext.Request != null)
				{
					wopiUrlData.ActivityNavId = SPRequestParameterUtility.TryGetValue<string>(httpContext.Request, "nav");
				}
			}
			wopiAppUrl = WopiOM.GenerateWacUrl(DiscoveryActionEntries, wopiUrlData, out var actionEntry, withAccessToken: false);
			if (string.IsNullOrEmpty(wopiAppUrl) || actionEntry == null)
			{
				ULS.SendTraceWithCallStackTag(1967363u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Exiting GetWOPITargetInternal Early - GenerateWacUrl failed to produce a URL/actionEntry for {0} with {1} '{2}'", flag ? ("folder " + folder.Name) : ("file " + file.Name), flag ? "progId" : "extension", flag ? progId : WopiOM.FixupExtension(ext));
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636614u), "GenerateWacUrl() failed to generate a URL or action entry.");
				return false;
			}
			allowedOrigins = GetViewEditActionOrigins(DiscoveryActionEntries, ext, wopiAppUrl);
			if (allowedOrigins.Length == 0 || string.IsNullOrEmpty(allowedOrigins[0]))
			{
				ULS.SendTraceWithCallStackTag(4863948u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetViewEditActionOrigins - failed to produce any valid origin for {0} with {1} '{2}'", "file " + file.Name, "extension", WopiOM.FixupExtension(ext));
			}
			if (web.Site.CompatibilityLevel >= 15)
			{
				wopiAppUrl = string.Format(CultureInfo.InvariantCulture, s_wopiAppUrlFormatString, new object[3] { wopiAppUrl, "wdEnableRoaming", "1" });
			}
			wopiAppUrl = AddWopiAppUrlQueryString(httpContext, web, wopiAppUrl);
			wopiFavIconUrl = actionEntry.FavIconUrl;
			wopiBootstrapperUrl = actionEntry.BootstrapperUrl;
			appName = actionEntry.App;
			wopiSrcUrl = wopiUrlData.WopiSrc;
			if (!SPGlobal.IsSPO)
			{
				string text2 = "WOPI App";
				if (!string.IsNullOrEmpty(actionEntry.App))
				{
					text2 = string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[2] { text2, actionEntry.App });
				}
				if (file != null)
				{
					if (file.Item != null)
					{
						SPWOPIHostUtility.AuditOpen(file.Item, text2);
					}
					else
					{
						SPWOPIHostUtility.AuditOpen(file, text2);
					}
				}
				else if (folder.Item != null)
				{
					SPWOPIHostUtility.AuditOpen(folder.Item, text2);
				}
				else
				{
					SPWOPIHostUtility.AuditOpen(folder, text2);
				}
			}
			sPReliabilityMonitor.Success();
			return true;
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex3);
			throw;
		}
	}

	internal static void GetQuerySignature(SPFile spFile, out string querySignature, out long accessTokenTtl)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string wOPISrc = GetWOPISrc(spFile);
		string extension = Path.GetExtension(spFile.Name);
		string proofKeyIdForFile = SPFileUrlRedirectManager.Local.GetProofKeyIdForFile(WopiOM.FixupExtension(extension));
		long ttl;
		string accessToken = GetAccessToken(spFile, proofKeyIdForFile, spFile.Web.Site.Zone, "", out ttl);
		wOPISrc = SPHttpUtility.UrlKeyValueEncode(wOPISrc);
		stringBuilder.AppendFormat("{0}={1}", "WopiSrc", wOPISrc);
		stringBuilder.AppendFormat("&{0}={1}", "access_token", accessToken);
		stringBuilder.AppendFormat("&{0}={1}", "access_token_ttl", ttl);
		accessTokenTtl = ttl;
		querySignature = stringBuilder.ToString();
	}

	internal static string GetWopiSrc(SPFile spFile)
	{
		return GetWOPISrc(spFile);
	}

	internal static string GetAccessToken(SPFile spFile)
	{
		string extension = Path.GetExtension(spFile.Name);
		string proofKeyIdForFile = SPFileUrlRedirectManager.Local.GetProofKeyIdForFile(WopiOM.FixupExtension(extension));
		long ttl;
		return GetAccessToken(spFile, proofKeyIdForFile, spFile.Web.Site.Zone, "", out ttl);
	}

	private static string[] GetViewEditActionOrigins(List<ActionEntry> discoveries, string extension, string wopiappurl)
	{
		WopiAction[] array = new WopiAction[3]
		{
			WopiAction.View,
			WopiAction.Edit,
			WopiAction.EditNew
		};
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(wopiappurl))
		{
			string components = new Uri(wopiappurl).GetComponents(UriComponents.SchemeAndServer, UriFormat.Unescaped);
			list.Add(components);
		}
		if (!string.IsNullOrEmpty(extension))
		{
			WopiAction[] array2 = array;
			foreach (WopiAction wopiAction in array2)
			{
				ActionEntry actionEntryForDocType = WopiOM.GetActionEntryForDocType(discoveries, GetWOPIZone(), wopiAction, extension, string.Empty);
				if (actionEntryForDocType != null && actionEntryForDocType.UrlSrc != null)
				{
					string components2 = new Uri(actionEntryForDocType.UrlSrc).GetComponents(UriComponents.SchemeAndServer, UriFormat.Unescaped);
					if (!list.Contains(components2))
					{
						list.Add(components2);
					}
				}
			}
		}
		return list.ToArray();
	}

	internal static string GetFrameUrl(SPListItem item, SPWOPIAction action)
	{
		if (item.File != null)
		{
			return GetFrameUrl(item.File, action);
		}
		if (item.Folder != null)
		{
			return GetFrameUrl(item.Folder, action);
		}
		ULS.SendTraceTag(2393998u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetFrameUrl - Could not find file or folder for list item {0}", item.ServerRedirectedUrl);
		return string.Empty;
	}

	internal static string GetFrameUrl(SPFile file, SPWOPIAction action)
	{
		if (file.Web.CurrentUser != null && file.Web.CurrentUser.IsShareByLinkGuestUser)
		{
			return GetFrameUrlForShareByLink(file, action, SPShareByLinkHelper.GetLinkType(file.Web.CurrentUser));
		}
		if (!IsWOPIEnabled(file, action))
		{
			return string.Empty;
		}
		string itemFullUrl = SPUrlUtility.CombineUrl(file.Web.ServerRelativeUrl, file.Url);
		string ext = Path.GetExtension(file.Url).TrimStart('.');
		if (file.UniqueId != Guid.Empty)
		{
			return GetFrameUrl(file.Web.Url, file.UniqueId, action, null, ext);
		}
		return GetFrameUrl(file.Web.Url, itemFullUrl, action, ext);
	}

	internal static string GetFrameUrl(SPFolder folder, SPWOPIAction action)
	{
		if (folder.ParentWeb.CurrentUser != null && folder.ParentWeb.CurrentUser.IsShareByLinkGuestUser)
		{
			return GetFrameUrlForShareByLink(folder, action, SPShareByLinkHelper.GetLinkType(folder.ParentWeb.CurrentUser));
		}
		if (!IsWOPIEnabled(folder, action))
		{
			return string.Empty;
		}
		string itemFullUrl = SPUrlUtility.CombineUrl(folder.ParentWeb.ServerRelativeUrl, folder.Url);
		if (folder.UniqueId != Guid.Empty)
		{
			return GetFrameUrl(folder.ParentWeb.Url, folder.UniqueId, action, null);
		}
		return GetFrameUrl(folder.ParentWeb.Url, itemFullUrl, action);
	}

	private static bool IsUniqueIdRedirectSuppressed()
	{
		if (HttpContext.Current.Request != null && HttpContext.Current.Request.Headers["NoUniqueIdRedirect"] == "1")
		{
			return true;
		}
		return false;
	}

	internal static void SuppressUniqueIdRedirect(bool bSuppress)
	{
		if (HttpContext.Current.Request == null)
		{
			throw new NotSupportedException();
		}
		if (bSuppress)
		{
			HttpContext.Current.Request.Headers["NoUniqueIdRedirect"] = "1";
		}
		else
		{
			HttpContext.Current.Request.Headers["NoUniqueIdRedirect"] = null;
		}
	}

	private static string GetFrameUrlForShareByLink(SPFile file, SPWOPIAction action, SPShareByLinkHelper.SharingType type)
	{
		if (!_actionReverseMap.ContainsKey(action))
		{
			return string.Empty;
		}
		Uri uri = SPShareByLinkHelper.FormWOPILink(file.Web, isFolder: false, file.UniqueId, action, type);
		if (uri == null)
		{
			return string.Empty;
		}
		return uri.AbsoluteUri;
	}

	private static string GetFrameUrlForShareByLink(SPFolder folder, SPWOPIAction action, SPShareByLinkHelper.SharingType type)
	{
		if (!_actionReverseMap.ContainsKey(action))
		{
			return string.Empty;
		}
		Uri uri = SPShareByLinkHelper.FormWOPILink(folder.ParentWeb, isFolder: false, folder.UniqueId, action, type);
		if (uri == null)
		{
			return string.Empty;
		}
		return uri.AbsoluteUri;
	}

	internal static SPWOPIAction GetWOPIActionFromUrl(Uri url)
	{
		string text = (string.IsNullOrEmpty(url.Query) ? null : HttpUtility.ParseQueryString(url.Query)["action"]);
		if (string.IsNullOrEmpty(text) || !_actionMap.TryGetValue(text, out var value))
		{
			if (!SPKillSwitch.IsActivated(FixShareLinkActionKillSwitch, "03/22/2018", "Fix shareLink to unifiedApp only change action if it is default."))
			{
				return SPWOPIAction.Default;
			}
			return SPWOPIAction.View;
		}
		return value;
	}

	internal static string AppendWOPIActionToUrl(string url, SPWOPIAction action)
	{
		StringBuilder stringBuilder = new StringBuilder(url);
		stringBuilder.Append("&");
		stringBuilder.Append("action");
		stringBuilder.Append("=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(_actionReverseMap[action]));
		return stringBuilder.ToString();
	}

	internal static void AddWOPIActionQueryParameter(NameValueCollection queryParameters, SPWOPIAction action)
	{
		if (queryParameters == null)
		{
			throw new ArgumentNullException("queryParameters");
		}
		queryParameters["action"] = _actionReverseMap[action];
	}

	internal static string GetFrameUrl(string webUrl, string itemFullUrl, SPWOPIAction action, string ext = null, string progId = null)
	{
		return GetFrameUrlCore(webUrl, "sourcedoc=" + SPHttpUtility.UrlKeyValueEncode(itemFullUrl), action, ext, progId);
	}

	internal static string GetFrameUrl(string webUrl, Guid uniqueId, SPWOPIAction action, string noAuthToken, string ext = null, string progId = null)
	{
		return GetFrameUrlCore(webUrl, "sourcedoc=" + uniqueId.ToString("B"), action, noAuthToken, ext, progId);
	}

	internal static string GetFrameUrlWithFileRep(string webUrl, string fileRep, SPWOPIAction action)
	{
		return GetFrameUrlCore(webUrl, "d=" + SPHttpUtility.UrlKeyValueEncode(fileRep), action, null);
	}

	private static string GetFrameUrlCore(string webUrl, string docParamValue, SPWOPIAction action, string noAuthToken, string ext = null, string progId = null)
	{
		if (!_actionReverseMap.ContainsKey(action))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(webUrl);
		stringBuilder.Append("/" + SPUtility.ContextLayoutsFolder + "/");
		if (IsPreAuthWopiFeatureEnabled && noAuthToken != null)
		{
			stringBuilder.Append("PreAuth.aspx?");
		}
		else if (ToDocAspxKillSwitchCheck(null, ext, progId))
		{
			stringBuilder.Append("Doc.aspx?");
		}
		else
		{
			stringBuilder.Append("WopiFrame.aspx?");
		}
		stringBuilder.Append(docParamValue);
		stringBuilder.Append("&");
		stringBuilder.Append("action");
		stringBuilder.Append("=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(_actionReverseMap[action]));
		if (IsPreAuthWopiFeatureEnabled && noAuthToken != null)
		{
			stringBuilder.Append("#");
			stringBuilder.Append("access_token");
			stringBuilder.Append("=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(noAuthToken));
		}
		return stringBuilder.ToString();
	}

	internal static string GetCreateNewDocumentUrl(string progId)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("/" + SPUtility.ContextLayoutsFolder + "/");
		stringBuilder.Append("CreateNewDocument.aspx?");
		stringBuilder.Append("id");
		stringBuilder.Append("=");
		stringBuilder.Append("|0");
		if (!string.IsNullOrEmpty(progId))
		{
			stringBuilder.Append("&");
			stringBuilder.Append("progid");
			stringBuilder.Append("=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(progId));
		}
		return stringBuilder.ToString();
	}

	private static string GetFrameRedirUrl(SPWOPIAction action)
	{
		return GetFrameRedirUrl(action, "|1");
	}

	internal static string GetFrameRedirUrl(SPWOPIAction action, string frameItemId, bool addLayoutsVersionUrl = true)
	{
		if (!_actionReverseMap.ContainsKey(action))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (addLayoutsVersionUrl)
		{
			stringBuilder.Append("/" + SPUtility.ContextLayoutsFolder + "/");
		}
		stringBuilder.Append("WopiFrame.aspx?");
		stringBuilder.Append("sourcedoc");
		stringBuilder.Append("=");
		stringBuilder.Append(frameItemId);
		stringBuilder.Append("&");
		stringBuilder.Append("action");
		stringBuilder.Append("=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(_actionReverseMap[action]));
		return stringBuilder.ToString();
	}

	internal static string GetFrameUrlForECB(string ext, string progId, SPWOPIAction action)
	{
		if (!_actionReverseMap.ContainsKey(action))
		{
			return string.Empty;
		}
		if (!IsWOPIEnabled(ext, progId, action))
		{
			return string.Empty;
		}
		string text = "WopiFrame.aspx";
		if (!SPKillSwitch.IsActivated(UseDocAspxKillSwitch, "6/20/2017", "Wopi Edit to doc.aspx") && (ToDocAspxKillSwitchCheck(null, ext, progId) || UnifiedAppEnabled(ext, progId, action)))
		{
			text = "Doc.aspx";
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}/{1}/{2}?{3}={4}&{5}={6}&{7}", "{SiteUrl}", SPUtility.ContextLayoutsFolder, text, "sourcedoc", "{ItemUrl}", "action", SPHttpUtility.UrlKeyValueEncode(_actionReverseMap[action]), "source={Source}");
	}

	internal static string GetAppName(string ext, string progId)
	{
		string url = "1." + ext;
		return SPUtility.GetFileType(progId, url);
	}

	internal static bool IsUnifiedAppUpsell(string ext, string progId, string app, bool isABExperimentTreatment = false)
	{
		if (string.IsNullOrEmpty(app) && string.IsNullOrEmpty(ext) && string.IsNullOrEmpty(progId))
		{
			return false;
		}
		if (string.IsNullOrEmpty(app))
		{
			app = GetAppName(ext, progId);
		}
		if (((string.Compare(app, "ms-word", ignoreCase: true) == 0 || string.Compare(app, "Word", ignoreCase: true) == 0) && (IsDocAspxForWordEnabled || isABExperimentTreatment)) || ((string.Compare(app, "ms-powerpoint", ignoreCase: true) == 0 || string.Compare(app, "PowerPoint", ignoreCase: true) == 0) && IsDocAspxForPowerpointEnabled) || ((string.Compare(app, "ms-visio", ignoreCase: true) == 0 || string.Compare(app, "Visio", ignoreCase: true) == 0) && IsDocAspxForVisioEnabled) || ((string.Compare(app, "ms-excel", ignoreCase: true) == 0 || string.Compare(app, "Excel", ignoreCase: true) == 0) && IsDocAspxForExcelEnabled))
		{
			return true;
		}
		return false;
	}

	internal static bool UnifiedAppEnabled(string ext, string progId, SPWOPIAction action)
	{
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WebEqualOneRedirectToDocAspx))
		{
			return false;
		}
		string url = "1." + ext;
		string fileType = SPUtility.GetFileType(progId, url);
		if (!SPMobileUtility.IsMobilePageRequest(HttpContext.Current, HttpContext.Current.Request.Browser) && ((action == SPWOPIAction.Edit && string.Compare(ext, "docx", ignoreCase: true) == 0 && IsDocAspxForWordEnabled) || (string.Compare(fileType, "ms-powerpoint", ignoreCase: true) == 0 && IsDocAspxForPowerpointEnabled) || (string.Compare(fileType, "ms-visio", ignoreCase: true) == 0 && IsDocAspxForVisioEnabled) || (string.Compare(fileType, "ms-excel", ignoreCase: true) == 0 && IsDocAspxForExcelEnabled)))
		{
			return true;
		}
		return false;
	}

	internal static bool ToDocAspxKillSwitchCheck(string app, string ext, string progId, bool addMobileCheck = false)
	{
		if (string.IsNullOrEmpty(app) && string.IsNullOrEmpty(ext) && string.IsNullOrEmpty(progId))
		{
			return false;
		}
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WebEqualOneRedirectToDocAspx))
		{
			return false;
		}
		if (string.IsNullOrEmpty(app))
		{
			app = GetAppName(ext, progId);
		}
		if ((!addMobileCheck || !SPMobileUtility.IsMobilePageRequest(HttpContext.Current, HttpContext.Current.Request.Browser)) && ((string.Compare(app, "ms-word", ignoreCase: true) == 0 && !SPKillSwitch.IsActivated(WordToDocAspxKillSwitch, "04/13/2018", "all word requests to docAspx Switch.")) || (string.Compare(app, "ms-excel", ignoreCase: true) == 0 && !SPKillSwitch.IsActivated(ExcelToDocAspxKillSwitch, "03/13/2018", "all excel requests to docAspx Switch."))))
		{
			return true;
		}
		return false;
	}

	internal static SPWOPIAction UnifiedAppAction(SPListItem item, SPWOPIAction spwopiAction)
	{
		string fileType = SPUtility.GetFileType(item.ProgId, item.Url);
		if (ToDocAspxKillSwitchCheck(fileType, null, null))
		{
			return spwopiAction;
		}
		if (!SPKillSwitch.IsActivated(FixShareLinkActionKillSwitch, "03/22/2018", "Fix shareLink to unifiedApp only change action if it is default."))
		{
			if (spwopiAction == SPWOPIAction.Default)
			{
				switch (fileType)
				{
				case "ms-word":
				case "ms-powerpoint":
					return SPWOPIAction.Edit;
				case "ms-visio":
					return SPWOPIAction.View;
				}
			}
			return spwopiAction;
		}
		switch (fileType)
		{
		case "ms-word":
			return SPWOPIAction.Edit;
		case "ms-powerpoint":
			return SPWOPIAction.Edit;
		case "ms-visio":
			return SPWOPIAction.View;
		case "ms-excel":
		case "onenote|UsePlain":
		case "ms-access":
		case "ms-project":
		case "ms-publisher":
		case "":
			return SPWOPIAction.Default;
		default:
			ULS.SendTraceTag(25010587u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.UsePreviewerForWopiFiles: Encountered an unknown app string: '{0}'.", fileType);
			return SPWOPIAction.Default;
		}
	}

	internal static bool TryGetDocAspxUri(SPListItem item, SPWOPIAction action, out Uri docAspxUri)
	{
		docAspxUri = null;
		try
		{
			UriBuilder uriBuilder;
			if (item.Folder != null)
			{
				SPFolder folder = item.Folder;
				if (folder.UniqueId != Guid.Empty)
				{
					uriBuilder = new UriBuilder(GetFrameUrl(folder.ParentWeb.Url, folder.UniqueId, action, null));
				}
				else
				{
					string itemFullUrl = SPUrlUtility.CombineUrl(folder.ParentWeb.ServerRelativeUrl, folder.Url);
					uriBuilder = new UriBuilder(GetFrameUrl(folder.ParentWeb.Url, itemFullUrl, action));
				}
			}
			else
			{
				if (item.File == null)
				{
					return false;
				}
				SPFile file = item.File;
				if (file.UniqueId != Guid.Empty)
				{
					uriBuilder = new UriBuilder(GetFrameUrl(file.Web.Url, file.UniqueId, action, null));
				}
				else
				{
					string itemFullUrl2 = SPUrlUtility.CombineUrl(file.Web.ServerRelativeUrl, file.Url);
					uriBuilder = new UriBuilder(GetFrameUrl(file.Web.Url, itemFullUrl2, action));
				}
			}
			uriBuilder.Path = uriBuilder.Path.Replace("WopiFrame.aspx", "Doc.aspx");
			docAspxUri = uriBuilder.Uri;
			return docAspxUri != null;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25010588u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "SPWOPIHost.TryGetDocAspxUri: Failed to generate Doc.Aspx url. Exception: {0}", ex);
			return false;
		}
	}

	internal static string TryGetFrameUrl(string webUrl, string itemFullUrl, Guid uniqueId, string progId, SPWOPIAction action)
	{
		string text = string.Empty;
		if (string.IsNullOrEmpty(progId))
		{
			text = SPUtility.GetUrlLeafExtension(itemFullUrl);
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
		}
		if (IsWOPIEnabled(text, progId, action))
		{
			if (uniqueId != Guid.Empty)
			{
				return GetFrameUrl(webUrl, uniqueId, action, null, text, progId);
			}
			return GetFrameUrl(webUrl, itemFullUrl, action, text, progId);
		}
		return string.Empty;
	}

	internal static Uri TryGetFrameUri(string webUrl, SPResourcePath itemFullPath, Guid uniqueId, string progId, SPWOPIAction action)
	{
		string text = TryGetFrameUrl(webUrl, itemFullPath.DecodedUrl, uniqueId, progId, action);
		if (!string.IsNullOrEmpty(text))
		{
			return new Uri(text);
		}
		return null;
	}

	internal static string GetFormsLink(SPFile file)
	{
		SharingLinkInfo sharingLinkInfo = null;
		return ((ISPShareableByLinkObject)file).ShareByLink(isReadWrite: true, SPShareByLinkHelper.SharingType.Forms, (DateTime?)null, out sharingLinkInfo);
	}

	internal static void RevokeFormsLink(SPFile file)
	{
		((ISPShareableByLinkObject)file).UnshareLink(isReadWrite: true, SPShareByLinkHelper.SharingType.Forms, SPShareByLinkHelper.ShareByLinkOptions.None);
	}

	internal static string GetWOPIRedirectUrl(string extension, string progId, SPTypeOfRedirect redirect)
	{
		if (string.IsNullOrEmpty(extension) && string.IsNullOrEmpty(progId))
		{
			return string.Empty;
		}
		if (!SPFileUrlRedirectManager.HasWopiBinding())
		{
			return string.Empty;
		}
		List<ActionEntry> discoveryActionEntries = DiscoveryActionEntries;
		WopiZone wOPIZone = GetWOPIZone();
		if (redirect == SPTypeOfRedirect.GetCreateRedirect)
		{
			ActionEntry actionEntryForDocType = WopiOM.GetActionEntryForDocType(discoveryActionEntries, wOPIZone, WopiAction.EditNew, extension, progId);
			if (actionEntryForDocType == null)
			{
				return string.Empty;
			}
			if (!IsWOPIEnabled(extension, progId, actionEntryForDocType.Action))
			{
				return string.Empty;
			}
			return GetWOPICreateUrl(extension, progId);
		}
		if (WopiOM.GetDefaultActionForExtension(discoveryActionEntries, wOPIZone, extension, progId) == WopiAction.Invalid)
		{
			return string.Empty;
		}
		return GetWOPIRedirectUrl(extension, progId, SPWOPIAction.Default);
	}

	internal static string GetWOPICreateUrl(string extension, string progId)
	{
		if (string.IsNullOrEmpty(extension) && string.IsNullOrEmpty(progId))
		{
			return string.Empty;
		}
		if (!SPFileUrlRedirectManager.HasWopiBinding())
		{
			return string.Empty;
		}
		return GetCreateNewDocumentUrl(progId);
	}

	internal static string GetWOPIRedirectUrl(string extension, string progId, SPWOPIAction spWopiAction)
	{
		if (string.IsNullOrEmpty(extension) && string.IsNullOrEmpty(progId))
		{
			return string.Empty;
		}
		if (!SPFileUrlRedirectManager.HasWopiBinding())
		{
			return string.Empty;
		}
		if (!IsWOPIEnabled(extension, progId, spWopiAction))
		{
			return string.Empty;
		}
		return GetFrameRedirUrl(spWopiAction);
	}

	internal static string GetWOPISignInUrl(string webUrl, string redirectUrl, bool formsSignIn = false)
	{
		try
		{
			if (string.IsNullOrEmpty(webUrl) || string.IsNullOrEmpty(redirectUrl) || SPUtility.UrlSubsumes(new Uri(redirectUrl), new Uri(webUrl), caseSensitive: false) == -1)
			{
				ULS.SendTraceTag(4838999u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPWOPIHost.GetWOPISignInUrl: Invalid arguments. WebUrl: '{0}'; GuestAccessUrl: '{1}'", webUrl, redirectUrl);
				return string.Empty;
			}
		}
		catch (UriFormatException ex)
		{
			ULS.SendTraceTag(4839000u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPWOPIHost.GetWOPISignInUrl: Caught an exception while checking if '{0}' subsumes '{1}': {2}", webUrl, redirectUrl, ex);
			return string.Empty;
		}
		if (formsSignIn)
		{
			UriBuilder uriBuilder = new UriBuilder(webUrl);
			uriBuilder.Path = "/_forms/default.aspx";
			uriBuilder.Query = SPHttpUtility.UrlKeyValueEncode("ReturnUrl", redirectUrl);
			return uriBuilder.Uri.AbsoluteUri;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string additionalNodes = SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "SignInRedirector.aspx");
		stringBuilder.Append(SPUrlUtility.CombineUrl(webUrl, additionalNodes));
		stringBuilder.Append("?" + SPHttpUtility.UrlKeyValueEncode("RedirectUrl", redirectUrl));
		return stringBuilder.ToString();
	}

	internal static WopiZone GetWOPIZone()
	{
		if (SPFileUrlRedirectManager.Local == null)
		{
			return WopiZone.Invalid;
		}
		return SPFileUrlRedirectManager.Local.WOPIZone;
	}

	public static string WopiQueryClientRenderString()
	{
		return WOPIQUERY_ClientRender;
	}

	public static bool IsClientRenderEnabled(string queryString)
	{
		return queryString.IndexOf(WOPIQUERY_ClientRender) != -1;
	}

	public static bool IsPreAuthRequest(string queryString)
	{
		return queryString.IndexOf(WOPIQUERY_PreAuth) != -1;
	}

	private static string GetSessionContext(HttpContext httpContext, SPSite site)
	{
		HttpCookie httpCookie = httpContext?.Request.Cookies["WOPISessionContext"];
		string keyOrValueToDecode = ((httpCookie == null || site.CompatibilityLevel < 15) ? string.Empty : httpCookie.Value);
		return SPHttpUtility.UrlKeyValueDecode(keyOrValueToDecode);
	}

	internal static SPWOPIAction GetSPWopiAction(HttpContext context)
	{
		string text = context.Request.Params["action"];
		if (string.IsNullOrEmpty(text) || !_actionMap.TryGetValue(text, out var value))
		{
			if (IsDocAspxRequest(context))
			{
				return SPWOPIAction.Default;
			}
			return SPWOPIAction.View;
		}
		return value;
	}

	internal static bool TryGetSPWopiAction(WopiAction wopiAction, out SPWOPIAction spWOPIAction)
	{
		spWOPIAction = SPWOPIAction.Default;
		string value = string.Empty;
		if (WopiOM.ReverseActionMap.TryGetValue(wopiAction, out value))
		{
			return _actionMap.TryGetValue(value, out spWOPIAction);
		}
		return false;
	}

	private static bool IsSuppressed(string extOrProgId, WopiAction action)
	{
		if (!WopiOM.ReverseActionMap.TryGetValue(action, out var value))
		{
			return false;
		}
		return SPWOPISuppressionSettingCollection.GetWOPISuppressionSetting(extOrProgId, value) != null;
	}

	internal static WopiAction GetWopiAction(string extension, string progId, SPWOPIAction spWopiAction, WopiAction defaultWopiAction = WopiAction.View)
	{
		WopiAction wopiAction = WopiAction.Invalid;
		if (TryConvertWopiAction(extension, progId, spWopiAction, out wopiAction))
		{
			return wopiAction;
		}
		return defaultWopiAction;
	}

	internal static bool TryConvertWopiAction(string extension, string progId, SPWOPIAction spWopiAction, out WopiAction wopiAction)
	{
		wopiAction = WopiAction.Invalid;
		if (spWopiAction == SPWOPIAction.Default)
		{
			WopiZone wOPIZone = GetWOPIZone();
			wopiAction = WopiOM.GetDefaultActionForExtension(DiscoveryActionEntries, wOPIZone, extension, progId);
			return true;
		}
		if (!_actionReverseMap.TryGetValue(spWopiAction, out var value))
		{
			return false;
		}
		if (WopiOM.ActionMap.TryGetValue(value, out wopiAction))
		{
			return true;
		}
		return false;
	}

	internal static bool IsWOPIEnabled(SPWeb web)
	{
		if (web == null)
		{
			ULS.SendTraceWithCallStackTag(2430027u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "web should not be null.");
			return false;
		}
		if (!web.Site.WebApplication.UseClaimsAuthentication)
		{
			ULS.SendTraceTag(2430028u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "WOPI is disabled because claims authentication is not used.");
			return false;
		}
		if (!SPFileUrlRedirectManager.HasWopiBinding())
		{
			ULS.SendTraceTag(2430029u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "WOPI is disabled because no discovery data are found.");
			return false;
		}
		return true;
	}

	internal static bool IsWOPIEnabled(SPList list)
	{
		if (list == null)
		{
			ULS.SendTraceWithCallStackTag(2430030u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "List should not be null.");
			return false;
		}
		SPWeb parentWeb = list.ParentWeb;
		if (!IsWOPIEnabled(parentWeb))
		{
			return false;
		}
		if (list.IrmEnabled)
		{
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				ULS.SendTraceTag(2369377u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "IsWOPIEnabled: false - WAC is disabled in IRM protected Document Libraries in O14 and earlier");
				return false;
			}
			if (IsWacDisabledDueToIrm(list))
			{
				ULS.SendTraceTag(2369378u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "IsWOPIEnabled: false - WAC is disabled in this particular IRM protected Document Library");
				return false;
			}
		}
		return true;
	}

	internal static bool IsWOPIEnabled(SPList list, SPWOPIAction spWopiAction)
	{
		if (!IsWOPIEnabled(list))
		{
			return false;
		}
		if (list.IrmEnabled && (SPWOPIAction.Edit == spWopiAction || SPWOPIAction.EditNew == spWopiAction))
		{
			ULS.SendTraceTag(2430031u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "IsWOPIEnabled: false - WAC is not supported for editing in this IRM protected Document Library");
			return false;
		}
		return true;
	}

	private static bool IsWOPIEnabled(SPFolder folder, SPWOPIAction spWopiAction)
	{
		if (folder == null)
		{
			return false;
		}
		if (!IsWOPIEnabled(folder.DocumentLibrary, spWopiAction))
		{
			return false;
		}
		string progId = (SPSharingUtility.IsOneNoteClassNotebookSectionGroup(folder) ? "OneNote.Notebook" : folder.ProgID);
		FixUpProgId(ref progId, spWopiAction);
		return IsWOPIEnabled(string.Empty, progId, spWopiAction, IsShareByLinkGuestUser(folder.ParentWeb) || IsEmailAuthenticationGuestUser(folder.ParentWeb));
	}

	internal static bool IsWOPIEnabled(SPFile file)
	{
		if (file == null)
		{
			ULS.SendTraceWithCallStackTag(8943776u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "File should not be null.");
			return false;
		}
		SPList sPList = file.DocumentLibrary ?? file.GetContainingList();
		if (sPList == null)
		{
			ULS.SendTraceWithCallStackTag(8943777u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "containingList should not be null.");
			return false;
		}
		SPWeb parentWeb = sPList.ParentWeb;
		if (!IsWOPIEnabled(parentWeb))
		{
			return false;
		}
		if (file.IsIRMed)
		{
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				ULS.SendTraceTag(8943778u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "IsWOPIEnabled: false - WAC is disabled in IRM protected files in O14 and earlier");
				return false;
			}
			if (IsWacDisabledDueToIrm(file))
			{
				ULS.SendTraceTag(8943779u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "IsWOPIEnabled: false - WAC is disabled in this particular IRM protected file");
				return false;
			}
		}
		return true;
	}

	private static bool IsWOPIEnabled(SPFile file, SPWOPIAction spWopiAction)
	{
		if (file == null)
		{
			return false;
		}
		if (!IsWOPIEnabled(file))
		{
			return false;
		}
		if (file.IsIRMed && (SPWOPIAction.Edit == spWopiAction || SPWOPIAction.EditNew == spWopiAction))
		{
			ULS.SendTraceTag(8943808u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "IsWOPIEnabled: false - WAC is not supported for editing in this IRM protected file");
			return false;
		}
		return IsWOPIEnabled(Path.GetExtension(file.Name), string.Empty, spWopiAction, IsShareByLinkGuestUser(file.Web) || IsEmailAuthenticationGuestUser(file.Web));
	}

	internal static bool IsWOPIEnabled(string extension, string progId, SPWOPIAction spWopiAction, bool isShareByLinkRequest = false)
	{
		if (!TryConvertWopiAction(extension, progId, spWopiAction, out var wopiAction))
		{
			ULS.SendTraceTag(1876962u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Failed to convert SPWOPIaction {0} for extension {1}, progid {2}", _actionReverseMap.ContainsKey(spWopiAction) ? _actionReverseMap[spWopiAction] : "Invalid", extension, progId);
			return false;
		}
		return IsWOPIEnabled(extension, progId, wopiAction, isShareByLinkRequest);
	}

	private static string GetActionEntryCacheKey(string appName, WopiZone zone, WopiAction action, string extension, string progId, WopiCapability capability)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}|{3}|{4}|{5}", appName ?? "", (int)zone, (int)action, extension ?? "", progId ?? "", (int)capability);
	}

	private static void TryFlushActionEntryCache()
	{
		bool flag = false;
		lock (s_ActionEntryCacheLockObj)
		{
			if (DateTime.UtcNow.Ticks > s_ActionEntryCacheTimer)
			{
				s_ActionEntryCacheTimer = DateTime.UtcNow.AddMinutes(60.0).Ticks;
				flag = true;
			}
		}
		if (flag)
		{
			s_ActionEntryCache.Clear();
			ULS.SendTraceTag(21313540u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "ActionEntryCache flush, cache miss: {0}, cache hit: {1}", s_ActionEntryCacheMiss, s_ActionEntryCacheHit);
			s_ActionEntryCacheOverflowLogged = false;
		}
	}

	internal static bool IsWOPIEnabled(string extension, string progId, WopiAction wopiAction, bool isShareByLinkRequest = false)
	{
		if (!SPFileUrlRedirectManager.HasWopiBinding())
		{
			return false;
		}
		if ((string.IsNullOrEmpty(extension) && string.IsNullOrEmpty(progId)) || wopiAction == WopiAction.Invalid)
		{
			return false;
		}
		WopiZone wOPIZone = GetWOPIZone();
		if (!SPKillSwitch.IsActivated(s_CacheActionEntriesKillSwitch, "1/19/2017", "cache action entry KillSwitch"))
		{
			string actionEntryCacheKey = GetActionEntryCacheKey(string.Empty, wOPIZone, wopiAction, extension, progId, WopiCapability.Invalid);
			if (DateTime.UtcNow.Ticks > s_ActionEntryCacheTimer)
			{
				TryFlushActionEntryCache();
			}
			if (s_ActionEntryCache.TryGetValue(actionEntryCacheKey, out var entry))
			{
				s_ActionEntryCacheHit++;
			}
			else
			{
				s_ActionEntryCacheMiss++;
				entry = DiscoveryActionEntries.Find(ActionEntry.FindActionEntry(string.Empty, wOPIZone, wopiAction, extension, progId, WopiCapability.Invalid));
				if (s_ActionEntryCache.Count < 20000)
				{
					s_ActionEntryCache.AddOrUpdate(actionEntryCacheKey, entry, (string k, ActionEntry oldEntry) => entry);
				}
				else if (!s_ActionEntryCacheOverflowLogged)
				{
					ULS.SendTraceTag(21313541u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "ActionEntryCache overflow, current size: {0}", s_ActionEntryCache.Count);
					s_ActionEntryCacheOverflowLogged = true;
				}
			}
			if (entry == null)
			{
				return false;
			}
		}
		else if (DiscoveryActionEntries.Find(ActionEntry.FindActionEntry(string.Empty, wOPIZone, wopiAction, extension, progId, WopiCapability.Invalid)) == null)
		{
			return false;
		}
		if ((IsSuppressed(extension, wopiAction) || IsSuppressed(progId, wopiAction)) && !isShareByLinkRequest)
		{
			return false;
		}
		return true;
	}

	private static bool TryParseFileRep(string representation, out Guid siteId, out Guid webId, out Guid fileId, out Guid folderId, out bool isFolder)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWOPIHost.TryParseFileRep()", TaggingUtilities.ReserveTag(5636615u), TaggingUtilities.ReserveTag(5636616u), TaggingUtilities.ReserveTag(5636617u));
		try
		{
			string text = SPHttpUtility.UrlKeyValueDecode(representation);
			siteId = Guid.Empty;
			webId = Guid.Empty;
			fileId = Guid.Empty;
			folderId = Guid.Empty;
			isFolder = false;
			if (string.IsNullOrEmpty(text))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636618u), "Decoded URL from representation is null or empty. [Representation: " + representation + "]");
				return false;
			}
			if (text.Length != 100)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636619u), "Decoded URL length is incorrect. [Decoded URL: " + text + "]");
				return false;
			}
			isFolder = false;
			string empty = string.Empty;
			if (text.StartsWith("O", StringComparison.OrdinalIgnoreCase))
			{
				isFolder = true;
				empty = text.Substring("O".Length);
			}
			else
			{
				if (!text.StartsWith("F", StringComparison.OrdinalIgnoreCase))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636620u), "Parsing function only works for files or folders. [Decoded URL: " + text + "]");
					return false;
				}
				isFolder = false;
				empty = text.Substring("F".Length);
			}
			Guid[] array = new Guid[3];
			for (int i = 0; i < array.Length; i++)
			{
				int num = empty.IndexOf('m');
				if (num != 32)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636621u), "GUID is malformed; not 32 characters long. [Suffix string: " + empty + "]");
					return false;
				}
				string text2 = empty.Substring(0, num);
				try
				{
					ref Guid reference = ref array[i];
					reference = new Guid(text2);
				}
				catch (FormatException)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636622u), "GUID is bad. [GUID string: " + text2 + "]");
					return false;
				}
				empty = empty.Substring(num + 1);
			}
			siteId = array[0];
			webId = array[1];
			if (isFolder)
			{
				folderId = array[2];
			}
			else
			{
				fileId = array[2];
			}
			sPReliabilityMonitor.Success();
			return true;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex2);
			throw;
		}
	}

	internal static bool IsWopiAppOverrideEnabled()
	{
		bool flag = false;
		if (!SPKillSwitch.IsActivated(DebugOnlyWACTokenBypassKillSwitch, "11/24/2017", "use DebugOnlyWACTokenBypass KillSwitch") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyWACTokenBypass))
		{
			flag = true;
		}
		ULS.SendTraceTag(2122894u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.VerboseEx, "SPWOPIHost.IsWopiAppOverrideEnabled - " + flag);
		return flag;
	}

	internal static void DoWopiAppOverride(string wopiTarget, out string newWopiTarget)
	{
		newWopiTarget = wopiTarget;
		string text = HttpContext.Current.Request.Params["wachost"];
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		Uri uri = null;
		try
		{
			uri = new Uri(text);
		}
		catch (UriFormatException)
		{
		}
		if (uri == null)
		{
			try
			{
				uri = new Uri("http://" + text);
			}
			catch (UriFormatException)
			{
			}
		}
		Uri uri2 = new Uri(wopiTarget);
		if (!string.IsNullOrEmpty(wopiTarget) && uri != null && uri.IsAbsoluteUri)
		{
			Uri uri3 = new Uri(uri, uri2.PathAndQuery);
			newWopiTarget = uri3.ToString();
		}
		ULS.SendTraceTag(2122895u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.VerboseEx, "Since SPWOPIHost.IsWopiAppOverrideEnabled is true, wopiTarget was modified from - " + wopiTarget + " to " + newWopiTarget);
	}

	internal static string GetHostRestUrl(SPFile file)
	{
		if (file == null)
		{
			return string.Empty;
		}
		if (!IsWOPIEnabled(file, SPWOPIAction.Rest))
		{
			return string.Empty;
		}
		string urlToEncode = SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(file.Web.Url, "_vti_bin/ExcelRest.aspx"), file.Url);
		return SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter: true, encodeUnicodeCharacters: true);
	}

	internal static bool TryCreateProxyRequest(HttpContext context, string url, string accessToken, long accessTokenTtl, out HttpWebRequest proxyRequest)
	{
		proxyRequest = null;
		string text = context.Request.Params["framemode"] ?? string.Empty;
		if (text.Equals("proxy", StringComparison.OrdinalIgnoreCase))
		{
			proxyRequest = WopiOM.CreateProxyRequest(context, url, accessToken, accessTokenTtl);
		}
		if (proxyRequest != null)
		{
			SetProxyRequestTimeout(proxyRequest);
			if (SPMonitoredScope.Current != null)
			{
				proxyRequest.Headers["X-CorrelationId"] = SPMonitoredScope.Current.Id.ToString();
			}
		}
		return proxyRequest != null;
	}

	internal static void SetProxyRequestTimeout(WebRequest request)
	{
		int proxyRequestTimeout = GetProxyRequestTimeout();
		if (proxyRequestTimeout > 0)
		{
			request.Timeout = proxyRequestTimeout;
			ULS.SendTraceTag(8230724u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "SPWopiHost.SetProxyRequestTimeout: Setting proxy request timeout to: {0}", proxyRequestTimeout);
		}
	}

	private static int GetProxyRequestTimeout()
	{
		return (SPFarm.Local.Properties["WopiProxyRequestTimeout"] as int?) ?? 0;
	}

	internal static bool TryGetObjectInfo(object fileOrFolderObject, out SPWeb web, out string itemUrl, out string itemName, out string progID)
	{
		web = null;
		itemUrl = string.Empty;
		itemName = string.Empty;
		progID = string.Empty;
		SPFile sPFile = fileOrFolderObject as SPFile;
		SPFolder sPFolder = fileOrFolderObject as SPFolder;
		if (sPFile == null && sPFolder == null)
		{
			return false;
		}
		if (sPFile != null)
		{
			web = sPFile.Web;
			itemUrl = sPFile.Url;
			itemName = sPFile.Name;
			progID = sPFile.ProgID;
		}
		else
		{
			web = sPFolder.ParentWeb;
			itemUrl = sPFolder.Url;
			itemName = sPFolder.Name;
			progID = (SPSharingUtility.IsOneNoteClassNotebookSectionGroup(sPFolder) ? "OneNote.Notebook" : sPFolder.ProgID);
		}
		return true;
	}

	private static bool IsShareByLinkGuestUser(SPWeb web)
	{
		if (web == null || web.CurrentUser == null)
		{
			return false;
		}
		return web.CurrentUser.IsShareByLinkGuestUser;
	}

	private static bool IsEmailAuthenticationGuestUser(SPWeb web)
	{
		if (web == null || web.CurrentUser == null)
		{
			return false;
		}
		return false;
	}

	private static void FixUpProgId(ref string progId, SPWOPIAction action)
	{
		if (action == SPWOPIAction.LegacyWebService)
		{
			progId = "Excel.LegacyWebService";
		}
		if (string.IsNullOrEmpty(progId))
		{
			progId = "OneNote.Notebook";
		}
	}

	internal static string GetHomeUrlForFile(SPFile file, bool isAttachment)
	{
		SPWeb web = file.Web;
		string empty = string.Empty;
		SPList sPList = file.DocumentLibrary ?? file.GetContainingList();
		if (sPList == null)
		{
			ULS.SendTraceTag(2394000u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "GetHomeUrlForFile: No containing SPList for file {0}", SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
			return string.Empty;
		}
		if (SPKillSwitch.IsActivated(NoCheckSIteAssetLibraryKillSwitch, "03/25/2016", "Don't check Asset Library") && web.SiteAssetsLibrary != null && sPList.ID == web.SiteAssetsLibrary.ID)
		{
			empty = web.ServerRelativeUrl;
		}
		else
		{
			SPFolder sPFolder;
			if (!SPKillSwitch.IsActivated(PerfImprovementKillSwitch, "03/25/2016", "WAC perf improvement"))
			{
				empty = sPList.RootFolderUrl;
				sPFolder = file.CachedParentFolder;
			}
			else
			{
				empty = sPList.DefaultViewUrl;
				sPFolder = file.ParentFolder;
			}
			bool flag = false;
			if (!SPKillSwitch.IsActivated(FixDocsetUrlKillSwitch, "10/20/2016", "FixDocsetUrl"))
			{
				flag = sPFolder != null && sPFolder.Exists && sPList.ContentTypesEnabled && !string.IsNullOrEmpty(sPFolder.ProgID) && sPFolder.ProgID.Equals("Sharepoint.DocumentSet", StringComparison.Ordinal);
				if (flag)
				{
					string serverRedirectedUrl = sPFolder.Item.ServerRedirectedUrl;
					if (!string.IsNullOrEmpty(serverRedirectedUrl))
					{
						empty = serverRedirectedUrl;
					}
					else
					{
						flag = false;
					}
				}
			}
			if (!flag && sPFolder != sPList.RootFolder && !isAttachment)
			{
				empty = SPUtilityInternal.AppendQueryStringParameterToUrl(empty, "RootFolder", sPFolder.ServerRelativeUrl);
			}
		}
		return empty;
	}

	internal static string GetHomeUrlForFolder(SPFolder folder, bool bBindingFail = false)
	{
		SPWeb parentWeb = folder.ParentWeb;
		string empty = string.Empty;
		if (folder.DocumentLibrary == null)
		{
			ULS.SendTraceTag(2394001u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "TryGetRedirectUrlForFolder: No DocumentLibrary for folder {0}", SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri));
			return string.Empty;
		}
		if (!bBindingFail && parentWeb.SiteAssetsLibrary != null && folder.DocumentLibrary.ID == parentWeb.SiteAssetsLibrary.ID)
		{
			empty = parentWeb.ServerRelativeUrl;
		}
		else
		{
			empty = folder.DocumentLibrary.DefaultViewUrl;
			if (folder.ParentFolder != folder.DocumentLibrary.RootFolder)
			{
				empty = SPUtilityInternal.AppendQueryStringParameterToUrl(empty, "RootFolder", folder.ParentFolder.ServerRelativeUrl);
			}
		}
		return empty;
	}

	internal static void GetWopiRedirectXml(out string xml)
	{
		xml = string.Empty;
		AttemptedGetWopiRedirectXml = true;
		if (SPFileUrlRedirectManager.Local == null || !SPFileUrlRedirectManager.HasWopiBinding())
		{
			return;
		}
		WopiZone wOPIZone = SPFileUrlRedirectManager.Local.WOPIZone;
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		foreach (ActionEntry discoveryActionEntry in DiscoveryActionEntries)
		{
			if (discoveryActionEntry.Zone == wOPIZone && (discoveryActionEntry.Action == WopiAction.View || discoveryActionEntry.ClaimsDefault || discoveryActionEntry.Action == WopiAction.EditNew))
			{
				bool flag = !string.IsNullOrEmpty(discoveryActionEntry.Extension);
				string text = (flag ? discoveryActionEntry.Extension : discoveryActionEntry.ProgId);
				if (!IsSuppressed(text, discoveryActionEntry.Action))
				{
					dictionary[text.ToUpperInvariant()] = flag;
				}
			}
		}
		if (dictionary.Count == 0)
		{
			return;
		}
		using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
		using SPXmlTextWriter sPXmlTextWriter = new SPXmlTextWriter(sPChunkedStringBuffer);
		sPXmlTextWriter.WriteStartDocument();
		sPXmlTextWriter.WriteStartElement("ServerFiles");
		foreach (string key in dictionary.Keys)
		{
			bool flag2 = dictionary[key];
			string text2 = (flag2 ? key : string.Empty);
			string text3 = (flag2 ? string.Empty : key);
			string text4 = GetWOPIRedirectUrl(text2, text3, SPTypeOfRedirect.None);
			string wOPIRedirectUrl = GetWOPIRedirectUrl(text2, text3, SPTypeOfRedirect.GetCreateRedirect);
			if (string.IsNullOrEmpty(text4) && string.IsNullOrEmpty(wOPIRedirectUrl))
			{
				continue;
			}
			sPXmlTextWriter.WriteStartElement("Mapping");
			if (!string.IsNullOrEmpty(text2))
			{
				sPXmlTextWriter.WriteAttributeString("FileExtension", text2);
			}
			if (!string.IsNullOrEmpty(text3))
			{
				sPXmlTextWriter.WriteAttributeString("ProgId", text3);
			}
			if (!string.IsNullOrEmpty(text4))
			{
				string appName = GetAppName(text2, text3);
				if (!SPKillSwitch.IsActivated(MoveToDocAspxKillSwitch, "08/13/2017", "Use doc.aspx endpoint"))
				{
					if ((appName == "ms-powerpoint" && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WebEqualOneRedirectToDocAspx)) || ToDocAspxKillSwitchCheck(appName, text2, text3))
					{
						text4 = text4.Replace("/WopiFrame.aspx", "/Doc.aspx");
						if (appName != "ms-excel" && appName != "ms-word")
						{
							text4 = text4.Replace("action=default", "action=edit");
						}
						text4 = text4 + "&" + s_MobileRedirect + "=true";
					}
					else if (appName == "ms-visio")
					{
						text4 = text4.Replace("/WopiFrame.aspx", "/Doc.aspx");
					}
				}
				sPXmlTextWriter.WriteAttributeString("RedirectUrlTemplate", text4);
			}
			if (!string.IsNullOrEmpty(wOPIRedirectUrl))
			{
				sPXmlTextWriter.WriteAttributeString("CreateRedirectUrlTemplate", wOPIRedirectUrl);
			}
			sPXmlTextWriter.WriteAttributeString("NoGetRedirect", "TRUE");
			sPXmlTextWriter.WriteEndElement();
		}
		sPXmlTextWriter.WriteEndElement();
		sPXmlTextWriter.WriteEndDocument();
		sPXmlTextWriter.Flush();
		xml = sPChunkedStringBuffer.ToString();
	}

	internal static bool HasViewListItems(SPBasePermissions perms)
	{
		return (perms & SPBasePermissions.ViewListItems) == SPBasePermissions.ViewListItems;
	}

	internal static bool HasOpenItems(SPBasePermissions perms)
	{
		return (perms & SPBasePermissions.OpenItems) == SPBasePermissions.OpenItems;
	}

	internal static bool HasReviewListItems(SPBasePermissions perms)
	{
		return (perms & SPBasePermissions.ReviewListItems) == SPBasePermissions.ReviewListItems;
	}

	internal static bool PermsValidForRead(SPBasePermissions perms)
	{
		if (!HasViewListItems(perms))
		{
			return HasOpenItems(perms);
		}
		return true;
	}

	internal static bool PermsValidForReview(SPBasePermissions perms)
	{
		if (!PermsValidForWrite(perms))
		{
			return HasReviewListItems(perms);
		}
		return true;
	}

	internal static bool PermsValidForWrite(SPBasePermissions perms)
	{
		return (perms & SPBasePermissions.EditListItems) == SPBasePermissions.EditListItems;
	}

	internal static SPInformationRightsManagementSettings GetIrmSettings(SPList list)
	{
		if (list == null)
		{
			ULS.SendTraceTag(2412819u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Can't get IRM Settings for null list");
			return null;
		}
		try
		{
			return list.InformationRightsManagementSettings;
		}
		catch (NotSupportedException ex)
		{
			ULS.SendTraceTag(2412820u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "IRM Settings are not supported on this list [ID: {0}].  \n{1}", list.ID, ex);
			return null;
		}
	}

	internal static SPEffectiveInformationRightsManagementSettings GetIrmSettings(SPFile file)
	{
		if (file == null)
		{
			ULS.SendTraceTag(8943809u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Can't get IRM Settings for null file");
			return null;
		}
		return file.EffectiveInformationRightsManagementSettings;
	}

	internal static bool IsWacDisabledDueToIrm(SPList list)
	{
		return GetIrmSettings(list)?.DisableDocumentBrowserView ?? false;
	}

	internal static bool IsWacDisabledDueToIrm(SPFile file)
	{
		return GetIrmSettings(file)?.DisableDocumentBrowserView ?? false;
	}

	internal static string GetWopiUrlForAction(SPWOPIAction wopiAction)
	{
		string text = null;
		Uri contextUri = SPAlternateUrl.ContextUri;
		if (contextUri != null)
		{
			text = contextUri.OriginalString;
			if (!string.IsNullOrEmpty(text))
			{
				bool flag = false;
				text = text.Split('?')[0];
				if (!string.IsNullOrEmpty(text))
				{
					NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(contextUri.Query);
					if (nameValueCollection != null)
					{
						string text2 = "?";
						foreach (string item in nameValueCollection)
						{
							if (!string.IsNullOrEmpty(item))
							{
								string valueToEncode = nameValueCollection[item];
								if (string.Compare(item, "action", StringComparison.OrdinalIgnoreCase) == 0)
								{
									flag = true;
									valueToEncode = wopiAction.ToString();
								}
								text = text + text2 + SPHttpUtility.UrlKeyValueEncode(item, valueToEncode);
								text2 = "&";
							}
						}
					}
				}
				if (!flag)
				{
					text = null;
				}
			}
		}
		return text;
	}

	internal static string GetWOPIRestrictedTargetUrl(object spFileOrFolder, SPWOPIFrameAction frameAction)
	{
		SPFile sPFile = spFileOrFolder as SPFile;
		SPFolder sPFolder = spFileOrFolder as SPFolder;
		if (sPFile == null && sPFolder == null)
		{
			ULS.SendTraceTag(2990611u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPIRestrictedTargetUrl: Invalid spFileOrFolder: {0}", spFileOrFolder);
			return string.Empty;
		}
		SPWOPIAction requestedAction;
		string restriction;
		switch (frameAction)
		{
		case SPWOPIFrameAction.Syndicate:
			requestedAction = SPWOPIAction.Syndicate;
			restriction = "SYNDICATE";
			break;
		case SPWOPIFrameAction.LegacyWebService:
			requestedAction = SPWOPIAction.LegacyWebService;
			restriction = "LEGACYWEBSERVICE";
			break;
		default:
			ULS.SendTraceTag(2990612u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPIRestrictedTargetUrl: Invalid SPWOPIAction: {0}", frameAction);
			return string.Empty;
		}
		SPWeb sPWeb = ((sPFile != null) ? sPFile.Web : sPFolder.ParentWeb);
		SPRegionalSettings spSettings = null;
		try
		{
			spSettings = ((sPWeb.CurrentUser == null || sPWeb.CurrentUser.RegionalSettings == null) ? sPWeb.RegionalSettings : sPWeb.CurrentUser.RegionalSettings);
		}
		catch (Exception ex)
		{
			if (SPUtility.FIsFatalException(ex))
			{
				throw;
			}
			ULS.SendTraceTag(2990613u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPIRestrictedTargetUrl: Unexpected exception trying to get SPRegionalSettings: {0}", ex);
		}
		if (!GetWOPITargetInternal(HttpContext.Current, sPWeb, ref spFileOrFolder, ref requestedAction, spSettings, restriction, out var wopiAppUrl, out var _, out var wopiAccessToken, out var wopiAccessTokenTtl, out var errorMessageToDisplay, out var _))
		{
			ULS.SendTraceTag(2990615u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPIRestrictedTargetUrl: Failed to get WOPI target. Error message: '{0}", errorMessageToDisplay);
			return string.Empty;
		}
		if (!string.IsNullOrEmpty(wopiAccessToken))
		{
			wopiAppUrl = string.Format(CultureInfo.InvariantCulture, "{0}&{1}={2}&{3}={4}", wopiAppUrl, "access_token", SPHttpUtility.UrlKeyValueEncode(wopiAccessToken), "access_token_ttl", wopiAccessTokenTtl);
		}
		ULS.SendTraceTag(2990617u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "GetWOPIRestrictedTargetUrl: Generated WOPI app url: '{0}", wopiAppUrl);
		return wopiAppUrl;
	}

	internal static bool IsWopiFileUrl(string url)
	{
		if (url == null)
		{
			throw new ArgumentNullException("url");
		}
		string value = "/_vti_bin/wopi.ashx/files/";
		return url.Contains(value);
	}

	internal static bool IsWopiFrameOrDurableLinkUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return false;
		}
		int num = url.IndexOf("?", StringComparison.InvariantCulture);
		string text = url;
		string text2 = string.Empty;
		string value = "d=w";
		if (num >= 0)
		{
			text = url.Substring(0, num);
			text2 = url.Substring(num);
		}
		if (!text.EndsWith("WopiFrame.aspx", StringComparison.OrdinalIgnoreCase) && !text.EndsWith("WopiFrame2.aspx", StringComparison.OrdinalIgnoreCase))
		{
			return text2.IndexOf(value, StringComparison.OrdinalIgnoreCase) != -1;
		}
		return true;
	}

	internal static string GetWopiQueryStringValue(string url, string key)
	{
		if (string.IsNullOrEmpty(url))
		{
			return null;
		}
		int num = url.IndexOf("?", StringComparison.InvariantCulture);
		if (num == -1)
		{
			return null;
		}
		int num2 = url.IndexOf(key + "=", num, StringComparison.InvariantCulture);
		if (num2 == -1)
		{
			return null;
		}
		string text = url.Substring(num2 + key.Length + 1);
		int num3 = text.IndexOf("&");
		if (num3 != -1)
		{
			text = text.Substring(0, num3);
		}
		return text;
	}

	internal static string GetWopiSourceDocumentFromQuery(string docUrl)
	{
		string wopiQueryStringValue = GetWopiQueryStringValue(docUrl, "sourcedoc");
		if (string.IsNullOrEmpty(wopiQueryStringValue))
		{
			wopiQueryStringValue = GetWopiQueryStringValue(docUrl, "d");
		}
		return wopiQueryStringValue;
	}

	private static bool IsEmbeddingPageOriginInAllowedlist(string embeddingPageOrigin)
	{
		int num = s_TrustedEmbeddingPageOrigins.Length;
		for (int i = 0; i < num; i++)
		{
			if (!string.IsNullOrEmpty(s_TrustedEmbeddingPageOrigins[i]))
			{
				ULS.SendTraceTag(22333020u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Matching {0} and {1}", embeddingPageOrigin, s_TrustedEmbeddingPageOrigins[i]);
				if (embeddingPageOrigin.Equals(s_TrustedEmbeddingPageOrigins[i], StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(22333021u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Found EmbeddingPageOrigin in Allowed list : {0}", embeddingPageOrigin);
					return true;
				}
			}
		}
		return false;
	}

	private static bool IsValidEmbeddingPageOriginAndSessionInfo(string embeddingPageOrigin, string embeddingPageSessionInfo, string webUrl)
	{
		if (string.IsNullOrEmpty(embeddingPageOrigin) || string.IsNullOrEmpty(embeddingPageSessionInfo))
		{
			return false;
		}
		if (SPAppRequestContext.Current != null && IsPreAuthWopiFeatureEnabled && IsPreAuthWopiEmbedPageFeatureEnabled)
		{
			ULS.SendTraceTag(21284240u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Found Valid EmbeddingPageOrigin, EmbeddingPageSessionInfo in SPAppRequestContext:{0}", embeddingPageOrigin);
			return true;
		}
		if (SPAppRequestContext.Current == null)
		{
			if (SPSite.ValidateDomainCompatibility(embeddingPageOrigin, webUrl) || IsEmbeddingPageOriginInAllowedlist(embeddingPageOrigin))
			{
				ULS.SendTraceTag(21284241u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Found Valid EmbeddingPageOrigin, EmbeddingPageSessionInfo in Non-SPAppRequestContext:{0}", embeddingPageOrigin);
				return true;
			}
			ULS.SendTraceTag(21284242u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Mismatch EmbeddingPageOrigin, File domian url in Non-SPAppRequestContext:{0}, {1}", embeddingPageOrigin, webUrl);
			throw new SPException(string.Format(CultureInfo.InvariantCulture, "Mismatch between Embedding Origin and File domain"));
		}
		return false;
	}

	internal static List<SPWOPIWebAppProperties> GetWebApplicationUrlsInternal(string appNames, string actions)
	{
		List<SPWOPIWebAppProperties> list = new List<SPWOPIWebAppProperties>();
		using (new SPReliabilityMonitor("GetWebApplicationUrlsInternal", TaggingUtilities.ReserveTag(22110807u), TaggingUtilities.ReserveTag(22110808u), TaggingUtilities.ReserveTag(22110809u)))
		{
			if (!SPFileUrlRedirectManager.HasWopiBinding() || string.IsNullOrEmpty(appNames) || string.IsNullOrEmpty(actions))
			{
				ULS.SendTraceTag(22110810u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "GetWebApplicationUrlsInternal is called on environment no wopibinding enabled or argument is null.");
				return list;
			}
			string[] array = appNames.Split(',');
			string[] array2 = actions.Split(',');
			WopiZone wOPIZone = GetWOPIZone();
			string[] array3 = array;
			foreach (string app in array3)
			{
				SPWOPIWebAppProperties sPWOPIWebAppProperties = new SPWOPIWebAppProperties();
				sPWOPIWebAppProperties.App = app;
				List<SPWebAppUrlsByAction> list2 = new List<SPWebAppUrlsByAction>();
				string[] array4 = array2;
				foreach (string s in array4)
				{
					SPWOPIAction spWopiAction = (SPWOPIAction)int.Parse(s);
					WopiAction wopiAction = GetWopiAction(string.Empty, string.Empty, spWopiAction);
					SPWebAppUrlsByAction sPWebAppUrlsByAction = new SPWebAppUrlsByAction();
					sPWebAppUrlsByAction.Action = wopiAction.ToString();
					sPWebAppUrlsByAction.UrlsByExt = GetWebAppUrlsByAction(wOPIZone, app, wopiAction);
					list2.Add(sPWebAppUrlsByAction);
				}
				if (!SPKillSwitch.IsActivated(UseDiscoveryBootstrapperUrlKillSwitch, "3/02/2018", "API return WAC CDN from Discovery killswitch."))
				{
					sPWOPIWebAppProperties.BootstrapperUrl = GetWebAppBootStrapperUrl(wOPIZone, app, WopiAction.Edit);
				}
				sPWOPIWebAppProperties.ListByAction = list2;
				list.Add(sPWOPIWebAppProperties);
			}
			return list;
		}
	}

	internal static string GetEnvironment()
	{
		string result = "none";
		if (SPUtility.TryGetGridInformation(SPFarm.Local, out var environmentType, out var environmentSubtype, out var _, out var _, out var _) && string.Equals(environmentType, "DataCenter", StringComparison.OrdinalIgnoreCase))
		{
			if (string.Equals(environmentSubtype, "ProdBubble", StringComparison.OrdinalIgnoreCase))
			{
				result = "prodbubble";
			}
			else if (string.Equals(environmentSubtype, "Prod", StringComparison.OrdinalIgnoreCase))
			{
				result = "prod";
			}
			else if (string.Equals(environmentSubtype, "EDog", StringComparison.OrdinalIgnoreCase))
			{
				result = "edog";
			}
		}
		return result;
	}

	internal static string GetDefaultBootstrapperUrl(string env, string appName)
	{
		string result = string.Empty;
		if (appName.Equals("Word", StringComparison.InvariantCultureIgnoreCase))
		{
			result = (env.Equals("edog", StringComparison.InvariantCultureIgnoreCase) ? "https://c1-word-view-df.cdn.office.net/wv/s/App_Scripts/word.boot.js" : ((!env.Equals("prodbubble", StringComparison.InvariantCultureIgnoreCase)) ? "https://c1-word-view-15.cdn.office.net/wv/s/App_Scripts/word.boot.js" : "https://c4-word-view-15.cdn.office.net/wv/s/App_Scripts/word.boot.js"));
		}
		else if (appName.Equals("PowerPoint", StringComparison.InvariantCultureIgnoreCase))
		{
			result = "https://contentstorage.osi.office.net/boot/powerpoint.boot.js";
		}
		else if (appName.Equals("Visio", StringComparison.InvariantCultureIgnoreCase))
		{
			result = (env.Equals("edog", StringComparison.InvariantCultureIgnoreCase) ? "https://c2-visio-df.cdn.office.net/v/s/App_Scripts/visio.boot.js" : ((!env.Equals("prodbubble", StringComparison.InvariantCultureIgnoreCase)) ? "https://c1-visio-15.cdn.office.net/v/s/App_Scripts/visio.boot.js" : "https://c4-visio-15.cdn.office.net/v/s/App_Scripts/visio.boot.js"));
		}
		else if (appName.Equals("Excel", StringComparison.InvariantCultureIgnoreCase))
		{
			result = (env.Equals("edog", StringComparison.InvariantCultureIgnoreCase) ? "https://c2-excel-df.cdn.office.net/x/s/_layouts/app_scripts/excel-boot.min.js" : ((!env.Equals("prodbubble", StringComparison.InvariantCultureIgnoreCase)) ? "https://c1-excel-15.cdn.office.net/x/s/_layouts/App_Scripts/excel-boot.min.js" : "https://c4-excel-15.cdn.office.net/x/s/_layouts/App_Scripts/excel-boot.min.js"));
		}
		else
		{
			ULS.SendTraceTag(36579467u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "SPWopiHost - Unspecifined boot js url for app: {0} on env {1}", appName, env);
		}
		return result;
	}

	private static string GetWebAppBootStrapperUrl(WopiZone zone, string app, WopiAction wopiAction)
	{
		string result = string.Empty;
		ActionEntry actionEntry = DiscoveryActionEntries.Find(ActionEntry.FindActionEntry(app, zone, wopiAction, string.Empty, string.Empty, WopiCapability.Invalid));
		if (actionEntry != null)
		{
			string environment = GetEnvironment();
			result = ((!environment.Equals("none", StringComparison.InvariantCultureIgnoreCase) && !string.IsNullOrEmpty(actionEntry.BootstrapperUrl)) ? actionEntry.BootstrapperUrl : GetDefaultBootstrapperUrl(string.Empty, app));
		}
		else
		{
			ULS.SendTraceTag(36579468u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "GetWebAppBootStrapperUrl does not find any action entries for app {0}, zone {1} action {2}.", app, zone, wopiAction.ToString());
		}
		return result;
	}

	private static List<WebAppExtUrlPair> GetWebAppUrlsByAction(WopiZone zone, string app, WopiAction wopiAction)
	{
		List<WebAppExtUrlPair> list = new List<WebAppExtUrlPair>();
		List<ActionEntry> list2 = DiscoveryActionEntries.FindAll(ActionEntry.FindActionEntry(app, zone, wopiAction, string.Empty, string.Empty, WopiCapability.Invalid));
		if (list2 == null || list2.Count == 0)
		{
			ULS.SendTraceTag(22110811u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "GetWebAppUrlsByAction does not find any action entries for app {0}, zone {1} action {2}.", app, zone, wopiAction.ToString());
			return list;
		}
		foreach (ActionEntry item in list2)
		{
			WebAppExtUrlPair webAppExtUrlPair = new WebAppExtUrlPair();
			webAppExtUrlPair.Ext = item.Extension;
			webAppExtUrlPair.WacUrl = item.UrlSrc;
			list.Add(webAppExtUrlPair);
		}
		return list;
	}

	private static bool IsValidAppForWopiOAuth()
	{
		string[] source = new string[1] { "4345a7b9-9a63-4910-a426-35363201d503" };
		bool result = false;
		if (SPAppRequestContext.Current == null)
		{
			ULS.SendTraceTag(36558087u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "SPWopiHost: SPAppRequestContext.Current is null.");
		}
		else if (string.IsNullOrWhiteSpace(SPAppRequestContext.Current.ClientId))
		{
			ULS.SendTraceTag(36558088u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "SPWopiHost: SPAppRequestContext.Current is empty.");
		}
		else if (source.Any((string x) => SPAppRequestContext.Current.ClientId.Equals(x, StringComparison.OrdinalIgnoreCase)))
		{
			ULS.SendTraceTag(36558089u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "SPWopiHost: Client Id is whitelisted to use OAuth against WopiFrame / WopiDoc. Client Id : '{0}'.", SPAppRequestContext.Current.ClientId);
			result = true;
		}
		else
		{
			ULS.SendTraceTag(36558090u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "SPWopiHost: Client Id is not whitelisted to use OAuth against WopiFrame / WopiDoc. Client Id : '{0}'.", SPAppRequestContext.Current.ClientId);
		}
		return result;
	}

	internal static bool IsValidOAuthCall(out string errorMsg)
	{
		bool flag = false;
		errorMsg = "";
		if (!SPUtilityInternal.IsUserAuthenticated)
		{
			errorMsg = "User / App isn't authenticated.";
			ULS.SendTraceTag(35734016u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "SPWopiHost: User / App isn't authenciated. Transferring to error page.");
			return false;
		}
		if (SPAppRequestContext.Current != null && IsValidAppForWopiOAuth())
		{
			ULS.SendTraceTag(36558091u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPWopiHost: This is a not a native app, but a client authorized to use OAuth on WopiFrame / WopiDoc.");
			return true;
		}
		if (SPAppRequestContext.Current != null)
		{
			errorMsg = "Client is not whitelisted to use OAuth to call WopiFrame / WopiDoc.";
			string clientId = SPAppRequestContext.Current.ClientId;
			ULS.SendTraceTag(35734017u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPWopiHost: This is not a native app. Hence it isn't whitelisted for OAuth to WopiFrame / WopiDoc. ClientId: '{0}'.", clientId);
			return false;
		}
		ULS.SendTraceTag(35734018u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPWopiHost: SpAPPRequestContext.Current is null. This is an OAuth call from a native app.");
		return true;
	}

	internal static bool SuccessfulValidationsIfOAuthRequest(out string errorMsg)
	{
		bool flag = false;
		errorMsg = "";
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenWopiOAuthSupport))
		{
			if (HttpContext.Current == null)
			{
				ULS.SendTraceTag(35734019u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "HttpContext.Current is null. Ignoring validations for OAuth request.");
				return true;
			}
			if (!SPApplicationRequestHelper.IsOAuthRequest(HttpContext.Current))
			{
				ULS.SendTraceTag(35734020u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "This is not an OAuth call. Ignoring validations for OAuth request.");
				return true;
			}
			if (!IsValidOAuthCall(out errorMsg))
			{
				ULS.SendTraceTag(35734021u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Invalid OAuth call to WopiFrame / WopiDoc.");
				return false;
			}
			ULS.SendTraceTag(35734022u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Valid OAuth call to WopiFrame / WopiDoc.");
			return true;
		}
		ULS.SendTraceTag(35734023u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "AuthZenWopiOAuthSupport flight is disabled.");
		return true;
	}
}
