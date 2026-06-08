using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Manifest;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent;

internal static class SPClientSideFirstPartyComponentProvider
{
	private const string firstPartyWebPartsManifestServerProject = "FirstPartyWebParts";

	internal const string SpfxProjectsIndex = "sp-client_index";

	internal const string SpfxDefaultProject = "default";

	private static object onPremManifestFileLock = new object();

	private static Dictionary<Guid, SPClientSideComponentQueryResult> onPremFirstPartyManifests = null;

	private static Dictionary<Guid, SPClientSideComponentQueryResult> OnPremFirstPartyManifests
	{
		get
		{
			EnsureDictionaries();
			return onPremFirstPartyManifests;
		}
	}

	[Obsolete("Use GetNotFoundQueryResults() instead")]
	internal static int GetNotFoundComponents(SPClientSideComponentQueryResultCollection requests)
	{
		int manifestsFound = 0;
		int manifestsSearched = 0;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		Guid[] array = requests.NotFoundComponents.ToArray();
		foreach (Guid id in array)
		{
			GetComponentOnPrem(requests, ref manifestsFound, ref manifestsSearched, dictionary, id);
		}
		SPUserEngagement.WriteLog("FirstPartyGetComponentManifest", dictionary);
		ULS.SendTraceTag(21233933u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Searched for {0} manifests.  Found {1} manifests.", manifestsSearched, manifestsFound);
		return manifestsFound;
	}

	[Obsolete("Use GetNotFoundQueryResults() instead")]
	private static void GetComponentInSPO(SPClientSideComponentQueryResultCollection requests, ref int manifestsFound, ref int manifestsSearched, Dictionary<string, object> foundComponentIds, Guid id)
	{
		if (!id.Equals(SPClientWebPartComponentProvider.ClientWebPartManifestId))
		{
			SPClientSideComponentQueryResult sPClientSideComponentQueryResult = null;
			string resourceManifest;
			SPClientSideComponentQueryResult resourceManifestFromServiceDeserialized = SPOManifestSynchronizer.GetResourceManifestFromServiceDeserialized<SPClientSideComponentQueryResult>(id.ToString(), out resourceManifest);
			if (resourceManifestFromServiceDeserialized != null)
			{
				sPClientSideComponentQueryResult = resourceManifestFromServiceDeserialized.DeepCopy();
			}
			if (sPClientSideComponentQueryResult != null)
			{
				requests.SetQueryResult(SPClientSideComponentManifestDeserializer.ProcessDeserializedManifestData(sPClientSideComponentQueryResult, id));
				foundComponentIds["ComponentId" + manifestsFound] = id;
				manifestsFound++;
			}
			else if (!string.IsNullOrEmpty(resourceManifest))
			{
				ULS.SendTraceTag(21292035u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cached query result not used.");
				requests.SetQueryResult(SPClientSideComponentManifestDeserializer.DeserializeManifestData(resourceManifest, id));
				foundComponentIds["ComponentId" + manifestsFound] = id;
				manifestsFound++;
			}
			manifestsSearched++;
		}
	}

	[Obsolete("Use GetNotFoundQueryResults() instead")]
	private static void GetComponentOnPrem(SPClientSideComponentQueryResultCollection requests, ref int manifestsFound, ref int manifestsSearched, Dictionary<string, object> foundComponentIds, Guid id)
	{
		SPClientSideComponentQueryResult sPClientSideComponentQueryResult = null;
		SPClientSideComponentQueryResult value = null;
		if (OnPremFirstPartyManifests.TryGetValue(id, out value) && value != null)
		{
			sPClientSideComponentQueryResult = value.DeepCopy();
			requests.SetQueryResult(SPClientSideComponentManifestDeserializer.ProcessDeserializedManifestData(sPClientSideComponentQueryResult, id));
			foundComponentIds["ComponentId" + manifestsFound] = id;
			manifestsFound++;
		}
		manifestsSearched++;
	}

	private static void EnsureDictionaries()
	{
		if (onPremFirstPartyManifests == null)
		{
			lock (onPremManifestFileLock)
			{
				if (onPremFirstPartyManifests == null)
				{
					Dictionary<string, SPClientSideComponentQueryResult> dictionary = new Dictionary<string, SPClientSideComponentQueryResult>();
					try
					{
						bool flag = false;
						string text = null;
						string absoluteManifestFilePath = null;
						if (SPUtility.EnableSideBySide)
						{
							text = LoadOnPremManifestFile(SPUtility.SideBySideToken, out absoluteManifestFilePath);
							flag = true;
						}
						if (string.IsNullOrEmpty(text))
						{
							text = LoadOnPremManifestFile(null, out absoluteManifestFilePath);
							flag = false;
						}
						dictionary = JsonConvert.DeserializeObject<Dictionary<string, SPClientSideComponentQueryResult>>(text);
						Dictionary<Guid, SPClientSideComponentQueryResult> dictionary2 = new Dictionary<Guid, SPClientSideComponentQueryResult>();
						foreach (string key in dictionary.Keys)
						{
							if (Guid.TryParse(key, out var result))
							{
								SPClientSideComponentQueryResult sPClientSideComponentQueryResult = dictionary[key];
								sPClientSideComponentQueryResult.Version = new Version(dictionary[key].ManifestObject.Version);
								if (flag)
								{
									SPClientSideComponentManifest manifestObject = sPClientSideComponentQueryResult.ManifestObject;
									string text2 = manifestObject.LoaderConfig.InternalModuleBaseUrls[0];
									if (text2.StartsWith(SPUtility.LAYOUTS_LATESTVERSION))
									{
										text2 = text2.Insert(SPUtility.LAYOUTS_LATESTVERSION.Length, SPUtility.SideBySideToken + "/");
										manifestObject.LoaderConfig.InternalModuleBaseUrls[0] = text2;
										sPClientSideComponentQueryResult.ManifestObject = manifestObject;
									}
									else
									{
										ULS.SendTraceTag(36716992u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Unable to split up internalModuleBaseUrl to insert SideBySideToken. Falling back to non-SideBySide behavior");
									}
								}
								dictionary2.Add(result, sPClientSideComponentQueryResult);
							}
							else
							{
								ULS.SendTraceTag(25216192u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Unable to parse a manifest key {0}. This may reduce or eliminate the ability to render client side apps or pages. Check the manifest file at {1}.", key, absoluteManifestFilePath);
							}
						}
						onPremFirstPartyManifests = dictionary2;
						return;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(25216193u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Unable to load manifest file. No client side apps or pages can render. Error: {0}", ex);
						onPremFirstPartyManifests = new Dictionary<Guid, SPClientSideComponentQueryResult>();
						return;
					}
				}
				return;
			}
		}
		if (onPremFirstPartyManifests.Count == 0)
		{
			ULS.SendTraceTag(25216194u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Unable to load manifest file in a previous attempt, so an empty one was found. No client side apps or pages can render.");
		}
	}

	private static string LoadOnPremManifestFile(string sideBySideToken, out string absoluteManifestFilePath)
	{
		absoluteManifestFilePath = null;
		try
		{
			string text = (string.IsNullOrEmpty(sideBySideToken) ? string.Empty : (sideBySideToken + "\\"));
			string strSubdir = string.Format(CultureInfo.InvariantCulture, "template\\manifests\\{0}spclientManifests.json", new object[1] { text });
			absoluteManifestFilePath = SPUtility.GetVersionedGenericSetupPath(strSubdir, 0);
			return File.ReadAllText(absoluteManifestFilePath);
		}
		catch
		{
			return null;
		}
	}

	internal static int GetNotFoundQueryResults(SPClientSideComponentQueryResultCollection requests)
	{
		int manifestsFound = 0;
		int manifestsSearched = 0;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		SPClientSideComponentQueryResult[] array = requests.NotFoundQueryResults.ToArray();
		foreach (SPClientSideComponentQueryResult sPClientSideComponentQueryResult in array)
		{
			if (!SPKillSwitch.IsActivated(new Guid("{15DFAD5C-06B2-4006-B602-13C21DFA21F8}"), "2017/12/4", "Fix comparing string vs Guid"))
			{
				if (sPClientSideComponentQueryResult.IdGuid.Equals(SPClientWebPartComponentProvider.ClientWebPartManifestId))
				{
					continue;
				}
			}
			else if (sPClientSideComponentQueryResult.Id.Equals(SPClientWebPartComponentProvider.ClientWebPartManifestId))
			{
				continue;
			}
			GetQueryResultOnPrem(requests, ref manifestsFound, ref manifestsSearched, dictionary, sPClientSideComponentQueryResult);
		}
		SPUserEngagement.WriteLog("FirstPartyGetComponentManifest", dictionary);
		ULS.SendTraceTag(25228830u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Searched for {0} manifests.  Found {1} manifests.", manifestsSearched, manifestsFound);
		return manifestsFound;
	}

	private static void GetQueryResultInSPO(SPClientSideComponentQueryResultCollection requests, ref int manifestsFound, ref int manifestsSearched, Dictionary<string, object> foundComponentIds, SPClientSideComponentQueryResult qr)
	{
		SPClientSideComponentQueryResult componentQueryResultFromManifestServer = GetComponentQueryResultFromManifestServer(qr);
		if (componentQueryResultFromManifestServer != null)
		{
			requests.SetQueryResult(SPClientSideComponentManifestDeserializer.ProcessDeserializedManifestData(componentQueryResultFromManifestServer, qr.IdGuid));
			foundComponentIds["ComponentId" + manifestsFound.ToString(CultureInfo.InvariantCulture)] = qr.IdGuid;
			manifestsFound++;
		}
		manifestsSearched++;
	}

	private static SPClientSideManifestQueryResult GetResourceManifestFromServiceDeserialized(string id, string project = "default")
	{
		string resourceManifest;
		SPFirstPartyProjectIndex resourceManifestFromServiceDeserialized = SPOManifestSynchronizer.GetResourceManifestFromServiceDeserialized<SPFirstPartyProjectIndex>("sp-client_index", out resourceManifest);
		if (resourceManifestFromServiceDeserialized != null && resourceManifestFromServiceDeserialized.ProjectMap != null)
		{
			if (resourceManifestFromServiceDeserialized.ProjectMap.TryGetValue(project, out var value))
			{
				string resourceManifest2;
				SPFirstPartyProjects resourceManifestFromServiceDeserialized2 = SPOManifestSynchronizer.GetResourceManifestFromServiceDeserialized<SPFirstPartyProjects>(value, out resourceManifest2);
				if (resourceManifestFromServiceDeserialized2 != null)
				{
					SPClientSideManifestQueryResult manifest = resourceManifestFromServiceDeserialized2.GetManifest(id);
					if (manifest != null)
					{
						ULS.SendTraceTag(34182467u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[SPClientSideFirstPartyComponentProvider.GetResourceManifestFromServiceDeserialized] Found manifest {0} in first party components", id);
						return manifest;
					}
					ULS.SendTraceTag(34182468u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideFirstPartyComponentProvider.GetResourceManifestFromServiceDeserialized] Component {0} does not exist", id);
				}
				else
				{
					ULS.SendTraceTag(34182469u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideFirstPartyComponentProvider.GetResourceManifestFromServiceDeserialized] Could not get manifest from project {0}", value);
				}
			}
			else
			{
				ULS.SendTraceTag(34182470u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideFirstPartyComponentProvider.GetResourceManifestFromServiceDeserialized] Mapped project {0} does not exist", project);
			}
			ULS.SendTraceTag(34182471u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[SPClientSideFirstPartyComponentProvider.GetResourceManifestFromServiceDeserialized] Manifest with Id {0} not found in first party components in project {1}.", id, project);
		}
		else
		{
			ULS.SendTraceTag(34182472u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideFirstPartyComponentProvider.GetResourceManifestFromServiceDeserialized] Could not get list of projects from manifest server");
		}
		return null;
	}

	private static SPClientSideComponentQueryResult GetComponentQueryResultFromManifestServer(SPClientSideComponentQueryResult qr)
	{
		SPClientSideManifestQueryResult resourceManifestFromServiceDeserialized = GetResourceManifestFromServiceDeserialized(qr.Id);
		if (resourceManifestFromServiceDeserialized != null)
		{
			try
			{
				return resourceManifestFromServiceDeserialized.GetComponentQueryResult(qr.Version);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25228832u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideFirstPartyComponentProvider.GetComponentQueryResultFromManifestServer] Component manifest not found for id '{0}' and version '{1}'. Original exception: {2}", qr.Id, qr.Version, ex);
				return null;
			}
		}
		ULS.SendTraceTag(25228833u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideFirstPartyComponentProvider.GetComponentQueryResultFromManifestServer] Could not get query result from manifest server Id: {0}", qr.Id);
		return null;
	}

	private static void GetQueryResultOnPrem(SPClientSideComponentQueryResultCollection requests, ref int manifestsFound, ref int manifestsSearched, Dictionary<string, object> foundComponentIds, SPClientSideComponentQueryResult qr)
	{
		SPClientSideComponentQueryResult value = null;
		if (OnPremFirstPartyManifests.TryGetValue(qr.IdGuid, out value) && value != null)
		{
			SPClientSideComponentQueryResult qr2 = value.DeepCopy();
			requests.SetQueryResult(SPClientSideComponentManifestDeserializer.ProcessDeserializedManifestData(qr2, qr.IdGuid));
			foundComponentIds["ComponentId" + manifestsFound] = qr.IdGuid;
			manifestsFound++;
		}
		manifestsSearched++;
	}

	[Obsolete("Replaced by DevCookieEnhancementsKillSwitch")]
	internal static string GetManifestJsonById(string id)
	{
		string resourceManifestDataById = SPManifests.GetResourceManifestDataById(id);
		return JsonConvert.DeserializeObject<string>(resourceManifestDataById);
	}

	internal static IEnumerable<SPClientSideWebPartComponent> GetEnabledWebparts(SPContext context)
	{
		List<SPClientSideWebPartComponent> list = new List<SPClientSideWebPartComponent>();
		try
		{
			IEnumerable<SPClientSideWebPartComponent> webpartsFromManifestServer = GetWebpartsFromManifestServer();
			foreach (SPClientSideWebPartComponent item in webpartsFromManifestServer)
			{
				if (string.IsNullOrEmpty(item.FlightName) || (Enum.TryParse<ExpFeatureId>(item.FlightName, out var result) && VariantConfiguration.IsExpFeatureToggleEnabled(context, result)))
				{
					list.Add(item);
					SPUserEngagement.WriteLog("FirstPartyGetComponentManifest", new Dictionary<string, object> { { "ComponentId", item.ClientSideWebPartId } });
				}
				else
				{
					ULS.SendTraceTag(19981513u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "[SPClientSideFirstPartyComponentProvider.GetEnabledWebparts] Flight not enabled or not found - {0}", item.FlightName);
				}
			}
			return list;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19981514u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "[SPClientSideFirstPartyComponentProvider.GetEnabledWebparts] Exception: {0}", ex);
			return new SPClientSideWebPartComponent[0];
		}
	}

	private static SPClientSideWebPartComponent[] GetWebpartsFromManifestServer()
	{
		SPFirstPartyWebPartIndex sPFirstPartyWebPartIndex = null;
		string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("template\\manifests\\FirstPartyWebParts.json", 0);
		string text = File.ReadAllText(versionedGenericSetupPath);
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(19981515u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "[SPClientSideFirstPartyComponentProvider.GetWebpartsFromManifestServer] Could not parse first party WebPart index from Manifest Server.");
			return new SPClientSideWebPartComponent[0];
		}
		sPFirstPartyWebPartIndex = ParseJsonStringAsObject<SPFirstPartyWebPartIndex>(text);
		if (sPFirstPartyWebPartIndex == null || sPFirstPartyWebPartIndex.FirstPartyWebParts == null)
		{
			ULS.SendTraceTag(19981516u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "[SPClientSideFirstPartyComponentProvider.GetWebpartsFromManifestServer] Could not parse first party WebPart index.");
			return new SPClientSideWebPartComponent[0];
		}
		return sPFirstPartyWebPartIndex.FirstPartyWebParts;
	}

	private static TResult ParseJsonStringAsObject<TResult>(string jsonString) where TResult : class
	{
		if (string.IsNullOrEmpty(jsonString))
		{
			return null;
		}
		try
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(TResult));
			return dataContractJsonSerializer.ReadObject(new MemoryStream(Encoding.Unicode.GetBytes(jsonString))) as TResult;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18617805u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "SPClientSideFirstPartyComponentProvider:ParseJsonStringAsObject:: {0}", ex);
			return null;
		}
	}
}
