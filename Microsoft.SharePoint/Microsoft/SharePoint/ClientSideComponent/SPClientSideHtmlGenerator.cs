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

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010A0 RID: 4256
	internal sealed class SPClientSideHtmlGenerator
	{
		// Token: 0x0600ABC3 RID: 43971 RVA: 0x004511D0 File Offset: 0x0044F3D0
		internal SPClientSideHtmlGenerator(SPList currentList, SPListItem currentListItem, HttpResponse response, IClientSideDevCookie devCookie = null, IClientSideJavaScriptGenerator scriptGenerator = null, IClientSideComponentManifestReader componentManifestReader = null)
		{
			this.CurrentList = currentList;
			this.CurrentListItem = currentListItem;
			this.response = response;
			this.devCookie = devCookie;
			this.perfMarker = new PerformanceMarker();
			this.manifestReader = componentManifestReader ?? new SPClientSideComponentManifestReader();
			if (SPClientSideJavaScriptGenerator.RetryAssemblyForIe)
			{
				this.scriptGenerator = scriptGenerator ?? new SPClientSideJavaScriptGenerator(this.CurrentList, this.CurrentListItem, this.devCookie, this.manifestReader);
			}
			else
			{
				this.scriptGenerator = scriptGenerator ?? new SPClientSideJavaScriptGenerator(this.CurrentList, this.CurrentListItem, null, null);
			}
			this.WebPartManifests = new Dictionary<string, SPClientSideComponentManifest>();
		}

		// Token: 0x17003409 RID: 13321
		// (get) Token: 0x0600ABC4 RID: 43972 RVA: 0x00451278 File Offset: 0x0044F478
		// (set) Token: 0x0600ABC5 RID: 43973 RVA: 0x00451280 File Offset: 0x0044F480
		internal IDictionary<string, SPClientSideComponentManifest> WebPartManifests
		{
			get
			{
				return this.webPartManifests;
			}
			set
			{
				this.webPartManifests = value;
			}
		}

		// Token: 0x1700340A RID: 13322
		// (get) Token: 0x0600ABC6 RID: 43974 RVA: 0x00451289 File Offset: 0x0044F489
		internal static bool PreloadEnabled
		{
			get
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatScriptTags) && !SPRequestParameterUtility.GetValue<bool>(HttpContext.Current.Request, "omitScriptTags", SPRequestParameterSource.QueryStringValues);
			}
		}

		// Token: 0x1700340B RID: 13323
		// (get) Token: 0x0600ABC7 RID: 43975 RVA: 0x004512B6 File Offset: 0x0044F4B6
		internal static bool IsIEPreloadEnabled
		{
			get
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexSitePagesIEScriptPreload);
			}
		}

		// Token: 0x0600ABC8 RID: 43976 RVA: 0x004512C8 File Offset: 0x0044F4C8
		[Obsolete("Use Render")]
		internal string GenerateHtmlMarkup(SPClientSideApplicationManifest manifest, bool noRedirectionFlag = false, bool useDebugScript = false, CultureInfo culture = null, string moduleLoaderPath = null, string listItemSerializationOption = null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = null;
			if (this.CurrentList != null || this.CurrentListItem != null)
			{
				text = ((this.CurrentListItem != null) ? this.CurrentListItem.Title : this.CurrentList.Title);
			}
			CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
			string text2 = (currentUICulture.TextInfo.IsRightToLeft ? "rtl" : "ltr");
			string name = currentUICulture.Name;
			string text3 = this.GenerateHtmlHead(manifest, text, culture, useDebugScript, moduleLoaderPath);
			string text4 = this.GenerateHtmlBody(manifest, noRedirectionFlag, culture, listItemSerializationOption, useDebugScript);
			string text5 = string.Format(CultureInfo.InvariantCulture, "{0}\n{1}", new object[] { text3, text4 });
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\r\n<!DOCTYPE html>\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\" dir=\"{0}\" lang=\"{1}\">\r\n{2}\r\n</html>", new object[] { text2, name, text5 }));
			return stringBuilder.ToString();
		}

		// Token: 0x0600ABC9 RID: 43977 RVA: 0x004513B8 File Offset: 0x0044F5B8
		private static void RenderScriptPreload(string src, HtmlTextWriter writer)
		{
			if (string.IsNullOrEmpty(src))
			{
				return;
			}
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

		// Token: 0x0600ABCA RID: 43978 RVA: 0x0045141E File Offset: 0x0044F61E
		private static void RenderScript(string src, HtmlTextWriter writer)
		{
			if (string.IsNullOrEmpty(src))
			{
				return;
			}
			if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
			{
				CSPHelpers.AddCSPNonceAttribute(writer);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Src, src);
			writer.RenderBeginTag(HtmlTextWriterTag.Script);
			writer.RenderEndTag();
		}

		// Token: 0x0600ABCB RID: 43979 RVA: 0x0045145C File Offset: 0x0044F65C
		private static void RenderCssLink(string src, HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Rel, "stylesheet");
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "text/css");
			writer.AddAttribute(HtmlTextWriterAttribute.Src, src);
			writer.RenderBeginTag(HtmlTextWriterTag.Link);
			writer.RenderEndTag();
		}

		// Token: 0x0600ABCC RID: 43980 RVA: 0x00451490 File Offset: 0x0044F690
		private static void RenderCssLinks(SPClientSideApplicationManifest pageManifest, HtmlTextWriter writer)
		{
			string[] cssLinks = pageManifest.CssLinks;
			if (cssLinks != null)
			{
				foreach (string text in cssLinks)
				{
					SPClientSideHtmlGenerator.RenderCssLink(text, writer);
				}
			}
		}

		// Token: 0x0600ABCD RID: 43981 RVA: 0x004514C4 File Offset: 0x0044F6C4
		private static void RenderMeta(HtmlTextWriter writer)
		{
			writer.Write("<meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\">");
			writer.Write("<meta charset=\"utf-8\">");
			writer.Write("<meta name=\"viewport\" content=\"width=device-width,initial-scale=1\">");
			writer.Write("<meta name=\"GENERATOR\" content=\"Microsoft SharePoint\">");
			Uri url = HttpContext.Current.Request.Url;
			string text;
			if (MobileAppBanner.TryGenerateAppleAppBannerString(url, out text))
			{
				writer.Write(text);
			}
			string text2;
			if (MobileAppBanner.TryGenerateAndroidAppBannerString(url, out text2))
			{
				writer.Write(text2);
			}
			writer.Write("<link rel=\"shortcut icon\" href=\"/_layouts/15/images/favicon.ico?rev=43\" type=\"image/vnd.microsoft.icon\" id=\"favicon\">");
		}

		// Token: 0x0600ABCE RID: 43982 RVA: 0x0045153A File Offset: 0x0044F73A
		private void RenderPreloadScripts(string scriptTags, HtmlTextWriter writer)
		{
			this.perfMarker.StartPerfMark(writer, "scriptPreload", false);
			writer.Write(scriptTags);
			this.perfMarker.EndPerfMark(writer, "scriptPreload", false);
		}

		// Token: 0x0600ABCF RID: 43983 RVA: 0x00451568 File Offset: 0x0044F768
		private void RenderPreloadImages(string imagePreloadTags, HtmlTextWriter writer)
		{
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WEXImagePreload))
			{
				return;
			}
			if (writer != null && !string.IsNullOrWhiteSpace(imagePreloadTags))
			{
				this.perfMarker.StartPerfMark(writer, "imagePreload", false);
				writer.Write(imagePreloadTags);
				this.perfMarker.EndPerfMark(writer, "imagePreload", false);
			}
		}

		// Token: 0x0600ABD0 RID: 43984 RVA: 0x004515BC File Offset: 0x0044F7BC
		private static void RenderStartDocument(HtmlTextWriter writer)
		{
			writer.WriteLine("<!DOCTYPE html>");
			bool isRightToLeft = Thread.CurrentThread.CurrentUICulture.TextInfo.IsRightToLeft;
			string name = Thread.CurrentThread.CurrentUICulture.Name;
			writer.AddAttribute(HtmlTextWriterAttribute.Dir, isRightToLeft ? "rtl" : "ltr");
			writer.AddAttribute("lang", name);
			writer.RenderBeginTag(HtmlTextWriterTag.Html);
		}

		// Token: 0x0600ABD1 RID: 43985 RVA: 0x00451624 File Offset: 0x0044F824
		private static void ResetFabricFontBaseUrl(HtmlTextWriter writer)
		{
			if (!SPKillSwitch.IsActivated(SPClientSideHtmlGenerator.FontBaseUrlConfigKillSwitch, "12/05/2017", "Fabric web font base URL configuration"))
			{
				if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
				{
					writer.Write("<script " + CSPHelpers.FullScriptNonceAttribute + ">if(window) { window.FabricConfig={fontBaseUrl:''}}</script>");
					return;
				}
				writer.Write("<script>if(window) { window.FabricConfig={fontBaseUrl:''}}</script>");
			}
		}

		// Token: 0x0600ABD2 RID: 43986 RVA: 0x00451684 File Offset: 0x0044F884
		private void RenderHead(SPClientSideApplicationManifest manifest, SPClientSideComponentQueryResultCollection manifests, HtmlTextWriter writer, CultureInfo culture, bool useDebugScript, string moduleLoaderUrl)
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Head);
			SPClientSideHtmlGenerator.RenderMeta(writer);
			this.perfMarker.InitializePerfMarker(writer);
			this.perfMarker.StartPerfMark(writer, "head", false);
			SPClientSideHtmlGenerator.ResetFabricFontBaseUrl(writer);
			bool preloadEnabled = SPClientSideHtmlGenerator.PreloadEnabled;
			bool flag = !useDebugScript && "IE".Equals(HttpContext.Current.Request.Browser.Browser, StringComparison.Ordinal) && SPClientSideHtmlGenerator.IsIEPreloadEnabled && preloadEnabled;
			string text = null;
			if (preloadEnabled)
			{
				string text2;
				ScriptPreloader.Preload(manifest, SPKillSwitch.IsActivated(SPClientSideHtmlGenerator.DefensivePreloadKillSwitch, "01/11/2018", "Better control of preloaded components, refactored code") ? manifests : null, this.WebPartManifests, this.CurrentListItem, out text, out text2);
				this.perfMarker.StartPerfMark(writer, "preconnect", false);
				writer.Write(text2);
				this.perfMarker.EndPerfMark(writer, "preconnect", false);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Title);
			writer.Write(SPHttpUtility.HtmlEncode(this.GetTitle()));
			writer.RenderEndTag();
			this.perfMarker.StartPerfMark(writer, "renderCssLink", false);
			SPClientSideHtmlGenerator.RenderCssLinks(manifest, writer);
			this.perfMarker.EndPerfMark(writer, "renderCssLink", false);
			string text3 = SPClientSideHtmlGenerator.GenerateImagePreloadTags(this.CurrentListItem);
			this.RenderPreloadImages(text3, writer);
			if (flag)
			{
				this.RenderPreloadScripts(text, writer);
			}
			this.perfMarker.StartPerfMark(writer, "moduleLoaderScript", false);
			this.RenderLoaderScript(manifest, writer, moduleLoaderUrl, culture, preloadEnabled, useDebugScript);
			this.perfMarker.EndPerfMark(writer, "moduleLoaderScript", false);
			if (!flag && preloadEnabled)
			{
				this.RenderPreloadScripts(text, writer);
			}
			this.perfMarker.EndPerfMark(writer, "head", false);
			writer.RenderEndTag();
		}

		// Token: 0x0600ABD3 RID: 43987 RVA: 0x00451820 File Offset: 0x0044FA20
		private void RenderLoaderScript(SPClientSideApplicationManifest applicationManifest, HtmlTextWriter writer, string assemblyUrl, CultureInfo culture, bool preload, bool useDebugScript)
		{
			string text;
			if (!SPKillSwitch.IsActivated(SPClientSideHtmlGenerator.ExposeGetAssemblyUrlKillSwitch, "2017/10/23", "Expose GetAssemblyUrl to code outside ClientSideFramework dll"))
			{
				IClientSideAssemblyUrlGenerator clientSideAssemblyUrlGenerator = new SPClientSideAssemblyUrlGenerator(this.manifestReader, this.devCookie);
				text = ((!string.IsNullOrWhiteSpace(assemblyUrl)) ? assemblyUrl : clientSideAssemblyUrlGenerator.GetAssemblyUrl(applicationManifest, culture, useDebugScript));
			}
			else
			{
				text = ((!string.IsNullOrWhiteSpace(assemblyUrl)) ? assemblyUrl : this.GetAssemblyUrl(applicationManifest, culture, useDebugScript));
			}
			if (preload)
			{
				SPClientSideHtmlGenerator.RenderScriptPreload(text, writer);
			}
			SPClientSideHtmlGenerator.RenderScript(text, writer);
		}

		// Token: 0x0600ABD4 RID: 43988 RVA: 0x00451898 File Offset: 0x0044FA98
		private void RenderBody(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, HtmlTextWriter writer, bool noRedirectionFlag, CultureInfo culture, string listItemSerializationOption, bool useDebugScript)
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Body);
			this.perfMarker.StartPerfMark(writer, "body", false);
			this.RenderExecutionScript(applicationManifest, manifests, writer, noRedirectionFlag, culture, listItemSerializationOption, useDebugScript);
			this.perfMarker.EndPerfMark(writer, "body", false);
			writer.RenderEndTag();
		}

		// Token: 0x0600ABD5 RID: 43989 RVA: 0x004518E8 File Offset: 0x0044FAE8
		private void RenderExecutionScript(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, HtmlTextWriter writer, bool noRedirectionFlag, CultureInfo culture, string listItemSerializationOption, bool useDebugScript)
		{
			string text = this.scriptGenerator.GenerateInlineScriptContent(applicationManifest, manifests, noRedirectionFlag, culture, listItemSerializationOption, useDebugScript, null);
			if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
			{
				CSPHelpers.AddCSPNonceAttribute(writer);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Script);
			this.perfMarker.StartPerfMark(writer, "executionScript", true);
			writer.WriteLine("//<!--");
			writer.Write(text);
			writer.WriteLine("//-->");
			this.perfMarker.EndPerfMark(writer, "executionScript", true);
			writer.RenderEndTag();
		}

		// Token: 0x0600ABD6 RID: 43990 RVA: 0x00451977 File Offset: 0x0044FB77
		private string GetTitle()
		{
			if (this.CurrentList == null && this.CurrentListItem == null)
			{
				return string.Empty;
			}
			if (this.CurrentListItem == null)
			{
				return this.CurrentList.Title;
			}
			return this.CurrentListItem.Title;
		}

		// Token: 0x0600ABD7 RID: 43991 RVA: 0x004519AE File Offset: 0x0044FBAE
		private void Flush(HtmlTextWriter writer, bool flushResponse)
		{
			writer.Flush();
			if (flushResponse && this.response != null)
			{
				this.response.Flush();
			}
		}

		// Token: 0x0600ABD8 RID: 43992 RVA: 0x004519CC File Offset: 0x0044FBCC
		internal void Render(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, HtmlTextWriter writer, bool noRedirectionFlag = false, bool useDebugScript = false, CultureInfo culture = null, string moduleLoaderPath = null, string listItemSerializationOption = null, bool preload = true)
		{
			if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
			{
				CSPHelpers.AddCSPHeaders();
			}
			SPClientSideHtmlGenerator.RenderStartDocument(writer);
			this.RenderHead(applicationManifest, manifests, writer, culture, useDebugScript, moduleLoaderPath);
			this.Flush(writer, true);
			ULS.SendTraceTag(24912714U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Flushed Header");
			this.RenderBody(applicationManifest, manifests, writer, noRedirectionFlag, culture, listItemSerializationOption, useDebugScript);
			writer.RenderEndTag();
			this.Flush(writer, false);
			ULS.SendTraceTag(21594137U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Flushed Body");
		}

		// Token: 0x0600ABD9 RID: 43993 RVA: 0x00451A5C File Offset: 0x0044FC5C
		internal void RenderSpfxScripts(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, HtmlTextWriter writer, bool noRedirectionFlag = false, bool useDebugScript = false, CultureInfo culture = null, string assemblyUrl = null, string listItemSerializationOption = null)
		{
			this.RenderLoaderScript(applicationManifest, writer, assemblyUrl, culture, false, useDebugScript);
			this.RenderExecutionScript(applicationManifest, manifests, writer, noRedirectionFlag, culture, listItemSerializationOption, useDebugScript);
			this.Flush(writer, false);
			ULS.SendTraceTag(22290656U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Flushed response stream");
		}

		// Token: 0x0600ABDA RID: 43994 RVA: 0x00451A9C File Offset: 0x0044FC9C
		[Obsolete("Use RenderHead")]
		private string GenerateHtmlHead(SPClientSideApplicationManifest manifest, string title, CultureInfo culture, bool useDebugScript, string moduleLoaderUrl)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string[] cssLinks = manifest.CssLinks;
			StringBuilder stringBuilder2 = new StringBuilder();
			if (cssLinks != null)
			{
				foreach (string text in cssLinks)
				{
					stringBuilder2.AppendLine(string.Format(CultureInfo.InvariantCulture, "<link rel=\"stylesheet\" type=\"text/css\" href=\"{0}\">", new object[] { HttpUtility.HtmlAttributeEncode(text) }));
				}
			}
			StringBuilder stringBuilder3 = new StringBuilder();
			string text2 = moduleLoaderUrl ?? SPClientSideHtmlGenerator.GetModuleLoaderPath(culture, useDebugScript, null);
			if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
			{
				stringBuilder3.Append(string.Format(CultureInfo.InvariantCulture, "<script {1} type=\"text/javascript\" src=\"{0}\"></script>", new object[]
				{
					text2,
					CSPHelpers.FullScriptNonceAttribute
				}));
			}
			else
			{
				stringBuilder3.Append(string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\" src=\"{0}\"></script>", new object[] { text2 }));
			}
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "\r\n<head>\r\n<meta charset=\"utf-8\" />\r\n<meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\" />\r\n<meta name=\"viewport\" content=\"width=device-width,initial-scale=1\" />\r\n<meta name=\"GENERATOR\" content=\"Microsoft SharePoint\" />\r\n<link rel=\"shortcut icon\" href=\"/_layouts/15/images/favicon.ico?rev=43\" type=\"image/vnd.microsoft.icon\" id=\"favicon\" />\r\n{0}\r\n<title>{1}</title>\r\n{2}\r\n</head>\r\n", new object[]
			{
				stringBuilder2.ToString(),
				HttpUtility.HtmlAttributeEncode(title),
				stringBuilder3.ToString()
			}));
			return stringBuilder.ToString();
		}

		// Token: 0x0600ABDB RID: 43995 RVA: 0x00451BD4 File Offset: 0x0044FDD4
		[Obsolete("Use RenderBody")]
		private string GenerateHtmlBody(SPClientSideApplicationManifest manifest, bool noRedirectionFlag, CultureInfo culture, string listItemSerializationOption, bool useDebugScript)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = this.scriptGenerator.GenerateInlineScriptContent(manifest, null, noRedirectionFlag, culture, listItemSerializationOption, useDebugScript, null);
			this.WebPartManifests = this.scriptGenerator.WebPartsManifests;
			if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
			{
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "\r\n<body><script {1} type=\"text/javascript\">\r\n//<!--\r\n{0}\r\n//-->\r\n</script></body>", new object[]
				{
					text,
					CSPHelpers.FullScriptNonceAttribute
				}));
			}
			else
			{
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "\r\n<body><script type=\"text/javascript\">\r\n//<!--\r\n{0}\r\n//-->\r\n</script></body>", new object[] { text }));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600ABDC RID: 43996 RVA: 0x00451C78 File Offset: 0x0044FE78
		[Obsolete("Replaced with GetAssemblyUrl()")]
		internal static string GetModuleLoaderPath(CultureInfo culture, bool useDebugScript, IClientSideComponentManifestReader manifestReader = null)
		{
			SPClientSideLibraryManifest assemblyManifest = SPClientSideHtmlGenerator.GetAssemblyManifest(SPWellKnownComponentIds.SPLoaderComponentId, culture, useDebugScript, manifestReader, null);
			return SPClientSideHtmlGenerator.BuildAssemblyUrl(assemblyManifest, useDebugScript);
		}

		// Token: 0x0600ABDD RID: 43997 RVA: 0x00451C9C File Offset: 0x0044FE9C
		[Obsolete("Use SPClientSideAssemblyUrlGenerator instead")]
		internal string GetAssemblyUrl(SPClientSideApplicationManifest appManifest, CultureInfo culture, bool useDebugScript)
		{
			Guid guid = SPClientSideHtmlGenerator.ChooseAssemblyForApplication(appManifest, useDebugScript);
			SPClientSideLibraryManifest assemblyManifest = SPClientSideHtmlGenerator.GetAssemblyManifest(guid, culture, useDebugScript, this.manifestReader, this.devCookie);
			return SPClientSideHtmlGenerator.BuildAssemblyUrl(assemblyManifest, useDebugScript);
		}

		// Token: 0x0600ABDE RID: 43998 RVA: 0x00451CD0 File Offset: 0x0044FED0
		[Obsolete("Use SPClientSideAssemblyUrlGenerator instead")]
		private static Guid ChooseAssemblyForApplication(SPClientSideApplicationManifest appManifest, bool useDebugScript)
		{
			if (useDebugScript)
			{
				ULS.SendTraceTag(22402127U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "[SPClientSideHtmlGenerator.GetAssemblyUrl] Debug flag enabled. Using minimal assembly.", new object[0]));
				return SPWellKnownComponentIds.SPLoaderAssemblyComponentId;
			}
			if (appManifest == null || string.IsNullOrEmpty(appManifest.Id))
			{
				ULS.SendTraceTag(21839940U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[SPClientSideHtmlGenerator.GetAssemblyUrl] No application requested. Returning default assembly.", new object[0]));
				return SPWellKnownComponentIds.DefaultAssemblyComponentId;
			}
			if (appManifest.AssemblyId != Guid.Empty)
			{
				return appManifest.AssemblyId;
			}
			return SPWellKnownComponentIds.DefaultAssemblyComponentId;
		}

		// Token: 0x0600ABDF RID: 43999 RVA: 0x00451D68 File Offset: 0x0044FF68
		[Obsolete("Use SPClientSideAssemblyUrlGenerator instead")]
		private static SPClientSideLibraryManifest GetAssemblyManifest(Guid assemblyId, CultureInfo culture, bool useDebugScript, IClientSideComponentManifestReader manifestReader = null, IClientSideDevCookie devCookie = null)
		{
			manifestReader = manifestReader ?? new SPClientSideComponentManifestReader();
			SPClientSideComponentQueryResult clientSideComponentQueryResult = manifestReader.GetClientSideComponentQueryResult(assemblyId, devCookie);
			if (clientSideComponentQueryResult == null || clientSideComponentQueryResult.ManifestObject == null || clientSideComponentQueryResult.Status != SPClientSideQueryStatus.Success)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[SPClientSideHtmlGenerator.GetAssemblyManifest] Invalid assembly id '{0}'.", new object[] { assemblyId }));
			}
			SPClientSideLibraryManifest localizedLibraryManifest = LocalizedManifestHelper.GetLocalizedLibraryManifest(clientSideComponentQueryResult.ManifestObject as SPClientSideLibraryManifest, culture, useDebugScript);
			if (localizedLibraryManifest == null || localizedLibraryManifest.LoaderConfig == null || localizedLibraryManifest.LoaderConfig.EntryModuleId == null || localizedLibraryManifest.LoaderConfig.ScriptResources[localizedLibraryManifest.LoaderConfig.EntryModuleId] == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[SPClientSideHtmlGenerator.GetAssemblyManifest] Invalid assembly manifest with id '{0}'.", new object[] { assemblyId }));
			}
			return localizedLibraryManifest;
		}

		// Token: 0x0600ABE0 RID: 44000 RVA: 0x00451E33 File Offset: 0x00450033
		[Obsolete("Use SPClientSideAssemblyUrlGenerator instead")]
		private static string BuildAssemblyUrl(SPClientSideLibraryManifest assemblyManifest, bool useDebugScript)
		{
			return SPUrlUtility.CombineUrl(assemblyManifest.LoaderConfig.InternalModuleBaseUrls[0], SPClientSideHtmlGenerator.GetPathFromLoaderConfig(assemblyManifest.LoaderConfig.ScriptResources[assemblyManifest.LoaderConfig.EntryModuleId], useDebugScript));
		}

		// Token: 0x0600ABE1 RID: 44001 RVA: 0x00451E68 File Offset: 0x00450068
		[Obsolete("Use SPClientSideAssemblyUrlGenerator instead")]
		private static string GetPathFromLoaderConfig(SPClientSideModuleConfig moduleConfig, bool useDebugScript)
		{
			string text = null;
			SPClientSideComponentModulePath spclientSideComponentModulePath;
			if (moduleConfig.Type == ModuleConfigType.Path)
			{
				spclientSideComponentModulePath = moduleConfig.Path as SPClientSideComponentModulePath;
				if (spclientSideComponentModulePath == null)
				{
					text = moduleConfig.Path as string;
				}
			}
			else
			{
				if (moduleConfig.Type != ModuleConfigType.LocalizedPath)
				{
					ULS.SendTraceTag(19435911U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Path cannot be fetched from a '{0}' module config type.", new object[] { moduleConfig.Type }));
					throw new InvalidOperationException("Framework or unsupported module config type.");
				}
				if (moduleConfig.DefaultPath != null)
				{
					spclientSideComponentModulePath = moduleConfig.DefaultPath as SPClientSideComponentModulePath;
					if (spclientSideComponentModulePath == null)
					{
						text = moduleConfig.DefaultPath as string;
					}
				}
				else
				{
					if (moduleConfig.Paths == null || moduleConfig.Paths["default"] == null)
					{
						ULS.SendTraceTag(19435910U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not find default locale value in a localized module config.");
						throw new InvalidOperationException("Localized module config does not contain the default locale value.");
					}
					spclientSideComponentModulePath = moduleConfig.Paths["default"] as SPClientSideComponentModulePath;
					if (spclientSideComponentModulePath == null)
					{
						text = moduleConfig.Paths["default"] as string;
					}
				}
			}
			if (spclientSideComponentModulePath != null)
			{
				if (!useDebugScript || string.IsNullOrEmpty(spclientSideComponentModulePath.Debug))
				{
					return spclientSideComponentModulePath.Default;
				}
				return spclientSideComponentModulePath.Debug;
			}
			else
			{
				if (text != null)
				{
					return text;
				}
				ULS.SendTraceTag(19435912U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot find valid Path in module config.");
				throw new InvalidOperationException("Cannot find valid Path in module config.");
			}
		}

		// Token: 0x0600ABE2 RID: 44002 RVA: 0x00451FD0 File Offset: 0x004501D0
		private static string GenerateImagePreloadTags(SPListItem listItem)
		{
			return string.Empty;
		}

		// Token: 0x0400627A RID: 25210
		private const string HtmlMarkup = "\r\n<!DOCTYPE html>\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\" dir=\"{0}\" lang=\"{1}\">\r\n{2}\r\n</html>";

		// Token: 0x0400627B RID: 25211
		private const string HtmlHead = "\r\n<head>\r\n<meta charset=\"utf-8\" />\r\n<meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\" />\r\n<meta name=\"viewport\" content=\"width=device-width,initial-scale=1\" />\r\n<meta name=\"GENERATOR\" content=\"Microsoft SharePoint\" />\r\n<link rel=\"shortcut icon\" href=\"/_layouts/15/images/favicon.ico?rev=43\" type=\"image/vnd.microsoft.icon\" id=\"favicon\" />\r\n{0}\r\n<title>{1}</title>\r\n{2}\r\n</head>\r\n";

		// Token: 0x0400627C RID: 25212
		private const string csp_HtmlBody = "\r\n<body><script {1} type=\"text/javascript\">\r\n//<!--\r\n{0}\r\n//-->\r\n</script></body>";

		// Token: 0x0400627D RID: 25213
		private const string csp_HtmlBodyDeprecated = "\r\n<body><script {1} type=\"text/javascript\">\r\n{0}\r\n</script></body>";

		// Token: 0x0400627E RID: 25214
		private const string HtmlBody = "\r\n<body><script type=\"text/javascript\">\r\n//<!--\r\n{0}\r\n//-->\r\n</script></body>";

		// Token: 0x0400627F RID: 25215
		private const string HtmlBodyDeprecated = "\r\n<body><script type=\"text/javascript\">\r\n{0}\r\n</script></body>";

		// Token: 0x04006280 RID: 25216
		private const string CssLinkMarkup = "<link rel=\"stylesheet\" type=\"text/css\" href=\"{0}\">";

		// Token: 0x04006281 RID: 25217
		private const string ScriptTagMarkup = "<script type=\"text/javascript\" src=\"{0}\"></script>";

		// Token: 0x04006282 RID: 25218
		private const string csp_ScriptTagMarkup = "<script {1} type=\"text/javascript\" src=\"{0}\"></script>";

		// Token: 0x04006283 RID: 25219
		internal const string DefaultCultureKey = "default";

		// Token: 0x04006284 RID: 25220
		private const string LocaleOverrideQueryStringKey = "market";

		// Token: 0x04006285 RID: 25221
		private static readonly Guid ExposeGetAssemblyUrlKillSwitch = new Guid("{2A7A855A-7756-41A6-855E-9C3A93EB153F}");

		// Token: 0x04006286 RID: 25222
		private static readonly Guid FontBaseUrlConfigKillSwitch = new Guid("{340C48B4-EF92-4D8A-A535-8478BE085BDE}");

		// Token: 0x04006287 RID: 25223
		private static readonly Guid DefensivePreloadKillSwitch = new Guid("{EE17EFA4-9525-44DA-85EB-82261CA2CBB8}");

		// Token: 0x04006288 RID: 25224
		private readonly HttpResponse response;

		// Token: 0x04006289 RID: 25225
		private SPList CurrentList;

		// Token: 0x0400628A RID: 25226
		private SPListItem CurrentListItem;

		// Token: 0x0400628B RID: 25227
		private IDictionary<string, SPClientSideComponentManifest> webPartManifests;

		// Token: 0x0400628C RID: 25228
		private IClientSideDevCookie devCookie;

		// Token: 0x0400628D RID: 25229
		private PerformanceMarker perfMarker;

		// Token: 0x0400628E RID: 25230
		private IClientSideComponentManifestReader manifestReader;

		// Token: 0x0400628F RID: 25231
		private IClientSideJavaScriptGenerator scriptGenerator;
	}
}
