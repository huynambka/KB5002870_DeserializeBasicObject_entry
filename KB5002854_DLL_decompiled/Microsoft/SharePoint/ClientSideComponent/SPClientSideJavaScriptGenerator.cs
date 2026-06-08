using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Internal.SitePages;
using Microsoft.SharePoint.MicroService;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent;

internal sealed class SPClientSideJavaScriptGenerator : IClientSideJavaScriptGenerator
{
	private const string InlineJavaScript = "\r\n(function(global){{\r\n  var correlationId=\"{0}\",\r\n    handleFailure=function(errorInformation){{{1}}},\r\n    spClientSidePageContext={2};\r\n  var startSpfx = function(spfx) {{\r\n    {5}\r\n    try {{\r\n      global.moduleLoaderPromise=global.spModuleLoader.start(spClientSidePageContext,handleFailure).catch(function(e){{\r\n        handleFailure({{message:\"{3}\",error:e}});\r\n      }});\r\n    }} catch(e) {{\r\n      handleFailure({{message:\"{3}\",error:e}});\r\n    }}\r\n  }}\r\n  if (global.spModuleLoader) {{\r\n    startSpfx(global.spModuleLoader);\r\n  }} else {{\r\n    var spfxAssemblyScriptTag = document.createElement('script');\r\n    spfxAssemblyScriptTag.src = '{6}?' + new Date().getTime();\r\n    spfxAssemblyScriptTag.onload = function() {{\r\n      if (!global.spModuleLoader) {{\r\n        handleFailure({{message:\"{3}\",error:new Error(\"{4}\")}});\r\n        return;\r\n      }} else {{\r\n        startSpfx(global.spModuleLoader);\r\n      }}\r\n    }}\r\n    spfxAssemblyScriptTag.onerror = function(event) {{\r\n      handleFailure({{message:\"{3}\",error:new Error(event.message)}});\r\n    }}\r\n    document.head.appendChild(spfxAssemblyScriptTag); \r\n  }}\r\n}})(window);";

	private const string InlineJavaScript_BeforeRetryAssemblyForIe = "\r\n(function(global){{\r\n  var correlationId=\"{0}\",\r\n    handleFailure=function(errorInformation){{{1}}},\r\n    spClientSidePageContext={2};\r\n  if (!global.spModuleLoader){{\r\n    handleFailure({{message:\"{3}\",error:new Error(\"{4}\")}});\r\n    return;\r\n  }}\r\n  {5}\r\n  try {{\r\n    global.moduleLoaderPromise=global.spModuleLoader.start(spClientSidePageContext,handleFailure).catch(function(e){{\r\n      handleFailure({{message:\"{3}\",error:e}});\r\n    }});\r\n  }}catch(e){{\r\n    handleFailure({{message:\"{3}\",error:e}});\r\n  }}\r\n}})(window);";

	private const string InlineJavaScript_BeforeEmbeddedLegacyPageContext = "\r\n(function(global){{\r\n  var correlationId = \"{0}\";\r\n\r\n  var handleFailure = function(errorInformation) {{\r\n    {1}\r\n  }}\r\n\r\n  {2}\r\n\r\n  var spClientSidePageContext = {3};\r\n\r\n  // Make the legacy page context info available in preloaded context for client side app.\r\n  spClientSidePageContext.spPageContextInfo = _spPageContextInfo;\r\n\r\n  if (!global.spModuleLoader) {{\r\n    handleFailure({{ message: \"{4}\", error: new Error(\"{5}\") }});\r\n    return;\r\n  }}\r\n\r\n  try {{\r\n    global.moduleLoaderPromise = global.spModuleLoader.start(spClientSidePageContext, handleFailure).catch(function(e) {{\r\n      handleFailure({{ message: \"{4}\", error: e }});\r\n    }});\r\n  }} catch (e) {{\r\n    handleFailure({{ message: \"{4}\", error: e }});\r\n  }}\r\n}})(window);";

	private const string CSWPPageConext = "{{\r\n                'clientSideApplicationId': '{0}',\r\n                manifests: {1}\r\n              }}";

	private const string CSWPHostHTMLBodyForeachInstance = "(function cswp_{0}(global) {{\r\n                 if (global.moduleLoaderPromise) {{\r\n                   global.moduleLoaderPromise.then(function(application) {{\r\n                     try {{\r\n                        application.loadWebPart(\"{1}\", \"{2}\", {3}, {4}, {5}, {6}, {7});\r\n                        }}\r\n                     catch (e) {{\r\n                        if (application != null && application.logClientSideWebPartLoadError != null) {{\r\n                          application.logClientSideWebPartLoadError(\"{1}\", \"{8}\");\r\n                          console.error(e);\r\n                        }}\r\n                        else {{\r\n                            console.error(\"{8}\");\r\n                            console.error(e);\r\n                        }}\r\n                      }}\r\n                   }});\r\n                 }}\r\n                 else {{\r\n                   console.error(\"{9}\");\r\n                 }}\r\n               }})(window);";

	private const string CSWPHostHTMLBodyForeachInstanceWithOutLoadWebPart = "(function cswp_{0}(global) {{\r\n                 if (global.moduleLoaderPromise) {{\r\n                   global.moduleLoaderPromise.then(function(application) {{\r\n                     application.loadClientSideWebPart(\"{1}\", {2}, {3}, {4}, {5}, {6}, {7});\r\n                   }});\r\n                 }}\r\n                 else {{\r\n                   console.error('Client side application promise is not loaded.');\r\n                 }}\r\n               }})(window);";

	private const string CSWPHostHTMLBodyForeachInstanceLegacy = "(function cswp_{0}(global) {{\r\n                 if (global.moduleLoaderPromise) {{\r\n                   global.moduleLoaderPromise.then(function(application) {{\r\n                     application.loadClientSideWebPart(\"{1}\", {2}, {3}, {4}, {5}, {6});\r\n                   }});\r\n                 }}\r\n                 else {{\r\n                   console.error('Client side application promise is not loaded.');\r\n                 }}\r\n               }})(window);";

	private const string sitePageContentContext = "{{\r\n                \"DoesUserHaveEditPermission\" : {0},\r\n                \"Content\" : {1}\r\n            }}";

	private const string PerfMarkScriptForModuleLoader = "if (typeof markPerfStage === 'function') {markPerfStage('spModuleLoaderStart');};";

	private const string ConsoleErrorHandler = "    console.error(errorInformation.message);";

	private const string ConsoleErrorHandler_BeforeErrorHandlerClientSide = "    console.error(error);";

	private const string ErrorPageRedirect = "    global.location.href = \"{0}?{1}=\" + correlationId + \"&{2}=\" + encodeURIComponent(errorInformation.message) + \"&{3}=\" + encodeURIComponent(errorInformation.error || '') + \"&{4}=spfx&Workload=\" + encodeURIComponent(\"{5}\") + \"&Name=SpfxLoad\";";

	private const string ErrorPageRedirect_BeforeErrorAspxQos = "    global.location.href = \"{0}?{1}=\" + correlationId + \"&{2}=\" + encodeURIComponent(errorInformation.message) + \"&{3}=\" + encodeURIComponent(errorInformation.error || '') + \"&{4}=spfx\";";

	private const string ErrorPageRedirect_BeforeErrorHandlerClientSide = "    global.location.href = \"{0}?{1}=\" + correlationId + \"&{2}=\" + encodeURIComponent(error) + \"&{3}=spfx\";";

	private const string AuthoringCanvasContentFieldType = "HTML";

	private const string ClientSideApplicationIdKey = "clientSideApplicationId";

	private const string ContextWebInfoKey = "contextWebInfo";

	private const string ComponentManifestsKey = "manifests";

	private const string LegacyPageContextKey = "spPageContextInfo";

	private const string ListKey = "list";

	private const string ListItemKey = "item";

	private const string PageKey = "page";

	private const string UserKey = "user";

	private const string WebKey = "web";

	private const string MonitoringServiceUrlKey = "mgmserviceurl";

	private const string ListItemPropertiesKey = "itemProperties";

	private const string TelemetryVolumeMonitoringServiceName = "completeness";

	private static Regex ComponentIdDivRegex = new Regex("<div\\s+data-sp-componentid[^>]*>\\s*([^<]*)\\s*<\\/div>", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Guid EncodeCSWPHostHTMLBodyForeachInstanceErrorStringsKillSwitch = new Guid("{52cdf91f-b890-41af-a491-6307af755c1b}");

	private static readonly Guid ExposePageContextGeneratorKillSwitch = new Guid("{F5664599-FC0B-4BEB-81EF-B4061A301636}");

	internal static readonly Guid RetryAssemblyForIeKillSwitch = new Guid("{5259EF66-B0BB-421D-BAB4-8BD5F5AA13D4}");

	private static readonly Guid ErrorAspxQosKillSwitch = new Guid("{EE18B98F-5231-4E3E-B172-78A1774A2757}");

	private SPList CurrentList;

	private SPListItem CurrentListItem;

	private IClientSideDevCookie devCookie;

	private IClientSideComponentManifestReader manifestReader;

	private IDictionary<string, SPClientSideComponentManifest> webPartsManifests;

	internal static bool RetryAssemblyForIe => !SPKillSwitch.IsActivated(RetryAssemblyForIeKillSwitch, "2017/11/21", "Retry loading the assembly if IE fails to load it from the cache");

	public IDictionary<string, SPClientSideComponentManifest> WebPartsManifests
	{
		get
		{
			return webPartsManifests;
		}
		set
		{
			webPartsManifests = value;
		}
	}

	internal SPClientSideJavaScriptGenerator(SPList currentList, SPListItem currentListItem, IClientSideDevCookie devCookie = null, IClientSideComponentManifestReader manifestReader = null)
	{
		CurrentList = currentList;
		CurrentListItem = currentListItem;
		this.devCookie = devCookie;
		this.manifestReader = manifestReader ?? new SPClientSideComponentManifestReader();
		WebPartsManifests = new Dictionary<string, SPClientSideComponentManifest>();
	}

	public string GenerateInlineScriptContent(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, bool noRedirectionFlag, CultureInfo culture, string listItemSerializationOption, bool useDebugScript, SPClientSideComponentQueryResultCollection additionalManifests = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string errorHandler = GetErrorHandler(noRedirectionFlag, applicationManifest);
		string text;
		if (!SPKillSwitch.IsActivated(ExposePageContextGeneratorKillSwitch, "2017/10/23", "Expose PageContext generator outside ClientSideFramework dll"))
		{
			SPClientSidePageContextGenerator sPClientSidePageContextGenerator = new SPClientSidePageContextGenerator();
			sPClientSidePageContextGenerator.Initialize(CurrentList, CurrentListItem, WebPartsManifests);
			text = sPClientSidePageContextGenerator.GeneratePageContextJson(applicationManifest, manifests, noRedirectionFlag, culture, listItemSerializationOption, useDebugScript, additionalManifests);
		}
		else
		{
			text = GeneratePageContextJson(applicationManifest, manifests, noRedirectionFlag, culture, listItemSerializationOption, useDebugScript, additionalManifests);
		}
		stringBuilder.AppendLine();
		if (RetryAssemblyForIe)
		{
			SPClientSideAssemblyUrlGenerator sPClientSideAssemblyUrlGenerator = new SPClientSideAssemblyUrlGenerator(manifestReader, devCookie);
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "\r\n(function(global){{\r\n  var correlationId=\"{0}\",\r\n    handleFailure=function(errorInformation){{{1}}},\r\n    spClientSidePageContext={2};\r\n  var startSpfx = function(spfx) {{\r\n    {5}\r\n    try {{\r\n      global.moduleLoaderPromise=global.spModuleLoader.start(spClientSidePageContext,handleFailure).catch(function(e){{\r\n        handleFailure({{message:\"{3}\",error:e}});\r\n      }});\r\n    }} catch(e) {{\r\n      handleFailure({{message:\"{3}\",error:e}});\r\n    }}\r\n  }}\r\n  if (global.spModuleLoader) {{\r\n    startSpfx(global.spModuleLoader);\r\n  }} else {{\r\n    var spfxAssemblyScriptTag = document.createElement('script');\r\n    spfxAssemblyScriptTag.src = '{6}?' + new Date().getTime();\r\n    spfxAssemblyScriptTag.onload = function() {{\r\n      if (!global.spModuleLoader) {{\r\n        handleFailure({{message:\"{3}\",error:new Error(\"{4}\")}});\r\n        return;\r\n      }} else {{\r\n        startSpfx(global.spModuleLoader);\r\n      }}\r\n    }}\r\n    spfxAssemblyScriptTag.onerror = function(event) {{\r\n      handleFailure({{message:\"{3}\",error:new Error(event.message)}});\r\n    }}\r\n    document.head.appendChild(spfxAssemblyScriptTag); \r\n  }}\r\n}})(window);", ULS.CorrelationGet(), errorHandler, text, SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ClientSideApplication_LoaderUserFriendlyError")), SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ClientSideApplication_MissingLoaderError")), "if (typeof markPerfStage === 'function') {markPerfStage('spModuleLoaderStart');};", sPClientSideAssemblyUrlGenerator.GetAssemblyUrl(applicationManifest, culture, useDebugScript)));
		}
		else
		{
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "\r\n(function(global){{\r\n  var correlationId=\"{0}\",\r\n    handleFailure=function(errorInformation){{{1}}},\r\n    spClientSidePageContext={2};\r\n  if (!global.spModuleLoader){{\r\n    handleFailure({{message:\"{3}\",error:new Error(\"{4}\")}});\r\n    return;\r\n  }}\r\n  {5}\r\n  try {{\r\n    global.moduleLoaderPromise=global.spModuleLoader.start(spClientSidePageContext,handleFailure).catch(function(e){{\r\n      handleFailure({{message:\"{3}\",error:e}});\r\n    }});\r\n  }}catch(e){{\r\n    handleFailure({{message:\"{3}\",error:e}});\r\n  }}\r\n}})(window);", ULS.CorrelationGet(), errorHandler, text, SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ClientSideApplication_LoaderUserFriendlyError")), SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ClientSideApplication_MissingLoaderError")), "if (typeof markPerfStage === 'function') {markPerfStage('spModuleLoaderStart');};"));
		}
		return stringBuilder.ToString();
	}

	[Obsolete("Use SPClientSidePageContextGenerator instead")]
	internal string GeneratePageContextJson(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, bool noRedirectionFlag = false, CultureInfo culture = null, string listItemSerializationOption = null, bool useDebugScript = false, SPClientSideComponentQueryResultCollection additionalManifests = null)
	{
		Dictionary<string, string> pageContext = GeneratePageContext(applicationManifest, manifests, noRedirectionFlag, culture, listItemSerializationOption, useDebugScript, additionalManifests);
		return PageContextToJson(pageContext);
	}

	private static string GetErrorHandler(bool noRedirectionFlag, SPClientSideApplicationManifest applicationManifest)
	{
		string scriptLiteralToEncode = null;
		if (!noRedirectionFlag)
		{
			scriptLiteralToEncode = SPUrlUtility.CombineUrl(SPContext.Current.Site.Url, SPUtility.ContextLayoutsFolder, "error.aspx");
		}
		if (!SPKillSwitch.IsActivated(ErrorAspxQosKillSwitch, "2018/1/25", "Send Workload and Name to Error.aspx on load failures"))
		{
			string keyOrValueToEncode = string.Empty;
			if (applicationManifest != null && !string.IsNullOrEmpty(applicationManifest.Alias))
			{
				keyOrValueToEncode = applicationManifest.Alias;
			}
			if (!noRedirectionFlag)
			{
				return string.Format(CultureInfo.InvariantCulture, "    global.location.href = \"{0}?{1}=\" + correlationId + \"&{2}=\" + encodeURIComponent(errorInformation.message) + \"&{3}=\" + encodeURIComponent(errorInformation.error || '') + \"&{4}=spfx&Workload=\" + encodeURIComponent(\"{5}\") + \"&Name=SpfxLoad\";", SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode), SPHttpUtility.UrlKeyValueEncode("ErrorCorrelationId"), SPHttpUtility.UrlKeyValueEncode("ErrorText"), SPHttpUtility.UrlKeyValueEncode("ErrorDetails"), SPHttpUtility.UrlKeyValueEncode("ErrorCategory"), SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode));
			}
			return "    console.error(errorInformation.message);";
		}
		if (!noRedirectionFlag)
		{
			return string.Format(CultureInfo.InvariantCulture, "    global.location.href = \"{0}?{1}=\" + correlationId + \"&{2}=\" + encodeURIComponent(errorInformation.message) + \"&{3}=\" + encodeURIComponent(errorInformation.error || '') + \"&{4}=spfx\";", SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode), SPHttpUtility.UrlKeyValueEncode("ErrorCorrelationId"), SPHttpUtility.UrlKeyValueEncode("ErrorText"), SPHttpUtility.UrlKeyValueEncode("ErrorDetails"), SPHttpUtility.UrlKeyValueEncode("ErrorCategory"));
		}
		return "    console.error(errorInformation.message);";
	}

	internal static string GetComponentManifestsString(SPClientSideApplicationManifest manifest, SPClientSideComponentQueryResultCollection manifests, CultureInfo culture, bool useDebugScript, SPListItem currentListItem, IDictionary<string, SPClientSideComponentManifest> webPartsManifests, SPClientSideComponentQueryResultCollection additionalManifests)
	{
		List<string> values = ((manifests == null) ? PreloadClientSideComponents(manifest, culture, useDebugScript, currentListItem, webPartsManifests, additionalManifests) : GetLocalizedManifestStrings(manifests, culture, useDebugScript));
		return "[" + string.Join(", ", values) + "]";
	}

	internal static string ClientSideWebPartsStaticData(SPClientSideApplicationManifest cswpAppManifest, SPClientSideComponentQueryResultCollection additionalComponents = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string empty = string.Empty;
		SPClientSideDevCookie sPClientSideDevCookie = new SPClientSideDevCookie();
		empty = (sPClientSideDevCookie.IsEmpty ? GetComponentManifestsString(cswpAppManifest, null, CultureInfo.CurrentCulture, useDebugScript: false, null, null, additionalComponents) : GetComponentManifestsString(cswpAppManifest, null, sPClientSideDevCookie.CurrentCulture, sPClientSideDevCookie.UseDebugScripts, null, null, additionalComponents));
		string text = string.Format(CultureInfo.InvariantCulture, "{{\r\n                'clientSideApplicationId': '{0}',\r\n                manifests: {1}\r\n              }}", new object[2] { cswpAppManifest.Id, empty });
		bool noRedirectionFlag = true;
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "\r\n(function(global){{\r\n  var correlationId = \"{0}\";\r\n\r\n  var handleFailure = function(errorInformation) {{\r\n    {1}\r\n  }}\r\n\r\n  {2}\r\n\r\n  var spClientSidePageContext = {3};\r\n\r\n  // Make the legacy page context info available in preloaded context for client side app.\r\n  spClientSidePageContext.spPageContextInfo = _spPageContextInfo;\r\n\r\n  if (!global.spModuleLoader) {{\r\n    handleFailure({{ message: \"{4}\", error: new Error(\"{5}\") }});\r\n    return;\r\n  }}\r\n\r\n  try {{\r\n    global.moduleLoaderPromise = global.spModuleLoader.start(spClientSidePageContext, handleFailure).catch(function(e) {{\r\n      handleFailure({{ message: \"{4}\", error: e }});\r\n    }});\r\n  }} catch (e) {{\r\n    handleFailure({{ message: \"{4}\", error: e }});\r\n  }}\r\n}})(window);", ULS.CorrelationGet(), GetErrorHandler(noRedirectionFlag, cswpAppManifest), SPPageContextInfo.GetPageContextInfoJs(includeODBSettings: false, emitNavigationInfo: false), text, SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ClientSideApplication_LoaderUserFriendlyError")), SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ClientSideApplication_MissingLoaderError"))));
		return stringBuilder.ToString();
	}

	internal static string ClientSideWebPartsPerInstanceData(string webPartInstance, string webPartId, SPClientSideWebPartManifest cswpManifest, string clientSideWebPartData, bool isWebPartEditing, bool isPageEditing, bool isNewWebPart, List<string> links)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = (string.IsNullOrWhiteSpace(clientSideWebPartData) ? "undefined" : ((clientSideWebPartData.IndexOf("{\\\"") == 0) ? ("\"" + clientSideWebPartData + "\"") : JsonConvert.SerializeObject((object)clientSideWebPartData)));
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClassicPageWebPartManifests))
		{
			if (!SPKillSwitch.IsActivated(EncodeCSWPHostHTMLBodyForeachInstanceErrorStringsKillSwitch, "7/28/2017", "Encoding error strings."))
			{
				stringBuilder.Append(string.Format("(function cswp_{0}(global) {{\r\n                 if (global.moduleLoaderPromise) {{\r\n                   global.moduleLoaderPromise.then(function(application) {{\r\n                     try {{\r\n                        application.loadWebPart(\"{1}\", \"{2}\", {3}, {4}, {5}, {6}, {7});\r\n                        }}\r\n                     catch (e) {{\r\n                        if (application != null && application.logClientSideWebPartLoadError != null) {{\r\n                          application.logClientSideWebPartLoadError(\"{1}\", \"{8}\");\r\n                          console.error(e);\r\n                        }}\r\n                        else {{\r\n                            console.error(\"{8}\");\r\n                            console.error(e);\r\n                        }}\r\n                      }}\r\n                   }});\r\n                 }}\r\n                 else {{\r\n                   console.error(\"{9}\");\r\n                 }}\r\n               }})(window);", webPartInstance, webPartId, cswpManifest.Id, text, isWebPartEditing ? "2" : "1", isPageEditing ? "2" : "1", isNewWebPart ? "true" : "false", JsonConvert.SerializeObject((object)links), SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ClientSideApplication_FailedToLoadWebPart")), SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ClientSideApplication_FailedToLoadModuleLoaderPromise"))));
			}
			else
			{
				stringBuilder.Append(string.Format("(function cswp_{0}(global) {{\r\n                 if (global.moduleLoaderPromise) {{\r\n                   global.moduleLoaderPromise.then(function(application) {{\r\n                     try {{\r\n                        application.loadWebPart(\"{1}\", \"{2}\", {3}, {4}, {5}, {6}, {7});\r\n                        }}\r\n                     catch (e) {{\r\n                        if (application != null && application.logClientSideWebPartLoadError != null) {{\r\n                          application.logClientSideWebPartLoadError(\"{1}\", \"{8}\");\r\n                          console.error(e);\r\n                        }}\r\n                        else {{\r\n                            console.error(\"{8}\");\r\n                            console.error(e);\r\n                        }}\r\n                      }}\r\n                   }});\r\n                 }}\r\n                 else {{\r\n                   console.error(\"{9}\");\r\n                 }}\r\n               }})(window);", webPartInstance, webPartId, cswpManifest.Id, text, isWebPartEditing ? "2" : "1", isPageEditing ? "2" : "1", isNewWebPart ? "true" : "false", JsonConvert.SerializeObject((object)links), SPResource.GetString("ClientSideApplication_FailedToLoadWebPart"), SPResource.GetString("ClientSideApplication_FailedToLoadModuleLoaderPromise")));
			}
		}
		else
		{
			string text2 = JsonConvert.SerializeObject((object)cswpManifest);
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatServerLinkFixupOnClassicPagesDisabled))
			{
				stringBuilder.Append(string.Format("(function cswp_{0}(global) {{\r\n                 if (global.moduleLoaderPromise) {{\r\n                   global.moduleLoaderPromise.then(function(application) {{\r\n                     application.loadClientSideWebPart(\"{1}\", {2}, {3}, {4}, {5}, {6}, {7});\r\n                   }});\r\n                 }}\r\n                 else {{\r\n                   console.error('Client side application promise is not loaded.');\r\n                 }}\r\n               }})(window);", webPartInstance, webPartId, text2, text, isWebPartEditing ? "2" : "1", isPageEditing ? "2" : "1", isNewWebPart ? "true" : "false", JsonConvert.SerializeObject((object)links)));
			}
			else
			{
				stringBuilder.Append(string.Format("(function cswp_{0}(global) {{\r\n                 if (global.moduleLoaderPromise) {{\r\n                   global.moduleLoaderPromise.then(function(application) {{\r\n                     application.loadClientSideWebPart(\"{1}\", {2}, {3}, {4}, {5}, {6});\r\n                   }});\r\n                 }}\r\n                 else {{\r\n                   console.error('Client side application promise is not loaded.');\r\n                 }}\r\n               }})(window);", webPartInstance, webPartId, text2, text, isWebPartEditing ? "2" : "1", isPageEditing ? "2" : "1", isNewWebPart ? "true" : "false"));
			}
		}
		return stringBuilder.ToString();
	}

	private static List<string> PreloadClientSideComponents(SPClientSideApplicationManifest manifest, CultureInfo culture, bool useDebugScript, SPListItem currentListItem, IDictionary<string, SPClientSideComponentManifest> webPartsManifests, SPClientSideComponentQueryResultCollection additionalComponents)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		List<string> list = new List<string>();
		SPClientSideComponentManifestReader sPClientSideComponentManifestReader = new SPClientSideComponentManifestReader();
		JsonSerializerSettings val = new JsonSerializerSettings();
		val.DefaultValueHandling = (DefaultValueHandling)1;
		val.NullValueHandling = (NullValueHandling)1;
		JsonSerializerSettings serializerSettings = val;
		HashSet<Guid> hashSet = new HashSet<Guid>();
		HashSet<Guid> hashSet2 = new HashSet<Guid>();
		hashSet.Add(new Guid(manifest.Id));
		if (manifest.PreloadComponents != null && manifest.PreloadComponents.Length > 0)
		{
			hashSet.UnionWith(manifest.PreloadComponents);
		}
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatClientSidePageDataPrefetching))
		{
			UpdatePreloadedClientSideComponentIdsFromContent(hashSet2, currentListItem);
			hashSet.UnionWith(hashSet2);
		}
		else
		{
			UpdatePreloadedClientSideComponentIdsFromContent(hashSet, currentListItem);
		}
		Guid[] array = hashSet.ToArray();
		if ((array != null && array.Length > 0) || additionalComponents != null)
		{
			SPWeb web = ((SPContext.Current != null) ? SPContext.Current.Web : null);
			SPClientSideComponentQueryResultCollection sPClientSideComponentQueryResultCollection;
			if (additionalComponents == null)
			{
				sPClientSideComponentQueryResultCollection = sPClientSideComponentManifestReader.GetClientSideComponentQueryResultCollection(array, web);
			}
			else if (array == null || array.Length == 0)
			{
				sPClientSideComponentQueryResultCollection = additionalComponents;
			}
			else
			{
				bool flag = false;
				List<Guid> list2 = new List<Guid>();
				Guid[] array2 = array;
				foreach (Guid guid in array2)
				{
					if (!additionalComponents.ContainsKey(guid))
					{
						list2.Add(guid);
						flag = true;
					}
				}
				if (flag)
				{
					sPClientSideComponentQueryResultCollection = sPClientSideComponentManifestReader.GetClientSideComponentQueryResultCollection(list2.ToArray(), web);
					sPClientSideComponentQueryResultCollection.Add(additionalComponents.Items);
				}
				else
				{
					sPClientSideComponentQueryResultCollection = additionalComponents;
				}
			}
			foreach (SPClientSideComponentQueryResult item in sPClientSideComponentQueryResultCollection.Items)
			{
				SPClientSideComponentQueryResult sPClientSideComponentQueryResult = item;
				if (item.Status != SPClientSideQueryStatus.Success)
				{
					ULS.SendTraceTag(22062219u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientSideJavaScriptGenerator::PreloadClientSideComponents: component not loaded. componentId = {0}", item.Id);
					continue;
				}
				string localizedManifest = GetLocalizedManifest(sPClientSideComponentQueryResult, sPClientSideComponentQueryResult.IdGuid, culture, useDebugScript, serializerSettings);
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatClientSidePageDataPrefetching) && webPartsManifests != null && !string.IsNullOrWhiteSpace(sPClientSideComponentQueryResult.ManifestObject.Alias) && !webPartsManifests.ContainsKey(sPClientSideComponentQueryResult.ManifestObject.Alias) && sPClientSideComponentQueryResult.ComponentType == SPClientSideComponentType.WebPart && hashSet2.Contains(sPClientSideComponentQueryResult.IdGuid))
				{
					webPartsManifests.Add(sPClientSideComponentQueryResult.ManifestObject.Alias, sPClientSideComponentQueryResult.ManifestObject);
				}
				if (!string.IsNullOrEmpty(localizedManifest))
				{
					list.Add(localizedManifest);
				}
			}
		}
		return list;
	}

	private static List<string> GetLocalizedManifestStrings(SPClientSideComponentQueryResultCollection manifests, CultureInfo culture, bool useDebugScript)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		List<string> list = new List<string>();
		if (manifests != null && manifests.Count > 0)
		{
			JsonSerializerSettings val = new JsonSerializerSettings();
			val.DefaultValueHandling = (DefaultValueHandling)1;
			val.NullValueHandling = (NullValueHandling)1;
			JsonSerializerSettings serializerSettings = val;
			foreach (SPClientSideComponentQueryResult item in manifests.Items)
			{
				if (item.Status != SPClientSideQueryStatus.Success)
				{
					ULS.SendTraceTag(22070033u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideJavaScriptGenerator.GetLocalizedManifestStrings] Component not loaded. componentId = {0}", item.Id);
					continue;
				}
				string localizedManifest = GetLocalizedManifest(item, item.IdGuid, culture, useDebugScript, serializerSettings);
				if (!string.IsNullOrEmpty(localizedManifest))
				{
					list.Add(localizedManifest);
				}
			}
		}
		return list;
	}

	private static string GetLocalizedManifest(SPClientSideComponentQueryResult qr, Guid componentId, CultureInfo culture, bool useDebugScript, JsonSerializerSettings serializerSettings)
	{
		string result = null;
		if (IsQueryResultValid(qr, componentId))
		{
			if (qr.ManifestObject.ComponentType == SPClientSideComponentType.Application)
			{
				SPClientSideApplicationManifest localizedApplicationManifest = LocalizedManifestHelper.GetLocalizedApplicationManifest(qr.ManifestObject as SPClientSideApplicationManifest, culture, useDebugScript);
				result = JsonConvert.SerializeObject((object)localizedApplicationManifest, (Formatting)0, serializerSettings);
			}
			else if (qr.ManifestObject.ComponentType == SPClientSideComponentType.WebPart)
			{
				SPClientSideWebPartManifest localizedWebPartManifest = LocalizedManifestHelper.GetLocalizedWebPartManifest(qr.ManifestObject as SPClientSideWebPartManifest, culture, useDebugScript);
				result = JsonConvert.SerializeObject((object)localizedWebPartManifest, (Formatting)0, serializerSettings);
			}
			else if (qr.ManifestObject.ComponentType == SPClientSideComponentType.Library)
			{
				SPClientSideComponentManifest localizedComponentManifest = LocalizedManifestHelper.GetLocalizedComponentManifest(qr.ManifestObject, culture, useDebugScript);
				result = JsonConvert.SerializeObject((object)localizedComponentManifest, (Formatting)0, serializerSettings);
			}
			else if (qr.ManifestObject.ComponentType == SPClientSideComponentType.Extension)
			{
				SPClientSideExtensionManifest sPClientSideExtensionManifest = LocalizedManifestHelper.GetLocalizedComponentManifest(qr.ManifestObject, culture, useDebugScript) as SPClientSideExtensionManifest;
				result = JsonConvert.SerializeObject((object)sPClientSideExtensionManifest, (Formatting)0, serializerSettings);
			}
			else
			{
				ULS.SendTraceTag(19489048u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientSideJavaScriptGenerator::PreloadClientSideComponents: Component manifest has invalid ComponentType = {0}, ComponentId = {1}, Manifest = {2}", qr.ManifestObject.ComponentType, componentId.ToString(), qr.Manifest);
			}
		}
		return result;
	}

	private static bool IsQueryResultValid(SPClientSideComponentQueryResult qr, Guid componentId)
	{
		bool result = true;
		if (qr == null)
		{
			ULS.SendTraceTag(19489047u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientSideJavaScriptGenerator::PreloadClientSideComponents: Component manifest not found. componentId = {0}", componentId.ToString());
			result = false;
		}
		else if (qr.Status != SPClientSideQueryStatus.Success)
		{
			ULS.SendTraceTag(20067227u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientSideJavaScriptGenerator::PreloadClientSideComponents: Component manifest doesn't have status Success. componentId = {0}, status = {1}", componentId.ToString(), qr.Status);
			result = false;
		}
		else if (qr.ManifestObject == null)
		{
			ULS.SendTraceTag(20067228u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientSideJavaScriptGenerator::PreloadClientSideComponents: Component manifest object is null. componentId = {0}", componentId.ToString());
			result = false;
		}
		return result;
	}

	[Obsolete("Replaced with RacerClientSidePageGenerator.GetComponentIdsFromCanvasContent")]
	internal static void UpdatePreloadedClientSideComponentIdsFromContent(HashSet<Guid> componentIds, SPListItem currentListItem, IList<Guid> allWebpartManifestIds = null)
	{
		if (currentListItem == null)
		{
			ULS.SendTraceTag(19435914u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPClientJavaScriptGenerator::UpdatePreloadedClientSideComponentIdsFromContent: Current list item is null.");
			return;
		}
		foreach (SPField field in currentListItem.Fields)
		{
			if (!(field.TypeAsString == "HTML"))
			{
				continue;
			}
			using (new SPMonitoredScope("LoadCanvasContentComponents"))
			{
				string text = currentListItem[field.Id] as string;
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				foreach (Match item in ComponentIdDivRegex.Matches(text))
				{
					if (Guid.TryParse(item.Groups[1].ToString(), out var result))
					{
						componentIds.Add(result);
						allWebpartManifestIds?.Add(result);
					}
					else
					{
						ULS.SendTraceTag(19435915u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Cannot parse {0} as Guid.", new object[1] { item.Groups[1].ToString() }));
					}
				}
			}
		}
	}

	[Obsolete("Use SPClientSidePageContextGenerator instead")]
	private Dictionary<string, string> GeneratePageContext(SPClientSideApplicationManifest pageManifest, string listItemSerializationOption)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		SPClientSideApplicationPreloadOptions preloadOptions = pageManifest.PreloadOptions;
		AddPreloadPropertiesInContextDict(dictionary, preloadOptions, listItemSerializationOption);
		dictionary.Add("clientSideApplicationId", "\"" + pageManifest.Id.ToString() + "\"");
		dictionary.Add("contextWebInfo", JsonUtility.SerializeToJson(SPWeb.GetContextWebInformation()));
		if (SPClientSideFrameworkFlights.IsCustomActionsInModernPageEnabled())
		{
			dictionary.Add("customActions", SPClientSideCustomActions.GetPageCustomActionsAsJson());
		}
		bool emitNavigationInfo = pageManifest != null && pageManifest.PreloadOptions != null && pageManifest.PreloadOptions.ShouldPreloadQuickLaunch;
		StringBuilder stringBuilder = new StringBuilder(6857);
		SPPageContextInfo.GetPageContextInfoJson(stringBuilder, includeODBSettings: false, emitNavigationInfo, -1);
		dictionary.Add("spPageContextInfo", stringBuilder.ToString());
		return dictionary;
	}

	[Obsolete("Use SPClientSidePageContextGenerator instead")]
	private Dictionary<string, string> GeneratePageContext(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, bool noRedirectionFlag, CultureInfo culture, string listItemSerializationOption, bool useDebugScript, SPClientSideComponentQueryResultCollection additionalManifests = null)
	{
		if (applicationManifest != null && applicationManifest.PreloadOptions != null)
		{
			_ = applicationManifest.PreloadOptions.ShouldPreloadQuickLaunch;
		}
		if (applicationManifest != null && applicationManifest.PreloadOptions != null)
		{
			_ = applicationManifest.PreloadOptions.ShouldPreloadPerfData;
		}
		bool flag = true;
		Dictionary<string, string> dictionary = GeneratePageContext(applicationManifest, listItemSerializationOption);
		string componentManifestsString = GetComponentManifestsString(applicationManifest, manifests, culture, useDebugScript, CurrentListItem, WebPartsManifests, additionalManifests);
		dictionary.Add("manifests", componentManifestsString);
		if (flag)
		{
			SPRequestUsageEntry sPRequestUsageEntry = SPClientSideComponentMetricCollector.CollectPerformanceMonitorInfo();
			if (sPRequestUsageEntry != null)
			{
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
				dictionary2.Add("IisLatency", sPRequestUsageEntry.IisLatency.ToString());
				dictionary2.Add("spRequestDuration", sPRequestUsageEntry.Duration.ToString(CultureInfo.InvariantCulture));
				dictionary2.Add("QueryCount", sPRequestUsageEntry.QueryCount.ToString(CultureInfo.InvariantCulture));
				dictionary2.Add("QueryDuration", sPRequestUsageEntry.QueryDurationSum.ToString(CultureInfo.InvariantCulture));
				dictionary2.Add("CPUDuration", sPRequestUsageEntry.CPUDuration.ToString(CultureInfo.InvariantCulture));
				dictionary2.Add("ClaimsAuthenticationTime", sPRequestUsageEntry.ClaimsAuthenticationTime.ToString(CultureInfo.InvariantCulture));
				dictionary2.Add("ClaimsAuthenticationTimeType", sPRequestUsageEntry.ClaimsAuthenticationTimeType.ToString());
				dictionary2.Add("Network-WindowScaleOption", sPRequestUsageEntry.WindowScaleOption.ToString(CultureInfo.InvariantCulture));
				dictionary2.Add("Network-PacketRetransmitCount", sPRequestUsageEntry.PacketRetransmitCount.ToString(CultureInfo.InvariantCulture));
				dictionary2.Add("Network-SmoothedRoundTripTime", sPRequestUsageEntry.SmoothedRoundTripTime.ToString(CultureInfo.InvariantCulture));
				dictionary.Add("perf", JsonUtility.SerializeToJson(dictionary2));
			}
		}
		return dictionary;
	}

	[Obsolete("Use SPClientSidePageContextGenerator instead")]
	private void AddPreloadPropertiesInContextDict(Dictionary<string, string> pageContext, SPClientSideApplicationPreloadOptions preloadOptions, string listItemSerializationOption)
	{
		SPWeb sPWeb = ((CurrentListItem != null) ? CurrentListItem.Web : ((SPContext.Current != null) ? SPContext.Current.Web : null));
		if (sPWeb == null)
		{
			return;
		}
		using (new SPMonitoredScope("SPClientSidePageManager.PreloadPropertiesInContextDict", 10u, new SPSqlQueryCounter()))
		{
			SPUser currentUser = sPWeb.CurrentUser;
			if (preloadOptions.ShouldPreloadUser && currentUser != null)
			{
				pageContext.Add("user", SerializeToODataJson(currentUser, sPWeb.Url));
			}
			if (preloadOptions.ShouldPreloadWeb)
			{
				pageContext.Add("web", SerializeToODataJson(sPWeb, sPWeb.Url));
			}
			if (preloadOptions.ShouldPreloadList && CurrentList != null)
			{
				pageContext.Add("list", SerializeToODataJson(CurrentList, sPWeb.Url));
			}
			if (!preloadOptions.ShouldPreloadItem || CurrentListItem == null)
			{
				return;
			}
			if (SPClientSideFrameworkFlights.IsClientSideAllFlightsEnabled() || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatListItemSerializationOption))
			{
				string options = ((!string.IsNullOrEmpty(listItemSerializationOption)) ? listItemSerializationOption : preloadOptions.PreloadListItemQueryOption);
				pageContext.Add("item", SerializeToODataJson(CurrentListItem, sPWeb.Url, options));
			}
			else
			{
				pageContext.Add("item", SerializeToODataJson(CurrentListItem, sPWeb.Url));
			}
			if (preloadOptions.PreloadListItemProperties != null)
			{
				Dictionary<string, string> properties = new Dictionary<string, string>();
				Array.ForEach(preloadOptions.PreloadListItemProperties, delegate(string propertyName)
				{
					if (CurrentListItem.Properties.ContainsKey(propertyName))
					{
						properties.Add(propertyName, CurrentListItem.Properties[propertyName].ToString());
					}
				});
				pageContext.Add("itemProperties", JsonUtility.SerializeToJson(properties));
			}
			SitePageContent sitePageContent = null;
			SitePageContentBuilder.TryBuildSitePageContent(CurrentListItem, out sitePageContent);
			string text = JsonConvert.SerializeObject((object)sitePageContent);
			text = (string.IsNullOrEmpty(text) ? "undefined" : text.Replace("<", "\\u003c").Replace(">", "\\u003e"));
			pageContext.Add("page", string.Format(CultureInfo.InvariantCulture, "{{\r\n                \"DoesUserHaveEditPermission\" : {0},\r\n                \"Content\" : {1}\r\n            }}", new object[2]
			{
				JsonUtility.SerializeToJson(CurrentListItem.DoesUserHavePermissions(SPBasePermissions.EditListItems)),
				text
			}));
		}
	}

	[Obsolete("Use SPClientSidePageContextGenerator instead")]
	private static string SerializeToODataJson(object value, string currentWebUrl, string options = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (TextWriter writer = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
		{
			Uri baseUri = new Uri(SPUrlUtility.CombineUrl(currentWebUrl, "_api"));
			if (options != null)
			{
				ODataSerializationOptions oDataSerializationOptions = new ODataSerializationOptions();
				oDataSerializationOptions.Query = options;
				JsonUtility.SerializeToODataJson(value, ODataProtocolVersion.V4, baseUri, writer, oDataSerializationOptions);
			}
			else
			{
				JsonUtility.SerializeToODataJson(value, ODataProtocolVersion.V4, baseUri, writer);
			}
		}
		if (stringBuilder.Length != 0)
		{
			return stringBuilder.ToString().Replace("<", "\\u003c").Replace(">", "\\u003e");
		}
		return "undefined";
	}

	[Obsolete("Use SPClientSidePageContextGenerator instead")]
	private string PageContextToJson(Dictionary<string, string> pageContext)
	{
		IEnumerable<string> values = pageContext.Select((KeyValuePair<string, string> d) => string.Format(CultureInfo.InvariantCulture, "\"{0}\" : {1}", new object[2] { d.Key, d.Value }));
		return "{ \r\n\r\n" + string.Join(",\r\n\r\n", values) + "\r\n}";
	}

	[Obsolete("Use SPClientSidePageContextGenerator instead")]
	private string GetMicroServiceEndpointUrl()
	{
		try
		{
			List<string> serviceEndpointUrl = MicroServiceUtilities.GetServiceEndpointUrl("completeness");
			if (serviceEndpointUrl == null || serviceEndpointUrl.Count <= 0)
			{
				return string.Empty;
			}
			return serviceEndpointUrl[0];
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(24967049u, ULSCat.msoulscat_WSS_General, ex, "Failed to retrieve the Data Completeness Micorservice URL.");
			return string.Empty;
		}
	}
}
