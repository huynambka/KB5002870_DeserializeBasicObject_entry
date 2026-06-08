using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002214 RID: 8724
	[ParseChildren(false)]
	[NonVisualControl]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class LiteModuleLink : BaseModuleLink, IModuleLinkForCSP
	{
		// Token: 0x060156B8 RID: 87736 RVA: 0x0083C91C File Offset: 0x0083AB1C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			using (new SPMonitoredScope("LiteModuleLink Control PreRender", TraceSeverity.High, new ISPScopedPerformanceMonitor[0]))
			{
				base.OnPreRender(e);
				if (this.Page != null)
				{
					this.LoadManifest();
				}
			}
		}

		// Token: 0x060156B9 RID: 87737 RVA: 0x0083C970 File Offset: 0x0083AB70
		protected override void LoadManifest()
		{
			ULS.SendTraceTag(34928128U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "LiteModuleLink is attempting to load the resource manifest named '{0}' on the page '{1}'", new object[] { base.ManifestName, base.PageUri });
			bool usingRedirectCookie = SPBaseManifest.UsingRedirectCookie;
			bool flag;
			SPResourceManifest resourceManifest = SPResourceManifest.GetResourceManifest(base.ManifestName, out flag, base.BypassManifestCache);
			string text = string.Empty;
			LiteModuleLinkCacheValue liteModuleLinkCacheValue = null;
			if (!usingRedirectCookie)
			{
				text = resourceManifest.GetCulture(flag) ?? string.Empty;
				this.baseUrl = resourceManifest.DefaultBaseUri.ToString();
				liteModuleLinkCacheValue = LiteModuleLinkResultCache.Instance.GetData(base.ManifestName, resourceManifest.BuildNumber, this.baseUrl, text, resourceManifest.CurrentResourcesVersion);
			}
			if (liteModuleLinkCacheValue != null)
			{
				this.requireJsConfigMetaDataScriptBlock = liteModuleLinkCacheValue.RequireJSConfigData;
				this.loaderContextScriptBlock = liteModuleLinkCacheValue.LoaderContextScriptBlock;
				this.requirePath = liteModuleLinkCacheValue.RequireJSPath;
				this.bootScriptPath = liteModuleLinkCacheValue.BootScriptPath;
				return;
			}
			this.requireJsConfigMetaDataScriptBlock = LiteModuleLink.GetRequireJsConfigMetaDataScriptBlock(resourceManifest, base.ScenarioName, flag, out this.baseUrl, out this.requirePath, out this.bootScriptPath);
			this.loaderContextScriptBlock = BaseModuleLink.GetLoaderContextScriptBlock(resourceManifest, base.ManifestName, base.ScenarioName, SPBaseManifest.UsingRedirectCookie);
			if (!usingRedirectCookie)
			{
				LiteModuleLinkCacheValue liteModuleLinkCacheValue2 = new LiteModuleLinkCacheValue();
				liteModuleLinkCacheValue2.RequireJSConfigData = this.requireJsConfigMetaDataScriptBlock;
				liteModuleLinkCacheValue2.RequireJSPath = this.requirePath;
				liteModuleLinkCacheValue2.LoaderContextScriptBlock = this.loaderContextScriptBlock;
				liteModuleLinkCacheValue2.BootScriptPath = this.bootScriptPath;
				LiteModuleLinkResultCache.Instance.UpdateData(base.ManifestName, resourceManifest.BuildNumber, this.baseUrl, text, resourceManifest.CurrentResourcesVersion, liteModuleLinkCacheValue2);
			}
		}

		// Token: 0x060156BA RID: 87738 RVA: 0x0083CAFC File Offset: 0x0083ACFC
		protected override void Render(HtmlTextWriter writer)
		{
			using (SPControl.NewSPMonitoredScope("Lite ModuleLink Control Render"))
			{
				base.Render(writer);
				if (this.Page.Form == null || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext))
				{
					ULS.SendTraceTag(34928129U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Lite ModuleLink is rendering inline on the '{0}' page because no ASP.NET Form is available.", new object[] { base.PageUri });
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
					writer.AddAttribute("type", "text/javascript");
					writer.AddAttribute("id", "requireConfigMetadata");
					if (!string.IsNullOrEmpty(base.CSPNonce))
					{
						writer.AddAttribute("nonce", base.CSPNonce);
					}
					writer.RenderBeginTag("script");
					writer.Write(this.requireJsConfigMetaDataScriptBlock);
					writer.RenderEndTag();
					writer.AddAttribute("type", "text/javascript");
					writer.AddAttribute("src", base.GetRequireJSPath());
					writer.RenderBeginTag("script");
					writer.RenderEndTag();
					string text = SPUrlUtility.CombineUrl(this.baseUrl, this.bootScriptPath);
					writer.AddAttribute("type", "text/javascript");
					writer.AddAttribute("src", text);
					writer.RenderBeginTag("script");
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

		// Token: 0x060156BB RID: 87739 RVA: 0x0083CD08 File Offset: 0x0083AF08
		internal static IDictionary<string, string> GetLocaleScriptPathData(SPResourceManifest manifest, bool isLocalManifest, out string requirePath, string scenarioName = null)
		{
			IDictionary<string, string> dictionary = null;
			string culture = manifest.GetCulture(SPKillSwitch.IsActivated(LiteModuleLink.useCultureNameForLocalManifests, "10/17/2017", "LiteModule Link - Use culture name for local manifests"));
			requirePath = null;
			if (manifest != null && manifest.Resources != null)
			{
				dictionary = new Dictionary<string, string>();
				foreach (ScriptResource scriptResource in manifest.Resources.Scripts)
				{
					if (string.Equals(scriptResource.Name, "require", StringComparison.OrdinalIgnoreCase))
					{
						string scriptPath = scriptResource.GetScriptPath(culture);
						string scriptUrl = BaseModuleLink.GetScriptUrl(manifest, scriptPath);
						requirePath = scriptUrl;
					}
					else if (scriptResource.Localized)
					{
						string scriptPath2 = scriptResource.GetScriptPath(culture);
						string text = BaseModuleLink.GetScriptUrl(manifest, scriptPath2);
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

		// Token: 0x060156BC RID: 87740 RVA: 0x0083CE08 File Offset: 0x0083B008
		private static string GetRequireJsConfigMetaDataScriptBlock(SPResourceManifest manifest, string scenarioName, bool isLocalManifest, out string baseUrl, out string requirePath, out string bootScriptPath)
		{
			new JavaScriptSerializer();
			IDictionary<string, string> dictionary = null;
			string[] array = null;
			requirePath = null;
			baseUrl = "";
			bootScriptPath = null;
			if (manifest != null && manifest.Resources != null)
			{
				dictionary = LiteModuleLink.GetLocaleScriptPathData(manifest, isLocalManifest, out requirePath, scenarioName);
				if (!string.IsNullOrEmpty(scenarioName))
				{
					if (manifest.Resources.ScenariosV2 != null)
					{
						ScenarioV2[] filteredScenariosV = manifest.Resources.GetFilteredScenariosV2();
						if (filteredScenariosV != null && filteredScenariosV.Count<ScenarioV2>() > 0)
						{
							foreach (ScenarioV2 scenarioV in filteredScenariosV)
							{
								if (scenarioV != null && string.Equals(scenarioV.Name, scenarioName, StringComparison.OrdinalIgnoreCase))
								{
									ULS.SendTraceTag(34928130U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "LiteModuleLink is loading script dependencies on for scenario '{0}' from filtered ScenariosV2.", new object[] { scenarioName });
									array = scenarioV.Deps.ToArray<string>();
									break;
								}
							}
						}
						if (array == null)
						{
							ULS.SendTraceTag(34928131U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "The scenario with the name '{0}' was not found in the filtered ScenariosV2.", new object[] { scenarioName });
						}
					}
					else if (manifest.Resources.Scenarios.ContainsKey(scenarioName))
					{
						ULS.SendTraceTag(34928132U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ModuleLink is loading script dependencies on for scenario '{0}'.", new object[] { scenarioName });
						array = manifest.Resources.Scenarios[scenarioName];
					}
					else
					{
						ULS.SendTraceTag(34928133U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "The scenario with the name '{0}' was not found.", new object[] { scenarioName });
					}
				}
				baseUrl = manifest.DefaultBaseUri.ToString();
				bootScriptPath = (string.IsNullOrEmpty(manifest.Resources.BootScript) ? "" : manifest.Resources.BootScript);
			}
			string text = JsonConvert.SerializeObject(dictionary);
			string text2 = JsonConvert.SerializeObject(array);
			string text3 = string.Format(CultureInfo.InvariantCulture, "$requirejsConfigData = {{localePaths:{0},deps:{1},baseUrl:\"{2}\"}};", new object[]
			{
				text,
				text2,
				SPHttpUtility.EcmaScriptStringLiteralEncode(baseUrl)
			});
			ULS.SendTraceTag(34928134U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "LiteModuleLink generated the RequireJS config block: '{0}'", new object[] { text3 });
			return text3;
		}

		// Token: 0x0400DE22 RID: 56866
		private const string RequireJsConfigScriptBlockFormat = "$requirejsConfigData = {{localePaths:{0},deps:{1},baseUrl:\"{2}\"}};";

		// Token: 0x0400DE23 RID: 56867
		private const string LoaderContextScriptBlockFormat = "window[\"_spModuleLink\"]={0};";

		// Token: 0x0400DE24 RID: 56868
		private const string RequireScriptName = "require";

		// Token: 0x0400DE25 RID: 56869
		private string requireJsConfigMetaDataScriptBlock = string.Empty;

		// Token: 0x0400DE26 RID: 56870
		private string bootScriptPath;

		// Token: 0x0400DE27 RID: 56871
		private static readonly Guid useCultureNameForLocalManifests = new Guid("C0022A12-6D19-4277-9DA7-EF61B16CFECC");
	}
}
