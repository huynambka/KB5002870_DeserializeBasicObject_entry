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

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200107C RID: 4220
	internal static class SPClientSideFirstPartyComponentProvider
	{
		// Token: 0x0600AAAA RID: 43690 RVA: 0x004495C4 File Offset: 0x004477C4
		[Obsolete("Use GetNotFoundQueryResults() instead")]
		internal static int GetNotFoundComponents(SPClientSideComponentQueryResultCollection requests)
		{
			int num = 0;
			int num2 = 0;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (Guid guid in requests.NotFoundComponents.ToArray<Guid>())
			{
				SPClientSideFirstPartyComponentProvider.GetComponentOnPrem(requests, ref num, ref num2, dictionary, guid);
			}
			SPUserEngagement.WriteLog("FirstPartyGetComponentManifest", dictionary);
			ULS.SendTraceTag(21233933U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Searched for {0} manifests.  Found {1} manifests.", new object[] { num2, num });
			return num;
		}

		// Token: 0x0600AAAB RID: 43691 RVA: 0x00449658 File Offset: 0x00447858
		[Obsolete("Use GetNotFoundQueryResults() instead")]
		private static void GetComponentInSPO(SPClientSideComponentQueryResultCollection requests, ref int manifestsFound, ref int manifestsSearched, Dictionary<string, object> foundComponentIds, Guid id)
		{
			if (id.Equals(SPClientWebPartComponentProvider.ClientWebPartManifestId))
			{
				return;
			}
			SPClientSideComponentQueryResult spclientSideComponentQueryResult = null;
			string text;
			SPClientSideComponentQueryResult resourceManifestFromServiceDeserialized = SPOManifestSynchronizer.GetResourceManifestFromServiceDeserialized<SPClientSideComponentQueryResult>(id.ToString(), out text);
			if (resourceManifestFromServiceDeserialized != null)
			{
				spclientSideComponentQueryResult = resourceManifestFromServiceDeserialized.DeepCopy();
			}
			if (spclientSideComponentQueryResult != null)
			{
				requests.SetQueryResult(SPClientSideComponentManifestDeserializer.ProcessDeserializedManifestData(spclientSideComponentQueryResult, new Guid?(id)));
				foundComponentIds["ComponentId" + manifestsFound.ToString()] = id;
				manifestsFound++;
			}
			else if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(21292035U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cached query result not used.");
				requests.SetQueryResult(SPClientSideComponentManifestDeserializer.DeserializeManifestData(text, new Guid?(id)));
				foundComponentIds["ComponentId" + manifestsFound.ToString()] = id;
				manifestsFound++;
			}
			manifestsSearched++;
		}

		// Token: 0x0600AAAC RID: 43692 RVA: 0x0044972C File Offset: 0x0044792C
		[Obsolete("Use GetNotFoundQueryResults() instead")]
		private static void GetComponentOnPrem(SPClientSideComponentQueryResultCollection requests, ref int manifestsFound, ref int manifestsSearched, Dictionary<string, object> foundComponentIds, Guid id)
		{
			SPClientSideComponentQueryResult spclientSideComponentQueryResult = null;
			if (SPClientSideFirstPartyComponentProvider.OnPremFirstPartyManifests.TryGetValue(id, out spclientSideComponentQueryResult) && spclientSideComponentQueryResult != null)
			{
				SPClientSideComponentQueryResult spclientSideComponentQueryResult2 = spclientSideComponentQueryResult.DeepCopy();
				requests.SetQueryResult(SPClientSideComponentManifestDeserializer.ProcessDeserializedManifestData(spclientSideComponentQueryResult2, new Guid?(id)));
				foundComponentIds["ComponentId" + manifestsFound.ToString()] = id;
				manifestsFound++;
			}
			manifestsSearched++;
		}

		// Token: 0x0600AAAD RID: 43693 RVA: 0x00449794 File Offset: 0x00447994
		private static void EnsureDictionaries()
		{
			if (SPClientSideFirstPartyComponentProvider.onPremFirstPartyManifests == null)
			{
				lock (SPClientSideFirstPartyComponentProvider.onPremManifestFileLock)
				{
					if (SPClientSideFirstPartyComponentProvider.onPremFirstPartyManifests == null)
					{
						Dictionary<string, SPClientSideComponentQueryResult> dictionary = new Dictionary<string, SPClientSideComponentQueryResult>();
						try
						{
							bool flag2 = false;
							string text = null;
							string text2 = null;
							if (SPUtility.EnableSideBySide)
							{
								text = SPClientSideFirstPartyComponentProvider.LoadOnPremManifestFile(SPUtility.SideBySideToken, out text2);
								flag2 = true;
							}
							if (string.IsNullOrEmpty(text))
							{
								text = SPClientSideFirstPartyComponentProvider.LoadOnPremManifestFile(null, out text2);
								flag2 = false;
							}
							dictionary = JsonConvert.DeserializeObject<Dictionary<string, SPClientSideComponentQueryResult>>(text);
							Dictionary<Guid, SPClientSideComponentQueryResult> dictionary2 = new Dictionary<Guid, SPClientSideComponentQueryResult>();
							foreach (string text3 in dictionary.Keys)
							{
								Guid guid;
								if (Guid.TryParse(text3, out guid))
								{
									SPClientSideComponentQueryResult spclientSideComponentQueryResult = dictionary[text3];
									spclientSideComponentQueryResult.Version = new Version(dictionary[text3].ManifestObject.Version);
									if (flag2)
									{
										SPClientSideComponentManifest manifestObject = spclientSideComponentQueryResult.ManifestObject;
										string text4 = manifestObject.LoaderConfig.InternalModuleBaseUrls[0];
										if (text4.StartsWith(SPUtility.LAYOUTS_LATESTVERSION))
										{
											text4 = text4.Insert(SPUtility.LAYOUTS_LATESTVERSION.Length, SPUtility.SideBySideToken + "/");
											manifestObject.LoaderConfig.InternalModuleBaseUrls[0] = text4;
											spclientSideComponentQueryResult.ManifestObject = manifestObject;
										}
										else
										{
											ULS.SendTraceTag(36716992U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Unable to split up internalModuleBaseUrl to insert SideBySideToken. Falling back to non-SideBySide behavior");
										}
									}
									dictionary2.Add(guid, spclientSideComponentQueryResult);
								}
								else
								{
									ULS.SendTraceTag(25216192U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Unable to parse a manifest key {0}. This may reduce or eliminate the ability to render client side apps or pages. Check the manifest file at {1}.", new object[] { text3, text2 });
								}
							}
							SPClientSideFirstPartyComponentProvider.onPremFirstPartyManifests = dictionary2;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(25216193U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Unable to load manifest file. No client side apps or pages can render. Error: {0}", new object[] { ex });
							SPClientSideFirstPartyComponentProvider.onPremFirstPartyManifests = new Dictionary<Guid, SPClientSideComponentQueryResult>();
						}
					}
					return;
				}
			}
			if (SPClientSideFirstPartyComponentProvider.onPremFirstPartyManifests.Count == 0)
			{
				ULS.SendTraceTag(25216194U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Unable to load manifest file in a previous attempt, so an empty one was found. No client side apps or pages can render.");
			}
		}

		// Token: 0x0600AAAE RID: 43694 RVA: 0x004499E8 File Offset: 0x00447BE8
		private static string LoadOnPremManifestFile(string sideBySideToken, out string absoluteManifestFilePath)
		{
			absoluteManifestFilePath = null;
			string text3;
			try
			{
				string text = (string.IsNullOrEmpty(sideBySideToken) ? string.Empty : (sideBySideToken + "\\"));
				string text2 = string.Format(CultureInfo.InvariantCulture, "template\\manifests\\{0}spclientManifests.json", new object[] { text });
				absoluteManifestFilePath = SPUtility.GetVersionedGenericSetupPath(text2, 0);
				text3 = File.ReadAllText(absoluteManifestFilePath);
			}
			catch
			{
				text3 = null;
			}
			return text3;
		}

		// Token: 0x170033DA RID: 13274
		// (get) Token: 0x0600AAAF RID: 43695 RVA: 0x00449A58 File Offset: 0x00447C58
		private static Dictionary<Guid, SPClientSideComponentQueryResult> OnPremFirstPartyManifests
		{
			get
			{
				SPClientSideFirstPartyComponentProvider.EnsureDictionaries();
				return SPClientSideFirstPartyComponentProvider.onPremFirstPartyManifests;
			}
		}

		// Token: 0x0600AAB0 RID: 43696 RVA: 0x00449A64 File Offset: 0x00447C64
		internal static int GetNotFoundQueryResults(SPClientSideComponentQueryResultCollection requests)
		{
			int num = 0;
			int num2 = 0;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			SPClientSideComponentQueryResult[] array = requests.NotFoundQueryResults.ToArray<SPClientSideComponentQueryResult>();
			int i = 0;
			while (i < array.Length)
			{
				SPClientSideComponentQueryResult spclientSideComponentQueryResult = array[i];
				if (!SPKillSwitch.IsActivated(new Guid("{15DFAD5C-06B2-4006-B602-13C21DFA21F8}"), "2017/12/4", "Fix comparing string vs Guid"))
				{
					if (!spclientSideComponentQueryResult.IdGuid.Equals(SPClientWebPartComponentProvider.ClientWebPartManifestId))
					{
						goto IL_006C;
					}
				}
				else if (!spclientSideComponentQueryResult.Id.Equals(SPClientWebPartComponentProvider.ClientWebPartManifestId))
				{
					goto IL_006C;
				}
				IL_0078:
				i++;
				continue;
				IL_006C:
				SPClientSideFirstPartyComponentProvider.GetQueryResultOnPrem(requests, ref num, ref num2, dictionary, spclientSideComponentQueryResult);
				goto IL_0078;
			}
			SPUserEngagement.WriteLog("FirstPartyGetComponentManifest", dictionary);
			ULS.SendTraceTag(25228830U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Searched for {0} manifests.  Found {1} manifests.", new object[] { num2, num });
			return num;
		}

		// Token: 0x0600AAB1 RID: 43697 RVA: 0x00449B38 File Offset: 0x00447D38
		private static void GetQueryResultInSPO(SPClientSideComponentQueryResultCollection requests, ref int manifestsFound, ref int manifestsSearched, Dictionary<string, object> foundComponentIds, SPClientSideComponentQueryResult qr)
		{
			SPClientSideComponentQueryResult componentQueryResultFromManifestServer = SPClientSideFirstPartyComponentProvider.GetComponentQueryResultFromManifestServer(qr);
			if (componentQueryResultFromManifestServer != null)
			{
				requests.SetQueryResult(SPClientSideComponentManifestDeserializer.ProcessDeserializedManifestData(componentQueryResultFromManifestServer, new Guid?(qr.IdGuid)));
				foundComponentIds["ComponentId" + manifestsFound.ToString(CultureInfo.InvariantCulture)] = qr.IdGuid;
				manifestsFound++;
			}
			manifestsSearched++;
		}

		// Token: 0x0600AAB2 RID: 43698 RVA: 0x00449B9C File Offset: 0x00447D9C
		private static SPClientSideManifestQueryResult GetResourceManifestFromServiceDeserialized(string id, string project = "default")
		{
			string text;
			SPFirstPartyProjectIndex resourceManifestFromServiceDeserialized = SPOManifestSynchronizer.GetResourceManifestFromServiceDeserialized<SPFirstPartyProjectIndex>("sp-client_index", out text);
			if (resourceManifestFromServiceDeserialized != null && resourceManifestFromServiceDeserialized.ProjectMap != null)
			{
				string text2;
				if (resourceManifestFromServiceDeserialized.ProjectMap.TryGetValue(project, out text2))
				{
					string text3;
					SPFirstPartyProjects resourceManifestFromServiceDeserialized2 = SPOManifestSynchronizer.GetResourceManifestFromServiceDeserialized<SPFirstPartyProjects>(text2, out text3);
					if (resourceManifestFromServiceDeserialized2 != null)
					{
						SPClientSideManifestQueryResult manifest = resourceManifestFromServiceDeserialized2.GetManifest(id);
						if (manifest != null)
						{
							ULS.SendTraceTag(34182467U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[SPClientSideFirstPartyComponentProvider.GetResourceManifestFromServiceDeserialized] Found manifest {0} in first party components", new object[] { id });
							return manifest;
						}
						ULS.SendTraceTag(34182468U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideFirstPartyComponentProvider.GetResourceManifestFromServiceDeserialized] Component {0} does not exist", new object[] { id });
					}
					else
					{
						ULS.SendTraceTag(34182469U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideFirstPartyComponentProvider.GetResourceManifestFromServiceDeserialized] Could not get manifest from project {0}", new object[] { text2 });
					}
				}
				else
				{
					ULS.SendTraceTag(34182470U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideFirstPartyComponentProvider.GetResourceManifestFromServiceDeserialized] Mapped project {0} does not exist", new object[] { project });
				}
				ULS.SendTraceTag(34182471U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[SPClientSideFirstPartyComponentProvider.GetResourceManifestFromServiceDeserialized] Manifest with Id {0} not found in first party components in project {1}.", new object[] { id, project });
			}
			else
			{
				ULS.SendTraceTag(34182472U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideFirstPartyComponentProvider.GetResourceManifestFromServiceDeserialized] Could not get list of projects from manifest server");
			}
			return null;
		}

		// Token: 0x0600AAB3 RID: 43699 RVA: 0x00449CD4 File Offset: 0x00447ED4
		private static SPClientSideComponentQueryResult GetComponentQueryResultFromManifestServer(SPClientSideComponentQueryResult qr)
		{
			SPClientSideManifestQueryResult resourceManifestFromServiceDeserialized = SPClientSideFirstPartyComponentProvider.GetResourceManifestFromServiceDeserialized(qr.Id, "default");
			if (resourceManifestFromServiceDeserialized != null)
			{
				try
				{
					return resourceManifestFromServiceDeserialized.GetComponentQueryResult(qr.Version);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(25228832U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideFirstPartyComponentProvider.GetComponentQueryResultFromManifestServer] Component manifest not found for id '{0}' and version '{1}'. Original exception: {2}", new object[] { qr.Id, qr.Version, ex });
					return null;
				}
			}
			ULS.SendTraceTag(25228833U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideFirstPartyComponentProvider.GetComponentQueryResultFromManifestServer] Could not get query result from manifest server Id: {0}", new object[] { qr.Id });
			return null;
		}

		// Token: 0x0600AAB4 RID: 43700 RVA: 0x00449D7C File Offset: 0x00447F7C
		private static void GetQueryResultOnPrem(SPClientSideComponentQueryResultCollection requests, ref int manifestsFound, ref int manifestsSearched, Dictionary<string, object> foundComponentIds, SPClientSideComponentQueryResult qr)
		{
			SPClientSideComponentQueryResult spclientSideComponentQueryResult = null;
			if (SPClientSideFirstPartyComponentProvider.OnPremFirstPartyManifests.TryGetValue(qr.IdGuid, out spclientSideComponentQueryResult) && spclientSideComponentQueryResult != null)
			{
				SPClientSideComponentQueryResult spclientSideComponentQueryResult2 = spclientSideComponentQueryResult.DeepCopy();
				requests.SetQueryResult(SPClientSideComponentManifestDeserializer.ProcessDeserializedManifestData(spclientSideComponentQueryResult2, new Guid?(qr.IdGuid)));
				foundComponentIds["ComponentId" + manifestsFound.ToString()] = qr.IdGuid;
				manifestsFound++;
			}
			manifestsSearched++;
		}

		// Token: 0x0600AAB5 RID: 43701 RVA: 0x00449DF4 File Offset: 0x00447FF4
		[Obsolete("Replaced by DevCookieEnhancementsKillSwitch")]
		internal static string GetManifestJsonById(string id)
		{
			string resourceManifestDataById = SPManifests.GetResourceManifestDataById(id);
			return JsonConvert.DeserializeObject<string>(resourceManifestDataById);
		}

		// Token: 0x0600AAB6 RID: 43702 RVA: 0x00449E10 File Offset: 0x00448010
		internal static IEnumerable<SPClientSideWebPartComponent> GetEnabledWebparts(SPContext context)
		{
			List<SPClientSideWebPartComponent> list = new List<SPClientSideWebPartComponent>();
			try
			{
				IEnumerable<SPClientSideWebPartComponent> webpartsFromManifestServer = SPClientSideFirstPartyComponentProvider.GetWebpartsFromManifestServer();
				foreach (SPClientSideWebPartComponent spclientSideWebPartComponent in webpartsFromManifestServer)
				{
					ExpFeatureId expFeatureId;
					if (string.IsNullOrEmpty(spclientSideWebPartComponent.FlightName) || (Enum.TryParse<ExpFeatureId>(spclientSideWebPartComponent.FlightName, out expFeatureId) && VariantConfiguration.IsExpFeatureToggleEnabled(context, expFeatureId)))
					{
						list.Add(spclientSideWebPartComponent);
						SPUserEngagement.WriteLog("FirstPartyGetComponentManifest", new Dictionary<string, object> { { "ComponentId", spclientSideWebPartComponent.ClientSideWebPartId } });
					}
					else
					{
						ULS.SendTraceTag(19981513U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "[SPClientSideFirstPartyComponentProvider.GetEnabledWebparts] Flight not enabled or not found - {0}", new object[] { spclientSideWebPartComponent.FlightName });
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19981514U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "[SPClientSideFirstPartyComponentProvider.GetEnabledWebparts] Exception: {0}", new object[] { ex });
				return new SPClientSideWebPartComponent[0];
			}
			return list;
		}

		// Token: 0x0600AAB7 RID: 43703 RVA: 0x00449F30 File Offset: 0x00448130
		private static SPClientSideWebPartComponent[] GetWebpartsFromManifestServer()
		{
			string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("template\\manifests\\FirstPartyWebParts.json", 0);
			string text = File.ReadAllText(versionedGenericSetupPath);
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(19981515U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "[SPClientSideFirstPartyComponentProvider.GetWebpartsFromManifestServer] Could not parse first party WebPart index from Manifest Server.");
				return new SPClientSideWebPartComponent[0];
			}
			SPFirstPartyWebPartIndex spfirstPartyWebPartIndex = SPClientSideFirstPartyComponentProvider.ParseJsonStringAsObject<SPFirstPartyWebPartIndex>(text);
			if (spfirstPartyWebPartIndex == null || spfirstPartyWebPartIndex.FirstPartyWebParts == null)
			{
				ULS.SendTraceTag(19981516U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "[SPClientSideFirstPartyComponentProvider.GetWebpartsFromManifestServer] Could not parse first party WebPart index.");
				return new SPClientSideWebPartComponent[0];
			}
			return spfirstPartyWebPartIndex.FirstPartyWebParts;
		}

		// Token: 0x0600AAB8 RID: 43704 RVA: 0x00449FAC File Offset: 0x004481AC
		private static TResult ParseJsonStringAsObject<TResult>(string jsonString) where TResult : class
		{
			if (string.IsNullOrEmpty(jsonString))
			{
				return default(TResult);
			}
			TResult tresult;
			try
			{
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(TResult));
				tresult = dataContractJsonSerializer.ReadObject(new MemoryStream(Encoding.Unicode.GetBytes(jsonString))) as TResult;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18617805U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "SPClientSideFirstPartyComponentProvider:ParseJsonStringAsObject:: {0}", new object[] { ex });
				tresult = default(TResult);
			}
			return tresult;
		}

		// Token: 0x040061D5 RID: 25045
		private const string firstPartyWebPartsManifestServerProject = "FirstPartyWebParts";

		// Token: 0x040061D6 RID: 25046
		internal const string SpfxProjectsIndex = "sp-client_index";

		// Token: 0x040061D7 RID: 25047
		internal const string SpfxDefaultProject = "default";

		// Token: 0x040061D8 RID: 25048
		private static object onPremManifestFileLock = new object();

		// Token: 0x040061D9 RID: 25049
		private static Dictionary<Guid, SPClientSideComponentQueryResult> onPremFirstPartyManifests = null;
	}
}
