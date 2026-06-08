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

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010A2 RID: 4258
	internal sealed class SPClientSideJavaScriptGenerator : IClientSideJavaScriptGenerator
	{
		// Token: 0x1700340D RID: 13325
		// (get) Token: 0x0600ABE7 RID: 44007 RVA: 0x00452013 File Offset: 0x00450213
		internal static bool RetryAssemblyForIe
		{
			get
			{
				return !SPKillSwitch.IsActivated(SPClientSideJavaScriptGenerator.RetryAssemblyForIeKillSwitch, "2017/11/21", "Retry loading the assembly if IE fails to load it from the cache");
			}
		}

		// Token: 0x0600ABE8 RID: 44008 RVA: 0x0045202C File Offset: 0x0045022C
		internal SPClientSideJavaScriptGenerator(SPList currentList, SPListItem currentListItem, IClientSideDevCookie devCookie = null, IClientSideComponentManifestReader manifestReader = null)
		{
			this.CurrentList = currentList;
			this.CurrentListItem = currentListItem;
			this.devCookie = devCookie;
			this.manifestReader = manifestReader ?? new SPClientSideComponentManifestReader();
			this.WebPartsManifests = new Dictionary<string, SPClientSideComponentManifest>();
		}

		// Token: 0x1700340E RID: 13326
		// (get) Token: 0x0600ABE9 RID: 44009 RVA: 0x00452065 File Offset: 0x00450265
		// (set) Token: 0x0600ABEA RID: 44010 RVA: 0x0045206D File Offset: 0x0045026D
		public IDictionary<string, SPClientSideComponentManifest> WebPartsManifests
		{
			get
			{
				return this.webPartsManifests;
			}
			set
			{
				this.webPartsManifests = value;
			}
		}

		// Token: 0x0600ABEB RID: 44011 RVA: 0x00452078 File Offset: 0x00450278
		public string GenerateInlineScriptContent(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, bool noRedirectionFlag, CultureInfo culture, string listItemSerializationOption, bool useDebugScript, SPClientSideComponentQueryResultCollection additionalManifests = null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string errorHandler = SPClientSideJavaScriptGenerator.GetErrorHandler(noRedirectionFlag, applicationManifest);
			string text;
			if (!SPKillSwitch.IsActivated(SPClientSideJavaScriptGenerator.ExposePageContextGeneratorKillSwitch, "2017/10/23", "Expose PageContext generator outside ClientSideFramework dll"))
			{
				SPClientSidePageContextGenerator spclientSidePageContextGenerator = new SPClientSidePageContextGenerator();
				spclientSidePageContextGenerator.Initialize(this.CurrentList, this.CurrentListItem, this.WebPartsManifests);
				text = spclientSidePageContextGenerator.GeneratePageContextJson(applicationManifest, manifests, noRedirectionFlag, culture, listItemSerializationOption, useDebugScript, additionalManifests);
			}
			else
			{
				text = this.GeneratePageContextJson(applicationManifest, manifests, noRedirectionFlag, culture, listItemSerializationOption, useDebugScript, additionalManifests);
			}
			stringBuilder.AppendLine();
			if (SPClientSideJavaScriptGenerator.RetryAssemblyForIe)
			{
				SPClientSideAssemblyUrlGenerator spclientSideAssemblyUrlGenerator = new SPClientSideAssemblyUrlGenerator(this.manifestReader, this.devCookie);
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "\r\n(function(global){{\r\n  var correlationId=\"{0}\",\r\n    handleFailure=function(errorInformation){{{1}}},\r\n    spClientSidePageContext={2};\r\n  var startSpfx = function(spfx) {{\r\n    {5}\r\n    try {{\r\n      global.moduleLoaderPromise=global.spModuleLoader.start(spClientSidePageContext,handleFailure).catch(function(e){{\r\n        handleFailure({{message:\"{3}\",error:e}});\r\n      }});\r\n    }} catch(e) {{\r\n      handleFailure({{message:\"{3}\",error:e}});\r\n    }}\r\n  }}\r\n  if (global.spModuleLoader) {{\r\n    startSpfx(global.spModuleLoader);\r\n  }} else {{\r\n    var spfxAssemblyScriptTag = document.createElement('script');\r\n    spfxAssemblyScriptTag.src = '{6}?' + new Date().getTime();\r\n    spfxAssemblyScriptTag.onload = function() {{\r\n      if (!global.spModuleLoader) {{\r\n        handleFailure({{message:\"{3}\",error:new Error(\"{4}\")}});\r\n        return;\r\n      }} else {{\r\n        startSpfx(global.spModuleLoader);\r\n      }}\r\n    }}\r\n    spfxAssemblyScriptTag.onerror = function(event) {{\r\n      handleFailure({{message:\"{3}\",error:new Error(event.message)}});\r\n    }}\r\n    document.head.appendChild(spfxAssemblyScriptTag); \r\n  }}\r\n}})(window);", new object[]
				{
					ULS.CorrelationGet(),
					errorHandler,
					text,
					SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ClientSideApplication_LoaderUserFriendlyError", new object[0])),
					SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ClientSideApplication_MissingLoaderError", new object[0])),
					"if (typeof markPerfStage === 'function') {markPerfStage('spModuleLoaderStart');};",
					spclientSideAssemblyUrlGenerator.GetAssemblyUrl(applicationManifest, culture, useDebugScript)
				}));
			}
			else
			{
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "\r\n(function(global){{\r\n  var correlationId=\"{0}\",\r\n    handleFailure=function(errorInformation){{{1}}},\r\n    spClientSidePageContext={2};\r\n  if (!global.spModuleLoader){{\r\n    handleFailure({{message:\"{3}\",error:new Error(\"{4}\")}});\r\n    return;\r\n  }}\r\n  {5}\r\n  try {{\r\n    global.moduleLoaderPromise=global.spModuleLoader.start(spClientSidePageContext,handleFailure).catch(function(e){{\r\n      handleFailure({{message:\"{3}\",error:e}});\r\n    }});\r\n  }}catch(e){{\r\n    handleFailure({{message:\"{3}\",error:e}});\r\n  }}\r\n}})(window);", new object[]
				{
					ULS.CorrelationGet(),
					errorHandler,
					text,
					SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ClientSideApplication_LoaderUserFriendlyError", new object[0])),
					SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ClientSideApplication_MissingLoaderError", new object[0])),
					"if (typeof markPerfStage === 'function') {markPerfStage('spModuleLoaderStart');};"
				}));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600ABEC RID: 44012 RVA: 0x00452210 File Offset: 0x00450410
		[Obsolete("Use SPClientSidePageContextGenerator instead")]
		internal string GeneratePageContextJson(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, bool noRedirectionFlag = false, CultureInfo culture = null, string listItemSerializationOption = null, bool useDebugScript = false, SPClientSideComponentQueryResultCollection additionalManifests = null)
		{
			Dictionary<string, string> dictionary = this.GeneratePageContext(applicationManifest, manifests, noRedirectionFlag, culture, listItemSerializationOption, useDebugScript, additionalManifests);
			return this.PageContextToJson(dictionary);
		}

		// Token: 0x0600ABED RID: 44013 RVA: 0x00452238 File Offset: 0x00450438
		private static string GetErrorHandler(bool noRedirectionFlag, SPClientSideApplicationManifest applicationManifest)
		{
			string text = null;
			if (!noRedirectionFlag)
			{
				text = SPUrlUtility.CombineUrl(new string[]
				{
					SPContext.Current.Site.Url,
					SPUtility.ContextLayoutsFolder,
					"error.aspx"
				});
			}
			if (!SPKillSwitch.IsActivated(SPClientSideJavaScriptGenerator.ErrorAspxQosKillSwitch, "2018/1/25", "Send Workload and Name to Error.aspx on load failures"))
			{
				string text2 = string.Empty;
				if (applicationManifest != null && !string.IsNullOrEmpty(applicationManifest.Alias))
				{
					text2 = applicationManifest.Alias;
				}
				if (!noRedirectionFlag)
				{
					return string.Format(CultureInfo.InvariantCulture, "    global.location.href = \"{0}?{1}=\" + correlationId + \"&{2}=\" + encodeURIComponent(errorInformation.message) + \"&{3}=\" + encodeURIComponent(errorInformation.error || '') + \"&{4}=spfx&Workload=\" + encodeURIComponent(\"{5}\") + \"&Name=SpfxLoad\";", new object[]
					{
						SPHttpUtility.EcmaScriptStringLiteralEncode(text),
						SPHttpUtility.UrlKeyValueEncode("ErrorCorrelationId"),
						SPHttpUtility.UrlKeyValueEncode("ErrorText"),
						SPHttpUtility.UrlKeyValueEncode("ErrorDetails"),
						SPHttpUtility.UrlKeyValueEncode("ErrorCategory"),
						SPHttpUtility.UrlKeyValueEncode(text2)
					});
				}
				return "    console.error(errorInformation.message);";
			}
			else
			{
				if (!noRedirectionFlag)
				{
					return string.Format(CultureInfo.InvariantCulture, "    global.location.href = \"{0}?{1}=\" + correlationId + \"&{2}=\" + encodeURIComponent(errorInformation.message) + \"&{3}=\" + encodeURIComponent(errorInformation.error || '') + \"&{4}=spfx\";", new object[]
					{
						SPHttpUtility.EcmaScriptStringLiteralEncode(text),
						SPHttpUtility.UrlKeyValueEncode("ErrorCorrelationId"),
						SPHttpUtility.UrlKeyValueEncode("ErrorText"),
						SPHttpUtility.UrlKeyValueEncode("ErrorDetails"),
						SPHttpUtility.UrlKeyValueEncode("ErrorCategory")
					});
				}
				return "    console.error(errorInformation.message);";
			}
		}

		// Token: 0x0600ABEE RID: 44014 RVA: 0x0045237C File Offset: 0x0045057C
		internal static string GetComponentManifestsString(SPClientSideApplicationManifest manifest, SPClientSideComponentQueryResultCollection manifests, CultureInfo culture, bool useDebugScript, SPListItem currentListItem, IDictionary<string, SPClientSideComponentManifest> webPartsManifests, SPClientSideComponentQueryResultCollection additionalManifests)
		{
			List<string> list;
			if (manifests != null)
			{
				list = SPClientSideJavaScriptGenerator.GetLocalizedManifestStrings(manifests, culture, useDebugScript);
			}
			else
			{
				list = SPClientSideJavaScriptGenerator.PreloadClientSideComponents(manifest, culture, useDebugScript, currentListItem, webPartsManifests, additionalManifests);
			}
			return "[" + string.Join(", ", list) + "]";
		}

		// Token: 0x0600ABEF RID: 44015 RVA: 0x004523C0 File Offset: 0x004505C0
		internal static string ClientSideWebPartsStaticData(SPClientSideApplicationManifest cswpAppManifest, SPClientSideComponentQueryResultCollection additionalComponents = null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = string.Empty;
			SPClientSideDevCookie spclientSideDevCookie = new SPClientSideDevCookie();
			if (!spclientSideDevCookie.IsEmpty)
			{
				text = SPClientSideJavaScriptGenerator.GetComponentManifestsString(cswpAppManifest, null, spclientSideDevCookie.CurrentCulture, spclientSideDevCookie.UseDebugScripts, null, null, additionalComponents);
			}
			else
			{
				text = SPClientSideJavaScriptGenerator.GetComponentManifestsString(cswpAppManifest, null, CultureInfo.CurrentCulture, false, null, null, additionalComponents);
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "{{\r\n                'clientSideApplicationId': '{0}',\r\n                manifests: {1}\r\n              }}", new object[] { cswpAppManifest.Id, text });
			bool flag = true;
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "\r\n(function(global){{\r\n  var correlationId = \"{0}\";\r\n\r\n  var handleFailure = function(errorInformation) {{\r\n    {1}\r\n  }}\r\n\r\n  {2}\r\n\r\n  var spClientSidePageContext = {3};\r\n\r\n  // Make the legacy page context info available in preloaded context for client side app.\r\n  spClientSidePageContext.spPageContextInfo = _spPageContextInfo;\r\n\r\n  if (!global.spModuleLoader) {{\r\n    handleFailure({{ message: \"{4}\", error: new Error(\"{5}\") }});\r\n    return;\r\n  }}\r\n\r\n  try {{\r\n    global.moduleLoaderPromise = global.spModuleLoader.start(spClientSidePageContext, handleFailure).catch(function(e) {{\r\n      handleFailure({{ message: \"{4}\", error: e }});\r\n    }});\r\n  }} catch (e) {{\r\n    handleFailure({{ message: \"{4}\", error: e }});\r\n  }}\r\n}})(window);", new object[]
			{
				ULS.CorrelationGet(),
				SPClientSideJavaScriptGenerator.GetErrorHandler(flag, cswpAppManifest),
				SPPageContextInfo.GetPageContextInfoJs(false, false, -1),
				text2,
				SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ClientSideApplication_LoaderUserFriendlyError", new object[0])),
				SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ClientSideApplication_MissingLoaderError", new object[0]))
			}));
			return stringBuilder.ToString();
		}

		// Token: 0x0600ABF0 RID: 44016 RVA: 0x004524C0 File Offset: 0x004506C0
		internal static string ClientSideWebPartsPerInstanceData(string webPartInstance, string webPartId, SPClientSideWebPartManifest cswpManifest, string clientSideWebPartData, bool isWebPartEditing, bool isPageEditing, bool isNewWebPart, List<string> links)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = ((!string.IsNullOrWhiteSpace(clientSideWebPartData)) ? ((clientSideWebPartData.IndexOf("{\\\"") == 0) ? ("\"" + clientSideWebPartData + "\"") : JsonConvert.SerializeObject(clientSideWebPartData)) : "undefined");
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClassicPageWebPartManifests))
			{
				if (!SPKillSwitch.IsActivated(SPClientSideJavaScriptGenerator.EncodeCSWPHostHTMLBodyForeachInstanceErrorStringsKillSwitch, "7/28/2017", "Encoding error strings."))
				{
					stringBuilder.Append(string.Format("(function cswp_{0}(global) {{\r\n                 if (global.moduleLoaderPromise) {{\r\n                   global.moduleLoaderPromise.then(function(application) {{\r\n                     try {{\r\n                        application.loadWebPart(\"{1}\", \"{2}\", {3}, {4}, {5}, {6}, {7});\r\n                        }}\r\n                     catch (e) {{\r\n                        if (application != null && application.logClientSideWebPartLoadError != null) {{\r\n                          application.logClientSideWebPartLoadError(\"{1}\", \"{8}\");\r\n                          console.error(e);\r\n                        }}\r\n                        else {{\r\n                            console.error(\"{8}\");\r\n                            console.error(e);\r\n                        }}\r\n                      }}\r\n                   }});\r\n                 }}\r\n                 else {{\r\n                   console.error(\"{9}\");\r\n                 }}\r\n               }})(window);", new object[]
					{
						webPartInstance,
						webPartId,
						cswpManifest.Id,
						text,
						isWebPartEditing ? "2" : "1",
						isPageEditing ? "2" : "1",
						isNewWebPart ? "true" : "false",
						JsonConvert.SerializeObject(links),
						SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ClientSideApplication_FailedToLoadWebPart", new object[0])),
						SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ClientSideApplication_FailedToLoadModuleLoaderPromise", new object[0]))
					}));
				}
				else
				{
					stringBuilder.Append(string.Format("(function cswp_{0}(global) {{\r\n                 if (global.moduleLoaderPromise) {{\r\n                   global.moduleLoaderPromise.then(function(application) {{\r\n                     try {{\r\n                        application.loadWebPart(\"{1}\", \"{2}\", {3}, {4}, {5}, {6}, {7});\r\n                        }}\r\n                     catch (e) {{\r\n                        if (application != null && application.logClientSideWebPartLoadError != null) {{\r\n                          application.logClientSideWebPartLoadError(\"{1}\", \"{8}\");\r\n                          console.error(e);\r\n                        }}\r\n                        else {{\r\n                            console.error(\"{8}\");\r\n                            console.error(e);\r\n                        }}\r\n                      }}\r\n                   }});\r\n                 }}\r\n                 else {{\r\n                   console.error(\"{9}\");\r\n                 }}\r\n               }})(window);", new object[]
					{
						webPartInstance,
						webPartId,
						cswpManifest.Id,
						text,
						isWebPartEditing ? "2" : "1",
						isPageEditing ? "2" : "1",
						isNewWebPart ? "true" : "false",
						JsonConvert.SerializeObject(links),
						SPResource.GetString("ClientSideApplication_FailedToLoadWebPart", new object[0]),
						SPResource.GetString("ClientSideApplication_FailedToLoadModuleLoaderPromise", new object[0])
					}));
				}
			}
			else
			{
				string text2 = JsonConvert.SerializeObject(cswpManifest);
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatServerLinkFixupOnClassicPagesDisabled))
				{
					stringBuilder.Append(string.Format("(function cswp_{0}(global) {{\r\n                 if (global.moduleLoaderPromise) {{\r\n                   global.moduleLoaderPromise.then(function(application) {{\r\n                     application.loadClientSideWebPart(\"{1}\", {2}, {3}, {4}, {5}, {6}, {7});\r\n                   }});\r\n                 }}\r\n                 else {{\r\n                   console.error('Client side application promise is not loaded.');\r\n                 }}\r\n               }})(window);", new object[]
					{
						webPartInstance,
						webPartId,
						text2,
						text,
						isWebPartEditing ? "2" : "1",
						isPageEditing ? "2" : "1",
						isNewWebPart ? "true" : "false",
						JsonConvert.SerializeObject(links)
					}));
				}
				else
				{
					stringBuilder.Append(string.Format("(function cswp_{0}(global) {{\r\n                 if (global.moduleLoaderPromise) {{\r\n                   global.moduleLoaderPromise.then(function(application) {{\r\n                     application.loadClientSideWebPart(\"{1}\", {2}, {3}, {4}, {5}, {6});\r\n                   }});\r\n                 }}\r\n                 else {{\r\n                   console.error('Client side application promise is not loaded.');\r\n                 }}\r\n               }})(window);", new object[]
					{
						webPartInstance,
						webPartId,
						text2,
						text,
						isWebPartEditing ? "2" : "1",
						isPageEditing ? "2" : "1",
						isNewWebPart ? "true" : "false"
					}));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600ABF1 RID: 44017 RVA: 0x00452780 File Offset: 0x00450980
		private static List<string> PreloadClientSideComponents(SPClientSideApplicationManifest manifest, CultureInfo culture, bool useDebugScript, SPListItem currentListItem, IDictionary<string, SPClientSideComponentManifest> webPartsManifests, SPClientSideComponentQueryResultCollection additionalComponents)
		{
			List<string> list = new List<string>();
			SPClientSideComponentManifestReader spclientSideComponentManifestReader = new SPClientSideComponentManifestReader();
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
			{
				DefaultValueHandling = DefaultValueHandling.Ignore,
				NullValueHandling = NullValueHandling.Ignore
			};
			HashSet<Guid> hashSet = new HashSet<Guid>();
			HashSet<Guid> hashSet2 = new HashSet<Guid>();
			hashSet.Add(new Guid(manifest.Id));
			if (manifest.PreloadComponents != null && manifest.PreloadComponents.Length > 0)
			{
				hashSet.UnionWith(manifest.PreloadComponents);
			}
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatClientSidePageDataPrefetching))
			{
				SPClientSideJavaScriptGenerator.UpdatePreloadedClientSideComponentIdsFromContent(hashSet2, currentListItem, null);
				hashSet.UnionWith(hashSet2);
			}
			else
			{
				SPClientSideJavaScriptGenerator.UpdatePreloadedClientSideComponentIdsFromContent(hashSet, currentListItem, null);
			}
			Guid[] array = hashSet.ToArray<Guid>();
			if ((array != null && array.Length > 0) || additionalComponents != null)
			{
				SPWeb spweb = ((SPContext.Current != null) ? SPContext.Current.Web : null);
				SPClientSideComponentQueryResultCollection spclientSideComponentQueryResultCollection;
				if (additionalComponents == null)
				{
					spclientSideComponentQueryResultCollection = spclientSideComponentManifestReader.GetClientSideComponentQueryResultCollection(array, spweb, null);
				}
				else if (array == null || array.Length == 0)
				{
					spclientSideComponentQueryResultCollection = additionalComponents;
				}
				else
				{
					bool flag = false;
					List<Guid> list2 = new List<Guid>();
					foreach (Guid guid in array)
					{
						if (!additionalComponents.ContainsKey(guid))
						{
							list2.Add(guid);
							flag = true;
						}
					}
					if (flag)
					{
						spclientSideComponentQueryResultCollection = spclientSideComponentManifestReader.GetClientSideComponentQueryResultCollection(list2.ToArray(), spweb, null);
						spclientSideComponentQueryResultCollection.Add(additionalComponents.Items);
					}
					else
					{
						spclientSideComponentQueryResultCollection = additionalComponents;
					}
				}
				foreach (SPClientSideComponentQueryResult spclientSideComponentQueryResult in spclientSideComponentQueryResultCollection.Items)
				{
					SPClientSideComponentQueryResult spclientSideComponentQueryResult2 = spclientSideComponentQueryResult;
					if (spclientSideComponentQueryResult.Status != SPClientSideQueryStatus.Success)
					{
						ULS.SendTraceTag(22062219U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientSideJavaScriptGenerator::PreloadClientSideComponents: component not loaded. componentId = {0}", new object[] { spclientSideComponentQueryResult.Id });
					}
					else
					{
						string localizedManifest = SPClientSideJavaScriptGenerator.GetLocalizedManifest(spclientSideComponentQueryResult2, spclientSideComponentQueryResult2.IdGuid, culture, useDebugScript, jsonSerializerSettings);
						if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatClientSidePageDataPrefetching) && webPartsManifests != null && !string.IsNullOrWhiteSpace(spclientSideComponentQueryResult2.ManifestObject.Alias) && !webPartsManifests.ContainsKey(spclientSideComponentQueryResult2.ManifestObject.Alias) && spclientSideComponentQueryResult2.ComponentType == SPClientSideComponentType.WebPart && hashSet2.Contains(spclientSideComponentQueryResult2.IdGuid))
						{
							webPartsManifests.Add(spclientSideComponentQueryResult2.ManifestObject.Alias, spclientSideComponentQueryResult2.ManifestObject);
						}
						if (!string.IsNullOrEmpty(localizedManifest))
						{
							list.Add(localizedManifest);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0600ABF2 RID: 44018 RVA: 0x00452A00 File Offset: 0x00450C00
		private static List<string> GetLocalizedManifestStrings(SPClientSideComponentQueryResultCollection manifests, CultureInfo culture, bool useDebugScript)
		{
			List<string> list = new List<string>();
			if (manifests != null && manifests.Count > 0)
			{
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
				{
					DefaultValueHandling = DefaultValueHandling.Ignore,
					NullValueHandling = NullValueHandling.Ignore
				};
				foreach (SPClientSideComponentQueryResult spclientSideComponentQueryResult in manifests.Items)
				{
					if (spclientSideComponentQueryResult.Status != SPClientSideQueryStatus.Success)
					{
						ULS.SendTraceTag(22070033U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideJavaScriptGenerator.GetLocalizedManifestStrings] Component not loaded. componentId = {0}", new object[] { spclientSideComponentQueryResult.Id });
					}
					else
					{
						string localizedManifest = SPClientSideJavaScriptGenerator.GetLocalizedManifest(spclientSideComponentQueryResult, spclientSideComponentQueryResult.IdGuid, culture, useDebugScript, jsonSerializerSettings);
						if (!string.IsNullOrEmpty(localizedManifest))
						{
							list.Add(localizedManifest);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0600ABF3 RID: 44019 RVA: 0x00452AD4 File Offset: 0x00450CD4
		private static string GetLocalizedManifest(SPClientSideComponentQueryResult qr, Guid componentId, CultureInfo culture, bool useDebugScript, JsonSerializerSettings serializerSettings)
		{
			string text = null;
			if (SPClientSideJavaScriptGenerator.IsQueryResultValid(qr, componentId))
			{
				if (qr.ManifestObject.ComponentType == SPClientSideComponentType.Application)
				{
					SPClientSideApplicationManifest localizedApplicationManifest = LocalizedManifestHelper.GetLocalizedApplicationManifest(qr.ManifestObject as SPClientSideApplicationManifest, culture, useDebugScript);
					text = JsonConvert.SerializeObject(localizedApplicationManifest, Formatting.None, serializerSettings);
				}
				else if (qr.ManifestObject.ComponentType == SPClientSideComponentType.WebPart)
				{
					SPClientSideWebPartManifest localizedWebPartManifest = LocalizedManifestHelper.GetLocalizedWebPartManifest(qr.ManifestObject as SPClientSideWebPartManifest, culture, useDebugScript);
					text = JsonConvert.SerializeObject(localizedWebPartManifest, Formatting.None, serializerSettings);
				}
				else if (qr.ManifestObject.ComponentType == SPClientSideComponentType.Library)
				{
					SPClientSideComponentManifest localizedComponentManifest = LocalizedManifestHelper.GetLocalizedComponentManifest(qr.ManifestObject, culture, useDebugScript);
					text = JsonConvert.SerializeObject(localizedComponentManifest, Formatting.None, serializerSettings);
				}
				else if (qr.ManifestObject.ComponentType == SPClientSideComponentType.Extension)
				{
					SPClientSideExtensionManifest spclientSideExtensionManifest = LocalizedManifestHelper.GetLocalizedComponentManifest(qr.ManifestObject, culture, useDebugScript) as SPClientSideExtensionManifest;
					text = JsonConvert.SerializeObject(spclientSideExtensionManifest, Formatting.None, serializerSettings);
				}
				else
				{
					ULS.SendTraceTag(19489048U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientSideJavaScriptGenerator::PreloadClientSideComponents: Component manifest has invalid ComponentType = {0}, ComponentId = {1}, Manifest = {2}", new object[]
					{
						qr.ManifestObject.ComponentType,
						componentId.ToString(),
						qr.Manifest
					});
				}
			}
			return text;
		}

		// Token: 0x0600ABF4 RID: 44020 RVA: 0x00452BF8 File Offset: 0x00450DF8
		private static bool IsQueryResultValid(SPClientSideComponentQueryResult qr, Guid componentId)
		{
			bool flag = true;
			if (qr == null)
			{
				ULS.SendTraceTag(19489047U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientSideJavaScriptGenerator::PreloadClientSideComponents: Component manifest not found. componentId = {0}", new object[] { componentId.ToString() });
				flag = false;
			}
			else if (qr.Status != SPClientSideQueryStatus.Success)
			{
				ULS.SendTraceTag(20067227U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientSideJavaScriptGenerator::PreloadClientSideComponents: Component manifest doesn't have status Success. componentId = {0}, status = {1}", new object[]
				{
					componentId.ToString(),
					qr.Status
				});
				flag = false;
			}
			else if (qr.ManifestObject == null)
			{
				ULS.SendTraceTag(20067228U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientSideJavaScriptGenerator::PreloadClientSideComponents: Component manifest object is null. componentId = {0}", new object[] { componentId.ToString() });
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600ABF5 RID: 44021 RVA: 0x00452CC0 File Offset: 0x00450EC0
		[Obsolete("Replaced with RacerClientSidePageGenerator.GetComponentIdsFromCanvasContent")]
		internal static void UpdatePreloadedClientSideComponentIdsFromContent(HashSet<Guid> componentIds, SPListItem currentListItem, IList<Guid> allWebpartManifestIds = null)
		{
			if (currentListItem == null)
			{
				ULS.SendTraceTag(19435914U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPClientJavaScriptGenerator::UpdatePreloadedClientSideComponentIdsFromContent: Current list item is null.");
				return;
			}
			foreach (object obj in currentListItem.Fields)
			{
				SPField spfield = (SPField)obj;
				if (spfield.TypeAsString == "HTML")
				{
					using (new SPMonitoredScope("LoadCanvasContentComponents"))
					{
						string text = currentListItem[spfield.Id] as string;
						if (!string.IsNullOrEmpty(text))
						{
							foreach (object obj2 in SPClientSideJavaScriptGenerator.ComponentIdDivRegex.Matches(text))
							{
								Match match = (Match)obj2;
								Guid guid;
								if (Guid.TryParse(match.Groups[1].ToString(), out guid))
								{
									componentIds.Add(guid);
									if (allWebpartManifestIds != null)
									{
										allWebpartManifestIds.Add(guid);
									}
								}
								else
								{
									ULS.SendTraceTag(19435915U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Cannot parse {0} as Guid.", new object[] { match.Groups[1].ToString() }));
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600ABF6 RID: 44022 RVA: 0x00452E74 File Offset: 0x00451074
		[Obsolete("Use SPClientSidePageContextGenerator instead")]
		private Dictionary<string, string> GeneratePageContext(SPClientSideApplicationManifest pageManifest, string listItemSerializationOption)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			SPClientSideApplicationPreloadOptions preloadOptions = pageManifest.PreloadOptions;
			this.AddPreloadPropertiesInContextDict(dictionary, preloadOptions, listItemSerializationOption);
			dictionary.Add("clientSideApplicationId", "\"" + pageManifest.Id.ToString() + "\"");
			dictionary.Add("contextWebInfo", JsonUtility.SerializeToJson(SPWeb.GetContextWebInformation()));
			if (SPClientSideFrameworkFlights.IsCustomActionsInModernPageEnabled())
			{
				dictionary.Add("customActions", SPClientSideCustomActions.GetPageCustomActionsAsJson());
			}
			bool flag = pageManifest != null && pageManifest.PreloadOptions != null && pageManifest.PreloadOptions.ShouldPreloadQuickLaunch;
			StringBuilder stringBuilder = new StringBuilder(6857);
			SPPageContextInfo.GetPageContextInfoJson(stringBuilder, false, flag, -1);
			dictionary.Add("spPageContextInfo", stringBuilder.ToString());
			return dictionary;
		}

		// Token: 0x0600ABF7 RID: 44023 RVA: 0x00452F2C File Offset: 0x0045112C
		[Obsolete("Use SPClientSidePageContextGenerator instead")]
		private Dictionary<string, string> GeneratePageContext(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, bool noRedirectionFlag, CultureInfo culture, string listItemSerializationOption, bool useDebugScript, SPClientSideComponentQueryResultCollection additionalManifests = null)
		{
			if (applicationManifest != null && applicationManifest.PreloadOptions != null)
			{
				bool shouldPreloadQuickLaunch = applicationManifest.PreloadOptions.ShouldPreloadQuickLaunch;
			}
			if (applicationManifest != null && applicationManifest.PreloadOptions != null)
			{
				bool shouldPreloadPerfData = applicationManifest.PreloadOptions.ShouldPreloadPerfData;
			}
			bool flag = true;
			Dictionary<string, string> dictionary = this.GeneratePageContext(applicationManifest, listItemSerializationOption);
			string componentManifestsString = SPClientSideJavaScriptGenerator.GetComponentManifestsString(applicationManifest, manifests, culture, useDebugScript, this.CurrentListItem, this.WebPartsManifests, additionalManifests);
			dictionary.Add("manifests", componentManifestsString);
			if (flag)
			{
				SPRequestUsageEntry sprequestUsageEntry = SPClientSideComponentMetricCollector.CollectPerformanceMonitorInfo();
				if (sprequestUsageEntry != null)
				{
					dictionary.Add("perf", JsonUtility.SerializeToJson(new Dictionary<string, string>
					{
						{
							"IisLatency",
							sprequestUsageEntry.IisLatency.ToString()
						},
						{
							"spRequestDuration",
							sprequestUsageEntry.Duration.ToString(CultureInfo.InvariantCulture)
						},
						{
							"QueryCount",
							sprequestUsageEntry.QueryCount.ToString(CultureInfo.InvariantCulture)
						},
						{
							"QueryDuration",
							sprequestUsageEntry.QueryDurationSum.ToString(CultureInfo.InvariantCulture)
						},
						{
							"CPUDuration",
							sprequestUsageEntry.CPUDuration.ToString(CultureInfo.InvariantCulture)
						},
						{
							"ClaimsAuthenticationTime",
							sprequestUsageEntry.ClaimsAuthenticationTime.ToString(CultureInfo.InvariantCulture)
						},
						{
							"ClaimsAuthenticationTimeType",
							sprequestUsageEntry.ClaimsAuthenticationTimeType.ToString()
						},
						{
							"Network-WindowScaleOption",
							sprequestUsageEntry.WindowScaleOption.ToString(CultureInfo.InvariantCulture)
						},
						{
							"Network-PacketRetransmitCount",
							sprequestUsageEntry.PacketRetransmitCount.ToString(CultureInfo.InvariantCulture)
						},
						{
							"Network-SmoothedRoundTripTime",
							sprequestUsageEntry.SmoothedRoundTripTime.ToString(CultureInfo.InvariantCulture)
						}
					}));
				}
			}
			return dictionary;
		}

		// Token: 0x0600ABF8 RID: 44024 RVA: 0x00453154 File Offset: 0x00451354
		[Obsolete("Use SPClientSidePageContextGenerator instead")]
		private void AddPreloadPropertiesInContextDict(Dictionary<string, string> pageContext, SPClientSideApplicationPreloadOptions preloadOptions, string listItemSerializationOption)
		{
			SPWeb spweb = ((this.CurrentListItem != null) ? this.CurrentListItem.Web : ((SPContext.Current != null) ? SPContext.Current.Web : null));
			if (spweb == null)
			{
				return;
			}
			using (new SPMonitoredScope("SPClientSidePageManager.PreloadPropertiesInContextDict", 10U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter()
			}))
			{
				SPUser currentUser = spweb.CurrentUser;
				if (preloadOptions.ShouldPreloadUser && currentUser != null)
				{
					pageContext.Add("user", SPClientSideJavaScriptGenerator.SerializeToODataJson(currentUser, spweb.Url, null));
				}
				if (preloadOptions.ShouldPreloadWeb)
				{
					pageContext.Add("web", SPClientSideJavaScriptGenerator.SerializeToODataJson(spweb, spweb.Url, null));
				}
				if (preloadOptions.ShouldPreloadList && this.CurrentList != null)
				{
					pageContext.Add("list", SPClientSideJavaScriptGenerator.SerializeToODataJson(this.CurrentList, spweb.Url, null));
				}
				if (preloadOptions.ShouldPreloadItem && this.CurrentListItem != null)
				{
					if (SPClientSideFrameworkFlights.IsClientSideAllFlightsEnabled() || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatListItemSerializationOption))
					{
						string text = ((!string.IsNullOrEmpty(listItemSerializationOption)) ? listItemSerializationOption : preloadOptions.PreloadListItemQueryOption);
						pageContext.Add("item", SPClientSideJavaScriptGenerator.SerializeToODataJson(this.CurrentListItem, spweb.Url, text));
					}
					else
					{
						pageContext.Add("item", SPClientSideJavaScriptGenerator.SerializeToODataJson(this.CurrentListItem, spweb.Url, null));
					}
					if (preloadOptions.PreloadListItemProperties != null)
					{
						Dictionary<string, string> properties = new Dictionary<string, string>();
						Array.ForEach<string>(preloadOptions.PreloadListItemProperties, delegate(string propertyName)
						{
							if (this.CurrentListItem.Properties.ContainsKey(propertyName))
							{
								properties.Add(propertyName, this.CurrentListItem.Properties[propertyName].ToString());
							}
						});
						pageContext.Add("itemProperties", JsonUtility.SerializeToJson(properties));
					}
					SitePageContent sitePageContent = null;
					SitePageContentBuilder.TryBuildSitePageContent(this.CurrentListItem, out sitePageContent);
					string text2 = JsonConvert.SerializeObject(sitePageContent);
					text2 = (string.IsNullOrEmpty(text2) ? "undefined" : text2.Replace("<", "\\u003c").Replace(">", "\\u003e"));
					pageContext.Add("page", string.Format(CultureInfo.InvariantCulture, "{{\r\n                \"DoesUserHaveEditPermission\" : {0},\r\n                \"Content\" : {1}\r\n            }}", new object[]
					{
						JsonUtility.SerializeToJson(this.CurrentListItem.DoesUserHavePermissions(SPBasePermissions.EditListItems)),
						text2
					}));
				}
			}
		}

		// Token: 0x0600ABF9 RID: 44025 RVA: 0x004533B0 File Offset: 0x004515B0
		[Obsolete("Use SPClientSidePageContextGenerator instead")]
		private static string SerializeToODataJson(object value, string currentWebUrl, string options = null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (TextWriter textWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
			{
				Uri uri = new Uri(SPUrlUtility.CombineUrl(currentWebUrl, "_api"));
				if (options != null)
				{
					JsonUtility.SerializeToODataJson(value, ODataProtocolVersion.V4, uri, textWriter, new ODataSerializationOptions
					{
						Query = options
					});
				}
				else
				{
					JsonUtility.SerializeToODataJson(value, ODataProtocolVersion.V4, uri, textWriter);
				}
			}
			if (stringBuilder.Length != 0)
			{
				return stringBuilder.ToString().Replace("<", "\\u003c").Replace(">", "\\u003e");
			}
			return "undefined";
		}

		// Token: 0x0600ABFA RID: 44026 RVA: 0x0045348C File Offset: 0x0045168C
		[Obsolete("Use SPClientSidePageContextGenerator instead")]
		private string PageContextToJson(Dictionary<string, string> pageContext)
		{
			IEnumerable<string> enumerable = pageContext.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> d) => string.Format(CultureInfo.InvariantCulture, "\"{0}\" : {1}", new object[] { d.Key, d.Value }));
			return "{ \r\n\r\n" + string.Join(",\r\n\r\n", enumerable) + "\r\n}";
		}

		// Token: 0x0600ABFB RID: 44027 RVA: 0x004534D8 File Offset: 0x004516D8
		[Obsolete("Use SPClientSidePageContextGenerator instead")]
		private string GetMicroServiceEndpointUrl()
		{
			string text;
			try
			{
				List<string> serviceEndpointUrl = Microsoft.SharePoint.MicroService.MicroServiceUtilities.GetServiceEndpointUrl("completeness");
				if (serviceEndpointUrl == null || serviceEndpointUrl.Count <= 0)
				{
					text = string.Empty;
				}
				else
				{
					text = serviceEndpointUrl[0];
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(24967049U, ULSCat.msoulscat_WSS_General, ex, "Failed to retrieve the Data Completeness Micorservice URL.", new object[0]);
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x04006290 RID: 25232
		private const string InlineJavaScript = "\r\n(function(global){{\r\n  var correlationId=\"{0}\",\r\n    handleFailure=function(errorInformation){{{1}}},\r\n    spClientSidePageContext={2};\r\n  var startSpfx = function(spfx) {{\r\n    {5}\r\n    try {{\r\n      global.moduleLoaderPromise=global.spModuleLoader.start(spClientSidePageContext,handleFailure).catch(function(e){{\r\n        handleFailure({{message:\"{3}\",error:e}});\r\n      }});\r\n    }} catch(e) {{\r\n      handleFailure({{message:\"{3}\",error:e}});\r\n    }}\r\n  }}\r\n  if (global.spModuleLoader) {{\r\n    startSpfx(global.spModuleLoader);\r\n  }} else {{\r\n    var spfxAssemblyScriptTag = document.createElement('script');\r\n    spfxAssemblyScriptTag.src = '{6}?' + new Date().getTime();\r\n    spfxAssemblyScriptTag.onload = function() {{\r\n      if (!global.spModuleLoader) {{\r\n        handleFailure({{message:\"{3}\",error:new Error(\"{4}\")}});\r\n        return;\r\n      }} else {{\r\n        startSpfx(global.spModuleLoader);\r\n      }}\r\n    }}\r\n    spfxAssemblyScriptTag.onerror = function(event) {{\r\n      handleFailure({{message:\"{3}\",error:new Error(event.message)}});\r\n    }}\r\n    document.head.appendChild(spfxAssemblyScriptTag); \r\n  }}\r\n}})(window);";

		// Token: 0x04006291 RID: 25233
		private const string InlineJavaScript_BeforeRetryAssemblyForIe = "\r\n(function(global){{\r\n  var correlationId=\"{0}\",\r\n    handleFailure=function(errorInformation){{{1}}},\r\n    spClientSidePageContext={2};\r\n  if (!global.spModuleLoader){{\r\n    handleFailure({{message:\"{3}\",error:new Error(\"{4}\")}});\r\n    return;\r\n  }}\r\n  {5}\r\n  try {{\r\n    global.moduleLoaderPromise=global.spModuleLoader.start(spClientSidePageContext,handleFailure).catch(function(e){{\r\n      handleFailure({{message:\"{3}\",error:e}});\r\n    }});\r\n  }}catch(e){{\r\n    handleFailure({{message:\"{3}\",error:e}});\r\n  }}\r\n}})(window);";

		// Token: 0x04006292 RID: 25234
		private const string InlineJavaScript_BeforeEmbeddedLegacyPageContext = "\r\n(function(global){{\r\n  var correlationId = \"{0}\";\r\n\r\n  var handleFailure = function(errorInformation) {{\r\n    {1}\r\n  }}\r\n\r\n  {2}\r\n\r\n  var spClientSidePageContext = {3};\r\n\r\n  // Make the legacy page context info available in preloaded context for client side app.\r\n  spClientSidePageContext.spPageContextInfo = _spPageContextInfo;\r\n\r\n  if (!global.spModuleLoader) {{\r\n    handleFailure({{ message: \"{4}\", error: new Error(\"{5}\") }});\r\n    return;\r\n  }}\r\n\r\n  try {{\r\n    global.moduleLoaderPromise = global.spModuleLoader.start(spClientSidePageContext, handleFailure).catch(function(e) {{\r\n      handleFailure({{ message: \"{4}\", error: e }});\r\n    }});\r\n  }} catch (e) {{\r\n    handleFailure({{ message: \"{4}\", error: e }});\r\n  }}\r\n}})(window);";

		// Token: 0x04006293 RID: 25235
		private const string CSWPPageConext = "{{\r\n                'clientSideApplicationId': '{0}',\r\n                manifests: {1}\r\n              }}";

		// Token: 0x04006294 RID: 25236
		private const string CSWPHostHTMLBodyForeachInstance = "(function cswp_{0}(global) {{\r\n                 if (global.moduleLoaderPromise) {{\r\n                   global.moduleLoaderPromise.then(function(application) {{\r\n                     try {{\r\n                        application.loadWebPart(\"{1}\", \"{2}\", {3}, {4}, {5}, {6}, {7});\r\n                        }}\r\n                     catch (e) {{\r\n                        if (application != null && application.logClientSideWebPartLoadError != null) {{\r\n                          application.logClientSideWebPartLoadError(\"{1}\", \"{8}\");\r\n                          console.error(e);\r\n                        }}\r\n                        else {{\r\n                            console.error(\"{8}\");\r\n                            console.error(e);\r\n                        }}\r\n                      }}\r\n                   }});\r\n                 }}\r\n                 else {{\r\n                   console.error(\"{9}\");\r\n                 }}\r\n               }})(window);";

		// Token: 0x04006295 RID: 25237
		private const string CSWPHostHTMLBodyForeachInstanceWithOutLoadWebPart = "(function cswp_{0}(global) {{\r\n                 if (global.moduleLoaderPromise) {{\r\n                   global.moduleLoaderPromise.then(function(application) {{\r\n                     application.loadClientSideWebPart(\"{1}\", {2}, {3}, {4}, {5}, {6}, {7});\r\n                   }});\r\n                 }}\r\n                 else {{\r\n                   console.error('Client side application promise is not loaded.');\r\n                 }}\r\n               }})(window);";

		// Token: 0x04006296 RID: 25238
		private const string CSWPHostHTMLBodyForeachInstanceLegacy = "(function cswp_{0}(global) {{\r\n                 if (global.moduleLoaderPromise) {{\r\n                   global.moduleLoaderPromise.then(function(application) {{\r\n                     application.loadClientSideWebPart(\"{1}\", {2}, {3}, {4}, {5}, {6});\r\n                   }});\r\n                 }}\r\n                 else {{\r\n                   console.error('Client side application promise is not loaded.');\r\n                 }}\r\n               }})(window);";

		// Token: 0x04006297 RID: 25239
		private const string sitePageContentContext = "{{\r\n                \"DoesUserHaveEditPermission\" : {0},\r\n                \"Content\" : {1}\r\n            }}";

		// Token: 0x04006298 RID: 25240
		private const string PerfMarkScriptForModuleLoader = "if (typeof markPerfStage === 'function') {markPerfStage('spModuleLoaderStart');};";

		// Token: 0x04006299 RID: 25241
		private const string ConsoleErrorHandler = "    console.error(errorInformation.message);";

		// Token: 0x0400629A RID: 25242
		private const string ConsoleErrorHandler_BeforeErrorHandlerClientSide = "    console.error(error);";

		// Token: 0x0400629B RID: 25243
		private const string ErrorPageRedirect = "    global.location.href = \"{0}?{1}=\" + correlationId + \"&{2}=\" + encodeURIComponent(errorInformation.message) + \"&{3}=\" + encodeURIComponent(errorInformation.error || '') + \"&{4}=spfx&Workload=\" + encodeURIComponent(\"{5}\") + \"&Name=SpfxLoad\";";

		// Token: 0x0400629C RID: 25244
		private const string ErrorPageRedirect_BeforeErrorAspxQos = "    global.location.href = \"{0}?{1}=\" + correlationId + \"&{2}=\" + encodeURIComponent(errorInformation.message) + \"&{3}=\" + encodeURIComponent(errorInformation.error || '') + \"&{4}=spfx\";";

		// Token: 0x0400629D RID: 25245
		private const string ErrorPageRedirect_BeforeErrorHandlerClientSide = "    global.location.href = \"{0}?{1}=\" + correlationId + \"&{2}=\" + encodeURIComponent(error) + \"&{3}=spfx\";";

		// Token: 0x0400629E RID: 25246
		private const string AuthoringCanvasContentFieldType = "HTML";

		// Token: 0x0400629F RID: 25247
		private const string ClientSideApplicationIdKey = "clientSideApplicationId";

		// Token: 0x040062A0 RID: 25248
		private const string ContextWebInfoKey = "contextWebInfo";

		// Token: 0x040062A1 RID: 25249
		private const string ComponentManifestsKey = "manifests";

		// Token: 0x040062A2 RID: 25250
		private const string LegacyPageContextKey = "spPageContextInfo";

		// Token: 0x040062A3 RID: 25251
		private const string ListKey = "list";

		// Token: 0x040062A4 RID: 25252
		private const string ListItemKey = "item";

		// Token: 0x040062A5 RID: 25253
		private const string PageKey = "page";

		// Token: 0x040062A6 RID: 25254
		private const string UserKey = "user";

		// Token: 0x040062A7 RID: 25255
		private const string WebKey = "web";

		// Token: 0x040062A8 RID: 25256
		private const string MonitoringServiceUrlKey = "mgmserviceurl";

		// Token: 0x040062A9 RID: 25257
		private const string ListItemPropertiesKey = "itemProperties";

		// Token: 0x040062AA RID: 25258
		private const string TelemetryVolumeMonitoringServiceName = "completeness";

		// Token: 0x040062AB RID: 25259
		private static Regex ComponentIdDivRegex = new Regex("<div\\s+data-sp-componentid[^>]*>\\s*([^<]*)\\s*<\\/div>", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		// Token: 0x040062AC RID: 25260
		private static readonly Guid EncodeCSWPHostHTMLBodyForeachInstanceErrorStringsKillSwitch = new Guid("{52cdf91f-b890-41af-a491-6307af755c1b}");

		// Token: 0x040062AD RID: 25261
		private static readonly Guid ExposePageContextGeneratorKillSwitch = new Guid("{F5664599-FC0B-4BEB-81EF-B4061A301636}");

		// Token: 0x040062AE RID: 25262
		internal static readonly Guid RetryAssemblyForIeKillSwitch = new Guid("{5259EF66-B0BB-421D-BAB4-8BD5F5AA13D4}");

		// Token: 0x040062AF RID: 25263
		private static readonly Guid ErrorAspxQosKillSwitch = new Guid("{EE18B98F-5231-4E3E-B172-78A1774A2757}");

		// Token: 0x040062B0 RID: 25264
		private SPList CurrentList;

		// Token: 0x040062B1 RID: 25265
		private SPListItem CurrentListItem;

		// Token: 0x040062B2 RID: 25266
		private IClientSideDevCookie devCookie;

		// Token: 0x040062B3 RID: 25267
		private IClientSideComponentManifestReader manifestReader;

		// Token: 0x040062B4 RID: 25268
		private IDictionary<string, SPClientSideComponentManifest> webPartsManifests;
	}
}
