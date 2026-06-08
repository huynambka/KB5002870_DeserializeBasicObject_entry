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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[NonVisualControl]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class LiteModuleLink : BaseModuleLink, IModuleLinkForCSP
{
	private const string RequireJsConfigScriptBlockFormat = "$requirejsConfigData = {{localePaths:{0},deps:{1},baseUrl:\"{2}\"}};";

	private const string LoaderContextScriptBlockFormat = "window[\"_spModuleLink\"]={0};";

	private const string RequireScriptName = "require";

	private string requireJsConfigMetaDataScriptBlock = string.Empty;

	private string bootScriptPath;

	private static readonly Guid useCultureNameForLocalManifests = new Guid("C0022A12-6D19-4277-9DA7-EF61B16CFECC");

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		using (new SPMonitoredScope("LiteModuleLink Control PreRender", TraceSeverity.High))
		{
			base.OnPreRender(e);
			if (Page != null)
			{
				LoadManifest();
			}
		}
	}

	protected override void LoadManifest()
	{
		ULS.SendTraceTag(34928128u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "LiteModuleLink is attempting to load the resource manifest named '{0}' on the page '{1}'", base.ManifestName, base.PageUri);
		bool usingRedirectCookie = SPBaseManifest.UsingRedirectCookie;
		bool isLocalManifest;
		SPResourceManifest resourceManifest = SPResourceManifest.GetResourceManifest(base.ManifestName, out isLocalManifest, base.BypassManifestCache);
		string culture = string.Empty;
		LiteModuleLinkCacheValue liteModuleLinkCacheValue = null;
		if (!usingRedirectCookie)
		{
			culture = resourceManifest.GetCulture(isLocalManifest) ?? string.Empty;
			baseUrl = resourceManifest.DefaultBaseUri.ToString();
			liteModuleLinkCacheValue = LiteModuleLinkResultCache.Instance.GetData(base.ManifestName, resourceManifest.BuildNumber, baseUrl, culture, resourceManifest.CurrentResourcesVersion);
		}
		if (liteModuleLinkCacheValue != null)
		{
			requireJsConfigMetaDataScriptBlock = liteModuleLinkCacheValue.RequireJSConfigData;
			loaderContextScriptBlock = liteModuleLinkCacheValue.LoaderContextScriptBlock;
			requirePath = liteModuleLinkCacheValue.RequireJSPath;
			bootScriptPath = liteModuleLinkCacheValue.BootScriptPath;
			return;
		}
		requireJsConfigMetaDataScriptBlock = GetRequireJsConfigMetaDataScriptBlock(resourceManifest, base.ScenarioName, isLocalManifest, out baseUrl, out requirePath, out bootScriptPath);
		loaderContextScriptBlock = BaseModuleLink.GetLoaderContextScriptBlock(resourceManifest, base.ManifestName, base.ScenarioName, SPBaseManifest.UsingRedirectCookie);
		if (!usingRedirectCookie)
		{
			LiteModuleLinkCacheValue liteModuleLinkCacheValue2 = new LiteModuleLinkCacheValue();
			liteModuleLinkCacheValue2.RequireJSConfigData = requireJsConfigMetaDataScriptBlock;
			liteModuleLinkCacheValue2.RequireJSPath = requirePath;
			liteModuleLinkCacheValue2.LoaderContextScriptBlock = loaderContextScriptBlock;
			liteModuleLinkCacheValue2.BootScriptPath = bootScriptPath;
			LiteModuleLinkResultCache.Instance.UpdateData(base.ManifestName, resourceManifest.BuildNumber, baseUrl, culture, resourceManifest.CurrentResourcesVersion, liteModuleLinkCacheValue2);
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		using (SPControl.NewSPMonitoredScope("Lite ModuleLink Control Render"))
		{
			base.Render(writer);
			if (Page.Form != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext))
			{
				return;
			}
			ULS.SendTraceTag(34928129u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Lite ModuleLink is rendering inline on the '{0}' page because no ASP.NET Form is available.", base.PageUri);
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
			writer.AddAttribute("type", "text/javascript");
			writer.AddAttribute("id", "requireConfigMetadata");
			if (!string.IsNullOrEmpty(base.CSPNonce))
			{
				writer.AddAttribute("nonce", base.CSPNonce);
			}
			writer.RenderBeginTag("script");
			writer.Write(requireJsConfigMetaDataScriptBlock);
			writer.RenderEndTag();
			writer.AddAttribute("type", "text/javascript");
			writer.AddAttribute("src", GetRequireJSPath());
			writer.RenderBeginTag("script");
			writer.RenderEndTag();
			string value = SPUrlUtility.CombineUrl(baseUrl, bootScriptPath);
			writer.AddAttribute("type", "text/javascript");
			writer.AddAttribute("src", value);
			writer.RenderBeginTag("script");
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

	internal static IDictionary<string, string> GetLocaleScriptPathData(SPResourceManifest manifest, bool isLocalManifest, out string requirePath, string scenarioName = null)
	{
		IDictionary<string, string> dictionary = null;
		string culture = manifest.GetCulture(SPKillSwitch.IsActivated(useCultureNameForLocalManifests, "10/17/2017", "LiteModule Link - Use culture name for local manifests"));
		requirePath = null;
		if (manifest != null && manifest.Resources != null)
		{
			dictionary = new Dictionary<string, string>();
			foreach (ScriptResource script in manifest.Resources.Scripts)
			{
				if (string.Equals(script.Name, "require", StringComparison.OrdinalIgnoreCase))
				{
					string scriptPath = script.GetScriptPath(culture);
					string scriptUrl = BaseModuleLink.GetScriptUrl(manifest, scriptPath);
					requirePath = scriptUrl;
				}
				else if (script.Localized)
				{
					string scriptPath2 = script.GetScriptPath(culture);
					string text = BaseModuleLink.GetScriptUrl(manifest, scriptPath2);
					if (text.EndsWith(".js", StringComparison.OrdinalIgnoreCase))
					{
						text = text.Substring(0, text.Length - 3);
					}
					dictionary.Add(script.Name, text);
				}
			}
		}
		return dictionary;
	}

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
			dictionary = GetLocaleScriptPathData(manifest, isLocalManifest, out requirePath, scenarioName);
			if (!string.IsNullOrEmpty(scenarioName))
			{
				if (manifest.Resources.ScenariosV2 != null)
				{
					ScenarioV2[] filteredScenariosV = manifest.Resources.GetFilteredScenariosV2();
					if (filteredScenariosV != null && filteredScenariosV.Count() > 0)
					{
						ScenarioV2[] array2 = filteredScenariosV;
						foreach (ScenarioV2 scenarioV in array2)
						{
							if (scenarioV != null && string.Equals(scenarioV.Name, scenarioName, StringComparison.OrdinalIgnoreCase))
							{
								ULS.SendTraceTag(34928130u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "LiteModuleLink is loading script dependencies on for scenario '{0}' from filtered ScenariosV2.", scenarioName);
								array = scenarioV.Deps.ToArray();
								break;
							}
						}
					}
					if (array == null)
					{
						ULS.SendTraceTag(34928131u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "The scenario with the name '{0}' was not found in the filtered ScenariosV2.", scenarioName);
					}
				}
				else if (manifest.Resources.Scenarios.ContainsKey(scenarioName))
				{
					ULS.SendTraceTag(34928132u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ModuleLink is loading script dependencies on for scenario '{0}'.", scenarioName);
					array = manifest.Resources.Scenarios[scenarioName];
				}
				else
				{
					ULS.SendTraceTag(34928133u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "The scenario with the name '{0}' was not found.", scenarioName);
				}
			}
			baseUrl = manifest.DefaultBaseUri.ToString();
			bootScriptPath = (string.IsNullOrEmpty(manifest.Resources.BootScript) ? "" : manifest.Resources.BootScript);
		}
		string text = JsonConvert.SerializeObject((object)dictionary);
		string text2 = JsonConvert.SerializeObject((object)array);
		string text3 = string.Format(CultureInfo.InvariantCulture, "$requirejsConfigData = {{localePaths:{0},deps:{1},baseUrl:\"{2}\"}};", new object[3]
		{
			text,
			text2,
			SPHttpUtility.EcmaScriptStringLiteralEncode(baseUrl)
		});
		ULS.SendTraceTag(34928134u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "LiteModuleLink generated the RequireJS config block: '{0}'", text3);
		return text3;
	}
}
