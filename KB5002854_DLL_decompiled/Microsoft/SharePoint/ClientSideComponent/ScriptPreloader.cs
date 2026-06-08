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

namespace Microsoft.SharePoint.ClientSideComponent;

internal sealed class ScriptPreloader
{
	private static readonly Guid PreloadNonWebPartComponentsKillSwitch = new Guid("{94589B3A-E0D0-4B4E-9B1B-6EAD0A22E129}");

	private readonly SPClientSideApplicationManifest manifest;

	private readonly SPClientSideComponentQueryResultCollection manifests;

	private IDictionary<string, SPClientSideComponentManifest> webPartManifests;

	private readonly SPListItem listItem;

	private readonly StringBuilder scriptTags;

	private readonly StringBuilder preconnectTags;

	private readonly HashSet<string> addedScripts = new HashSet<string>(StringComparer.Ordinal);

	private readonly HashSet<string> preconnectedUrls = new HashSet<string>(StringComparer.Ordinal);

	private List<Guid> webPartManifestIdsFromContent;

	private readonly bool isInternetExplorer;

	private static readonly Guid RichTextEditorManifestId = new Guid("4d5eb168-6729-49a8-aec7-0e397f486b6e");

	private static readonly HashSet<Guid> prebundledComponentIds = new HashSet<Guid>
	{
		new Guid("73e1dc6c-8441-42cc-ad47-4bd3659f8a3a"),
		new Guid("7263c7d0-1d6a-45ec-8d85-d4d1d234171b"),
		new Guid("8217e442-8ed3-41fd-957d-b112e841286a"),
		new Guid("cc2cc925-b5be-41bb-880a-f0f8030c6aff")
	};

	private static readonly Guid ComponentLayoutsComponentId = new Guid("5dc33b5c-db72-4f7f-b248-6b32e6408bc7");

	private static readonly Guid WebpartSharedComponentId = new Guid("914330ee-2df2-4f6e-a858-30c23a812408");

	private static readonly Guid DataProvidersComponentId = new Guid("1cea229f-b208-4202-8014-22503d92a019");

	private static readonly Guid HeroLayoutComponentId = new Guid("9586b262-54de-4b27-9eb9-34c671400c33");

	private static readonly Guid CarouselLayoutComponentId = new Guid("8ac0c53c-e8d0-4e3e-87d0-7449eb0d4027");

	private static readonly Guid CompactCardLayoutComponentId = new Guid("abfccb4d-fcbc-4720-8bcc-6183ce66c391");

	private static readonly Guid MasonryLayoutComponentId = new Guid("828b2762-67ad-4bfd-94e8-5f678fd83664");

	private static readonly HashSet<Guid> preloadedNonWebPartComponentIds = new HashSet<Guid> { ComponentLayoutsComponentId, WebpartSharedComponentId, DataProvidersComponentId, HeroLayoutComponentId, CarouselLayoutComponentId, CompactCardLayoutComponentId, MasonryLayoutComponentId };

	private static bool ShouldProcessComponentDependency => VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WEXDynamicComponentDependency);

	private ScriptPreloader(SPClientSideApplicationManifest manifest, SPClientSideComponentQueryResultCollection manifests, IDictionary<string, SPClientSideComponentManifest> webPartManifests, SPListItem listItem, StringBuilder scriptTags, StringBuilder preconnectTags)
	{
		this.manifest = manifest;
		this.manifests = manifests;
		this.webPartManifests = webPartManifests;
		this.listItem = listItem;
		this.scriptTags = scriptTags;
		this.preconnectTags = preconnectTags;
		isInternetExplorer = SPClientSideHtmlGenerator.IsIEPreloadEnabled && HttpContext.Current != null && "IE".Equals(HttpContext.Current.Request.Browser.Browser, StringComparison.Ordinal);
	}

	private void AddPreconnectUri(Uri uri)
	{
		if (uri != null && uri.IsAbsoluteUri)
		{
			string leftPart = uri.GetLeftPart(UriPartial.Authority);
			if (!preconnectedUrls.Contains(leftPart))
			{
				preconnectedUrls.Add(leftPart);
				preconnectTags.Append("<link rel=\"preconnect\" href=\"");
				preconnectTags.Append(leftPart);
				preconnectTags.Append("\" crossorigin>");
			}
		}
	}

	private void ResolveUrl(ref string url, SPClientSideComponentLoaderConfig loaderConfig)
	{
		if (!Uri.TryCreate(url, UriKind.Absolute, out var result))
		{
			url = Path.Combine(loaderConfig.InternalModuleBaseUrls[0], url);
			result = new Uri(url);
		}
		AddPreconnectUri(result);
	}

	private void AddExtraPageLayoutComponentIds(HashSet<Guid> dest)
	{
		IList<SPClientSidePrefetchDataGenerator> prefetchDataGenerators = SPClientSidePrefetchDataGeneratorFactory.GetPrefetchDataGenerators(listItem, webPartManifests);
		foreach (SPClientSidePrefetchDataGenerator item2 in prefetchDataGenerators)
		{
			Guid[] preloadedComponentIds = item2.GetPreloadedComponentIds();
			if (preloadedComponentIds != null)
			{
				Guid[] array = preloadedComponentIds;
				foreach (Guid item in array)
				{
					dest.Add(item);
				}
			}
		}
	}

	private void AppendScriptPreload(string src, string componentId, SPClientSideComponentLoaderConfig loaderConfig)
	{
		if (src == null || addedScripts.Contains(src))
		{
			return;
		}
		addedScripts.Add(src);
		ResolveUrl(ref src, loaderConfig);
		if (!isInternetExplorer)
		{
			scriptTags.Append("<link href=\"");
			scriptTags.Append(HttpUtility.HtmlAttributeEncode(src));
			scriptTags.Append("\" rel=\"preload\" as=\"script\" ");
			if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
			{
				scriptTags.Append(CSPHelpers.FullScriptNonceAttribute);
			}
			scriptTags.Append("data-sp-componentId=\"");
			scriptTags.Append(componentId);
			scriptTags.Append('"');
			scriptTags.Append('>');
		}
		else
		{
			if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
			{
				scriptTags.Append("<script ");
				scriptTags.Append(CSPHelpers.FullScriptNonceAttribute);
				scriptTags.Append(" src =\"");
			}
			else
			{
				scriptTags.Append("<script src=\"");
			}
			scriptTags.Append(HttpUtility.HtmlAttributeEncode(src));
			scriptTags.Append("\"></script>");
		}
	}

	private void AppendPath(SPClientSideModuleConfig moduleConfig, string componentId, SPClientSideComponentLoaderConfig loaderConfig)
	{
		AppendScriptPreload(moduleConfig.Path as string, componentId, loaderConfig);
	}

	private void AppendLocalizedPath(SPClientSideModuleConfig moduleConfig, string componentId, SPClientSideComponentLoaderConfig loaderConfig)
	{
		if (moduleConfig.DefaultPath is SPClientSideComponentModulePath sPClientSideComponentModulePath)
		{
			AppendScriptPreload(sPClientSideComponentModulePath.Default, componentId, loaderConfig);
		}
	}

	private void PreloadManifest(SPClientSideComponentManifest componentManifest)
	{
		SPClientSideComponentLoaderConfig loaderConfig = componentManifest.LoaderConfig;
		Dictionary<string, SPClientSideModuleConfig> scriptResources = loaderConfig.ScriptResources;
		foreach (SPClientSideModuleConfig value in scriptResources.Values)
		{
			switch (value.Type)
			{
			case ModuleConfigType.Path:
				AppendPath(value, componentManifest.Id, loaderConfig);
				break;
			case ModuleConfigType.LocalizedPath:
				AppendLocalizedPath(value, componentManifest.Id, loaderConfig);
				break;
			}
		}
	}

	private void RenderIEDefineFunction()
	{
		if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
		{
			scriptTags.Append("<script ");
			scriptTags.Append(CSPHelpers.FullScriptNonceAttribute);
			scriptTags.Append(">!function(){\r\nwindow.__spfxPreloadedModules={};\r\nwindow.define=function(id,d,f){\r\nwindow.__spfxPreloadedModules[id]={id:id,deps:d,f:f};\r\n};\r\n}();</script>");
		}
		else
		{
			scriptTags.Append("<script>!function(){\r\nwindow.__spfxPreloadedModules={};\r\nwindow.define=function(id,d,f){\r\nwindow.__spfxPreloadedModules[id]={id:id,deps:d,f:f};\r\n};\r\n}();</script>");
		}
	}

	private void Preload()
	{
		HashSet<Guid> hashSet = null;
		SPClientSideComponentManifestReader sPClientSideComponentManifestReader = new SPClientSideComponentManifestReader();
		HashSet<Guid> componentIdsFromLayoutContent = ClientSidePageGenerator.GetComponentIdsFromLayoutContent(listItem, 1);
		int value = 2;
		if (!SPKillSwitch.IsActivated(SPClientSidePrefetchDataGeneratorFactory.TeamsiteHomePageV2KillSwitch, "02/06/2018", "Preload More web parts for Teamsite Home V2 experiment") && listItem != null && SPClientSidePrefetchDataGeneratorFactory.IsModernTeamSiteHomePage(listItem))
		{
			string value2 = listItem.Properties[SPClientSidePrefetchDataGeneratorFactory.DefaultCanvasContentVersionKey] as string;
			if (SPClientSidePrefetchDataGeneratorFactory.TeamSiteHomepageV2ContentVersion.Equals(value2, StringComparison.OrdinalIgnoreCase) || SPClientSidePrefetchDataGeneratorFactory.TeamSiteHomepageV2_1ContentVersion.Equals(value2, StringComparison.OrdinalIgnoreCase))
			{
				value = 4;
			}
		}
		hashSet = ClientSidePageGenerator.GetComponentIdsFromCanvasContent(listItem, value);
		AddExtraPageLayoutComponentIds(hashSet);
		if (componentIdsFromLayoutContent != null)
		{
			hashSet.UnionWith(componentIdsFromLayoutContent);
		}
		if (ShouldProcessComponentDependency)
		{
			ClientSidePageGenerator.GetDynamicDependeciesFromCanvasContent(listItem);
			hashSet.UnionWith(componentIdsFromLayoutContent.Take(2));
		}
		webPartManifestIdsFromContent = hashSet.ToList();
		Dictionary<Guid, string> webPartManifestMap = new Dictionary<Guid, string>();
		if (isInternetExplorer)
		{
			RenderIEDefineFunction();
		}
		if (manifests == null)
		{
			SPClientSideComponentQueryResultCollection clientSideComponentQueryResultCollection = sPClientSideComponentManifestReader.GetClientSideComponentQueryResultCollection(hashSet.ToArray(), SPContext.Current.Web);
			foreach (SPClientSideComponentQueryResult item in clientSideComponentQueryResultCollection.Items)
			{
				Guid idGuid = item.IdGuid;
				if (!prebundledComponentIds.Contains(idGuid))
				{
					SPClientSideComponentManifest localizedComponentManifest = LocalizedManifestHelper.GetLocalizedComponentManifest(item.ManifestObject, CultureInfo.CurrentUICulture);
					if (localizedComponentManifest != null && (localizedComponentManifest.ComponentType == SPClientSideComponentType.WebPart || preloadedNonWebPartComponentIds.Contains(idGuid)))
					{
						PreloadManifest(localizedComponentManifest);
						UpdateWebPartManifestToAliasMap(webPartManifestMap, localizedComponentManifest);
					}
				}
			}
		}
		else
		{
			SPClientSideComponentQueryResultCollection clientSideComponentQueryResultCollection = manifests;
			clientSideComponentQueryResultCollection.Items.Select((SPClientSideComponentQueryResult qr) => qr.IdGuid).ToArray();
			bool flag = SPKillSwitch.IsActivated(PreloadNonWebPartComponentsKillSwitch, "04/10/2018", "PreloadNonWebpartComponents");
			foreach (SPClientSideComponentQueryResult item2 in clientSideComponentQueryResultCollection.Items)
			{
				SPClientSideComponentManifest localizedComponentManifest2 = LocalizedManifestHelper.GetLocalizedComponentManifest(item2.ManifestObject, CultureInfo.CurrentUICulture);
				Guid idGuid2 = item2.IdGuid;
				if (localizedComponentManifest2 == null || prebundledComponentIds.Contains(idGuid2))
				{
					continue;
				}
				if (localizedComponentManifest2.ComponentType == SPClientSideComponentType.WebPart)
				{
					if (hashSet != null && !hashSet.Contains(idGuid2))
					{
						continue;
					}
				}
				else if ((!flag && !preloadedNonWebPartComponentIds.Contains(idGuid2)) || (flag && idGuid2 != WebpartSharedComponentId && idGuid2 != DataProvidersComponentId && idGuid2 != ComponentLayoutsComponentId))
				{
					continue;
				}
				PreloadManifest(localizedComponentManifest2);
				UpdateWebPartManifestToAliasMap(webPartManifestMap, localizedComponentManifest2);
			}
		}
		LogWebPartsOnPage(webPartManifestMap);
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.UseMediaThumbnailService))
		{
			AddPreconnectUri(new Uri(MediaTAServiceManager.MediaTAServiceHostUrl));
		}
	}

	private static void UpdateWebPartManifestToAliasMap(Dictionary<Guid, string> webPartManifestMap, SPClientSideComponentManifest componentManifest)
	{
		try
		{
			if (componentManifest is SPClientSideWebPartManifest sPClientSideWebPartManifest)
			{
				webPartManifestMap[Guid.Parse(sPClientSideWebPartManifest.Id)] = sPClientSideWebPartManifest.Alias;
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(23863568u, ULSCat.msoulscat_WSS_General, ex);
		}
	}

	private void LogWebPartsOnPage(Dictionary<Guid, string> webPartManifestMap)
	{
		if (webPartManifestIdsFromContent == null)
		{
			return;
		}
		try
		{
			string[] array = new string[webPartManifestIdsFromContent.Count];
			for (int i = 0; i < webPartManifestIdsFromContent.Count; i++)
			{
				Guid key = webPartManifestIdsFromContent[i];
				if (webPartManifestMap.TryGetValue(key, out var value))
				{
					array[i] = value;
				}
				else if (key.Equals(RichTextEditorManifestId))
				{
					array[i] = "RTE";
				}
				else
				{
					array[i] = key.ToString("D");
				}
			}
			SPUserEngagement.WriteLog("ModernWebPartsOnPage", new Dictionary<string, object>
			{
				{ "ApplicationAlias", manifest.Alias },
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
			ULS.SendExceptionTag(23863569u, ULSCat.msoulscat_WSS_General, ex);
		}
	}

	internal static void Preload(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, IDictionary<string, SPClientSideComponentManifest> webPartManifests, SPListItem listItem, out string scriptTags, out string preconnectTags)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPClientSideHtmlGenerator+ScriptPreloader.Preload", TaggingUtilities.ReserveTag(23863570u), TaggingUtilities.ReserveTag(23863571u), TaggingUtilities.ReserveTag(23863572u));
		using (new SPMonitoredScope("SPClientSideHtmlGenerator+ScriptPreloader.Preload.Counter", TraceSeverity.Medium, new SPExecutionTimeCounter()))
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder(3111);
				StringBuilder stringBuilder2 = new StringBuilder(61);
				ScriptPreloader scriptPreloader = new ScriptPreloader(applicationManifest, manifests, webPartManifests, listItem, stringBuilder, stringBuilder2);
				scriptPreloader.Preload();
				scriptTags = stringBuilder.ToString();
				preconnectTags = stringBuilder2.ToString();
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(23863573u, ULSCat.msoulscat_WSS_General, ex, "Exception in SPClientSideHtmlGenerator+ScriptPreloader.Preload.");
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23863574u), ex);
				scriptTags = string.Empty;
				preconnectTags = string.Empty;
			}
		}
	}
}
