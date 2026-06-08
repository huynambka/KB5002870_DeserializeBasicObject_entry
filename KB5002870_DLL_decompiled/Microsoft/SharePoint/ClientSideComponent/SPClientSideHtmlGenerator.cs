using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent;

internal sealed class SPClientSideHtmlGenerator
{
	private const string HtmlMarkup = "\r\n<!DOCTYPE html>\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\" dir=\"{0}\" lang=\"{1}\">\r\n{2}\r\n</html>";

	private const string HtmlHead = "\r\n<head>\r\n<meta charset=\"utf-8\" />\r\n<meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\" />\r\n<meta name=\"viewport\" content=\"width=device-width,initial-scale=1\" />\r\n<meta name=\"GENERATOR\" content=\"Microsoft SharePoint\" />\r\n<link rel=\"shortcut icon\" href=\"/_layouts/15/images/favicon.ico?rev=43\" type=\"image/vnd.microsoft.icon\" id=\"favicon\" />\r\n{0}\r\n<title>{1}</title>\r\n{2}\r\n</head>\r\n";

	private const string csp_HtmlBody = "\r\n<body><script {1} type=\"text/javascript\">\r\n//<!--\r\n{0}\r\n//-->\r\n</script></body>";

	private const string csp_HtmlBodyDeprecated = "\r\n<body><script {1} type=\"text/javascript\">\r\n{0}\r\n</script></body>";

	private const string HtmlBody = "\r\n<body><script type=\"text/javascript\">\r\n//<!--\r\n{0}\r\n//-->\r\n</script></body>";

	private const string HtmlBodyDeprecated = "\r\n<body><script type=\"text/javascript\">\r\n{0}\r\n</script></body>";

	private const string CssLinkMarkup = "<link rel=\"stylesheet\" type=\"text/css\" href=\"{0}\">";

	private const string ScriptTagMarkup = "<script type=\"text/javascript\" src=\"{0}\"></script>";

	private const string csp_ScriptTagMarkup = "<script {1} type=\"text/javascript\" src=\"{0}\"></script>";

	internal const string DefaultCultureKey = "default";

	private const string LocaleOverrideQueryStringKey = "market";

	private static readonly Guid ExposeGetAssemblyUrlKillSwitch = new Guid("{2A7A855A-7756-41A6-855E-9C3A93EB153F}");

	private static readonly Guid FontBaseUrlConfigKillSwitch = new Guid("{340C48B4-EF92-4D8A-A535-8478BE085BDE}");

	private static readonly Guid DefensivePreloadKillSwitch = new Guid("{EE17EFA4-9525-44DA-85EB-82261CA2CBB8}");

	private readonly HttpResponse response;

	private SPList CurrentList;

	private SPListItem CurrentListItem;

	private IDictionary<string, SPClientSideComponentManifest> webPartManifests;

	private IClientSideDevCookie devCookie;

	private PerformanceMarker perfMarker;

	private IClientSideComponentManifestReader manifestReader;

	private IClientSideJavaScriptGenerator scriptGenerator;

	internal IDictionary<string, SPClientSideComponentManifest> WebPartManifests
	{
		get
		{
			return webPartManifests;
		}
		set
		{
			webPartManifests = value;
		}
	}

	internal static bool PreloadEnabled
	{
		get
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatScriptTags))
			{
				return !SPRequestParameterUtility.GetValue<bool>(HttpContext.Current.Request, "omitScriptTags", SPRequestParameterSource.QueryStringValues);
			}
			return false;
		}
	}

	internal static bool IsIEPreloadEnabled => VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexSitePagesIEScriptPreload);

	internal SPClientSideHtmlGenerator(SPList currentList, SPListItem currentListItem, HttpResponse response, IClientSideDevCookie devCookie = null, IClientSideJavaScriptGenerator scriptGenerator = null, IClientSideComponentManifestReader componentManifestReader = null)
	{
		CurrentList = currentList;
		CurrentListItem = currentListItem;
		this.response = response;
		this.devCookie = devCookie;
		perfMarker = new PerformanceMarker();
		manifestReader = componentManifestReader ?? new SPClientSideComponentManifestReader();
		if (SPClientSideJavaScriptGenerator.RetryAssemblyForIe)
		{
			this.scriptGenerator = scriptGenerator ?? new SPClientSideJavaScriptGenerator(CurrentList, CurrentListItem, this.devCookie, manifestReader);
		}
		else
		{
			this.scriptGenerator = scriptGenerator ?? new SPClientSideJavaScriptGenerator(CurrentList, CurrentListItem);
		}
		WebPartManifests = new Dictionary<string, SPClientSideComponentManifest>();
	}

	[Obsolete("Use Render")]
	internal string GenerateHtmlMarkup(SPClientSideApplicationManifest manifest, bool noRedirectionFlag = false, bool useDebugScript = false, CultureInfo culture = null, string moduleLoaderPath = null, string listItemSerializationOption = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string title = null;
		if (CurrentList != null || CurrentListItem != null)
		{
			title = ((CurrentListItem != null) ? CurrentListItem.Title : CurrentList.Title);
		}
		CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
		string text = (currentUICulture.TextInfo.IsRightToLeft ? "rtl" : "ltr");
		string name = currentUICulture.Name;
		string text2 = GenerateHtmlHead(manifest, title, culture, useDebugScript, moduleLoaderPath);
		string text3 = GenerateHtmlBody(manifest, noRedirectionFlag, culture, listItemSerializationOption, useDebugScript);
		string text4 = string.Format(CultureInfo.InvariantCulture, "{0}\n{1}", new object[2] { text2, text3 });
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\r\n<!DOCTYPE html>\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\" dir=\"{0}\" lang=\"{1}\">\r\n{2}\r\n</html>", new object[3] { text, name, text4 }));
		return stringBuilder.ToString();
	}

	private static void RenderScriptPreload(string src, HtmlTextWriter writer)
	{
		if (!string.IsNullOrEmpty(src))
		{
			if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
			{
				CSPHelpers.AddCSPNonceAttribute(writer);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Href, src);
			writer.AddAttribute(HtmlTextWriterAttribute.Rel, "preload");
			writer.AddAttribute("as", "script");
			writer.RenderBeginTag(HtmlTextWriterTag.Link);
			writer.RenderEndTag();
		}
	}

	private static void RenderScript(string src, HtmlTextWriter writer)
	{
		if (!string.IsNullOrEmpty(src))
		{
			if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
			{
				CSPHelpers.AddCSPNonceAttribute(writer);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Src, src);
			writer.RenderBeginTag(HtmlTextWriterTag.Script);
			writer.RenderEndTag();
		}
	}

	private static void RenderCssLink(string src, HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Rel, "stylesheet");
		writer.AddAttribute(HtmlTextWriterAttribute.Type, "text/css");
		writer.AddAttribute(HtmlTextWriterAttribute.Src, src);
		writer.RenderBeginTag(HtmlTextWriterTag.Link);
		writer.RenderEndTag();
	}

	private static void RenderCssLinks(SPClientSideApplicationManifest pageManifest, HtmlTextWriter writer)
	{
		string[] cssLinks = pageManifest.CssLinks;
		if (cssLinks != null)
		{
			string[] array = cssLinks;
			foreach (string src in array)
			{
				RenderCssLink(src, writer);
			}
		}
	}

	private static void RenderMeta(HtmlTextWriter writer)
	{
		writer.Write("<meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\">");
		writer.Write("<meta charset=\"utf-8\">");
		writer.Write("<meta name=\"viewport\" content=\"width=device-width,initial-scale=1\">");
		writer.Write("<meta name=\"GENERATOR\" content=\"Microsoft SharePoint\">");
		Uri url = HttpContext.Current.Request.Url;
		if (MobileAppBanner.TryGenerateAppleAppBannerString(url, out var htmlElement))
		{
			writer.Write(htmlElement);
		}
		if (MobileAppBanner.TryGenerateAndroidAppBannerString(url, out var htmlElement2))
		{
			writer.Write(htmlElement2);
		}
		writer.Write("<link rel=\"shortcut icon\" href=\"/_layouts/15/images/favicon.ico?rev=43\" type=\"image/vnd.microsoft.icon\" id=\"favicon\">");
	}

	private void RenderPreloadScripts(string scriptTags, HtmlTextWriter writer)
	{
		perfMarker.StartPerfMark(writer, "scriptPreload");
		writer.Write(scriptTags);
		perfMarker.EndPerfMark(writer, "scriptPreload");
	}

	private void RenderPreloadImages(string imagePreloadTags, HtmlTextWriter writer)
	{
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WEXImagePreload) && writer != null && !string.IsNullOrWhiteSpace(imagePreloadTags))
		{
			perfMarker.StartPerfMark(writer, "imagePreload");
			writer.Write(imagePreloadTags);
			perfMarker.EndPerfMark(writer, "imagePreload");
		}
	}

	private static void RenderStartDocument(HtmlTextWriter writer)
	{
		writer.WriteLine("<!DOCTYPE html>");
		bool isRightToLeft = Thread.CurrentThread.CurrentUICulture.TextInfo.IsRightToLeft;
		string name = Thread.CurrentThread.CurrentUICulture.Name;
		writer.AddAttribute(HtmlTextWriterAttribute.Dir, isRightToLeft ? "rtl" : "ltr");
		writer.AddAttribute("lang", name);
		writer.RenderBeginTag(HtmlTextWriterTag.Html);
	}

	private static void ResetFabricFontBaseUrl(HtmlTextWriter writer)
	{
		if (!SPKillSwitch.IsActivated(FontBaseUrlConfigKillSwitch, "12/05/2017", "Fabric web font base URL configuration"))
		{
			if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
			{
				writer.Write("<script " + CSPHelpers.FullScriptNonceAttribute + ">if(window) { window.FabricConfig={fontBaseUrl:''}}</script>");
			}
			else
			{
				writer.Write("<script>if(window) { window.FabricConfig={fontBaseUrl:''}}</script>");
			}
		}
	}

	private void RenderHead(SPClientSideApplicationManifest manifest, SPClientSideComponentQueryResultCollection manifests, HtmlTextWriter writer, CultureInfo culture, bool useDebugScript, string moduleLoaderUrl)
	{
		writer.RenderBeginTag(HtmlTextWriterTag.Head);
		RenderMeta(writer);
		perfMarker.InitializePerfMarker(writer);
		perfMarker.StartPerfMark(writer, "head");
		ResetFabricFontBaseUrl(writer);
		bool preloadEnabled = PreloadEnabled;
		bool flag = !useDebugScript && "IE".Equals(HttpContext.Current.Request.Browser.Browser, StringComparison.Ordinal) && IsIEPreloadEnabled && preloadEnabled;
		string scriptTags = null;
		if (preloadEnabled)
		{
			ScriptPreloader.Preload(manifest, SPKillSwitch.IsActivated(DefensivePreloadKillSwitch, "01/11/2018", "Better control of preloaded components, refactored code") ? manifests : null, WebPartManifests, CurrentListItem, out scriptTags, out var preconnectTags);
			perfMarker.StartPerfMark(writer, "preconnect");
			writer.Write(preconnectTags);
			perfMarker.EndPerfMark(writer, "preconnect");
		}
		writer.RenderBeginTag(HtmlTextWriterTag.Title);
		writer.Write(SPHttpUtility.HtmlEncode(GetTitle()));
		writer.RenderEndTag();
		perfMarker.StartPerfMark(writer, "renderCssLink");
		RenderCssLinks(manifest, writer);
		perfMarker.EndPerfMark(writer, "renderCssLink");
		string imagePreloadTags = GenerateImagePreloadTags(CurrentListItem);
		RenderPreloadImages(imagePreloadTags, writer);
		if (flag)
		{
			RenderPreloadScripts(scriptTags, writer);
		}
		perfMarker.StartPerfMark(writer, "moduleLoaderScript");
		RenderLoaderScript(manifest, writer, moduleLoaderUrl, culture, preloadEnabled, useDebugScript);
		perfMarker.EndPerfMark(writer, "moduleLoaderScript");
		if (!flag && preloadEnabled)
		{
			RenderPreloadScripts(scriptTags, writer);
		}
		perfMarker.EndPerfMark(writer, "head");
		writer.RenderEndTag();
	}

	private void RenderLoaderScript(SPClientSideApplicationManifest applicationManifest, HtmlTextWriter writer, string assemblyUrl, CultureInfo culture, bool preload, bool useDebugScript)
	{
		string src;
		if (!SPKillSwitch.IsActivated(ExposeGetAssemblyUrlKillSwitch, "2017/10/23", "Expose GetAssemblyUrl to code outside ClientSideFramework dll"))
		{
			IClientSideAssemblyUrlGenerator clientSideAssemblyUrlGenerator = new SPClientSideAssemblyUrlGenerator(manifestReader, devCookie);
			src = ((!string.IsNullOrWhiteSpace(assemblyUrl)) ? assemblyUrl : clientSideAssemblyUrlGenerator.GetAssemblyUrl(applicationManifest, culture, useDebugScript));
		}
		else
		{
			src = ((!string.IsNullOrWhiteSpace(assemblyUrl)) ? assemblyUrl : GetAssemblyUrl(applicationManifest, culture, useDebugScript));
		}
		if (preload)
		{
			RenderScriptPreload(src, writer);
		}
		RenderScript(src, writer);
	}

	private void RenderBody(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, HtmlTextWriter writer, bool noRedirectionFlag, CultureInfo culture, string listItemSerializationOption, bool useDebugScript)
	{
		writer.RenderBeginTag(HtmlTextWriterTag.Body);
		perfMarker.StartPerfMark(writer, "body");
		RenderExecutionScript(applicationManifest, manifests, writer, noRedirectionFlag, culture, listItemSerializationOption, useDebugScript);
		perfMarker.EndPerfMark(writer, "body");
		writer.RenderEndTag();
	}

	private void RenderExecutionScript(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, HtmlTextWriter writer, bool noRedirectionFlag, CultureInfo culture, string listItemSerializationOption, bool useDebugScript)
	{
		string value = scriptGenerator.GenerateInlineScriptContent(applicationManifest, manifests, noRedirectionFlag, culture, listItemSerializationOption, useDebugScript);
		if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
		{
			CSPHelpers.AddCSPNonceAttribute(writer);
		}
		writer.RenderBeginTag(HtmlTextWriterTag.Script);
		perfMarker.StartPerfMark(writer, "executionScript", onlyJs: true);
		writer.WriteLine("//<!--");
		writer.Write(value);
		writer.WriteLine("//-->");
		perfMarker.EndPerfMark(writer, "executionScript", onlyJs: true);
		writer.RenderEndTag();
	}

	private string GetTitle()
	{
		if (CurrentList != null || CurrentListItem != null)
		{
			if (CurrentListItem == null)
			{
				return CurrentList.Title;
			}
			return CurrentListItem.Title;
		}
		return string.Empty;
	}

	private void Flush(HtmlTextWriter writer, bool flushResponse)
	{
		writer.Flush();
		if (flushResponse && response != null)
		{
			response.Flush();
		}
	}

	internal void Render(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, HtmlTextWriter writer, bool noRedirectionFlag = false, bool useDebugScript = false, CultureInfo culture = null, string moduleLoaderPath = null, string listItemSerializationOption = null, bool preload = true)
	{
		if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
		{
			CSPHelpers.AddCSPHeaders();
		}
		RenderStartDocument(writer);
		RenderHead(applicationManifest, manifests, writer, culture, useDebugScript, moduleLoaderPath);
		Flush(writer, flushResponse: true);
		ULS.SendTraceTag(24912714u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Flushed Header");
		RenderBody(applicationManifest, manifests, writer, noRedirectionFlag, culture, listItemSerializationOption, useDebugScript);
		writer.RenderEndTag();
		Flush(writer, flushResponse: false);
		ULS.SendTraceTag(21594137u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Flushed Body");
	}

	internal void RenderSpfxScripts(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, HtmlTextWriter writer, bool noRedirectionFlag = false, bool useDebugScript = false, CultureInfo culture = null, string assemblyUrl = null, string listItemSerializationOption = null)
	{
		RenderLoaderScript(applicationManifest, writer, assemblyUrl, culture, preload: false, useDebugScript);
		RenderExecutionScript(applicationManifest, manifests, writer, noRedirectionFlag, culture, listItemSerializationOption, useDebugScript);
		Flush(writer, flushResponse: false);
		ULS.SendTraceTag(22290656u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Flushed response stream");
	}

	[Obsolete("Use RenderHead")]
	private string GenerateHtmlHead(SPClientSideApplicationManifest manifest, string title, CultureInfo culture, bool useDebugScript, string moduleLoaderUrl)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string[] cssLinks = manifest.CssLinks;
		StringBuilder stringBuilder2 = new StringBuilder();
		if (cssLinks != null)
		{
			string[] array = cssLinks;
			foreach (string s in array)
			{
				stringBuilder2.AppendLine(string.Format(CultureInfo.InvariantCulture, "<link rel=\"stylesheet\" type=\"text/css\" href=\"{0}\">", new object[1] { HttpUtility.HtmlAttributeEncode(s) }));
			}
		}
		StringBuilder stringBuilder3 = new StringBuilder();
		string text = moduleLoaderUrl ?? GetModuleLoaderPath(culture, useDebugScript);
		if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
		{
			stringBuilder3.Append(string.Format(CultureInfo.InvariantCulture, "<script {1} type=\"text/javascript\" src=\"{0}\"></script>", new object[2]
			{
				text,
				CSPHelpers.FullScriptNonceAttribute
			}));
		}
		else
		{
			stringBuilder3.Append(string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\" src=\"{0}\"></script>", new object[1] { text }));
		}
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "\r\n<head>\r\n<meta charset=\"utf-8\" />\r\n<meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\" />\r\n<meta name=\"viewport\" content=\"width=device-width,initial-scale=1\" />\r\n<meta name=\"GENERATOR\" content=\"Microsoft SharePoint\" />\r\n<link rel=\"shortcut icon\" href=\"/_layouts/15/images/favicon.ico?rev=43\" type=\"image/vnd.microsoft.icon\" id=\"favicon\" />\r\n{0}\r\n<title>{1}</title>\r\n{2}\r\n</head>\r\n", new object[3]
		{
			stringBuilder2.ToString(),
			HttpUtility.HtmlAttributeEncode(title),
			stringBuilder3.ToString()
		}));
		return stringBuilder.ToString();
	}

	[Obsolete("Use RenderBody")]
	private string GenerateHtmlBody(SPClientSideApplicationManifest manifest, bool noRedirectionFlag, CultureInfo culture, string listItemSerializationOption, bool useDebugScript)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = scriptGenerator.GenerateInlineScriptContent(manifest, null, noRedirectionFlag, culture, listItemSerializationOption, useDebugScript);
		WebPartManifests = scriptGenerator.WebPartsManifests;
		if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
		{
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "\r\n<body><script {1} type=\"text/javascript\">\r\n//<!--\r\n{0}\r\n//-->\r\n</script></body>", new object[2]
			{
				text,
				CSPHelpers.FullScriptNonceAttribute
			}));
		}
		else
		{
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "\r\n<body><script type=\"text/javascript\">\r\n//<!--\r\n{0}\r\n//-->\r\n</script></body>", new object[1] { text }));
		}
		return stringBuilder.ToString();
	}

	[Obsolete("Replaced with GetAssemblyUrl()")]
	internal static string GetModuleLoaderPath(CultureInfo culture, bool useDebugScript, IClientSideComponentManifestReader manifestReader = null)
	{
		SPClientSideLibraryManifest assemblyManifest = GetAssemblyManifest(SPWellKnownComponentIds.SPLoaderComponentId, culture, useDebugScript, manifestReader);
		return BuildAssemblyUrl(assemblyManifest, useDebugScript);
	}

	[Obsolete("Use SPClientSideAssemblyUrlGenerator instead")]
	internal string GetAssemblyUrl(SPClientSideApplicationManifest appManifest, CultureInfo culture, bool useDebugScript)
	{
		Guid assemblyId = ChooseAssemblyForApplication(appManifest, useDebugScript);
		SPClientSideLibraryManifest assemblyManifest = GetAssemblyManifest(assemblyId, culture, useDebugScript, manifestReader, devCookie);
		return BuildAssemblyUrl(assemblyManifest, useDebugScript);
	}

	[Obsolete("Use SPClientSideAssemblyUrlGenerator instead")]
	private static Guid ChooseAssemblyForApplication(SPClientSideApplicationManifest appManifest, bool useDebugScript)
	{
		if (useDebugScript)
		{
			ULS.SendTraceTag(22402127u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "[SPClientSideHtmlGenerator.GetAssemblyUrl] Debug flag enabled. Using minimal assembly."));
			return SPWellKnownComponentIds.SPLoaderAssemblyComponentId;
		}
		if (appManifest == null || string.IsNullOrEmpty(appManifest.Id))
		{
			ULS.SendTraceTag(21839940u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[SPClientSideHtmlGenerator.GetAssemblyUrl] No application requested. Returning default assembly."));
			return SPWellKnownComponentIds.DefaultAssemblyComponentId;
		}
		if (appManifest.AssemblyId != Guid.Empty)
		{
			return appManifest.AssemblyId;
		}
		return SPWellKnownComponentIds.DefaultAssemblyComponentId;
	}

	[Obsolete("Use SPClientSideAssemblyUrlGenerator instead")]
	private static SPClientSideLibraryManifest GetAssemblyManifest(Guid assemblyId, CultureInfo culture, bool useDebugScript, IClientSideComponentManifestReader manifestReader = null, IClientSideDevCookie devCookie = null)
	{
		manifestReader = manifestReader ?? new SPClientSideComponentManifestReader();
		SPClientSideComponentQueryResult clientSideComponentQueryResult = manifestReader.GetClientSideComponentQueryResult(assemblyId, devCookie);
		if (clientSideComponentQueryResult == null || clientSideComponentQueryResult.ManifestObject == null || clientSideComponentQueryResult.Status != SPClientSideQueryStatus.Success)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[SPClientSideHtmlGenerator.GetAssemblyManifest] Invalid assembly id '{0}'.", new object[1] { assemblyId }));
		}
		SPClientSideLibraryManifest localizedLibraryManifest = LocalizedManifestHelper.GetLocalizedLibraryManifest(clientSideComponentQueryResult.ManifestObject as SPClientSideLibraryManifest, culture, useDebugScript);
		if (localizedLibraryManifest == null || localizedLibraryManifest.LoaderConfig == null || localizedLibraryManifest.LoaderConfig.EntryModuleId == null || localizedLibraryManifest.LoaderConfig.ScriptResources[localizedLibraryManifest.LoaderConfig.EntryModuleId] == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[SPClientSideHtmlGenerator.GetAssemblyManifest] Invalid assembly manifest with id '{0}'.", new object[1] { assemblyId }));
		}
		return localizedLibraryManifest;
	}

	[Obsolete("Use SPClientSideAssemblyUrlGenerator instead")]
	private static string BuildAssemblyUrl(SPClientSideLibraryManifest assemblyManifest, bool useDebugScript)
	{
		return SPUrlUtility.CombineUrl(assemblyManifest.LoaderConfig.InternalModuleBaseUrls[0], GetPathFromLoaderConfig(assemblyManifest.LoaderConfig.ScriptResources[assemblyManifest.LoaderConfig.EntryModuleId], useDebugScript));
	}

	[Obsolete("Use SPClientSideAssemblyUrlGenerator instead")]
	private static string GetPathFromLoaderConfig(SPClientSideModuleConfig moduleConfig, bool useDebugScript)
	{
		SPClientSideComponentModulePath sPClientSideComponentModulePath = null;
		string text = null;
		if (moduleConfig.Type == ModuleConfigType.Path)
		{
			sPClientSideComponentModulePath = moduleConfig.Path as SPClientSideComponentModulePath;
			if (sPClientSideComponentModulePath == null)
			{
				text = moduleConfig.Path as string;
			}
		}
		else
		{
			if (moduleConfig.Type != ModuleConfigType.LocalizedPath)
			{
				ULS.SendTraceTag(19435911u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Path cannot be fetched from a '{0}' module config type.", new object[1] { moduleConfig.Type }));
				throw new InvalidOperationException("Framework or unsupported module config type.");
			}
			if (moduleConfig.DefaultPath != null)
			{
				sPClientSideComponentModulePath = moduleConfig.DefaultPath as SPClientSideComponentModulePath;
				if (sPClientSideComponentModulePath == null)
				{
					text = moduleConfig.DefaultPath as string;
				}
			}
			else
			{
				if (moduleConfig.Paths == null || moduleConfig.Paths["default"] == null)
				{
					ULS.SendTraceTag(19435910u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not find default locale value in a localized module config.");
					throw new InvalidOperationException("Localized module config does not contain the default locale value.");
				}
				sPClientSideComponentModulePath = moduleConfig.Paths["default"] as SPClientSideComponentModulePath;
				if (sPClientSideComponentModulePath == null)
				{
					text = moduleConfig.Paths["default"] as string;
				}
			}
		}
		if (sPClientSideComponentModulePath != null)
		{
			if (!useDebugScript || string.IsNullOrEmpty(sPClientSideComponentModulePath.Debug))
			{
				return sPClientSideComponentModulePath.Default;
			}
			return sPClientSideComponentModulePath.Debug;
		}
		if (text != null)
		{
			return text;
		}
		ULS.SendTraceTag(19435912u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot find valid Path in module config.");
		throw new InvalidOperationException("Cannot find valid Path in module config.");
	}

	private static string GenerateImagePreloadTags(SPListItem listItem)
	{
		return string.Empty;
	}
}
