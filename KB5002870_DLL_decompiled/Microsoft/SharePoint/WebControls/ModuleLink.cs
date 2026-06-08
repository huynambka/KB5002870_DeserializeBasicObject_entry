using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ClientCallableType(Name = "ModuleLink", ServerTypeId = "{6585CBBD-FB91-45E7-B687-08D8CD8FF94C}", IsBeta = true)]
[NonVisualControl]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ModuleLink : BaseModuleLink, IDeferredRenderWithControlledFlush, IDeferredRender, IModuleLinkForCSP
{
	private const string RequireJsConfigScriptBlockKey = "RequireJsConfig";

	private const string RequireJsConfigScriptBlockFormat = "require.config({{paths:{0},bundles:{1},shim:{2},deps:{3},baseUrl:\"{4}\",waitSeconds:0,enforceDefine:true}});";

	private const string LoaderContextScriptBlockKey = "ModuleLinkContext";

	private const string RequireScriptName = "require";

	private static readonly string[] ModuleLinkCacheAllowedScenarios = new string[2] { "SPList", "ODBOneDrive" };

	private static readonly Guid enableScriptPreload = new Guid("9AAF64C3-8ACF-4547-BDE4-F6EB1488885F");

	private static readonly Guid s_ModuleLinkDataCacheKillSwitchId = new Guid("DCCF1B32-DAEE-4645-BBF2-F3CBAF5A7F84");

	internal static readonly Guid s_ModulePathMappingKillSwitchId = new Guid("B1C4F535-DD03-4C97-B520-F983BBBCBB71");

	private string requireJsConfigScriptBlock = string.Empty;

	private string moduleNameMappingJSONString;

	private List<string> parallelDownloadScripts;

	internal static Guid KILLSWITCH_FILTERED_SCHEMA_V2 = new Guid("DA5C5FFB-CD2A-4C39-9D17-6FE1BC4719E5");

	private static readonly Guid useCultureNameForLocalManifests = new Guid("C0022A12-6D19-4277-9DA7-EF61B16CFECC");

	public DeferredRenderPriority Priority => DeferredRenderPriority.High;

	internal static bool ModuleLinkDataCacheEnabled
	{
		get
		{
			if (!SPKillSwitch.IsActivated(s_ModuleLinkDataCacheKillSwitchId, "1/20/2016", "Module Link Data Cache"))
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ModuleLinkDataCache);
			}
			return false;
		}
	}

	public bool SkipFlush()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		using (new SPMonitoredScope("ModuleLink Control PreRender", TraceSeverity.High))
		{
			base.OnPreRender(e);
			if (Page == null)
			{
				return;
			}
			LoadManifest();
			if (Page.Form != null)
			{
				ULS.SendTraceTag(6890688u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ModuleLink is rendering on '{0}' using the ASP.NET ScriptManager", base.PageUri);
				ScriptLink.Register(Page, "require.js", localizable: false);
				SPPageContentManager.RegisterStartupScript(this, typeof(ModuleLink), "RequireJsConfig" + ClientID, requireJsConfigScriptBlock);
				if (!string.IsNullOrEmpty(loaderContextScriptBlock))
				{
					SPPageContentManager.RegisterStartupScript(this, typeof(ModuleLink), "ModuleLinkContext" + ClientID, loaderContextScriptBlock);
				}
			}
		}
	}

	protected override void LoadManifest()
	{
		ULS.SendTraceTag(7341642u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ModuleLink is attempting to load the resource manifest named '{0}' on the page '{1}'", base.ManifestName, base.PageUri);
		bool usingRedirectCookie = SPBaseManifest.UsingRedirectCookie;
		bool isLocalManifest;
		SPResourceManifest resourceManifest = SPResourceManifest.GetResourceManifest(base.ManifestName, out isLocalManifest, base.BypassManifestCache);
		string culture = string.Empty;
		bool flag = ModuleLinkDataCacheEnabled && Array.Exists(ModuleLinkCacheAllowedScenarios, (string scenarioName) => string.Equals(scenarioName, base.ScenarioName, StringComparison.OrdinalIgnoreCase));
		ModuleLinkCacheValue moduleLinkCacheValue = null;
		if (flag && !usingRedirectCookie)
		{
			culture = resourceManifest.GetCulture(isLocalManifest) ?? string.Empty;
			baseUrl = resourceManifest.DefaultBaseUri.ToString();
			moduleLinkCacheValue = ModuleLinkResultCache.Instance.GetData(base.ManifestName, resourceManifest.BuildNumber, baseUrl, culture, resourceManifest.CurrentResourcesVersion);
		}
		if (moduleLinkCacheValue != null)
		{
			requireJsConfigScriptBlock = moduleLinkCacheValue.RequireJsConfigScriptBlock;
			parallelDownloadScripts = moduleLinkCacheValue.ParallelDownloadScripts;
			loaderContextScriptBlock = moduleLinkCacheValue.LoaderContextScriptBlock;
			moduleNameMappingJSONString = moduleLinkCacheValue.ModuleNameMappingJSONString;
			requirePath = moduleLinkCacheValue.RequirePath;
			return;
		}
		requireJsConfigScriptBlock = GetRequireJsScriptBlock(resourceManifest, isLocalManifest, out baseUrl, out requirePath, out parallelDownloadScripts, base.ScenarioName);
		loaderContextScriptBlock = BaseModuleLink.GetLoaderContextScriptBlock(resourceManifest, base.ManifestName, base.ScenarioName, SPBaseManifest.UsingRedirectCookie);
		if (!SPKillSwitch.IsActivated(s_ModulePathMappingKillSwitchId, "12/06/2017", "Module Link - ModulePathMapping"))
		{
			moduleNameMappingJSONString = ((resourceManifest.CurrentResources.ModuleNameMapping == null) ? null : JsonConvert.SerializeObject((object)resourceManifest.CurrentResources.ModuleNameMapping));
		}
		if (flag && !usingRedirectCookie)
		{
			ModuleLinkCacheValue moduleLinkCacheValue2 = new ModuleLinkCacheValue();
			moduleLinkCacheValue2.LoaderContextScriptBlock = loaderContextScriptBlock;
			moduleLinkCacheValue2.ParallelDownloadScripts = parallelDownloadScripts;
			moduleLinkCacheValue2.RequireJsConfigScriptBlock = requireJsConfigScriptBlock;
			moduleLinkCacheValue2.RequirePath = requirePath;
			moduleLinkCacheValue2.ModuleNameMappingJSONString = moduleNameMappingJSONString;
			ModuleLinkResultCache.Instance.UpdateData(base.ManifestName, resourceManifest.BuildNumber, baseUrl, culture, resourceManifest.CurrentResourcesVersion, moduleLinkCacheValue2);
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		using (SPControl.NewSPMonitoredScope("ModuleLink Control Render"))
		{
			base.Render(writer);
			if (Page.Form != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext) && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SiteHubNext))
			{
				return;
			}
			ULS.SendTraceTag(6890689u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ModuleLink is rendering inline on the '{0}' page because no ASP.NET Form is available.", base.PageUri);
			RenderPreconnectLink(writer);
			writer.AddAttribute("type", "text/javascript");
			if (!string.IsNullOrEmpty(base.CSPNonce))
			{
				writer.AddAttribute("nonce", base.CSPNonce);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Script);
			writer.Write("var g_responseEnd = new Date().getTime();");
			writer.Write("window['FabricConfig'] = { fontBaseUrl: ''};");
			writer.RenderEndTag();
			if (!SPKillSwitch.IsActivated(s_ModulePathMappingKillSwitchId, "12/06/2017", "Module Link - ModulePathMapping"))
			{
				RenderModuleNameMapping(writer);
			}
			writer.AddAttribute("type", "text/javascript");
			writer.AddAttribute("src", GetRequireJSPath());
			writer.RenderBeginTag("script");
			writer.RenderEndTag();
			if (!SPKillSwitch.IsActivated(enableScriptPreload, "04/02/2018", "Module Link - Enable script preload for SPList") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListScriptParallelDownload) && parallelDownloadScripts != null)
			{
				foreach (string parallelDownloadScript in parallelDownloadScripts)
				{
					if (!string.IsNullOrEmpty(parallelDownloadScript))
					{
						writer.AddAttribute("href", SPUrlUtility.CombineUrl(baseUrl, parallelDownloadScript));
						writer.AddAttribute("rel", "preload");
						writer.AddAttribute("as", "script");
						writer.RenderBeginTag("link");
						writer.RenderEndTag();
					}
				}
			}
			writer.AddAttribute("type", "text/javascript");
			writer.AddAttribute("id", "requireConfig");
			if (!string.IsNullOrEmpty(base.CSPNonce))
			{
				writer.AddAttribute("nonce", base.CSPNonce);
			}
			writer.RenderBeginTag("script");
			writer.Write(requireJsConfigScriptBlock);
			writer.RenderEndTag();
			if (!string.IsNullOrEmpty(loaderContextScriptBlock))
			{
				writer.AddAttribute("type", "text/javascript");
				if (!string.IsNullOrEmpty(base.CSPNonce))
				{
					writer.AddAttribute("nonce", base.CSPNonce);
				}
				writer.RenderBeginTag("script");
				writer.Write(loaderContextScriptBlock);
				writer.RenderEndTag();
			}
		}
	}

	public void PostRender(HtmlTextWriter writer)
	{
		OnPreRender(null);
		RenderOnePageScripts(writer);
	}

	public string GetOnePageContext()
	{
		LoadManifest();
		return BuildOnePageScripts();
	}

	internal static Stream GetOnePageContextAsStream()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		using (new SPMonitoredScope("ModuleLink_OnePageContext_RestEndPoint"))
		{
			ModuleLink moduleLink = new ModuleLink();
			moduleLink.ManifestName = "SPList";
			moduleLink.ScenarioName = "SPList";
			string onePageContext = moduleLink.GetOnePageContext();
			ChunkStringBuilder val = new ChunkStringBuilder(onePageContext);
			return val.CreateUTF8ReadonlyStream();
		}
	}

	[ClientCallableMethod(RESTfulExtensionMethod = true, OperationType = OperationType.Read)]
	internal static ResourceManifestInformation GetResourceManifestInformation(SPWeb web, string manifestName)
	{
		using (SPControl.NewSPMonitoredScope("ModuleLink GetResourceManifestInformation"))
		{
			bool isLocalManifest;
			SPResourceManifest resourceManifest = SPResourceManifest.GetResourceManifest(manifestName, out isLocalManifest, SPBaseManifest.UsingRedirectCookie);
			return GetResourceManifestInformation(resourceManifest, isLocalManifest);
		}
	}

	internal static ResourceManifestInformation GetResourceManifestInformation(SPResourceManifest resourceManifest, bool isLocalManifest, string scenarioName = null)
	{
		ResourceManifestInformation resourceManifestInformation = null;
		if (resourceManifest != null && resourceManifest.CurrentResources != null)
		{
			resourceManifestInformation = new ResourceManifestInformation();
			resourceManifestInformation.RequireJsScriptBlock = GetRequireJsScriptBlock(resourceManifest, isLocalManifest, out var text, out var _, out var _);
			resourceManifestInformation.BaseUrl = text;
			if (!SPKillSwitch.IsActivated(KILLSWITCH_FILTERED_SCHEMA_V2, "6/28/2016", "Use filtered schema V2 of scenarios (resources.scenariosV2)") && resourceManifest.CurrentResources.ScenariosV2 != null)
			{
				ScenarioV2[] filteredScenariosV = resourceManifest.CurrentResources.GetFilteredScenariosV2();
				if (filteredScenariosV != null && filteredScenariosV.Count() > 0)
				{
					resourceManifestInformation.ScenarioMapping = new Dictionary<string, string>();
					ScenarioV2[] array = filteredScenariosV;
					foreach (ScenarioV2 scenarioV in array)
					{
						if (!resourceManifestInformation.ScenarioMapping.ContainsKey(scenarioV.Name))
						{
							string value = string.Join(",", scenarioV.Deps);
							resourceManifestInformation.ScenarioMapping.Add(scenarioV.Name, value);
						}
						else
						{
							ULS.SendTraceTag(19505245u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ModuleLink.GetResourceManifestInformation: duplicate scenarios with name '{0}' were found in resources.scenariosV2. Pick up the first and ignore the rest.", scenarioName);
						}
					}
				}
			}
			else if (resourceManifest.CurrentResources.Scenarios != null)
			{
				resourceManifestInformation.ScenarioMapping = new Dictionary<string, string>();
				foreach (KeyValuePair<string, string[]> scenario in resourceManifest.CurrentResources.Scenarios)
				{
					string value2 = string.Join(",", scenario.Value);
					resourceManifestInformation.ScenarioMapping.Add(scenario.Key, value2);
				}
			}
		}
		return resourceManifestInformation;
	}

	internal static IDictionary<string, string> GetScriptPathData(SPResourceManifest manifest, bool isLocalManifest, out string requirePath, out List<string> parallelDownloadScripts, string scenarioName = null)
	{
		IDictionary<string, string> dictionary = null;
		string culture = manifest.GetCulture(SPKillSwitch.IsActivated(useCultureNameForLocalManifests, "10/17/2017", "Module Link - Use culture name for local manifests"));
		requirePath = null;
		parallelDownloadScripts = null;
		if (manifest != null && manifest.CurrentResources != null)
		{
			dictionary = new Dictionary<string, string>();
			List<string> list = new List<string>();
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListScriptParallelDownload) && IsScenarioEnabledForParallelScriptDownload(scenarioName) && manifest.CurrentResources.ScenariosV2 != null && manifest.CurrentResources.ScenariosV2.Length > 0)
			{
				ScenarioV2[] filteredScenariosV = manifest.CurrentResources.GetFilteredScenariosV2();
				if (filteredScenariosV != null && filteredScenariosV.Count() > 0)
				{
					if (string.IsNullOrEmpty(scenarioName))
					{
						list = filteredScenariosV[0].Bundles.ToList();
					}
					else
					{
						ScenarioV2 scenarioV = filteredScenariosV.FirstOrDefault((ScenarioV2 s) => string.Equals(s.Name, scenarioName, StringComparison.OrdinalIgnoreCase));
						if (scenarioV != null)
						{
							list = scenarioV.Bundles.ToList();
						}
					}
				}
				else
				{
					ULS.SendTraceTag(19505246u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ModuleLink.GetScriptPathData: filtereed resources.scenariosV2 is either null or empty. Flight setting must have been messed up.");
				}
			}
			foreach (ScriptResource script in manifest.CurrentResources.Scripts)
			{
				string scriptPath = script.GetScriptPath(culture);
				string text = BaseModuleLink.GetScriptUrl(manifest, scriptPath);
				if (string.Equals(script.Name, "require", StringComparison.OrdinalIgnoreCase))
				{
					requirePath = text;
					continue;
				}
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListScriptParallelDownload) && IsScenarioEnabledForParallelScriptDownload(scenarioName) && list.Contains(script.Name))
				{
					if (parallelDownloadScripts == null)
					{
						parallelDownloadScripts = new List<string>();
					}
					parallelDownloadScripts.Add(text);
				}
				if (text.EndsWith(".js", StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(0, text.Length - 3);
				}
				dictionary.Add(script.Name, text);
			}
		}
		return dictionary;
	}

	private static bool IsScenarioEnabledForParallelScriptDownload(string scenarioName)
	{
		bool result = false;
		if (!string.IsNullOrEmpty(scenarioName))
		{
			string strA = scenarioName.ToUpperInvariant();
			if (string.CompareOrdinal(strA, "SPLIST") == 0)
			{
				result = true;
			}
			else if (string.CompareOrdinal(strA, "SHAREPOINTHOME") == 0)
			{
				result = true;
			}
			else if (string.CompareOrdinal(strA, "SPOONEUP") == 0)
			{
				result = true;
			}
			else if (string.CompareOrdinal(strA, "ODBONEDRIVE") == 0)
			{
				result = true;
			}
			else if (string.CompareOrdinal(strA, "ODBONEUP") == 0)
			{
				result = true;
			}
		}
		return result;
	}

	private static string GetRequireJsScriptBlock(SPResourceManifest manifest, bool isLocalManifest, out string baseUrl, out string requirePath, out List<string> parallelDownloadScripts, string scenarioName = null)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		IDictionary<string, string> dictionary = null;
		IDictionary<string, string[]> dictionary2 = null;
		object obj = null;
		baseUrl = "";
		string[] array = null;
		requirePath = null;
		parallelDownloadScripts = null;
		if (manifest != null && manifest.CurrentResources != null)
		{
			dictionary = GetScriptPathData(manifest, isLocalManifest, out requirePath, out parallelDownloadScripts, scenarioName);
			dictionary2 = manifest.CurrentResources.Bundles;
			obj = manifest.CurrentResources.Shim;
			if (!string.IsNullOrEmpty(scenarioName))
			{
				if (!SPKillSwitch.IsActivated(KILLSWITCH_FILTERED_SCHEMA_V2, "6/28/2016", "Use filtered schema V2 of scenarios (resources.scenariosV2)") && manifest.CurrentResources.ScenariosV2 != null)
				{
					ScenarioV2[] filteredScenariosV = manifest.CurrentResources.GetFilteredScenariosV2();
					if (filteredScenariosV != null && filteredScenariosV.Count() > 0)
					{
						ScenarioV2[] array2 = filteredScenariosV;
						foreach (ScenarioV2 scenarioV in array2)
						{
							if (scenarioV != null && string.Equals(scenarioV.Name, scenarioName, StringComparison.OrdinalIgnoreCase))
							{
								ULS.SendTraceTag(19505247u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ModuleLink is loading script dependencies on for scenario '{0}' from filtered ScenariosV2.", scenarioName);
								array = scenarioV.Deps.ToArray();
								break;
							}
						}
					}
					if (array == null)
					{
						ULS.SendTraceTag(19505248u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "The scenario with the name '{0}' was not found in the filtered ScenariosV2.", scenarioName);
					}
				}
				else if (manifest.CurrentResources.Scenarios.ContainsKey(scenarioName))
				{
					ULS.SendTraceTag(6890690u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ModuleLink is loading script dependencies on for scenario '{0}'.", scenarioName);
					array = manifest.CurrentResources.Scenarios[scenarioName];
				}
				else
				{
					ULS.SendTraceTag(6890691u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "The scenario with the name '{0}' was not found.", scenarioName);
				}
			}
			baseUrl = manifest.DefaultBaseUri.ToString();
		}
		string text;
		string text2;
		string text3;
		string text4;
		if (ModuleLinkDataCacheEnabled)
		{
			text = JsonConvert.SerializeObject((object)dictionary);
			text2 = JsonConvert.SerializeObject((object)dictionary2);
			text3 = JsonConvert.SerializeObject(obj);
			text4 = JsonConvert.SerializeObject((object)array);
		}
		else
		{
			text = javaScriptSerializer.Serialize(dictionary);
			text2 = javaScriptSerializer.Serialize(dictionary2);
			text3 = javaScriptSerializer.Serialize(obj);
			text4 = javaScriptSerializer.Serialize(array);
		}
		string text5 = string.Format(CultureInfo.InvariantCulture, "require.config({{paths:{0},bundles:{1},shim:{2},deps:{3},baseUrl:\"{4}\",waitSeconds:0,enforceDefine:true}});", text, text2, text3, text4, SPHttpUtility.EcmaScriptStringLiteralEncode(baseUrl));
		ULS.SendTraceTag(6890692u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ModuleLink generated the RequireJS config block: '{0}'", text5);
		return text5;
	}

	private void RenderModuleNameMapping(HtmlTextWriter writer)
	{
		if (!string.IsNullOrEmpty(moduleNameMappingJSONString) && writer != null)
		{
			writer.AddAttribute("type", "text/javascript");
			if (!string.IsNullOrEmpty(base.CSPNonce))
			{
				writer.AddAttribute("nonce", base.CSPNonce);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Script);
			writer.Write(string.Format(CultureInfo.InvariantCulture, "window['moduleNameMapping']={0};", new object[1] { moduleNameMappingJSONString }));
			writer.RenderEndTag();
		}
	}

	private void RenderOnePageScripts(HtmlTextWriter writer)
	{
		writer.AddAttribute("type", "text/javascript");
		if (!string.IsNullOrEmpty(base.CSPNonce))
		{
			writer.AddAttribute("nonce", base.CSPNonce);
		}
		writer.AddAttribute("id", "spOnePageContext");
		writer.RenderBeginTag(HtmlTextWriterTag.Script);
		string value = BuildOnePageScripts();
		writer.Write(value);
		writer.RenderEndTag();
	}

	private string BuildOnePageScripts()
	{
		string text = ((parallelDownloadScripts == null) ? "" : string.Join(",", parallelDownloadScripts.Select((string scriptPath) => string.Format(CultureInfo.InvariantCulture, "'{0}'", new object[1] { SPUrlUtility.CombineUrl(baseUrl, scriptPath) })).ToArray()));
		if (!SPKillSwitch.IsActivated(s_ModulePathMappingKillSwitchId, "12/06/2017", "Module Link - ModulePathMapping"))
		{
			string text2 = "\r\nvar __onePageContext = {};\r\n__onePageContext.bodyNodesBeforeOnePageNavigation =  document.querySelectorAll('body>*');\r\n__onePageContext.headNodesBeforeOnePageNavigation =  document.querySelectorAll('head>*');\r\n__onePageContext.workingOnIt = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)HttpContext.GetGlobalResourceObject("wss", "WorkingOnIt", CultureInfo.CurrentUICulture)) + "';\r\n__onePageContext.requireJSPath = '" + GetRequireJSPath() + "';\r\n__onePageContext.bundlePaths = [" + text + "];\r\n__onePageContext.requireConfig = function onePageRequireConfig() { " + requireJsConfigScriptBlock + " };\r\n__onePageContext.resolvedToBeRegisteredStyles = [];\r\n";
			if (!string.IsNullOrEmpty(moduleNameMappingJSONString))
			{
				text2 = text2 + "\r\n__onePageContext.moduleNameMapping = " + moduleNameMappingJSONString + ";\r\n";
			}
			return text2 + (("if (typeof __onePageContextReady != 'undefined' && __onePageContextReady) { __onePageContextReady(__onePageContext); } \r\n" + loaderContextScriptBlock) ?? "");
		}
		return ("\r\nvar __onePageContext = {};\r\n__onePageContext.bodyNodesBeforeOnePageNavigation =  document.querySelectorAll('body>*');\r\n__onePageContext.headNodesBeforeOnePageNavigation =  document.querySelectorAll('head>*');\r\n__onePageContext.workingOnIt = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)HttpContext.GetGlobalResourceObject("wss", "WorkingOnIt", CultureInfo.CurrentUICulture)) + "';\r\n__onePageContext.requireJSPath = '" + GetRequireJSPath() + "';\r\n__onePageContext.bundlePaths = [" + text + "];\r\n__onePageContext.requireConfig = function onePageRequireConfig() { " + requireJsConfigScriptBlock + " };\r\n__onePageContext.resolvedToBeRegisteredStyles = [];\r\nif (typeof __onePageContextReady != 'undefined' && __onePageContextReady) { __onePageContextReady(__onePageContext); } \r\n" + loaderContextScriptBlock) ?? "";
	}
}
