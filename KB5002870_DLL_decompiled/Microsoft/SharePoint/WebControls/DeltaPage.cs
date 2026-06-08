using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Hosting;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class DeltaPage : Page
{
	private class RegisteredStyleBlock
	{
		internal string id;

		internal string content;

		internal RegisteredStyleBlock(string styleBlockId, string styleBlockContent)
		{
			id = styleBlockId;
			content = styleBlockContent;
		}
	}

	internal enum MasterPageMatchType
	{
		FullMatch,
		ErrorPage,
		VersionMismatch,
		FileMismatch,
		WebMismatch,
		Invalid
	}

	internal const string LinkClickHandler = "return STSNavigate(this.href);";

	internal const string MinimalDownloadField = "__MINIMALDOWNLOAD";

	internal const string AjaxLoadMaster = "OrigMaster";

	internal const string IsDlg = "IsDlg";

	private const char LengthEncodeDelimiter = '|';

	private const char PageModePropertiesDelimiter = ':';

	private const char MasterPageUrlDelimiter = '|';

	private const string BasePathToken = "basePath";

	private const string StyleBlockToken = "styleBlock";

	internal const string ScriptBlockToken = "scriptBlock";

	internal const string ScriptPathToken = "ScriptPath";

	internal const string ScriptContentNoTagsToken = "ScriptContentNoTags";

	internal const string DynamicScriptContent = "dynamicScriptBlock";

	internal const string ScriptStartupBlockToken = "scriptStartupBlock";

	private const string OnSubmitToken = "onSubmit";

	private const string HiddenFieldToken = "hiddenField";

	private const string CssLinkToken = "cssLink";

	internal const string ControlDeltaToken = "controlDelta";

	private const string PageTitleToken = "pageTitle";

	private const string ArrayDeclarationToken = "arrayDeclaration";

	private const string PageRedirectToken = "pageRedirect";

	private const string PageStartRedirectToken = "pageStartRedirect";

	private const string FullPageLoadRequired = "fullPageLoadRequired";

	private const string FileMismatch = "fileMismatch";

	private const string VersionMismatch = "versionMismatch";

	private const string InvalidMaster = "invalidMaster";

	internal const string ExpandoToken = "expando";

	internal const string c_loadSPFrameworkQueryParameter = "loadSpfx";

	private const string startPath = "start.aspx";

	private const string MDSLoginAllowedQuery = "MDSLoginAllowed";

	internal const string MDSHashSaverQuery = "MDSLoginAllowedUrl";

	private static ConcurrentDictionary<string, bool> _assemblies = new ConcurrentDictionary<string, bool>();

	private TextWriter _output;

	private HtmlTextWriter _deltaOutput;

	private HtmlTextWriter _directOutput;

	private string _contentTitle;

	private SPPageContextInfo _pageContextInfo;

	private IList<IDeferredRender> _deferredRenderControls;

	private static Regex ScriptTagRegex = new Regex("<script(\\s+(?<attrname>\\w[-\\w:]*)(\\s*=\\s*\"(?<attrval>[^\"]*)\"|\\s*=\\s*'(?<attrval>[^']*)'))*\\s*(?<empty>/)?>", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Compiled | RegexOptions.Singleline);

	private Collection<Control> _specialControls;

	private Collection<AjaxDelta> _ajaxDeltaControls;

	private bool _postChildrenRender;

	private string _mainContentID = "PlaceHolderMain";

	private bool suppressDelta;

	private string _redirectLocation;

	private int _currentId;

	private CssLink _cssLink;

	private bool? isMdsCompliant;

	private static readonly Guid s_ClassicToModernOnePageNavigation = new Guid("79D8320F-D4AA-45D1-A83F-9B7AF522EE5C");

	private string currentMPToken;

	private static bool? canUseLayoutsBundle;

	private static readonly Guid AllowFramingKillswitch = new Guid("1B838A3C-3992-4358-943C-D94DAAFA8174");

	private static readonly Guid PickerFramingKillswitch = new Guid("8EE4766B-2B15-4719-853A-B9F61FFFDDBE");

	private static readonly Guid ShareFramingKillswitch = new Guid("FFEDB455-1278-4FB7-A124-01F6F13E618A");

	private static readonly Guid EmbedFramingKillswitch = new Guid("17B160EB-BDC2-4AA5-B738-7F22AE7FD4F5");

	private static readonly Guid logLocaleSettingKillswitch = new Guid("1F56EBE3-415E-4050-8CB3-B5974FDC090D");

	private static readonly Guid changePageContextScriptOrder = new Guid("BC6CCB26-9C4B-4C14-8BBC-BCB2F2BBE22F");

	private static readonly Guid SupportCSPKillSwitch = new Guid("6AF3ACEF-C53A-4493-ADE6-71EF5947BC8B");

	private static readonly Guid externalServiceCSPKillSwitch = new Guid("55995199-B38C-42DD-B0C0-8FAEC920397C");

	private static readonly Guid SupportXSSHeaderKillSwitch = new Guid("CE35B9A0-6493-4673-A050-175E13C0FA45");

	private static readonly Guid addSlashToShortcutIconKillSwitch = new Guid("8358ED38-3464-4A46-857F-C3B558E0EEF8");

	private static readonly Guid activityMonitorMinifiedScriptKillSwitch = new Guid("a038b8ae-7408-4caf-9fb2-1c32df1ee4a1");

	private static readonly Guid s_LiteModuleLinkKillSwitch = new Guid("B152B199-1DD5-486B-BCCD-A2935A5DE41D");

	private static string s_domainUrl;

	internal static string s_CSPKey = "CSPKey";

	private static bool s_environmentInitilized;

	private static bool s_isProd;

	private bool? m_isClientRender;

	private string m_manifestName;

	private string m_scenarioName;

	private bool? m_canClientRender;

	private static string[] MdsAssemblyWhitelist = new string[2] { "System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" };

	private string _deltaBoundary;

	private static readonly Guid writeHTMLBody = new Guid("FF0EC9C9-7C28-45E4-B01A-8225728EF32C");

	private List<RegisteredStyleBlock> _deltaPageStyleBlockCollection;

	private List<RegisteredHeadScript> _deltaPageHeadScriptCollection;

	internal bool PostChildrenRender
	{
		get
		{
			return _postChildrenRender;
		}
		set
		{
			_postChildrenRender = value;
		}
	}

	public string MainContentID
	{
		get
		{
			return _mainContentID;
		}
		set
		{
			_mainContentID = value;
		}
	}

	public static bool IsStartPage => IsMDSStartPageUrl(SPAlternateUrl.ContextUri.AbsolutePath);

	public bool RenderDelta
	{
		get
		{
			if (Page.MasterPageFile != null)
			{
				return SPUtility.RenderDelta(HttpContext.Current);
			}
			return false;
		}
	}

	internal static bool IsErrorPage => !string.IsNullOrEmpty(SPUtility.GetStringFromContextOrQueryString("ErrorCorrelationId"));

	internal bool SuppressDelta
	{
		get
		{
			return suppressDelta;
		}
		set
		{
			suppressDelta = value;
		}
	}

	private string RedirectLocation
	{
		get
		{
			return _redirectLocation;
		}
		set
		{
			_redirectLocation = value;
		}
	}

	public TextWriter Output
	{
		get
		{
			return _output;
		}
		set
		{
			_output = value;
		}
	}

	internal HtmlTextWriter DirectOutput => _directOutput;

	internal int CurrentID => _currentId++;

	internal HtmlTextWriter DeltaOutput => _deltaOutput;

	internal CssLink CssLink
	{
		get
		{
			return _cssLink;
		}
		set
		{
			if (_cssLink != null)
			{
				throw new InvalidOperationException();
			}
			_cssLink = value;
		}
	}

	internal string ContentTitle
	{
		get
		{
			return _contentTitle;
		}
		set
		{
			_contentTitle = value;
		}
	}

	internal static string OriginalMPToken
	{
		get
		{
			string headerToken = HttpContext.Current.Request.Headers["Pragma"];
			string text = FindSharePointMPToken(headerToken);
			if (string.IsNullOrEmpty(text))
			{
				headerToken = HttpContext.Current.Request.Headers["X-SharePoint"];
				text = FindSharePointMPToken(headerToken);
			}
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			if ("POST" == HttpContext.Current.Request.HttpMethod)
			{
				return SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "OrigMaster", SPRequestParameterSource.Form);
			}
			return SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "OrigMaster");
		}
	}

	internal bool IsMdsCompliant
	{
		get
		{
			if (!isMdsCompliant.HasValue)
			{
				isMdsCompliant = IsControlMdsCompliant(this, insideAjaxDelta: false);
			}
			return isMdsCompliant.Value;
		}
	}

	protected internal virtual bool DisableDeltaRedirect => false;

	internal static bool ClassicToModernOnePageNavigationEnabled
	{
		get
		{
			if (!SPKillSwitch.IsActivated(s_ClassicToModernOnePageNavigation, "02/18/2017", "classic UX to modern UX one page navigation") && SPContext.IsCurrentContextInitialized && SPContext.Current != null)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ClassicToModernOnePageNavigation);
			}
			return false;
		}
	}

	internal string CurrentMasterPage
	{
		get
		{
			string virtualPath = SPHttpUtility.UrlPathDecode(GetPathOnly(HttpContext.Current.Request.Url.PathAndQuery), allowHashParameter: true);
			SPDatabaseFile spvf = SPVirtualFile.GetFile(virtualPath, fetchContent: false) as SPDatabaseFile;
			return GetRealMasterPageUrl(spvf, Page);
		}
	}

	internal string CurrentMPToken
	{
		get
		{
			if (currentMPToken == null)
			{
				string text = SPHttpUtility.UrlPathDecode(GetPathOnly(HttpContext.Current.Request.Url.PathAndQuery), allowHashParameter: true);
				SPDatabaseFile spvf = SPVirtualFile.GetFile(text, fetchContent: false) as SPDatabaseFile;
				string realMasterPageUrl = GetRealMasterPageUrl(spvf, Page);
				if (!string.IsNullOrEmpty(realMasterPageUrl))
				{
					VirtualPathProvider virtualPathProvider = HostingEnvironment.VirtualPathProvider;
					realMasterPageUrl = virtualPathProvider.CombineVirtualPaths(text, realMasterPageUrl);
					currentMPToken = GeneratePageModeToken(realMasterPageUrl, text);
				}
				else
				{
					realMasterPageUrl = string.Empty;
				}
			}
			return currentMPToken.Replace('/', '|');
		}
	}

	internal string WebDefaultMPToken
	{
		get
		{
			string masterUrl = SPContext.Current.Web.MasterUrl;
			string reqUrl = SPHttpUtility.UrlPathDecode(GetPathOnly(HttpContext.Current.Request.Url.PathAndQuery), allowHashParameter: true);
			currentMPToken = GeneratePageModeToken(masterUrl, reqUrl).Replace('/', '|');
			return currentMPToken;
		}
	}

	internal Guid[] PageCustomActionClientSideComponentIds { get; set; }

	private static bool CanUseLayoutsBundle
	{
		get
		{
			if (!canUseLayoutsBundle.HasValue)
			{
				canUseLayoutsBundle = VersionsAllowBundle();
			}
			return canUseLayoutsBundle.Value;
		}
	}

	protected bool ShouldDeferRenderListData { get; set; }

	protected virtual bool ShouldDeferRenderModuleLink { get; set; }

	protected virtual bool ClientAllowsFraming => false;

	protected virtual bool ShouldLoadSPFramework => false;

	internal virtual bool IsCurrentListTemplateSharePointAppBannerEnabled
	{
		get
		{
			bool result = false;
			if (SPContext.Current != null)
			{
				SPList list = SPContext.Current.List;
				if (list != null && (list.BaseTemplate == SPListTemplateType.GenericList || list.BaseTemplate == SPListTemplateType.Contacts || list.BaseTemplate == SPListTemplateType.Events || list.BaseTemplate == SPListTemplateType.Tasks || list.BaseTemplate == SPListTemplateType.Announcements || list.BaseTemplate == SPListTemplateType.Links))
				{
					result = true;
				}
			}
			return result;
		}
	}

	private static string FixedDomainUrl
	{
		get
		{
			if (string.IsNullOrEmpty(s_domainUrl))
			{
				string[] array = new string[6] { "https://contentstorage.osi.office.net", "https://swx.cdn.skype.com", "https://res.delve.office.com", "https://static.sharepointonline.com", "https://widget.uservoice.com", "https://by2.uservoice.com" };
				if (!SPKillSwitch.IsActivated(SPList.IncludeSPFPageContextAndAssemblyUrl, "11/16/2017", "Include client-side pageContenxt and assembly url for inpace navigation to work for a page that has client-side extensions"))
				{
					List<string> list = new List<string>(array);
					if (IsProd)
					{
						list.Add("https://spoprod-a.akamaihd.net");
						array = list.ToArray();
					}
					else
					{
						list.Add("https://spoprod-a.akamaihd.net");
						list.Add("https://spoppe-a.akamaihd.net");
						list.Add("https://webshell.suite.officeppe.com");
						list.Add("https://az742526.vo.msecnd.net");
						array = list.ToArray();
					}
				}
				s_domainUrl = string.Join(" ", array);
			}
			return s_domainUrl;
		}
	}

	private static bool IsProd
	{
		get
		{
			EnsureEnvironmentInitialized();
			return s_isProd;
		}
	}

	internal bool IsClientRender
	{
		get
		{
			if (!m_isClientRender.HasValue)
			{
				m_isClientRender = CanClientRender && ShouldClientRender(out m_manifestName, out m_scenarioName);
			}
			return m_isClientRender.Value;
		}
		set
		{
			m_isClientRender = value;
		}
	}

	protected virtual bool HasJSLink => false;

	protected virtual bool RenderScriptLink => true;

	private bool CanClientRender
	{
		get
		{
			if (!m_canClientRender.HasValue)
			{
				m_canClientRender = _CanClientRender;
			}
			return m_canClientRender.Value;
		}
	}

	private bool _CanClientRender
	{
		get
		{
			if (SPContext.Current == null || SPContext.Current.IsDesignTime || SPContext.Current.Web == null)
			{
				return false;
			}
			HttpContext current = HttpContext.Current;
			if (current == null || current.Request == null)
			{
				return false;
			}
			if (base.IsPostBack || Page == null)
			{
				return false;
			}
			if (!string.IsNullOrEmpty(current.Request.UserAgent) && current.Request.UserAgent.StartsWith("ACTIVEMONITORING", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				return false;
			}
			return true;
		}
	}

	protected virtual bool IsClientRenderBasedContent => false;

	internal SPPageContextInfo PageContextInfo
	{
		get
		{
			if (_pageContextInfo == null)
			{
				_pageContextInfo = new SPPageContextInfo();
			}
			return _pageContextInfo;
		}
	}

	internal string DeltaBoundary
	{
		get
		{
			if (_deltaBoundary == null)
			{
				_deltaBoundary = "-deltaboundary-" + SPMonitoredScope.Current.Id.ToString() + "-";
			}
			return _deltaBoundary;
		}
	}

	public DeltaPage()
	{
		_specialControls = new Collection<Control>();
		_ajaxDeltaControls = new Collection<AjaxDelta>();
	}

	internal void AddScriptSubstitutionControl(Control control)
	{
		_specialControls.Add(control);
	}

	internal void RegisterAjaxDelta(AjaxDelta control)
	{
		_ajaxDeltaControls.Add(control);
	}

	public static Control FilterControl(Control control)
	{
		Page page = control.Page;
		if (page is DeltaPage { RenderDelta: not false })
		{
			return page;
		}
		return control;
	}

	internal static bool IsMDSUrl(string path)
	{
		int indexOfQueryOrHashDelimiter = GetIndexOfQueryOrHashDelimiter(path);
		path = path.Substring(0, indexOfQueryOrHashDelimiter);
		return IsMDSStartPageUrl(path);
	}

	private static bool IsMDSStartPageUrl(string path)
	{
		string value = ("/" + SPUtility.GetLayoutsFolder(14) + "/start.aspx").ToUpperInvariant();
		string value2 = ("/" + SPUtility.GetLayoutsFolder(15) + "/start.aspx").ToUpperInvariant();
		if (!path.ToUpperInvariant().EndsWith(value2, StringComparison.OrdinalIgnoreCase))
		{
			return path.ToUpperInvariant().EndsWith(value, StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	internal static bool IsCurrentRequestInitialMDSStartPage()
	{
		bool flag = false;
		Uri contextUri = SPAlternateUrl.ContextUri;
		if (contextUri == null)
		{
			ULS.SendTraceTag(2427095u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "DeltaPage.IsCurrentRequestInitialMDSStartPage: SPAlternateUrl.ContextUri is null, returning false.");
		}
		else
		{
			bool flag2 = IsMDSStartPageUrl(contextUri.AbsolutePath);
			bool flag3 = contextUri.Query.Contains("MDSLoginAllowed=");
			flag = flag2 && !flag3;
			ULS.SendTraceTag(2427096u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "DeltaPage.IsCurrentRequestInitialMDSStartPage: returned {0} for url {1}", flag, contextUri.AbsoluteUri);
		}
		return flag;
	}

	internal static void ModifyCurrentResponseForUnauthorizedMDSRequest(HttpContext context, string currentLocation)
	{
		context.Response.Clear();
		string text = DateTime.Now.Ticks.ToString(CultureInfo.InvariantCulture);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<html><head><script type='text/javascript'>");
		stringBuilder.Append("var hashSaverUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(currentLocation) + "' + window.location.hash;");
		stringBuilder.Append("window.location.href = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(currentLocation) + "?MDSLoginAllowed=" + text + "&MDSLoginAllowedUrl=' + encodeURIComponent(hashSaverUrl);");
		stringBuilder.Append("</script></head><body></body></html>");
		context.Response.Write(stringBuilder);
		context.Response.StatusCode = 200;
		context.Response.RedirectLocation = null;
		context.Response.ContentType = "text/html; charset=utf-8";
		context.Response.Cache.SetExpires(context.Timestamp.AddDays(-15.0));
		context.Response.Cache.SetMaxAge(TimeSpan.Zero);
		context.Response.Flush();
		try
		{
			context.Response.End();
		}
		catch (ThreadAbortException)
		{
		}
		ULS.SendTraceTag(2427097u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "DeltaPage.ModifyCurrentResponseForUnauthorizedMDSRequest: special response returned for url {0}", currentLocation);
	}

	public static bool IsRenderingDelta(Page page)
	{
		if (IsStartPage)
		{
			return true;
		}
		if (page is DeltaPage deltaPage)
		{
			return deltaPage.RenderDelta;
		}
		return false;
	}

	public static bool IsRenderingDelta(HttpContext context)
	{
		if (context != null)
		{
			if (context.Handler is DeltaPage deltaPage)
			{
				return deltaPage.RenderDelta;
			}
			return false;
		}
		return false;
	}

	public static string ConvertRegularURLtoMDSURL(SPWeb web, string fullPath)
	{
		return ConvertRegularURLtoMDSURL(web?.Url, fullPath);
	}

	public static string ConvertRegularURLtoMDSURL(string webUrl, string fullPath)
	{
		if (IsMDSUrl(fullPath))
		{
			return fullPath;
		}
		string result = null;
		if (!string.IsNullOrEmpty(webUrl))
		{
			char[] trimChars = new char[1] { '/' };
			webUrl = webUrl.TrimEnd(trimChars);
		}
		if (webUrl != null && fullPath.StartsWith(webUrl + "/", StringComparison.CurrentCultureIgnoreCase))
		{
			string text = fullPath.Substring(webUrl.Length + 1);
			if (string.IsNullOrEmpty(text))
			{
				text = "/";
			}
			else if ('/' != text[0])
			{
				text = "/" + text;
			}
			result = SPUrlUtility.CombineUrl(webUrl, SPUtility.ContextLayoutsFolder + "/start.aspx#" + text);
		}
		else
		{
			int num = fullPath.IndexOf("://", StringComparison.OrdinalIgnoreCase);
			if (num != -1)
			{
				int num2 = fullPath.IndexOf("/", num + 3, StringComparison.OrdinalIgnoreCase);
				if (num2 != -1)
				{
					string baseUrlPath = fullPath.Substring(0, num2);
					string text2 = fullPath.Substring(num2);
					if (string.IsNullOrEmpty(text2))
					{
						text2 = "/";
					}
					else if ('/' != text2[0])
					{
						text2 = "/" + text2;
					}
					result = SPUrlUtility.CombineUrl(baseUrlPath, SPUtility.ContextLayoutsFolder + "/start.aspx#/" + text2);
				}
			}
		}
		return result;
	}

	public static string ConvertMDSURLtoRegularURL(string mdsPath)
	{
		string result = mdsPath;
		if (!string.IsNullOrEmpty(mdsPath))
		{
			string text = SPUtility.ContextLayoutsFolder + "/start.aspx";
			int num = mdsPath.IndexOf(text, StringComparison.OrdinalIgnoreCase);
			if (num != -1)
			{
				string text2 = mdsPath.Substring(0, num);
				num += text.Length;
				if (mdsPath.Length == num)
				{
					result = text2;
				}
				else if (mdsPath[num] == '#')
				{
					num++;
					if (mdsPath.Length == num)
					{
						result = text2;
					}
					else if (mdsPath.Length >= num + 2 && mdsPath[num] == '/' && mdsPath[num + 1] == '/')
					{
						int num2 = mdsPath.IndexOf("://", StringComparison.OrdinalIgnoreCase);
						if (num2 != -1)
						{
							int num3 = mdsPath.IndexOf("/", num2 + 3, StringComparison.OrdinalIgnoreCase);
							if (num3 != -1)
							{
								string baseUrlPath = mdsPath.Substring(0, num3);
								string additionalNodes = mdsPath.Substring(num + 1);
								result = SPUrlUtility.CombineUrl(baseUrlPath, additionalNodes);
							}
						}
					}
					else if (mdsPath.Length >= num + 1 && mdsPath[num] == '/')
					{
						string additionalNodes2 = mdsPath.Substring(num);
						result = SPUrlUtility.CombineUrl(text2, additionalNodes2);
					}
				}
			}
		}
		return result;
	}

	private static string FindSharePointMPToken(string headerToken)
	{
		if (headerToken != null)
		{
			string[] array = headerToken.Split(',');
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text.StartsWith("SharePointAjaxDelta=", StringComparison.OrdinalIgnoreCase))
				{
					return text.Substring("SharePointAjaxDelta=".Length);
				}
			}
		}
		return null;
	}

	internal static bool IsDeltaRedirectDisabled(HttpContext context)
	{
		if (context != null)
		{
			if (context.Handler is DeltaPage deltaPage)
			{
				return deltaPage.DisableDeltaRedirect;
			}
			return false;
		}
		return false;
	}

	private string GeneratePageModeToken(string mpUrl, string reqUrl)
	{
		string text = GenerateMPTokenFromMasterPageUrl(mpUrl, reqUrl);
		text += GenerateLangToken();
		return text + GenerateAccessModeToken();
	}

	private string GenerateLangToken()
	{
		string text = ':' + Thread.CurrentThread.CurrentUICulture.Name;
		return text + ':' + Thread.CurrentThread.CurrentCulture.Name;
	}

	private string GenerateAccessModeToken()
	{
		SPWeb web = SPContext.Current.Web;
		return ':' + (web.Site.ReadOnly ? "RO" : "RW");
	}

	private string GenerateMPTokenFromMasterPageUrl(string mpUrl, string reqUrl)
	{
		string result = string.Empty;
		if (!string.IsNullOrEmpty(mpUrl))
		{
			SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(HttpContext.Current, allowCreate: true);
			SPVirtualFile webPartPageData = requestData.GetWebPartPageData(HttpContext.Current, mpUrl, throwIfFileNotFound: false);
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			string assemblyVersion = executingAssembly.GetName().Version.ToString();
			string text = GetSideBySideToken();
			if (string.IsNullOrEmpty(text))
			{
				text = FileVersionInfo.GetVersionInfo(executingAssembly.Location).FileVersion;
			}
			SPWeb web = SPContext.Current.Web;
			string serverRelativeUrlFromUrl = web.GetServerRelativeUrlFromUrl(web.Url);
			string webCTag = web.ClientTag.ToString(CultureInfo.CurrentCulture);
			result = CreateMasterPageToken(serverRelativeUrlFromUrl, mpUrl, GetVersionFromVirtualFile(webPartPageData), assemblyVersion, text, webCTag);
		}
		return result;
	}

	public static string GetQuery(Uri uri)
	{
		if (null != uri)
		{
			string query = uri.Query;
			if (!string.IsNullOrEmpty(query))
			{
				query = RemoveDeltaParametersFromQueryString(query.Substring(1));
				if (!string.IsNullOrEmpty(query))
				{
					query = "?" + query;
				}
				return query;
			}
			return string.Empty;
		}
		return string.Empty;
	}

	public static string RemoveDeltaQueryParameters(string strAddress)
	{
		if (!string.IsNullOrEmpty(strAddress))
		{
			int num = strAddress.IndexOf("?", StringComparison.OrdinalIgnoreCase);
			if (num != -1)
			{
				string text = strAddress.Substring(num + 1);
				strAddress = strAddress.Substring(0, num);
				if (!string.IsNullOrEmpty(text))
				{
					text = RemoveDeltaParametersFromQueryString(text);
					if (!string.IsNullOrEmpty(text))
					{
						strAddress = strAddress + "?" + text;
					}
				}
			}
			return strAddress;
		}
		return string.Empty;
	}

	private static string RemoveDeltaParametersFromQueryString(string query)
	{
		if (!string.IsNullOrEmpty(query))
		{
			query = GroupBoardUtility.RemoveQueryString(GroupBoardUtility.RemoveQueryString(query, "AjaxDelta"), "isStartPlt1");
			return query;
		}
		return string.Empty;
	}

	private static string GetRealMasterPageUrl(SPDatabaseFile spvf, Page page)
	{
		SPVirtualPathProvider sPVirtualPathProvider = new SPVirtualPathProvider();
		if (!sPVirtualPathProvider.GetRealMasterPageUrl(page.MasterPageFile, spvf, out var _, out var newRelativePath))
		{
			return page.MasterPageFile;
		}
		return newRelativePath;
	}

	private static string GetVersionFromVirtualFile(SPVirtualFile vf)
	{
		return ((vf is SPDatabaseFile sPDatabaseFile) ? sPDatabaseFile.Version : 0u).ToString(CultureInfo.InvariantCulture);
	}

	private static string GetPathOnly(string pathAndQuery)
	{
		int num = pathAndQuery.IndexOf('?');
		if (num <= 0)
		{
			return pathAndQuery;
		}
		return pathAndQuery.Substring(0, num);
	}

	private static string CreateMasterPageToken(string webUrl, string masterPageUrl, string mpversion, string assemblyVersion, string assemblyFileVersion, string webCTag)
	{
		bool flag = false;
		bool flag2 = false;
		VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
		if (globalSnapshot != null)
		{
			IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IEEdgeMode, new KeyValuePair<string, string>[0]);
			if (expFeature != null && expFeature.Enabled)
			{
				flag = true;
			}
			IExpFeatureToggle expFeature2 = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IEBrowserDetection, new KeyValuePair<string, string>[0]);
			if (expFeature2 != null && expFeature2.Enabled)
			{
				flag2 = true;
			}
		}
		string text = SPEncode.UrlEncodeAsUrl(webUrl, encodeUnicodeCharacters: true).Replace(",", "---") + ':' + SPEncode.UrlEncodeAsUrl(masterPageUrl, encodeUnicodeCharacters: true).Replace(",", "---") + ':' + mpversion + "." + assemblyVersion + "." + assemblyFileVersion + "." + webCTag + "." + SPUtility.EnableCdn.ToString() + "." + SPUtility.CdnPrefix + "." + SPUtility.SideBySideToken + ".Bundle=" + SPUtility.EnableAjaxBundling.ToString() + ".Flags=" + (flag ? "1" : "0") + (flag2 ? "1" : "0") + ".TAG=" + SPUtility.ResourceTag.ToString("D", CultureInfo.InvariantCulture);
		return text.ToUpperInvariant();
	}

	private static MasterPageMatchType GetMatchType(string currentMPToken, string originalMPToken)
	{
		MasterPageMatchType masterPageMatchType = MasterPageMatchType.Invalid;
		if (!string.IsNullOrEmpty(currentMPToken) && !string.IsNullOrEmpty(originalMPToken))
		{
			if (string.Equals(currentMPToken, originalMPToken))
			{
				masterPageMatchType = MasterPageMatchType.FullMatch;
				ULS.SendTraceTag(307846u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "MDSLog: Successful master page match in MDS: Context Page MP (currentMPToken) = ['{0}'], MP supplied by page in URL (originalMPToken) = ['{1}'], Current Request URL = ['{2}']", (!string.IsNullOrEmpty(currentMPToken)) ? currentMPToken : string.Empty, (!string.IsNullOrEmpty(originalMPToken)) ? originalMPToken : string.Empty, SPAlternateUrl.ContextUri.ToString());
			}
			else if (IsErrorPage)
			{
				masterPageMatchType = MasterPageMatchType.ErrorPage;
				ULS.SendTraceTag(307847u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "MDSLog: An error page was detected by MDS: Context Page MP (currentMPToken) = ['{0}'], MP supplied by page in URL (originalMPToken) = ['{1}'], Current Request URL = ['{2}']", (!string.IsNullOrEmpty(currentMPToken)) ? currentMPToken : string.Empty, (!string.IsNullOrEmpty(originalMPToken)) ? originalMPToken : string.Empty, SPAlternateUrl.ContextUri.ToString());
			}
			else
			{
				string[] array = currentMPToken.Split(':');
				string[] array2 = originalMPToken.Split(':');
				if (!string.Equals(array[0], array2[0]))
				{
					masterPageMatchType = MasterPageMatchType.WebMismatch;
					ULS.SendTraceTag(307848u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "MDSLog: MDSFailover: Web page mismatch occurred in MDS: Context Page token (currentMPToken) = ['{0}'], token supplied by page in URL (originalMPToken) = ['{1}'], Current Request URL = ['{2}']", (!string.IsNullOrEmpty(currentMPToken)) ? currentMPToken : string.Empty, (!string.IsNullOrEmpty(originalMPToken)) ? originalMPToken : string.Empty, SPAlternateUrl.ContextUri.ToString());
				}
				else if (!string.Equals(array[1], array2[1]))
				{
					masterPageMatchType = MasterPageMatchType.FileMismatch;
					ULS.SendTraceTag(2110146u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "MDSLog: MDSFailover: Master page mismatch occurred in MDS: Context Page MP (currentMPToken) = ['{0}'], MP supplied by page in URL (originalMPToken) = ['{1}'], Current Request URL = ['{2}']", (!string.IsNullOrEmpty(currentMPToken)) ? currentMPToken : string.Empty, (!string.IsNullOrEmpty(originalMPToken)) ? originalMPToken : string.Empty, SPAlternateUrl.ContextUri.ToString());
				}
				else if (!string.Equals(array[2], array2[2]) || !string.Equals(array[3], array2[3]) || !string.Equals(array[4], array2[4]))
				{
					masterPageMatchType = MasterPageMatchType.VersionMismatch;
					ULS.SendTraceTag(307849u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "MDSLog: Master page version mismatch occurred in MDS: Context Page MP (currentMPToken) = ['{0}'], MP supplied by page in URL (originalMPToken) = ['{1}'], Current Request URL = ['{2}']", (!string.IsNullOrEmpty(currentMPToken)) ? currentMPToken : string.Empty, (!string.IsNullOrEmpty(originalMPToken)) ? originalMPToken : string.Empty, SPAlternateUrl.ContextUri.ToString());
				}
			}
		}
		if (masterPageMatchType == MasterPageMatchType.Invalid)
		{
			ULS.SendTraceTag(139358u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "MDSLog: MDSFailover: Master page or master page token mismatch occurred in MDS: Context Page MP (currentMPToken) = ['{0}'], MP supplied by page in URL (originalMPToken) = ['{1}'], Current Request URL = ['{2}']", (!string.IsNullOrEmpty(currentMPToken)) ? currentMPToken : string.Empty, (!string.IsNullOrEmpty(originalMPToken)) ? originalMPToken : string.Empty, SPAlternateUrl.ContextUri.ToString());
		}
		return masterPageMatchType;
	}

	internal static string DetermineRedirectUrl(HttpContext context, string redirect)
	{
		if (context != null && redirect != null && context.Handler is DeltaPage && "POST" == context.Request.HttpMethod && !SPRequestParameterUtility.HasParameter(context.Request, "AjaxDelta", SPRequestParameterSource.Form) && "1" == SPRequestParameterUtility.GetValue<string>(context.Request, "__MINIMALDOWNLOAD", SPRequestParameterSource.Form) && SPContext.Current != null)
		{
			redirect = ConvertToMDSUrl(redirect);
		}
		return redirect;
	}

	private static string ConvertToMDSUrl(string redirect)
	{
		SPWeb web = SPContext.Current.Web;
		if (web != null && !IsMDSUrl(redirect))
		{
			string text2;
			try
			{
				string text = string.Empty;
				string strUrl = redirect;
				int indexOfQueryOrHashDelimiter = GetIndexOfQueryOrHashDelimiter(redirect);
				if (indexOfQueryOrHashDelimiter > 0)
				{
					text = redirect.Substring(indexOfQueryOrHashDelimiter);
					strUrl = redirect.Substring(0, indexOfQueryOrHashDelimiter);
				}
				text2 = web.GetWebRelativeUrlFromUrl(strUrl);
				if (!string.IsNullOrEmpty(text))
				{
					text2 += text;
				}
			}
			catch (Exception)
			{
				return null;
			}
			if (string.IsNullOrEmpty(text2))
			{
				text2 = "/";
			}
			else if ('/' != text2[0])
			{
				text2 = "/" + text2;
			}
			redirect = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, SPUtility.ContextLayoutsFolder + "/start.aspx#" + text2);
			Uri uri = new Uri(SPAlternateUrl.ContextUri.OriginalString);
			redirect = SPUrlUtility.CombineUrl(new UriBuilder(uri.Scheme, uri.Host, uri.Port).ToString(), redirect);
		}
		return redirect;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void VerifyRenderingInServerForm(Control control)
	{
		if (!RenderDelta)
		{
			base.VerifyRenderingInServerForm(control);
		}
	}

	internal void EncodeDynamicToken(string type, string id, string content)
	{
		DirectOutput.Write(content);
		DirectOutput.Write(DeltaBoundary);
		EncodeString(DeltaOutput, type, id, CurrentID.ToString("D", CultureInfo.InvariantCulture));
	}

	internal static void EncodeString(TextWriter writer, string type, string id, string content)
	{
		if (id == null)
		{
			id = string.Empty;
		}
		if (content == null)
		{
			content = string.Empty;
		}
		writer.Write(content.Length.ToString(CultureInfo.InvariantCulture));
		writer.Write('|');
		writer.Write(type);
		writer.Write('|');
		writer.Write(id);
		writer.Write('|');
		writer.Write(content);
		writer.Write('|');
	}

	private static void CheckScriptTagTweenSpace(string text, int start, int length)
	{
		string text2 = text.Substring(start, length);
		if (text2.Trim().Length != 0)
		{
			throw new InvalidOperationException();
		}
	}

	private void WriteScriptWithTags(string token, string scriptContent)
	{
		int num = 0;
		Match match = ScriptTagRegex.Match(scriptContent, num);
		while (match.Success)
		{
			CheckScriptTagTweenSpace(scriptContent, num, match.Index - num);
			OrderedDictionary orderedDictionary = new OrderedDictionary();
			if (match.Groups["empty"].Captures.Count > 0)
			{
				num = match.Index + match.Length;
			}
			else
			{
				int num2 = match.Index + match.Length;
				int num3 = scriptContent.IndexOf("</script>", num2, StringComparison.OrdinalIgnoreCase);
				if (num3 == -1)
				{
					throw new InvalidOperationException();
				}
				string value = scriptContent.Substring(num2, num3 - num2);
				orderedDictionary.Add("text", value);
				num = num3 + 9;
			}
			CaptureCollection captures = match.Groups["attrname"].Captures;
			CaptureCollection captures2 = match.Groups["attrval"].Captures;
			for (int i = 0; i < captures.Count; i++)
			{
				string key = captures[i].ToString();
				string s = captures2[i].ToString();
				s = HttpUtility.HtmlDecode(s);
				orderedDictionary.Add(key, s);
			}
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			string content = javaScriptSerializer.Serialize(orderedDictionary);
			EncodeDynamicToken(token, "ScriptContentWithTags", content);
			match = ScriptTagRegex.Match(scriptContent, num);
		}
		CheckScriptTagTweenSpace(scriptContent, num, scriptContent.Length - num);
		if (num == 0)
		{
			throw new InvalidOperationException();
		}
	}

	private void RenderActiveScriptBlocks<T>(HtmlTextWriter writer, string token, ReadOnlyCollection<T> scriptRegistrations)
	{
		StringBuilder stringBuilder = new StringBuilder();
		List<T> list = new List<T>();
		ListDictionary listDictionary = new ListDictionary();
		foreach (T scriptRegistration in scriptRegistrations)
		{
			Control control;
			Type type;
			string key;
			if (scriptRegistration is RegisteredScript)
			{
				RegisteredScript registeredScript = scriptRegistration as RegisteredScript;
				control = registeredScript.Control;
				type = registeredScript.Type;
				key = registeredScript.Key;
			}
			else
			{
				RegisteredHeadScript registeredHeadScript = scriptRegistration as RegisteredHeadScript;
				control = registeredHeadScript.Control;
				type = registeredHeadScript.Type;
				key = registeredHeadScript.Key;
			}
			if (IsControlRegistrationActive(control, pageAlwaysActive: true) || control == ScriptManager.GetCurrent(Page))
			{
				ScriptKey key2 = new ScriptKey(type, key);
				if (!listDictionary.Contains(key2))
				{
					list.Add(scriptRegistration);
					listDictionary.Add(key2, scriptRegistration);
				}
			}
		}
		foreach (T item in list)
		{
			bool addScriptTags;
			string url;
			string script;
			if (item is RegisteredScript)
			{
				RegisteredScript registeredScript2 = item as RegisteredScript;
				addScriptTags = registeredScript2.AddScriptTags;
				url = registeredScript2.Url;
				script = registeredScript2.Script;
				_ = registeredScript2.Control;
				_ = registeredScript2.Key;
			}
			else
			{
				RegisteredHeadScript registeredHeadScript2 = item as RegisteredHeadScript;
				addScriptTags = registeredHeadScript2.AddScriptTags;
				url = registeredHeadScript2.Url;
				script = registeredHeadScript2.Script;
				_ = registeredHeadScript2.Control;
				_ = registeredHeadScript2.Key;
			}
			if (string.IsNullOrEmpty(url))
			{
				if (addScriptTags)
				{
					stringBuilder.AppendLine(script);
					continue;
				}
				if (stringBuilder.Length > 0)
				{
					EncodeDynamicToken(token, "ScriptContentNoTags", stringBuilder.ToString());
					stringBuilder.Clear();
				}
				WriteScriptWithTags(token, script);
			}
			else
			{
				if (stringBuilder.Length > 0)
				{
					EncodeDynamicToken(token, "ScriptContentNoTags", stringBuilder.ToString());
					stringBuilder.Clear();
				}
				EncodeString(writer, token, "ScriptPath", url);
			}
		}
		if (stringBuilder.Length > 0)
		{
			EncodeDynamicToken(token, "ScriptContentNoTags", stringBuilder.ToString());
			stringBuilder.Clear();
		}
	}

	private bool IsControlRegistrationActive(Control child, bool pageAlwaysActive)
	{
		if (child == null)
		{
			return true;
		}
		if (pageAlwaysActive)
		{
			Page page = child as Page;
			if (page == Page)
			{
				return true;
			}
		}
		return IsControlInsideAjaxDelta(child, allowKnownControls: true);
	}

	private static bool IsControlInsideAjaxDelta(Control child, bool allowKnownControls)
	{
		while (child != null)
		{
			if (child is AjaxDelta || (allowKnownControls && child is SPWebPartManager))
			{
				return true;
			}
			child = child.Parent;
		}
		return false;
	}

	private static bool VersionsAllowBundle()
	{
		Assembly assembly = new ScriptResourceDefinition().GetType().Assembly;
		FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(assembly.Location);
		string text = versionInfo.FileVersion.ToString();
		int num = text.IndexOf(" ");
		if (-1 == num)
		{
			num = text.Length;
		}
		string input = text.Substring(0, num);
		if (!Version.TryParse(input, out var result) || result > new Version(4, 0, 30319, 36249))
		{
			return false;
		}
		Assembly assembly2 = new HtmlString(string.Empty).GetType().Assembly;
		FileVersionInfo versionInfo2 = FileVersionInfo.GetVersionInfo(assembly2.Location);
		string text2 = versionInfo2.FileVersion.ToString();
		num = text2.IndexOf(" ");
		if (-1 == num)
		{
			num = text2.Length;
		}
		input = text2.Substring(0, num);
		if (!Version.TryParse(input, out result) || result > new Version(4, 0, 30319, 36249))
		{
			return false;
		}
		return true;
	}

	private void AddScriptManagerProxy(ScriptManager scriptManager, string[] pathList, Assembly assembly, string pathBundle)
	{
		ScriptManagerProxy scriptManagerProxy = new ScriptManagerProxy();
		foreach (string name in pathList)
		{
			scriptManagerProxy.CompositeScript.Scripts.Add(new ScriptReference(name, assembly.ToString()));
		}
		scriptManagerProxy.CompositeScript.Path = pathBundle;
		Control parent = scriptManager.Parent;
		if (parent != null)
		{
			int index = parent.Controls.IndexOf(scriptManager);
			parent.Controls.AddAt(index, scriptManagerProxy);
		}
	}

	protected virtual void RegisterDeferredControl()
	{
	}

	protected static bool IsModernScenarioAndSupportsFraming()
	{
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "p");
		if (value == "2" && !SPKillSwitch.IsActivated(PickerFramingKillswitch, "6/22/2017", "Allow framing of Picker scenario."))
		{
			return true;
		}
		if (value == "12" && !SPKillSwitch.IsActivated(ShareFramingKillswitch, "6/22/2017", "Allow framing of Share scenario."))
		{
			return true;
		}
		if (value == "16" && !SPKillSwitch.IsActivated(EmbedFramingKillswitch, "6/22/2017", "Allow framing of Embed scenario."))
		{
			return true;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		if (!SPKillSwitch.IsActivated(AllowFramingKillswitch, "6/22/2017", "Allow pages to override framing behavior.") && ClientAllowsFraming)
		{
			Context.Items[SPRequestModule.AllowFramingFlag] = true;
		}
		if (IsClientRender && !string.IsNullOrEmpty(m_manifestName) && !string.IsNullOrEmpty(m_scenarioName))
		{
			ScriptLink.GetScriptLinks().Clear();
			SPHtmlTag sPHtmlTag = SPUtility.GetSPHtmlTag(Page);
			if (sPHtmlTag != null)
			{
				sPHtmlTag.Controls.Clear();
				IEVersionMetaTag iEVersionMetaTag = new IEVersionMetaTag();
				iEVersionMetaTag.VersionName = "IE=edge";
				sPHtmlTag.Controls.Add(iEVersionMetaTag);
				sPHtmlTag.Controls.Add(new ViewPortMetaTag());
				SPShortcutIcon sPShortcutIcon = new SPShortcutIcon();
				if (SPKillSwitch.IsActivated(addSlashToShortcutIconKillSwitch, "5/11/2017", "Add leading slash to shortcut icon path"))
				{
					sPShortcutIcon.IconUrl = new Uri(SPUtility.ContextLayoutsFolder + "/images/favicon.ico?rev=43", UriKind.Relative);
				}
				else
				{
					sPShortcutIcon.IconUrl = new Uri("/" + SPUtility.ContextLayoutsFolder + "/images/favicon.ico?rev=43", UriKind.Relative);
				}
				sPHtmlTag.Controls.Add(sPShortcutIcon);
				if (RenderScriptLink)
				{
					ScriptLink scriptLink = new ScriptLink();
					scriptLink.NoRenderAxdScripts = true;
					scriptLink.RenderJSLinkScript = HasJSLink;
					sPHtmlTag.Controls.Add(scriptLink);
				}
				if (!SPKillSwitch.IsActivated(changePageContextScriptOrder, "06/17/2016", "inject page context info json before module link scripts to minimize race condition"))
				{
					PageContextInfo.EmitNavigationInfo = true;
					sPHtmlTag.Controls.Add(PageContextInfo);
				}
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.LiteModuleLink) && !SPKillSwitch.IsActivated(s_LiteModuleLinkKillSwitch, "1/12/2018", "lite module link control") && m_manifestName == "SPList")
				{
					LiteModuleLink liteModuleLink = new LiteModuleLink();
					liteModuleLink.ManifestName = m_manifestName;
					liteModuleLink.ScenarioName = m_scenarioName;
					liteModuleLink.Page = Page;
					sPHtmlTag.Controls.Add(liteModuleLink);
					PageCustomActionClientSideComponentIds = GetPageCustomActions();
				}
				else
				{
					ModuleLink moduleLink = new ModuleLink();
					moduleLink.ManifestName = m_manifestName;
					moduleLink.ScenarioName = m_scenarioName;
					moduleLink.Page = Page;
					sPHtmlTag.Controls.Add(moduleLink);
					PageCustomActionClientSideComponentIds = GetPageCustomActions();
				}
				if (string.CompareOrdinal(m_manifestName.ToUpperInvariant(), "SPLIST") == 0 && string.CompareOrdinal(m_scenarioName.ToUpperInvariant(), "SPLIST") == 0)
				{
					ShouldDeferRenderListData = true;
				}
				IsClientRender = true;
				if (string.CompareOrdinal(m_manifestName, "SPList") == 0)
				{
					SPReliabilityMonitorBase.WriteUsageTag(19784918u, "SPList Rendered");
				}
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ListShowSharePointAppBanner) && IsCurrentListTemplateSharePointAppBannerEnabled)
				{
					HtmlControl control = null;
					if (MobileAppBanner.TryGenerateAppleAppBannerControl(HttpContext.Current.Request.Url, out control))
					{
						sPHtmlTag.Controls.Add(control);
					}
					HtmlControl control2 = null;
					if (MobileAppBanner.TryGenerateAndroidAppBannerControl(HttpContext.Current.Request.Url, out control2))
					{
						sPHtmlTag.Controls.Add(control2);
					}
				}
				base.OnInit(e);
				return;
			}
		}
		else if (HttpContext.Current.Items["NU_CheckMobileRedir"] != null && (SPMobileUtility.IsMobilePageRequest(HttpContext.Current, HttpContext.Current.Request.Browser) || (SPTouchAppHelper.IsClientSupportedByTouchApp(HttpContext.Current, SPContext.Current.Web) && !string.IsNullOrEmpty(SPTouchAppHelper.GetTouchAppUrl(SPContext.Current.Web, HttpContext.Current.Request)))))
		{
			ULS.SendTraceTag(18384027u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeltaPage.OnPreRender: Client rendering is not supported. Redirecting back to mobile.");
			HttpContext.Current.Items["NU_CheckMobileRedir"] = "0";
			SPRequestModule.HandleMobilePageRequest(HttpContext.Current);
		}
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ListShowSharePointAppBanner) && IsCurrentListTemplateSharePointAppBannerEnabled)
		{
			MobileAppBanner.InjectMobileAppBanner(Page);
		}
		if (SPUtility.IsCompatibilityLevel15Up && SPUtility.EnableAjaxBundling && CanUseLayoutsBundle)
		{
			ScriptManager current = ScriptManager.GetCurrent(Page);
			if (current != null)
			{
				if (!current.Parent.Controls.IsReadOnly)
				{
					Assembly assembly = new ScriptResourceDefinition().GetType().Assembly;
					Assembly assembly2 = new HtmlString(string.Empty).GetType().Assembly;
					string[] pathList = new string[4] { "MicrosoftAjax.js", "MicrosoftAjaxApplicationServices.js", "MicrosoftAjaxTimer.js", "MicrosoftAjaxWebForms.js" };
					string layoutsUrl = SPHttpUtility.UrlPathEncode(SPUtility.MakeBrowserCacheSafeLayoutsUrl("msajaxbundle.js", GetSideBySideToken(), localizable: false), allowHashParameter: true);
					layoutsUrl = SPUtility.TransformLayoutsUrlToCdnUrlIfAppropriate(layoutsUrl);
					AddScriptManagerProxy(current, pathList, assembly, layoutsUrl);
					string[] pathList2 = new string[9] { "WebForms.js", "WebUIValidation.js", "MenuStandards.js", "Focus.js", "GridView.js", "DetailsView.js", "TreeView.js", "WebParts.js", "Menu.js" };
					string layoutsUrl2 = SPHttpUtility.UrlPathEncode(SPUtility.MakeBrowserCacheSafeLayoutsUrl("msformbundle.js", GetSideBySideToken(), localizable: false), allowHashParameter: true);
					layoutsUrl2 = SPUtility.TransformLayoutsUrlToCdnUrlIfAppropriate(layoutsUrl2);
					AddScriptManagerProxy(current, pathList2, assembly2, layoutsUrl2);
				}
				else
				{
					ULS.SendTraceTag(6115798u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AjaxBundle: Page is read only.");
				}
			}
		}
		InjectIdleSessionActivityMonitorIfNeeded();
		base.OnInit(e);
	}

	private static void EnsureEnvironmentInitialized()
	{
		if (!s_environmentInitilized)
		{
			if (SPUtility.TryGetGridInformation(SPFarm.Local, out var environmentType, out var environmentSubtype, out var _, out var _, out var _))
			{
				s_isProd = string.Equals(environmentType, "DataCenter", StringComparison.OrdinalIgnoreCase) && string.Equals(environmentSubtype, "Prod", StringComparison.OrdinalIgnoreCase);
			}
			s_environmentInitilized = true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		base.OnPreInit(e);
		base.EnableViewStateMac = true;
	}

	protected virtual bool ShouldClientRender(out string manifestName, out string scenarioName)
	{
		manifestName = null;
		scenarioName = null;
		return false;
	}

	protected virtual void RenderDeferredContent(HtmlTextWriter writer)
	{
		if (_deferredRenderControls == null || _deferredRenderControls.Count <= 0)
		{
			return;
		}
		try
		{
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebPartPageFlush", TaggingUtilities.ReserveTag(21878612u), TaggingUtilities.ReserveTag(21878613u), TaggingUtilities.ReserveTag(21878614u)))
			{
				using (new SPMonitoredScope("DeferredControlRenderMonitoredScope", TraceSeverity.High))
				{
					try
					{
						Page.Response.Flush();
						sPReliabilityMonitor.Success();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(21878615u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Web part page flush encountered exception: {0}.", ex.ToString());
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21878616u), ex);
					}
				}
			}
			foreach (IDeferredRender item in _deferredRenderControls.OrderBy((IDeferredRender c) => c.Priority))
			{
				item.PostRender(writer);
				Page.Response.Flush();
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(21878617u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "RenderDeferredContent encountered exception: {0}.", ex2.ToString());
		}
	}

	public virtual void RegisterDeferredRenderControl(IDeferredRender control)
	{
		_deferredRenderControls = _deferredRenderControls ?? new List<IDeferredRender>();
		_deferredRenderControls.Add(control);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (!SPKillSwitch.IsActivated(logLocaleSettingKillswitch, "07/20/2017", "logging MUI") && SPContext.Current != null && SPContext.Current.Web != null)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("uiCultureLCID", Thread.CurrentThread.CurrentUICulture.LCID);
			dictionary.Add("webCultureLCID", SPContext.Current.Web.Language);
			SPUserEngagement.WriteLog("MUISetting", dictionary);
		}
		if (IsClientRender || IsClientRenderBasedContent)
		{
			base.OnPreRender(e);
			return;
		}
		if (IsStartPage)
		{
			ScriptManager.RegisterStartupScript(Page, typeof(DeltaPage), "mpid", "var origMP = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(CurrentMPToken) + "';", addScriptTags: true);
			string sideBySideToken = GetSideBySideToken();
			if (!string.IsNullOrEmpty(sideBySideToken))
			{
				ScriptManager.RegisterStartupScript(Page, typeof(DeltaPage), "SideBySideToken", "var sxsResourcesVersion = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(sideBySideToken) + "';", addScriptTags: true);
			}
		}
		if (RenderDelta)
		{
			HttpContext.Current.Response.ContentType = "text/plain; charset=UTF-8";
			HttpContext.Current.Response.AddHeader("deltaBoundary", DeltaBoundary);
		}
		base.OnPreRender(e);
		bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DisablePrefetch);
		if (RenderDelta)
		{
			Button button = new Button();
			button.ID = "CtlPostFullPageLoad";
			button.Width = default(Unit);
			button.Visible = false;
			Controls.Add(button);
			ScriptManager.RegisterStartupScript(Page, typeof(DeltaPage), "PostFullPageLoad", "function PostFullPageLoad(){" + Page.ClientScript.GetPostBackEventReference(button, "") + ";}", addScriptTags: true);
			if (!flag)
			{
				ScriptManager.RegisterStartupScript(Page, typeof(DeltaPage), "prefetch", "_spPreFetch();", addScriptTags: true);
			}
		}
		if (flag)
		{
			ScriptManager.RegisterStartupScript(Page, typeof(DeltaPage), "prefetch", "SP.SOD.set_prefetch(0);", addScriptTags: true);
		}
	}

	private static bool IsControlMdsCompliant(Control control, bool insideAjaxDelta)
	{
		if (!insideAjaxDelta || IsControlOnWhitelist(control) || IsControlTaggedMdsCompliant(control))
		{
			bool flag = control is AjaxDelta || control is SPWebPartManager;
			foreach (Control control2 in control.Controls)
			{
				if (!IsControlMdsCompliant(control2, flag || insideAjaxDelta))
				{
					return false;
				}
				if (control2 is PageRenderMode { RenderModeType: PageRenderModeType.Standard })
				{
					ULS.SendTraceTag(1361027u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "MDSLog: MDSFailover: A PageRenderMode control is on the page which specifies RenderModeType='Standard', Current Request URL = ['{0}']", SPAlternateUrl.ContextUri.ToString());
					return false;
				}
			}
			return true;
		}
		ULS.SendTraceTag(307850u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "MDSLog: MDSFailover: A control was discovered which does not comply with MDS: Control ID = ['{0}'], Control Type = ['{1}'], Current Request URL = ['{2}']", (control != null) ? control.ID : "<empty>", (control != null) ? control.GetType().ToString() : "<null>", SPAlternateUrl.ContextUri.ToString());
		return false;
	}

	private static bool IsControlOnWhitelist(Control control)
	{
		Type type = control.GetType();
		if (control is UserControl)
		{
			type = type.BaseType;
		}
		if (type.Assembly.Equals(Assembly.GetExecutingAssembly()))
		{
			return true;
		}
		string[] mdsAssemblyWhitelist = MdsAssemblyWhitelist;
		foreach (string a in mdsAssemblyWhitelist)
		{
			if (string.Equals(a, type.Assembly.FullName))
			{
				return true;
			}
		}
		if (!(control is Page))
		{
			return control is MasterPage;
		}
		return true;
	}

	private static bool IsControlTaggedMdsCompliant(Control control)
	{
		bool flag = false;
		Type type = ((control is UserControl) ? control.GetType().BaseType : control.GetType());
		Assembly assembly = Assembly.GetAssembly(type);
		AssemblyName name = assembly.GetName();
		bool inherit = AllowInheritanceForComplianceAttribute(control);
		bool value = false;
		if (_assemblies.TryGetValue(name.FullName, out value))
		{
			if (value)
			{
				flag = true;
			}
			else
			{
				object[] customAttributes = control.GetType().GetCustomAttributes(typeof(MdsCompliantAttribute), inherit);
				if (customAttributes.Length > 0)
				{
					flag = customAttributes[0] is MdsCompliantAttribute mdsCompliantAttribute && mdsCompliantAttribute.IsCompliant;
				}
			}
		}
		else
		{
			object[] customAttributes2 = assembly.GetCustomAttributes(typeof(MdsCompliantAttribute), inherit: false);
			if (customAttributes2.Length > 0)
			{
				flag = customAttributes2[0] is MdsCompliantAttribute mdsCompliantAttribute2 && mdsCompliantAttribute2.IsCompliant;
			}
			_assemblies.TryAdd(name.FullName, flag);
			if (!flag)
			{
				customAttributes2 = control.GetType().GetCustomAttributes(typeof(MdsCompliantAttribute), inherit);
				if (customAttributes2.Length > 0)
				{
					flag = customAttributes2[0] is MdsCompliantAttribute mdsCompliantAttribute3 && mdsCompliantAttribute3.IsCompliant;
				}
			}
		}
		return flag;
	}

	private static bool AllowInheritanceForComplianceAttribute(Control control)
	{
		return control is UserControl;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal void RenderForRenderDelta(HtmlTextWriter writer)
	{
		_directOutput = writer;
		ParserStringWriter parserStringWriter = new ParserStringWriter();
		parserStringWriter.ParseWrites = true;
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(parserStringWriter);
		ParserHtmlTextWriter parserHtmlTextWriter = new ParserHtmlTextWriter(htmlTextWriter);
		Output = htmlTextWriter.InnerWriter;
		if (null == HttpContext.Current.Request.UrlReferrer)
		{
			EncodeString(writer, "fullPageLoadRequired", Page.ClientID, string.Empty);
		}
		else
		{
			string text = HttpContext.Current.Request.UrlReferrer.ToString();
			int num = text.IndexOf('#');
			if (-1 != num)
			{
				text = text.Substring(0, num);
			}
			string urlToEncode = SPUrlUtility.CombineUrl(SPControl.GetContextWeb(Context).Url, SPUtility.ContextLayoutsFolder + "/start.aspx");
			MasterPageMatchType matchType = GetMatchType(CurrentMPToken, OriginalMPToken);
			switch (matchType)
			{
			case MasterPageMatchType.WebMismatch:
			{
				SPWeb web = SPContext.Current.Web;
				if (null != web && SPUtility.IsCompatibilityLevel15Up)
				{
					EncodeString(writer, "pageStartRedirect", string.Empty, SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter: true, encodeUnicodeCharacters: true, rfcCompliant: true));
				}
				else
				{
					EncodeString(writer, "fullPageLoadRequired", Page.ClientID, string.Empty);
				}
				break;
			}
			case MasterPageMatchType.FileMismatch:
				EncodeString(writer, "fileMismatch", Page.ClientID, CurrentMasterPage);
				break;
			case MasterPageMatchType.VersionMismatch:
				EncodeString(writer, "versionMismatch", Page.ClientID, CurrentMPToken);
				break;
			case MasterPageMatchType.Invalid:
				EncodeString(writer, "invalidMaster", Page.ClientID, CurrentMPToken);
				break;
			default:
				if (!IsMdsCompliant)
				{
					EncodeString(writer, "fullPageLoadRequired", Page.ClientID, string.Empty);
				}
				else if (SPControl.IsAccessibilityMode(HttpContext.Current))
				{
					EncodeString(writer, "fullPageLoadRequired", Page.ClientID, string.Empty);
					ULS.SendTraceTag(2111449u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "MDSLog: MDSFailover: Page is in accessibility mode.");
				}
				else
				{
					if (matchType != MasterPageMatchType.FullMatch && matchType != MasterPageMatchType.ErrorPage)
					{
						break;
					}
					if (!string.IsNullOrEmpty(RedirectLocation))
					{
						EncodeString(writer, "pageRedirect", string.Empty, RedirectLocation);
						break;
					}
					StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
					_deltaOutput = new HtmlTextWriter(stringWriter);
					RenderChildren(parserHtmlTextWriter);
					PostChildrenRender = true;
					foreach (Control specialControl in _specialControls)
					{
						specialControl.RenderControl(DirectOutput);
						DirectOutput.Write(DeltaBoundary);
						EncodeString(DeltaOutput, "dynamicScriptBlock", specialControl.ID, CurrentID.ToString("D", CultureInfo.InvariantCulture));
					}
					RenderASPPrivateScripts(parserStringWriter.ToString());
					RenderDeltaPageOutput(DeltaOutput, parserStringWriter, parserHtmlTextWriter);
					writer.Write(stringWriter.ToString());
				}
				break;
			}
		}
		htmlTextWriter.Close();
		parserStringWriter.Close();
		if (!IsStartPage && SPUtility.IsInitialContentForStartPage(HttpContext.Current, requireIsDelta: false))
		{
			base.Response.Cache.SetCacheability(HttpCacheability.Private);
		}
		else
		{
			base.Response.Cache.SetCacheability(HttpCacheability.NoCache);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal void RenderToBase(HtmlTextWriter writer)
	{
		if (!SuppressDelta && SPContext.Current != null)
		{
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					SPWeb web = SPContext.Current.Web;
					bool flag = null != web;
					if ("POST" == HttpContext.Current.Request.HttpMethod && "1" == SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "__MINIMALDOWNLOAD", SPRequestParameterSource.Form))
					{
						SPPageContentManager.RegisterHiddenField(Page, "__MINIMALDOWNLOAD", "1");
					}
					if (flag && web.EnableMinimalDownload && SPUtility.IsCompatibilityLevel15Up)
					{
						SPPageContentManager.RegisterStartupScript(Page, typeof(DeltaPage), "MinimalDownload", "var g_MinimalDownload = true;");
						SPPageContentManager.RegisterStartupScript(Page, typeof(DeltaPage), "WebServerRelativeUrl", "var g_WebServerRelativeUrl = \"" + web.ServerRelativeUrl + "\";");
						ULS.SendTraceTag(307851u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "MDSLog: MDS is currently enabled.");
						RenderExceptionList(Page);
					}
					else
					{
						ULS.SendTraceTag(307852u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "MDSLog: MDS is currently disabled.  web = [{0}], web.EnableMinimalDownload = [{1}], SPUtility.IsCompatibilityLevel15Up = [{2}]", flag ? web.ServerRelativeUrl : "<null>", flag ? web.EnableMinimalDownload.ToString() : "<web null>", flag ? SPUtility.IsCompatibilityLevel15Up.ToString() : "<web null>");
					}
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
		}
		if (IsStartPage)
		{
			RenderAjaxDeltaList();
		}
		base.Render(writer);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (IsClientRender)
		{
			base.Render(writer);
			if (!SPKillSwitch.IsActivated(writeHTMLBody, "06/19/2016", "write empty body element to modern page") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DeferredListData))
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Body);
				writer.RenderEndTag();
			}
			EmitServerRequestDuration(writer);
			return;
		}
		if (!string.IsNullOrEmpty(GetSideBySideToken()))
		{
			SPPageContentManager.RegisterHiddenField(Page, "SideBySideToken", GetSideBySideToken());
		}
		if (RenderDelta)
		{
			RenderForRenderDelta(writer);
		}
		else
		{
			RenderToBase(writer);
		}
		EmitServerRequestDuration(writer);
	}

	internal static void RenderExceptionList(Page page)
	{
		string script = "var _spFullDownloadList = ['closeconnection', 'download', 'signout', 'xlviewer', 'wordviewer', 'wordeditor', 'powerpoint', 'powerpointframe', 'onenote', 'visiowebaccess', 'storefront', 'wopiembedframe', 'wopihiddenframe', 'doc', 'wopiframe', 'appredirect', 'wfstart', 'developertools'];\n";
		SPPageContentManager.RegisterStartupScript(page, typeof(DeltaPage), "ExceptionList", script);
	}

	internal void RenderAjaxDeltaList()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("var g_AjaxDeltaList = [");
		bool flag = true;
		foreach (AjaxDelta ajaxDeltaControl in _ajaxDeltaControls)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append("{id:'");
			stringBuilder.Append(ajaxDeltaControl.ClientID);
			stringBuilder.Append("', container:");
			stringBuilder.Append(ajaxDeltaControl.Container.ToString().ToLower());
			stringBuilder.Append("}");
		}
		stringBuilder.Append("];\n");
		SPPageContentManager.RegisterStartupScript(Page, typeof(DeltaPage), "AjaxDeltaList", stringBuilder.ToString());
	}

	private void EmitServerRequestDuration(HtmlTextWriter writer)
	{
		if (!RenderDelta && !base.IsPostBack && Context.Response != null && Context.Response.ContentType.StartsWith("text/html") && (string.IsNullOrEmpty(Context.Response.Headers["Content-Disposition"]) || !Context.Response.Headers["Content-Disposition"].StartsWith("attachment;")) && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RUMOneServerLatency))
		{
			SPUtility.GetRequestLatency(out var duration, out var iisLatency);
			WriteTelemetryScriptMarkup(writer, new KeyValuePair<string, long>("duration", duration), new KeyValuePair<string, long>("iisLatency", iisLatency));
		}
	}

	private void WriteTelemetryScriptMarkup(HtmlTextWriter writer, params KeyValuePair<string, long>[] telemetries)
	{
		if (writer == null || telemetries.Length <= 0)
		{
			return;
		}
		writer.AddAttribute("type", "text/javascript");
		if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
		{
			CSPHelpers.AddCSPNonceAttribute(writer);
		}
		else
		{
			string value = SPThreadContext.Items[s_CSPKey] as string;
			if (!string.IsNullOrEmpty(value))
			{
				writer.AddAttribute("nonce", value);
			}
		}
		writer.RenderBeginTag(HtmlTextWriterTag.Script);
		for (int i = 0; i < telemetries.Length; i++)
		{
			KeyValuePair<string, long> keyValuePair = telemetries[i];
			writer.Write(string.Format(CultureInfo.InvariantCulture, "var g_{0} = {1};\n", new object[2]
			{
				keyValuePair.Key,
				keyValuePair.Value.ToString(CultureInfo.InvariantCulture)
			}));
		}
		writer.Write("var g_requireJSDone = new Date().getTime();");
		writer.RenderEndTag();
	}

	private static string GetRedirectLocation(string redirectUrl)
	{
		string empty = string.Empty;
		int indexOfQueryOrHashDelimiter = GetIndexOfQueryOrHashDelimiter(redirectUrl);
		string uriString = redirectUrl.Substring(0, indexOfQueryOrHashDelimiter);
		if (Uri.IsWellFormedUriString(uriString, UriKind.Absolute))
		{
			return redirectUrl;
		}
		if (redirectUrl.StartsWith("http:", StringComparison.OrdinalIgnoreCase) || redirectUrl.StartsWith("https:", StringComparison.OrdinalIgnoreCase))
		{
			return redirectUrl;
		}
		if (redirectUrl.Length > 0 && redirectUrl[0] == '/')
		{
			return redirectUrl;
		}
		return SPUrlUtility.CombineUrl(SPUtility.GetUrlDirectory(SPUtility.GetPageUrlPath(HttpContext.Current)), redirectUrl);
	}

	private static int GetIndexOfQueryOrHashDelimiter(string url)
	{
		int num = url.IndexOf("?", StringComparison.Ordinal);
		if (-1 == num)
		{
			num = url.Length;
		}
		int num2 = url.IndexOf("#", StringComparison.Ordinal);
		if (-1 == num2)
		{
			num2 = url.Length;
		}
		return Math.Min(num, num2);
	}

	internal void Redirect(HttpContext context, string redirectUrl, bool fEndResponse)
	{
		context.Response.Clear();
		context.Response.AddHeader("deltaBoundary", DeltaBoundary);
		string redirectLocation = GetRedirectLocation(redirectUrl);
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		EncodeString(stringWriter, "pageRedirect", string.Empty, redirectLocation);
		context.Response.Write(stringWriter.ToString());
		stringWriter.Close();
		if (fEndResponse)
		{
			context.Response.Flush();
			try
			{
				context.Response.End();
			}
			catch (ThreadAbortException)
			{
			}
		}
	}

	internal static bool AttemptMDSRedirect(HttpContext context, string redirectUrl, bool fEndResponse)
	{
		string text = ConvertToMDSUrl(redirectUrl);
		if (!string.IsNullOrEmpty(text))
		{
			context.Response.Clear();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<script type='text/javascript'>");
			stringBuilder.Append("window.location.href = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "';");
			stringBuilder.Append("</script>");
			context.Response.Write(stringBuilder);
			if (fEndResponse)
			{
				context.Response.Flush();
				try
				{
					context.Response.End();
				}
				catch (ThreadAbortException)
				{
				}
			}
			return true;
		}
		return false;
	}

	internal void RenderASPPrivateScripts(string pageText)
	{
		int num = -1;
		int num2 = -1;
		int startIndex = 0;
		do
		{
			num = pageText.IndexOf("<script type=\"text/javascript\">", startIndex, StringComparison.OrdinalIgnoreCase);
			if (-1 == num)
			{
				continue;
			}
			num2 = pageText.IndexOf("</script>", num, StringComparison.OrdinalIgnoreCase);
			if (-1 != num2)
			{
				StringBuilder stringBuilder = new StringBuilder(pageText, num + "<script type=\"text/javascript\">".Length, num2 - (num + "<script type=\"text/javascript\">".Length), 0);
				string text = stringBuilder.ToString();
				if (text.Contains("Sys.WebForms.PageRequestManager._initialize"))
				{
					EncodeDynamicToken("scriptBlock", "ScriptContentNoTags", stringBuilder.Replace("//<![CDATA[", "           ").Replace("//]]>", "     ").ToString());
				}
				else if (text.Contains("Sys.Application.setServerId"))
				{
					EncodeDynamicToken("scriptBlock", "ScriptContentNoTags", stringBuilder.Replace("//<![CDATA[", "           ").Replace("//]]>", "     ").ToString());
				}
				startIndex = num2 + "</script>".Length;
			}
		}
		while (-1 != num && -1 != num2);
		Type type = Page.ClientScript.GetType();
		ArrayList arrayList = (ArrayList)type.InvokeMember("_clientStartupScripts", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField, null, Page.ClientScript, null);
		if (arrayList != null)
		{
			foreach (object item in arrayList)
			{
				Type type2 = item.GetType();
				PropertyInfo property = type2.GetProperty("Item2");
				string text2 = (string)property.GetValue(item, null);
				PropertyInfo property2 = type2.GetProperty("Item3");
				bool flag = (bool)property2.GetValue(item, null);
				if (text2.Contains("WebForm_InitCallback(") || text2.Contains("WebForm_AutoFocus("))
				{
					if (flag)
					{
						EncodeDynamicToken("scriptStartupBlock", "ScriptContentNoTags", text2);
					}
					else
					{
						WriteScriptWithTags("scriptStartupBlock", text2);
					}
				}
			}
		}
		arrayList = (ArrayList)type.InvokeMember("_clientScriptBlocks", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField, null, Page.ClientScript, null);
		if (arrayList == null)
		{
			return;
		}
		foreach (object item2 in arrayList)
		{
			Type type3 = item2.GetType();
			PropertyInfo property3 = type3.GetProperty("Item2");
			string text3 = (string)property3.GetValue(item2, null);
			PropertyInfo property4 = type3.GetProperty("Item3");
			if ((bool)property4.GetValue(item2, null))
			{
				continue;
			}
			num = text3.IndexOf("<script src=\"", StringComparison.OrdinalIgnoreCase);
			if (-1 != num)
			{
				num2 = text3.IndexOf("\"", num + "<script src=\"".Length, StringComparison.OrdinalIgnoreCase);
				if (-1 != num2)
				{
					EncodeString(DeltaOutput, "scriptBlock", "ScriptPath", text3.Substring(num + "<script src=\"".Length, num2 - (num + "<script src=\"".Length)));
				}
			}
		}
	}

	internal void RenderPageTitle(HtmlTextWriter writer)
	{
		if (!string.IsNullOrEmpty(_contentTitle))
		{
			EncodeString(writer, "pageTitle", string.Empty, _contentTitle.Replace("\r", "").Replace("\n", ""));
		}
		else if (Page.Header != null)
		{
			string title = Page.Title;
			if (!string.IsNullOrEmpty(title))
			{
				EncodeString(writer, "pageTitle", string.Empty, title.Replace("\r", "").Replace("\n", ""));
			}
		}
	}

	internal void RenderDeltaPageOutput(HtmlTextWriter writer, ParserStringWriter stringWriter, ParserHtmlTextWriter parserHtmlTextWriter)
	{
		ScriptManager current = ScriptManager.GetCurrent(Page);
		if (parserHtmlTextWriter.FormAction != null)
		{
			string content = SPHttpUtility.UrlPathEncode(parserHtmlTextWriter.FormAction, allowHashParameter: true, encodeUnicodeCharacters: true);
			EncodeString(writer, "formAction", base.Form.ClientID, content);
		}
		if (parserHtmlTextWriter.FormEnctype != null)
		{
			EncodeString(writer, "formEnctype", base.Form.ClientID, parserHtmlTextWriter.FormEnctype);
		}
		string styleSheet = parserHtmlTextWriter.StyleSheet;
		if (!string.IsNullOrEmpty(styleSheet))
		{
			RegisterStyleBlock(styleSheet, ClientID);
		}
		RenderRegisteredStyleBlocks();
		RenderPageTitle(writer);
		string pageUrlPath = SPUtility.GetPageUrlPath(HttpContext.Current);
		EncodeString(writer, "basePath", Page.ClientID, pageUrlPath);
		foreach (KeyValuePair<string, string> hiddenField in stringWriter.HiddenFields)
		{
			EncodeString(writer, "hiddenField", hiddenField.Key, hiddenField.Value);
		}
		ScriptLink.RenderScriptBlockDeltaPage(this, writer, afterUI: false);
		if (current != null)
		{
			RenderScriptRegistrations(writer, current);
		}
		if (_cssLink == null)
		{
			return;
		}
		IEnumerator<CssRegistrationRecord> cssRefEnumerator = _cssLink.GetCssRefEnumerator();
		bool flag = false;
		do
		{
			flag = cssRefEnumerator.MoveNext();
			CssRegistrationRecord current3 = cssRefEnumerator.Current;
			if (current3 != null && IsControlRegistrationActive(current3.Control, pageAlwaysActive: true) && !string.IsNullOrEmpty(current3.ThemedCssReference) && !current3.bDelayLoad)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				string text = (dictionary["href"] = current3.ThemedCssReference);
				if (text != current3.ThemedCssReference)
				{
					dictionary["data-original-href"] = text;
				}
				string content2 = Serializer.Shared.SerializeToJson(dictionary);
				EncodeString(writer, "cssLink", current3.Id, content2);
			}
		}
		while (flag);
	}

	private void InjectIdleSessionActivityMonitorIfNeeded()
	{
	}

	internal void RegisterStyleBlock(string styleBlock, string id)
	{
		if (_deltaPageStyleBlockCollection == null)
		{
			_deltaPageStyleBlockCollection = new List<RegisteredStyleBlock>();
		}
		RegisteredStyleBlock item = new RegisteredStyleBlock(id, styleBlock);
		_deltaPageStyleBlockCollection.Add(item);
	}

	internal void RenderRegisteredStyleBlocks()
	{
		if (_deltaPageStyleBlockCollection == null || _deltaPageStyleBlockCollection.Count <= 0)
		{
			return;
		}
		foreach (RegisteredStyleBlock item in _deltaPageStyleBlockCollection)
		{
			EncodeDynamicToken("styleBlock", item.id, item.content);
		}
	}

	internal void RegisterHeadScriptBlock(Control control, Type type, string key, string script)
	{
		if (_deltaPageHeadScriptCollection == null)
		{
			_deltaPageHeadScriptCollection = new List<RegisteredHeadScript>();
		}
		RegisteredHeadScript item = new RegisteredHeadScript(control, type, key, script);
		_deltaPageHeadScriptCollection.Add(item);
	}

	private void RenderScriptRegistrations(HtmlTextWriter writer, ScriptManager scriptManager)
	{
		if (_deltaPageHeadScriptCollection != null && _deltaPageHeadScriptCollection.Count > 0)
		{
			RenderActiveScriptBlocks(writer, "scriptBlock", _deltaPageHeadScriptCollection.AsReadOnly());
		}
		RenderActiveScriptBlocks(writer, "scriptBlock", scriptManager.GetRegisteredClientScriptBlocks());
		RenderActiveScriptBlocks(writer, "scriptStartupBlock", scriptManager.GetRegisteredStartupScripts());
		foreach (RegisteredScript registeredOnSubmitStatement in scriptManager.GetRegisteredOnSubmitStatements())
		{
			if (IsControlRegistrationActive(registeredOnSubmitStatement.Control, pageAlwaysActive: true))
			{
				EncodeDynamicToken("onSubmit", null, registeredOnSubmitStatement.Script);
			}
		}
		foreach (RegisteredExpandoAttribute registeredExpandoAttribute in scriptManager.GetRegisteredExpandoAttributes())
		{
			if (IsControlRegistrationActive(registeredExpandoAttribute.Control, pageAlwaysActive: true))
			{
				string content = (registeredExpandoAttribute.Encode ? ("\"" + HttpUtility.JavaScriptStringEncode(registeredExpandoAttribute.Value) + "\"") : ((registeredExpandoAttribute.Value == null) ? "null" : ("\"" + registeredExpandoAttribute.Value + "\"")));
				string id = "document.getElementById('" + registeredExpandoAttribute.ControlId + "')['" + registeredExpandoAttribute.Name + "']";
				EncodeDynamicToken("expando", id, content);
			}
		}
		foreach (RegisteredArrayDeclaration registeredArrayDeclaration in scriptManager.GetRegisteredArrayDeclarations())
		{
			if (IsControlRegistrationActive(registeredArrayDeclaration.Control, pageAlwaysActive: true))
			{
				EncodeDynamicToken("arrayDeclaration", registeredArrayDeclaration.Name, registeredArrayDeclaration.Value);
			}
		}
	}

	protected virtual string GetSideBySideToken()
	{
		return SPUtility.SideBySideToken;
	}

	private Guid[] GetPageCustomActions()
	{
		SPWeb sPWeb = ((SPContext.Current == null) ? null : SPContext.Current.Web);
		if (sPWeb == null)
		{
			ULS.SendTraceTag(24262363u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetPageCustomActions(): contextWeb is null");
			return null;
		}
		SPList list = SPContext.Current.List;
		return GetPageCustomActions(sPWeb, list);
	}

	internal static Guid[] GetPageCustomActions(SPWeb web, SPList list)
	{
		if (SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideExtensionTenantCheckKillSwitch, "05/17/2017", "Enable client side extensions via dev tenant") || ((SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CustomActionsInModernPage)) && !SPClientSideFrameworkFlights.IsTenantDevSite()))
		{
			return null;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetPageCustomActions", TaggingUtilities.ReserveTag(22616074u), TaggingUtilities.ReserveTag(22616075u), TaggingUtilities.ReserveTag(22616076u));
		using (new SPMonitoredScope("DeltaPage.GetPageCustomActions", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
		{
			try
			{
				SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
				if (availableProvider != null)
				{
					List<SPCustomActionElement> list2 = availableProvider.QueryForCustomActions(web, list, null, "ClientSideExtension.ApplicationCustomizer", null);
					if (list2 != null && list2.Count > 0)
					{
						HashSet<Guid> hashSet = new HashSet<Guid>();
						foreach (SPCustomActionElement item in list2)
						{
							Guid clientSideComponentId = item.ClientSideComponentId;
							if (clientSideComponentId != Guid.Empty)
							{
								hashSet.Add(clientSideComponentId);
							}
						}
						sPReliabilityMonitor.Success();
						return hashSet.ToArray();
					}
				}
				sPReliabilityMonitor.Success();
				return null;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22616078u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetPageCustomActions encountered exception: {0}.", ex);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22616079u), ex);
				return null;
			}
		}
	}
}
