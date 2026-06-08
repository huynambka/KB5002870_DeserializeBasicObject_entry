using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.MicroService.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010B7 RID: 4279
	internal sealed class ScriptPreloader
	{
		// Token: 0x0600AC5F RID: 44127 RVA: 0x004555BC File Offset: 0x004537BC
		private ScriptPreloader(SPClientSideApplicationManifest manifest, SPClientSideComponentQueryResultCollection manifests, IDictionary<string, SPClientSideComponentManifest> webPartManifests, SPListItem listItem, StringBuilder scriptTags, StringBuilder preconnectTags)
		{
			this.manifest = manifest;
			this.manifests = manifests;
			this.webPartManifests = webPartManifests;
			this.listItem = listItem;
			this.scriptTags = scriptTags;
			this.preconnectTags = preconnectTags;
			this.isInternetExplorer = SPClientSideHtmlGenerator.IsIEPreloadEnabled && HttpContext.Current != null && "IE".Equals(HttpContext.Current.Request.Browser.Browser, StringComparison.Ordinal);
		}

		// Token: 0x0600AC60 RID: 44128 RVA: 0x00455654 File Offset: 0x00453854
		private void AddPreconnectUri(Uri uri)
		{
			if (uri != null && uri.IsAbsoluteUri)
			{
				string leftPart = uri.GetLeftPart(UriPartial.Authority);
				if (!this.preconnectedUrls.Contains(leftPart))
				{
					this.preconnectedUrls.Add(leftPart);
					this.preconnectTags.Append("<link rel=\"preconnect\" href=\"");
					this.preconnectTags.Append(leftPart);
					this.preconnectTags.Append("\" crossorigin>");
				}
			}
		}

		// Token: 0x0600AC61 RID: 44129 RVA: 0x004556C4 File Offset: 0x004538C4
		private void ResolveUrl(ref string url, SPClientSideComponentLoaderConfig loaderConfig)
		{
			Uri uri;
			if (!Uri.TryCreate(url, UriKind.Absolute, out uri))
			{
				url = Path.Combine(loaderConfig.InternalModuleBaseUrls[0], url);
				uri = new Uri(url);
			}
			this.AddPreconnectUri(uri);
		}

		// Token: 0x0600AC62 RID: 44130 RVA: 0x00455700 File Offset: 0x00453900
		private void AddExtraPageLayoutComponentIds(HashSet<Guid> dest)
		{
			IList<SPClientSidePrefetchDataGenerator> prefetchDataGenerators = SPClientSidePrefetchDataGeneratorFactory.GetPrefetchDataGenerators(this.listItem, this.webPartManifests);
			foreach (SPClientSidePrefetchDataGenerator spclientSidePrefetchDataGenerator in prefetchDataGenerators)
			{
				Guid[] preloadedComponentIds = spclientSidePrefetchDataGenerator.GetPreloadedComponentIds();
				if (preloadedComponentIds != null)
				{
					foreach (Guid guid in preloadedComponentIds)
					{
						dest.Add(guid);
					}
				}
			}
		}

		// Token: 0x0600AC63 RID: 44131 RVA: 0x00455790 File Offset: 0x00453990
		private void AppendScriptPreload(string src, string componentId, SPClientSideComponentLoaderConfig loaderConfig)
		{
			if (src == null || this.addedScripts.Contains(src))
			{
				return;
			}
			this.addedScripts.Add(src);
			this.ResolveUrl(ref src, loaderConfig);
			if (!this.isInternetExplorer)
			{
				this.scriptTags.Append("<link href=\"");
				this.scriptTags.Append(HttpUtility.HtmlAttributeEncode(src));
				this.scriptTags.Append("\" rel=\"preload\" as=\"script\" ");
				if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
				{
					this.scriptTags.Append(CSPHelpers.FullScriptNonceAttribute);
				}
				this.scriptTags.Append("data-sp-componentId=\"");
				this.scriptTags.Append(componentId);
				this.scriptTags.Append('"');
				this.scriptTags.Append('>');
				return;
			}
			if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
			{
				this.scriptTags.Append("<script ");
				this.scriptTags.Append(CSPHelpers.FullScriptNonceAttribute);
				this.scriptTags.Append(" src =\"");
			}
			else
			{
				this.scriptTags.Append("<script src=\"");
			}
			this.scriptTags.Append(HttpUtility.HtmlAttributeEncode(src));
			this.scriptTags.Append("\"></script>");
		}

		// Token: 0x0600AC64 RID: 44132 RVA: 0x004558E5 File Offset: 0x00453AE5
		private void AppendPath(SPClientSideModuleConfig moduleConfig, string componentId, SPClientSideComponentLoaderConfig loaderConfig)
		{
			this.AppendScriptPreload(moduleConfig.Path as string, componentId, loaderConfig);
		}

		// Token: 0x0600AC65 RID: 44133 RVA: 0x004558FC File Offset: 0x00453AFC
		private void AppendLocalizedPath(SPClientSideModuleConfig moduleConfig, string componentId, SPClientSideComponentLoaderConfig loaderConfig)
		{
			SPClientSideComponentModulePath spclientSideComponentModulePath = moduleConfig.DefaultPath as SPClientSideComponentModulePath;
			if (spclientSideComponentModulePath == null)
			{
				return;
			}
			this.AppendScriptPreload(spclientSideComponentModulePath.Default, componentId, loaderConfig);
		}

		// Token: 0x0600AC66 RID: 44134 RVA: 0x00455928 File Offset: 0x00453B28
		private void PreloadManifest(SPClientSideComponentManifest componentManifest)
		{
			SPClientSideComponentLoaderConfig loaderConfig = componentManifest.LoaderConfig;
			Dictionary<string, SPClientSideModuleConfig> scriptResources = loaderConfig.ScriptResources;
			foreach (SPClientSideModuleConfig spclientSideModuleConfig in scriptResources.Values)
			{
				switch (spclientSideModuleConfig.Type)
				{
				case ModuleConfigType.Path:
					this.AppendPath(spclientSideModuleConfig, componentManifest.Id, loaderConfig);
					break;
				case ModuleConfigType.LocalizedPath:
					this.AppendLocalizedPath(spclientSideModuleConfig, componentManifest.Id, loaderConfig);
					break;
				}
			}
		}

		// Token: 0x0600AC67 RID: 44135 RVA: 0x004559BC File Offset: 0x00453BBC
		private void RenderIEDefineFunction()
		{
			if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
			{
				this.scriptTags.Append("<script ");
				this.scriptTags.Append(CSPHelpers.FullScriptNonceAttribute);
				this.scriptTags.Append(">!function(){\r\nwindow.__spfxPreloadedModules={};\r\nwindow.define=function(id,d,f){\r\nwindow.__spfxPreloadedModules[id]={id:id,deps:d,f:f};\r\n};\r\n}();</script>");
				return;
			}
			this.scriptTags.Append("<script>!function(){\r\nwindow.__spfxPreloadedModules={};\r\nwindow.define=function(id,d,f){\r\nwindow.__spfxPreloadedModules[id]={id:id,deps:d,f:f};\r\n};\r\n}();</script>");
		}

		// Token: 0x0600AC68 RID: 44136 RVA: 0x00455A2C File Offset: 0x00453C2C
		private void Preload()
		{
			SPClientSideComponentManifestReader spclientSideComponentManifestReader = new SPClientSideComponentManifestReader();
			HashSet<Guid> componentIdsFromLayoutContent = ClientSidePageGenerator.GetComponentIdsFromLayoutContent(this.listItem, new int?(1));
			int num = 2;
			if (!SPKillSwitch.IsActivated(SPClientSidePrefetchDataGeneratorFactory.TeamsiteHomePageV2KillSwitch, "02/06/2018", "Preload More web parts for Teamsite Home V2 experiment") && this.listItem != null && SPClientSidePrefetchDataGeneratorFactory.IsModernTeamSiteHomePage(this.listItem))
			{
				string text = this.listItem.Properties[SPClientSidePrefetchDataGeneratorFactory.DefaultCanvasContentVersionKey] as string;
				if (SPClientSidePrefetchDataGeneratorFactory.TeamSiteHomepageV2ContentVersion.Equals(text, StringComparison.OrdinalIgnoreCase) || SPClientSidePrefetchDataGeneratorFactory.TeamSiteHomepageV2_1ContentVersion.Equals(text, StringComparison.OrdinalIgnoreCase))
				{
					num = 4;
				}
			}
			HashSet<Guid> componentIdsFromCanvasContent = ClientSidePageGenerator.GetComponentIdsFromCanvasContent(this.listItem, new int?(num));
			this.AddExtraPageLayoutComponentIds(componentIdsFromCanvasContent);
			if (componentIdsFromLayoutContent != null)
			{
				componentIdsFromCanvasContent.UnionWith(componentIdsFromLayoutContent);
			}
			if (ScriptPreloader.ShouldProcessComponentDependency)
			{
				ClientSidePageGenerator.GetDynamicDependeciesFromCanvasContent(this.listItem);
				componentIdsFromCanvasContent.UnionWith(componentIdsFromLayoutContent.Take<Guid>(2));
			}
			this.webPartManifestIdsFromContent = componentIdsFromCanvasContent.ToList<Guid>();
			Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
			if (this.isInternetExplorer)
			{
				this.RenderIEDefineFunction();
			}
			SPClientSideComponentQueryResultCollection clientSideComponentQueryResultCollection;
			if (this.manifests == null)
			{
				clientSideComponentQueryResultCollection = spclientSideComponentManifestReader.GetClientSideComponentQueryResultCollection(componentIdsFromCanvasContent.ToArray<Guid>(), SPContext.Current.Web, null);
				using (IEnumerator<SPClientSideComponentQueryResult> enumerator = clientSideComponentQueryResultCollection.Items.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPClientSideComponentQueryResult spclientSideComponentQueryResult = enumerator.Current;
						Guid idGuid = spclientSideComponentQueryResult.IdGuid;
						if (!ScriptPreloader.prebundledComponentIds.Contains(idGuid))
						{
							SPClientSideComponentManifest localizedComponentManifest = LocalizedManifestHelper.GetLocalizedComponentManifest(spclientSideComponentQueryResult.ManifestObject, CultureInfo.CurrentUICulture, false);
							if (localizedComponentManifest != null && (localizedComponentManifest.ComponentType == SPClientSideComponentType.WebPart || ScriptPreloader.preloadedNonWebPartComponentIds.Contains(idGuid)))
							{
								this.PreloadManifest(localizedComponentManifest);
								ScriptPreloader.UpdateWebPartManifestToAliasMap(dictionary, localizedComponentManifest);
							}
						}
					}
					goto IL_02B4;
				}
			}
			clientSideComponentQueryResultCollection = this.manifests;
			clientSideComponentQueryResultCollection.Items.Select<SPClientSideComponentQueryResult, Guid>((SPClientSideComponentQueryResult qr) => qr.IdGuid).ToArray<Guid>();
			bool flag = SPKillSwitch.IsActivated(ScriptPreloader.PreloadNonWebPartComponentsKillSwitch, "04/10/2018", "PreloadNonWebpartComponents");
			foreach (SPClientSideComponentQueryResult spclientSideComponentQueryResult2 in clientSideComponentQueryResultCollection.Items)
			{
				SPClientSideComponentManifest localizedComponentManifest2 = LocalizedManifestHelper.GetLocalizedComponentManifest(spclientSideComponentQueryResult2.ManifestObject, CultureInfo.CurrentUICulture, false);
				Guid idGuid2 = spclientSideComponentQueryResult2.IdGuid;
				if (localizedComponentManifest2 != null && !ScriptPreloader.prebundledComponentIds.Contains(idGuid2))
				{
					if (localizedComponentManifest2.ComponentType == SPClientSideComponentType.WebPart)
					{
						if (componentIdsFromCanvasContent != null && !componentIdsFromCanvasContent.Contains(idGuid2))
						{
							continue;
						}
					}
					else if ((!flag && !ScriptPreloader.preloadedNonWebPartComponentIds.Contains(idGuid2)) || (flag && idGuid2 != ScriptPreloader.WebpartSharedComponentId && idGuid2 != ScriptPreloader.DataProvidersComponentId && idGuid2 != ScriptPreloader.ComponentLayoutsComponentId))
					{
						continue;
					}
					this.PreloadManifest(localizedComponentManifest2);
					ScriptPreloader.UpdateWebPartManifestToAliasMap(dictionary, localizedComponentManifest2);
				}
			}
			IL_02B4:
			this.LogWebPartsOnPage(dictionary);
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.UseMediaThumbnailService))
			{
				this.AddPreconnectUri(new Uri(MediaTAServiceManager.MediaTAServiceHostUrl));
			}
		}

		// Token: 0x0600AC69 RID: 44137 RVA: 0x00455D30 File Offset: 0x00453F30
		private static void UpdateWebPartManifestToAliasMap(Dictionary<Guid, string> webPartManifestMap, SPClientSideComponentManifest componentManifest)
		{
			try
			{
				SPClientSideWebPartManifest spclientSideWebPartManifest = componentManifest as SPClientSideWebPartManifest;
				if (spclientSideWebPartManifest != null)
				{
					webPartManifestMap[Guid.Parse(spclientSideWebPartManifest.Id)] = spclientSideWebPartManifest.Alias;
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(23863568U, ULSCat.msoulscat_WSS_General, ex);
			}
		}

		// Token: 0x1700341D RID: 13341
		// (get) Token: 0x0600AC6A RID: 44138 RVA: 0x00455D84 File Offset: 0x00453F84
		private static bool ShouldProcessComponentDependency
		{
			get
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WEXDynamicComponentDependency);
			}
		}

		// Token: 0x0600AC6B RID: 44139 RVA: 0x00455D94 File Offset: 0x00453F94
		private void LogWebPartsOnPage(Dictionary<Guid, string> webPartManifestMap)
		{
			if (this.webPartManifestIdsFromContent != null)
			{
				try
				{
					string[] array = new string[this.webPartManifestIdsFromContent.Count];
					for (int i = 0; i < this.webPartManifestIdsFromContent.Count; i++)
					{
						Guid guid = this.webPartManifestIdsFromContent[i];
						string text;
						if (webPartManifestMap.TryGetValue(guid, out text))
						{
							array[i] = text;
						}
						else if (guid.Equals(ScriptPreloader.RichTextEditorManifestId))
						{
							array[i] = "RTE";
						}
						else
						{
							array[i] = guid.ToString("D");
						}
					}
					SPUserEngagement.WriteLog("ModernWebPartsOnPage", new Dictionary<string, object>
					{
						{
							"ApplicationAlias",
							this.manifest.Alias
						},
						{
							"Count",
							array.Length.ToString()
						},
						{
							"Aliases",
							string.Join(";", array)
						}
					});
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(23863569U, ULSCat.msoulscat_WSS_General, ex);
				}
			}
		}

		// Token: 0x0600AC6C RID: 44140 RVA: 0x00455E98 File Offset: 0x00454098
		internal static void Preload(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, IDictionary<string, SPClientSideComponentManifest> webPartManifests, SPListItem listItem, out string scriptTags, out string preconnectTags)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPClientSideHtmlGenerator+ScriptPreloader.Preload", TaggingUtilities.ReserveTag(23863570U), TaggingUtilities.ReserveTag(23863571U), TaggingUtilities.ReserveTag(23863572U), SPLogType.Engagement, null))
			{
				using (new SPMonitoredScope("SPClientSideHtmlGenerator+ScriptPreloader.Preload.Counter", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter()
				}))
				{
					try
					{
						StringBuilder stringBuilder = new StringBuilder(3111);
						StringBuilder stringBuilder2 = new StringBuilder(61);
						ScriptPreloader scriptPreloader = new ScriptPreloader(applicationManifest, manifests, webPartManifests, listItem, stringBuilder, stringBuilder2);
						scriptPreloader.Preload();
						scriptTags = stringBuilder.ToString();
						preconnectTags = stringBuilder2.ToString();
						spreliabilityMonitor.Success(null);
					}
					catch (Exception ex)
					{
						ULS.SendExceptionTag(23863573U, ULSCat.msoulscat_WSS_General, ex, "Exception in SPClientSideHtmlGenerator+ScriptPreloader.Preload.", new object[0]);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23863574U), ex, null);
						scriptTags = string.Empty;
						preconnectTags = string.Empty;
					}
				}
			}
		}

		// Token: 0x040062F1 RID: 25329
		private static readonly Guid PreloadNonWebPartComponentsKillSwitch = new Guid("{94589B3A-E0D0-4B4E-9B1B-6EAD0A22E129}");

		// Token: 0x040062F2 RID: 25330
		private readonly SPClientSideApplicationManifest manifest;

		// Token: 0x040062F3 RID: 25331
		private readonly SPClientSideComponentQueryResultCollection manifests;

		// Token: 0x040062F4 RID: 25332
		private IDictionary<string, SPClientSideComponentManifest> webPartManifests;

		// Token: 0x040062F5 RID: 25333
		private readonly SPListItem listItem;

		// Token: 0x040062F6 RID: 25334
		private readonly StringBuilder scriptTags;

		// Token: 0x040062F7 RID: 25335
		private readonly StringBuilder preconnectTags;

		// Token: 0x040062F8 RID: 25336
		private readonly HashSet<string> addedScripts = new HashSet<string>(StringComparer.Ordinal);

		// Token: 0x040062F9 RID: 25337
		private readonly HashSet<string> preconnectedUrls = new HashSet<string>(StringComparer.Ordinal);

		// Token: 0x040062FA RID: 25338
		private List<Guid> webPartManifestIdsFromContent;

		// Token: 0x040062FB RID: 25339
		private readonly bool isInternetExplorer;

		// Token: 0x040062FC RID: 25340
		private static readonly Guid RichTextEditorManifestId = new Guid("4d5eb168-6729-49a8-aec7-0e397f486b6e");

		// Token: 0x040062FD RID: 25341
		private static readonly HashSet<Guid> prebundledComponentIds = new HashSet<Guid>
		{
			new Guid("73e1dc6c-8441-42cc-ad47-4bd3659f8a3a"),
			new Guid("7263c7d0-1d6a-45ec-8d85-d4d1d234171b"),
			new Guid("8217e442-8ed3-41fd-957d-b112e841286a"),
			new Guid("cc2cc925-b5be-41bb-880a-f0f8030c6aff")
		};

		// Token: 0x040062FE RID: 25342
		private static readonly Guid ComponentLayoutsComponentId = new Guid("5dc33b5c-db72-4f7f-b248-6b32e6408bc7");

		// Token: 0x040062FF RID: 25343
		private static readonly Guid WebpartSharedComponentId = new Guid("914330ee-2df2-4f6e-a858-30c23a812408");

		// Token: 0x04006300 RID: 25344
		private static readonly Guid DataProvidersComponentId = new Guid("1cea229f-b208-4202-8014-22503d92a019");

		// Token: 0x04006301 RID: 25345
		private static readonly Guid HeroLayoutComponentId = new Guid("9586b262-54de-4b27-9eb9-34c671400c33");

		// Token: 0x04006302 RID: 25346
		private static readonly Guid CarouselLayoutComponentId = new Guid("8ac0c53c-e8d0-4e3e-87d0-7449eb0d4027");

		// Token: 0x04006303 RID: 25347
		private static readonly Guid CompactCardLayoutComponentId = new Guid("abfccb4d-fcbc-4720-8bcc-6183ce66c391");

		// Token: 0x04006304 RID: 25348
		private static readonly Guid MasonryLayoutComponentId = new Guid("828b2762-67ad-4bfd-94e8-5f678fd83664");

		// Token: 0x04006305 RID: 25349
		private static readonly HashSet<Guid> preloadedNonWebPartComponentIds = new HashSet<Guid>
		{
			ScriptPreloader.ComponentLayoutsComponentId,
			ScriptPreloader.WebpartSharedComponentId,
			ScriptPreloader.DataProvidersComponentId,
			ScriptPreloader.HeroLayoutComponentId,
			ScriptPreloader.CarouselLayoutComponentId,
			ScriptPreloader.CompactCardLayoutComponentId,
			ScriptPreloader.MasonryLayoutComponentId
		};
	}
}
