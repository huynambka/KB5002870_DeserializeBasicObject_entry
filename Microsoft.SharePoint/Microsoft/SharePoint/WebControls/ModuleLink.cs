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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002211 RID: 8721
	[NonVisualControl]
	[ParseChildren(false)]
	[ClientCallableType(Name = "ModuleLink", ServerTypeId = "{6585CBBD-FB91-45E7-B687-08D8CD8FF94C}", IsBeta = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ModuleLink : BaseModuleLink, IDeferredRenderWithControlledFlush, IDeferredRender, IModuleLinkForCSP
	{
		// Token: 0x170065D2 RID: 26066
		// (get) Token: 0x06015698 RID: 87704 RVA: 0x0083B7CE File Offset: 0x008399CE
		public DeferredRenderPriority Priority
		{
			get
			{
				return DeferredRenderPriority.High;
			}
		}

		// Token: 0x06015699 RID: 87705 RVA: 0x0083B7D5 File Offset: 0x008399D5
		public bool SkipFlush()
		{
			return false;
		}

		// Token: 0x170065D3 RID: 26067
		// (get) Token: 0x0601569A RID: 87706 RVA: 0x0083B7D8 File Offset: 0x008399D8
		internal static bool ModuleLinkDataCacheEnabled
		{
			get
			{
				return !SPKillSwitch.IsActivated(ModuleLink.s_ModuleLinkDataCacheKillSwitchId, "1/20/2016", "Module Link Data Cache") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ModuleLinkDataCache);
			}
		}

		// Token: 0x0601569B RID: 87707 RVA: 0x0083B804 File Offset: 0x00839A04
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			using (new SPMonitoredScope("ModuleLink Control PreRender", TraceSeverity.High, new ISPScopedPerformanceMonitor[0]))
			{
				base.OnPreRender(e);
				if (this.Page != null)
				{
					this.LoadManifest();
					if (this.Page.Form != null)
					{
						ULS.SendTraceTag(6890688U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ModuleLink is rendering on '{0}' using the ASP.NET ScriptManager", new object[] { base.PageUri });
						ScriptLink.Register(this.Page, "require.js", false);
						SPPageContentManager.RegisterStartupScript(this, typeof(ModuleLink), "RequireJsConfig" + this.ClientID, this.requireJsConfigScriptBlock);
						if (!string.IsNullOrEmpty(this.loaderContextScriptBlock))
						{
							SPPageContentManager.RegisterStartupScript(this, typeof(ModuleLink), "ModuleLinkContext" + this.ClientID, this.loaderContextScriptBlock);
						}
					}
				}
			}
		}

		// Token: 0x0601569C RID: 87708 RVA: 0x0083B90C File Offset: 0x00839B0C
		protected override void LoadManifest()
		{
			ULS.SendTraceTag(7341642U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ModuleLink is attempting to load the resource manifest named '{0}' on the page '{1}'", new object[] { base.ManifestName, base.PageUri });
			bool usingRedirectCookie = SPBaseManifest.UsingRedirectCookie;
			bool flag;
			SPResourceManifest resourceManifest = SPResourceManifest.GetResourceManifest(base.ManifestName, out flag, base.BypassManifestCache);
			string text = string.Empty;
			bool flag2 = ModuleLink.ModuleLinkDataCacheEnabled && Array.Exists<string>(ModuleLink.ModuleLinkCacheAllowedScenarios, (string scenarioName) => string.Equals(scenarioName, base.ScenarioName, StringComparison.OrdinalIgnoreCase));
			ModuleLinkCacheValue moduleLinkCacheValue = null;
			if (flag2 && !usingRedirectCookie)
			{
				text = resourceManifest.GetCulture(flag) ?? string.Empty;
				this.baseUrl = resourceManifest.DefaultBaseUri.ToString();
				moduleLinkCacheValue = ModuleLinkResultCache.Instance.GetData(base.ManifestName, resourceManifest.BuildNumber, this.baseUrl, text, resourceManifest.CurrentResourcesVersion);
			}
			if (moduleLinkCacheValue != null)
			{
				this.requireJsConfigScriptBlock = moduleLinkCacheValue.RequireJsConfigScriptBlock;
				this.parallelDownloadScripts = moduleLinkCacheValue.ParallelDownloadScripts;
				this.loaderContextScriptBlock = moduleLinkCacheValue.LoaderContextScriptBlock;
				this.moduleNameMappingJSONString = moduleLinkCacheValue.ModuleNameMappingJSONString;
				this.requirePath = moduleLinkCacheValue.RequirePath;
				return;
			}
			this.requireJsConfigScriptBlock = ModuleLink.GetRequireJsScriptBlock(resourceManifest, flag, out this.baseUrl, out this.requirePath, out this.parallelDownloadScripts, base.ScenarioName);
			this.loaderContextScriptBlock = BaseModuleLink.GetLoaderContextScriptBlock(resourceManifest, base.ManifestName, base.ScenarioName, SPBaseManifest.UsingRedirectCookie);
			if (!SPKillSwitch.IsActivated(ModuleLink.s_ModulePathMappingKillSwitchId, "12/06/2017", "Module Link - ModulePathMapping"))
			{
				this.moduleNameMappingJSONString = ((resourceManifest.CurrentResources.ModuleNameMapping == null) ? null : JsonConvert.SerializeObject(resourceManifest.CurrentResources.ModuleNameMapping));
			}
			if (flag2 && !usingRedirectCookie)
			{
				ModuleLinkCacheValue moduleLinkCacheValue2 = new ModuleLinkCacheValue();
				moduleLinkCacheValue2.LoaderContextScriptBlock = this.loaderContextScriptBlock;
				moduleLinkCacheValue2.ParallelDownloadScripts = this.parallelDownloadScripts;
				moduleLinkCacheValue2.RequireJsConfigScriptBlock = this.requireJsConfigScriptBlock;
				moduleLinkCacheValue2.RequirePath = this.requirePath;
				moduleLinkCacheValue2.ModuleNameMappingJSONString = this.moduleNameMappingJSONString;
				ModuleLinkResultCache.Instance.UpdateData(base.ManifestName, resourceManifest.BuildNumber, this.baseUrl, text, resourceManifest.CurrentResourcesVersion, moduleLinkCacheValue2);
			}
		}

		// Token: 0x0601569D RID: 87709 RVA: 0x0083BB18 File Offset: 0x00839D18
		protected override void Render(HtmlTextWriter writer)
		{
			using (SPControl.NewSPMonitoredScope("ModuleLink Control Render"))
			{
				base.Render(writer);
				if (this.Page.Form == null || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SiteHubNext))
				{
					ULS.SendTraceTag(6890689U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ModuleLink is rendering inline on the '{0}' page because no ASP.NET Form is available.", new object[] { base.PageUri });
					this.RenderPreconnectLink(writer);
					writer.AddAttribute("type", "text/javascript");
					if (!string.IsNullOrEmpty(base.CSPNonce))
					{
						writer.AddAttribute("nonce", base.CSPNonce);
					}
					writer.RenderBeginTag(HtmlTextWriterTag.Script);
					writer.Write("var g_responseEnd = new Date().getTime();");
					writer.Write("window['FabricConfig'] = { fontBaseUrl: ''};");
					writer.RenderEndTag();
					if (!SPKillSwitch.IsActivated(ModuleLink.s_ModulePathMappingKillSwitchId, "12/06/2017", "Module Link - ModulePathMapping"))
					{
						this.RenderModuleNameMapping(writer);
					}
					writer.AddAttribute("type", "text/javascript");
					writer.AddAttribute("src", base.GetRequireJSPath());
					writer.RenderBeginTag("script");
					writer.RenderEndTag();
					if (!SPKillSwitch.IsActivated(ModuleLink.enableScriptPreload, "04/02/2018", "Module Link - Enable script preload for SPList") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListScriptParallelDownload) && this.parallelDownloadScripts != null)
					{
						foreach (string text in this.parallelDownloadScripts)
						{
							if (!string.IsNullOrEmpty(text))
							{
								writer.AddAttribute("href", SPUrlUtility.CombineUrl(this.baseUrl, text));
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
					writer.Write(this.requireJsConfigScriptBlock);
					writer.RenderEndTag();
					if (!string.IsNullOrEmpty(this.loaderContextScriptBlock))
					{
						writer.AddAttribute("type", "text/javascript");
						if (!string.IsNullOrEmpty(base.CSPNonce))
						{
							writer.AddAttribute("nonce", base.CSPNonce);
						}
						writer.RenderBeginTag("script");
						writer.Write(this.loaderContextScriptBlock);
						writer.RenderEndTag();
					}
				}
			}
		}

		// Token: 0x0601569E RID: 87710 RVA: 0x0083BDE0 File Offset: 0x00839FE0
		public void PostRender(HtmlTextWriter writer)
		{
			this.OnPreRender(null);
			this.RenderOnePageScripts(writer);
		}

		// Token: 0x0601569F RID: 87711 RVA: 0x0083BDF0 File Offset: 0x00839FF0
		public string GetOnePageContext()
		{
			this.LoadManifest();
			return this.BuildOnePageScripts();
		}

		// Token: 0x060156A0 RID: 87712 RVA: 0x0083BE00 File Offset: 0x0083A000
		internal static Stream GetOnePageContextAsStream()
		{
			Stream stream;
			using (new SPMonitoredScope("ModuleLink_OnePageContext_RestEndPoint"))
			{
				string onePageContext = new ModuleLink
				{
					ManifestName = "SPList",
					ScenarioName = "SPList"
				}.GetOnePageContext();
				Microsoft.SharePoint.Client.ChunkStringBuilder chunkStringBuilder = new Microsoft.SharePoint.Client.ChunkStringBuilder(onePageContext);
				stream = chunkStringBuilder.CreateUTF8ReadonlyStream();
			}
			return stream;
		}

		// Token: 0x060156A1 RID: 87713 RVA: 0x0083BE6C File Offset: 0x0083A06C
		[ClientCallableMethod(RESTfulExtensionMethod = true, OperationType = OperationType.Read)]
		internal static ResourceManifestInformation GetResourceManifestInformation(SPWeb web, string manifestName)
		{
			ResourceManifestInformation resourceManifestInformation;
			using (SPControl.NewSPMonitoredScope("ModuleLink GetResourceManifestInformation"))
			{
				bool flag;
				SPResourceManifest resourceManifest = SPResourceManifest.GetResourceManifest(manifestName, out flag, SPBaseManifest.UsingRedirectCookie);
				resourceManifestInformation = ModuleLink.GetResourceManifestInformation(resourceManifest, flag, null);
			}
			return resourceManifestInformation;
		}

		// Token: 0x060156A2 RID: 87714 RVA: 0x0083BEB8 File Offset: 0x0083A0B8
		internal static ResourceManifestInformation GetResourceManifestInformation(SPResourceManifest resourceManifest, bool isLocalManifest, string scenarioName = null)
		{
			ResourceManifestInformation resourceManifestInformation = null;
			if (resourceManifest != null && resourceManifest.CurrentResources != null)
			{
				resourceManifestInformation = new ResourceManifestInformation();
				string text;
				string text2;
				List<string> list;
				resourceManifestInformation.RequireJsScriptBlock = ModuleLink.GetRequireJsScriptBlock(resourceManifest, isLocalManifest, out text, out text2, out list, null);
				resourceManifestInformation.BaseUrl = text;
				if (!SPKillSwitch.IsActivated(ModuleLink.KILLSWITCH_FILTERED_SCHEMA_V2, "6/28/2016", "Use filtered schema V2 of scenarios (resources.scenariosV2)") && resourceManifest.CurrentResources.ScenariosV2 != null)
				{
					ScenarioV2[] filteredScenariosV = resourceManifest.CurrentResources.GetFilteredScenariosV2();
					if (filteredScenariosV != null && filteredScenariosV.Count<ScenarioV2>() > 0)
					{
						resourceManifestInformation.ScenarioMapping = new Dictionary<string, string>();
						foreach (ScenarioV2 scenarioV in filteredScenariosV)
						{
							if (!resourceManifestInformation.ScenarioMapping.ContainsKey(scenarioV.Name))
							{
								string text3 = string.Join(",", scenarioV.Deps);
								resourceManifestInformation.ScenarioMapping.Add(scenarioV.Name, text3);
							}
							else
							{
								ULS.SendTraceTag(19505245U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ModuleLink.GetResourceManifestInformation: duplicate scenarios with name '{0}' were found in resources.scenariosV2. Pick up the first and ignore the rest.", new object[] { scenarioName });
							}
						}
					}
				}
				else if (resourceManifest.CurrentResources.Scenarios != null)
				{
					resourceManifestInformation.ScenarioMapping = new Dictionary<string, string>();
					foreach (KeyValuePair<string, string[]> keyValuePair in resourceManifest.CurrentResources.Scenarios)
					{
						string text4 = string.Join(",", keyValuePair.Value);
						resourceManifestInformation.ScenarioMapping.Add(keyValuePair.Key, text4);
					}
				}
			}
			return resourceManifestInformation;
		}

		// Token: 0x060156A3 RID: 87715 RVA: 0x0083C070 File Offset: 0x0083A270
		internal static IDictionary<string, string> GetScriptPathData(SPResourceManifest manifest, bool isLocalManifest, out string requirePath, out List<string> parallelDownloadScripts, string scenarioName = null)
		{
			IDictionary<string, string> dictionary = null;
			string culture = manifest.GetCulture(SPKillSwitch.IsActivated(ModuleLink.useCultureNameForLocalManifests, "10/17/2017", "Module Link - Use culture name for local manifests"));
			requirePath = null;
			parallelDownloadScripts = null;
			if (manifest != null && manifest.CurrentResources != null)
			{
				dictionary = new Dictionary<string, string>();
				List<string> list = new List<string>();
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListScriptParallelDownload) && ModuleLink.IsScenarioEnabledForParallelScriptDownload(scenarioName) && manifest.CurrentResources.ScenariosV2 != null && manifest.CurrentResources.ScenariosV2.Length > 0)
				{
					ScenarioV2[] filteredScenariosV = manifest.CurrentResources.GetFilteredScenariosV2();
					if (filteredScenariosV != null && filteredScenariosV.Count<ScenarioV2>() > 0)
					{
						if (string.IsNullOrEmpty(scenarioName))
						{
							list = filteredScenariosV[0].Bundles.ToList<string>();
						}
						else
						{
							ScenarioV2 scenarioV = filteredScenariosV.FirstOrDefault<ScenarioV2>((ScenarioV2 s) => string.Equals(s.Name, scenarioName, StringComparison.OrdinalIgnoreCase));
							if (scenarioV != null)
							{
								list = scenarioV.Bundles.ToList<string>();
							}
						}
					}
					else
					{
						ULS.SendTraceTag(19505246U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ModuleLink.GetScriptPathData: filtereed resources.scenariosV2 is either null or empty. Flight setting must have been messed up.");
					}
				}
				foreach (ScriptResource scriptResource in manifest.CurrentResources.Scripts)
				{
					string scriptPath = scriptResource.GetScriptPath(culture);
					string text = BaseModuleLink.GetScriptUrl(manifest, scriptPath);
					if (string.Equals(scriptResource.Name, "require", StringComparison.OrdinalIgnoreCase))
					{
						requirePath = text;
					}
					else
					{
						if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListScriptParallelDownload) && ModuleLink.IsScenarioEnabledForParallelScriptDownload(scenarioName) && list.Contains(scriptResource.Name))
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
						dictionary.Add(scriptResource.Name, text);
					}
				}
			}
			return dictionary;
		}

		// Token: 0x060156A4 RID: 87716 RVA: 0x0083C280 File Offset: 0x0083A480
		private static bool IsScenarioEnabledForParallelScriptDownload(string scenarioName)
		{
			bool flag = false;
			if (!string.IsNullOrEmpty(scenarioName))
			{
				string text = scenarioName.ToUpperInvariant();
				if (string.CompareOrdinal(text, "SPLIST") == 0)
				{
					flag = true;
				}
				else if (string.CompareOrdinal(text, "SHAREPOINTHOME") == 0)
				{
					flag = true;
				}
				else if (string.CompareOrdinal(text, "SPOONEUP") == 0)
				{
					flag = true;
				}
				else if (string.CompareOrdinal(text, "ODBONEDRIVE") == 0)
				{
					flag = true;
				}
				else if (string.CompareOrdinal(text, "ODBONEUP") == 0)
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x060156A5 RID: 87717 RVA: 0x0083C2F4 File Offset: 0x0083A4F4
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
				dictionary = ModuleLink.GetScriptPathData(manifest, isLocalManifest, out requirePath, out parallelDownloadScripts, scenarioName);
				dictionary2 = manifest.CurrentResources.Bundles;
				obj = manifest.CurrentResources.Shim;
				if (!string.IsNullOrEmpty(scenarioName))
				{
					if (!SPKillSwitch.IsActivated(ModuleLink.KILLSWITCH_FILTERED_SCHEMA_V2, "6/28/2016", "Use filtered schema V2 of scenarios (resources.scenariosV2)") && manifest.CurrentResources.ScenariosV2 != null)
					{
						ScenarioV2[] filteredScenariosV = manifest.CurrentResources.GetFilteredScenariosV2();
						if (filteredScenariosV != null && filteredScenariosV.Count<ScenarioV2>() > 0)
						{
							foreach (ScenarioV2 scenarioV in filteredScenariosV)
							{
								if (scenarioV != null && string.Equals(scenarioV.Name, scenarioName, StringComparison.OrdinalIgnoreCase))
								{
									ULS.SendTraceTag(19505247U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ModuleLink is loading script dependencies on for scenario '{0}' from filtered ScenariosV2.", new object[] { scenarioName });
									array = scenarioV.Deps.ToArray<string>();
									break;
								}
							}
						}
						if (array == null)
						{
							ULS.SendTraceTag(19505248U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "The scenario with the name '{0}' was not found in the filtered ScenariosV2.", new object[] { scenarioName });
						}
					}
					else if (manifest.CurrentResources.Scenarios.ContainsKey(scenarioName))
					{
						ULS.SendTraceTag(6890690U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ModuleLink is loading script dependencies on for scenario '{0}'.", new object[] { scenarioName });
						array = manifest.CurrentResources.Scenarios[scenarioName];
					}
					else
					{
						ULS.SendTraceTag(6890691U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "The scenario with the name '{0}' was not found.", new object[] { scenarioName });
					}
				}
				baseUrl = manifest.DefaultBaseUri.ToString();
			}
			string text;
			string text2;
			string text3;
			string text4;
			if (ModuleLink.ModuleLinkDataCacheEnabled)
			{
				text = JsonConvert.SerializeObject(dictionary);
				text2 = JsonConvert.SerializeObject(dictionary2);
				text3 = JsonConvert.SerializeObject(obj);
				text4 = JsonConvert.SerializeObject(array);
			}
			else
			{
				text = javaScriptSerializer.Serialize(dictionary);
				text2 = javaScriptSerializer.Serialize(dictionary2);
				text3 = javaScriptSerializer.Serialize(obj);
				text4 = javaScriptSerializer.Serialize(array);
			}
			string text5 = string.Format(CultureInfo.InvariantCulture, "require.config({{paths:{0},bundles:{1},shim:{2},deps:{3},baseUrl:\"{4}\",waitSeconds:0,enforceDefine:true}});", new object[]
			{
				text,
				text2,
				text3,
				text4,
				SPHttpUtility.EcmaScriptStringLiteralEncode(baseUrl)
			});
			ULS.SendTraceTag(6890692U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ModuleLink generated the RequireJS config block: '{0}'", new object[] { text5 });
			return text5;
		}

		// Token: 0x060156A6 RID: 87718 RVA: 0x0083C574 File Offset: 0x0083A774
		private void RenderModuleNameMapping(HtmlTextWriter writer)
		{
			if (!string.IsNullOrEmpty(this.moduleNameMappingJSONString) && writer != null)
			{
				writer.AddAttribute("type", "text/javascript");
				if (!string.IsNullOrEmpty(base.CSPNonce))
				{
					writer.AddAttribute("nonce", base.CSPNonce);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Script);
				writer.Write(string.Format(CultureInfo.InvariantCulture, "window['moduleNameMapping']={0};", new object[] { this.moduleNameMappingJSONString }));
				writer.RenderEndTag();
			}
		}

		// Token: 0x060156A7 RID: 87719 RVA: 0x0083C5F4 File Offset: 0x0083A7F4
		private void RenderOnePageScripts(HtmlTextWriter writer)
		{
			writer.AddAttribute("type", "text/javascript");
			if (!string.IsNullOrEmpty(base.CSPNonce))
			{
				writer.AddAttribute("nonce", base.CSPNonce);
			}
			writer.AddAttribute("id", "spOnePageContext");
			writer.RenderBeginTag(HtmlTextWriterTag.Script);
			string text = this.BuildOnePageScripts();
			writer.Write(text);
			writer.RenderEndTag();
		}

		// Token: 0x060156A8 RID: 87720 RVA: 0x0083C690 File Offset: 0x0083A890
		private string BuildOnePageScripts()
		{
			string text = ((this.parallelDownloadScripts == null) ? "" : string.Join(",", this.parallelDownloadScripts.Select<string, string>((string scriptPath) => string.Format(CultureInfo.InvariantCulture, "'{0}'", new object[] { SPUrlUtility.CombineUrl(this.baseUrl, scriptPath) })).ToArray<string>()));
			string text2;
			if (!SPKillSwitch.IsActivated(ModuleLink.s_ModulePathMappingKillSwitchId, "12/06/2017", "Module Link - ModulePathMapping"))
			{
				text2 = string.Concat(new string[]
				{
					"\r\nvar __onePageContext = {};\r\n__onePageContext.bodyNodesBeforeOnePageNavigation =  document.querySelectorAll('body>*');\r\n__onePageContext.headNodesBeforeOnePageNavigation =  document.querySelectorAll('head>*');\r\n__onePageContext.workingOnIt = '",
					SPHttpUtility.EcmaScriptStringLiteralEncode((string)HttpContext.GetGlobalResourceObject("wss", "WorkingOnIt", CultureInfo.CurrentUICulture)),
					"';\r\n__onePageContext.requireJSPath = '",
					base.GetRequireJSPath(),
					"';\r\n__onePageContext.bundlePaths = [",
					text,
					"];\r\n__onePageContext.requireConfig = function onePageRequireConfig() { ",
					this.requireJsConfigScriptBlock,
					" };\r\n__onePageContext.resolvedToBeRegisteredStyles = [];\r\n"
				});
				if (!string.IsNullOrEmpty(this.moduleNameMappingJSONString))
				{
					text2 = text2 + "\r\n__onePageContext.moduleNameMapping = " + this.moduleNameMappingJSONString + ";\r\n";
				}
				text2 += ("if (typeof __onePageContextReady != 'undefined' && __onePageContextReady) { __onePageContextReady(__onePageContext); } \r\n" + this.loaderContextScriptBlock) ?? "";
			}
			else
			{
				text2 = string.Concat(new string[]
				{
					"\r\nvar __onePageContext = {};\r\n__onePageContext.bodyNodesBeforeOnePageNavigation =  document.querySelectorAll('body>*');\r\n__onePageContext.headNodesBeforeOnePageNavigation =  document.querySelectorAll('head>*');\r\n__onePageContext.workingOnIt = '",
					SPHttpUtility.EcmaScriptStringLiteralEncode((string)HttpContext.GetGlobalResourceObject("wss", "WorkingOnIt", CultureInfo.CurrentUICulture)),
					"';\r\n__onePageContext.requireJSPath = '",
					base.GetRequireJSPath(),
					"';\r\n__onePageContext.bundlePaths = [",
					text,
					"];\r\n__onePageContext.requireConfig = function onePageRequireConfig() { ",
					this.requireJsConfigScriptBlock,
					" };\r\n__onePageContext.resolvedToBeRegisteredStyles = [];\r\nif (typeof __onePageContextReady != 'undefined' && __onePageContextReady) { __onePageContextReady(__onePageContext); } \r\n",
					this.loaderContextScriptBlock
				}) ?? "";
			}
			return text2;
		}

		// Token: 0x0400DE10 RID: 56848
		private const string RequireJsConfigScriptBlockKey = "RequireJsConfig";

		// Token: 0x0400DE11 RID: 56849
		private const string RequireJsConfigScriptBlockFormat = "require.config({{paths:{0},bundles:{1},shim:{2},deps:{3},baseUrl:\"{4}\",waitSeconds:0,enforceDefine:true}});";

		// Token: 0x0400DE12 RID: 56850
		private const string LoaderContextScriptBlockKey = "ModuleLinkContext";

		// Token: 0x0400DE13 RID: 56851
		private const string RequireScriptName = "require";

		// Token: 0x0400DE14 RID: 56852
		private static readonly string[] ModuleLinkCacheAllowedScenarios = new string[] { "SPList", "ODBOneDrive" };

		// Token: 0x0400DE15 RID: 56853
		private static readonly Guid enableScriptPreload = new Guid("9AAF64C3-8ACF-4547-BDE4-F6EB1488885F");

		// Token: 0x0400DE16 RID: 56854
		private static readonly Guid s_ModuleLinkDataCacheKillSwitchId = new Guid("DCCF1B32-DAEE-4645-BBF2-F3CBAF5A7F84");

		// Token: 0x0400DE17 RID: 56855
		internal static readonly Guid s_ModulePathMappingKillSwitchId = new Guid("B1C4F535-DD03-4C97-B520-F983BBBCBB71");

		// Token: 0x0400DE18 RID: 56856
		private string requireJsConfigScriptBlock = string.Empty;

		// Token: 0x0400DE19 RID: 56857
		private string moduleNameMappingJSONString;

		// Token: 0x0400DE1A RID: 56858
		private List<string> parallelDownloadScripts;

		// Token: 0x0400DE1B RID: 56859
		internal static Guid KILLSWITCH_FILTERED_SCHEMA_V2 = new Guid("DA5C5FFB-CD2A-4C39-9D17-6FE1BC4719E5");

		// Token: 0x0400DE1C RID: 56860
		private static readonly Guid useCultureNameForLocalManifests = new Guid("C0022A12-6D19-4277-9DA7-EF61B16CFECC");
	}
}
