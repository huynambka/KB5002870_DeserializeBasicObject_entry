using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Text;
using Microsoft.SharePoint.Administration.Manifest;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200093D RID: 2365
	internal static class SPManifests
	{
		// Token: 0x06006254 RID: 25172 RVA: 0x002E4749 File Offset: 0x002E2949
		internal static void Retrieve()
		{
			SPManifests.Retrieve(null);
		}

		// Token: 0x06006255 RID: 25173 RVA: 0x002E4751 File Offset: 0x002E2951
		[Obsolete("The SPManifests.Retrieve(farmLabel) is deprecated.  Use an SPOManifestSynchronizer.Retrieve(farmLabel) instead.", false)]
		internal static void Retrieve(string farmLabel)
		{
			SPOManifestSynchronizer.RetrieveAndUpdate(farmLabel);
		}

		// Token: 0x06006256 RID: 25174 RVA: 0x002E4759 File Offset: 0x002E2959
		private static bool IsLiveManifest(SPManifestInfo manifest)
		{
			return manifest.EntryState != 1 && !string.IsNullOrEmpty(manifest.Project) && ((manifest.IsLive && manifest.DeploymentPercentage > 0) || manifest.IsDogfood);
		}

		// Token: 0x06006257 RID: 25175 RVA: 0x002E478C File Offset: 0x002E298C
		private static Dictionary<string, SPProjectManifestInfo> GenerateManifestsListPerProject(SPManifestInfo[] manifests)
		{
			ULS.SendTraceTag(7439123U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Generating manifests list per project...");
			Dictionary<string, SPProjectManifestInfo> dictionary = new Dictionary<string, SPProjectManifestInfo>();
			foreach (SPManifestInfo spmanifestInfo in manifests)
			{
				ULS.SendTraceTag(7439124U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Processing manifest {0}", new object[] { spmanifestInfo.RowKey });
				if (SPManifests.IsLiveManifest(spmanifestInfo))
				{
					string text = SPManifests.NormalizeProjectName(spmanifestInfo.Project);
					SPProjectManifestInfo spprojectManifestInfo;
					if (!dictionary.ContainsKey(text))
					{
						spprojectManifestInfo = new SPProjectManifestInfo();
					}
					else
					{
						spprojectManifestInfo = dictionary[text];
					}
					if (spmanifestInfo.IsDogfood)
					{
						if (SPManifests.IsBetterManifest(spprojectManifestInfo.Dogfood, spmanifestInfo))
						{
							ULS.SendTraceTag(7439125U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Slotted {0} as dogfood manifest for project {1}", new object[] { spmanifestInfo.RowKey, text });
							spprojectManifestInfo.Dogfood = spmanifestInfo;
						}
					}
					else if (SPManifests.IsBetterManifest(spprojectManifestInfo.NewProductionManifest, spmanifestInfo))
					{
						ULS.SendTraceTag(7439126U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Slotted {0} as NewProductionManifest manifest for project {1}", new object[] { spmanifestInfo.RowKey, text });
						spprojectManifestInfo.OldProductionManifest = spprojectManifestInfo.NewProductionManifest;
						spprojectManifestInfo.NewProductionManifest = spmanifestInfo;
					}
					else if (SPManifests.IsBetterManifest(spprojectManifestInfo.OldProductionManifest, spmanifestInfo))
					{
						ULS.SendTraceTag(7439127U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Slotted {0} as OldProductionManifest manifest for project {1}", new object[] { spmanifestInfo.RowKey, text });
						spprojectManifestInfo.OldProductionManifest = spmanifestInfo;
					}
					dictionary[text] = spprojectManifestInfo;
				}
			}
			ULS.SendTraceTag(7439128U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Generating manifests list per project... Done");
			return dictionary;
		}

		// Token: 0x06006258 RID: 25176 RVA: 0x002E493C File Offset: 0x002E2B3C
		private static bool SameManifest(SPManifestInfo currentManifest, SPManifestInfo newManifest)
		{
			if (currentManifest == null && newManifest == null)
			{
				return true;
			}
			if (currentManifest == null || newManifest == null)
			{
				return false;
			}
			DateTime createDate = currentManifest.CreateDate;
			DateTime createDate2 = newManifest.CreateDate;
			ULS.SendTraceTag(7439129U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Current manifest {0} time stamp: {1}", new object[] { currentManifest.RowKey, createDate });
			ULS.SendTraceTag(7439130U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "New manifest {0} time stamp: {1}", new object[] { newManifest.RowKey, createDate2 });
			return Math.Abs((createDate2 - createDate).TotalSeconds) < 1.0;
		}

		// Token: 0x06006259 RID: 25177 RVA: 0x002E49E8 File Offset: 0x002E2BE8
		private static bool HasChanged(SPManifestsSettings settings, Dictionary<string, SPProjectManifestInfo> latestManifestsPerProject)
		{
			ULS.SendTraceTag(7439131U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Calculating if there is a change in manifests...");
			bool flag = false;
			foreach (KeyValuePair<string, SPProjectManifestInfo> keyValuePair in latestManifestsPerProject)
			{
				string key = keyValuePair.Key;
				SPProjectManifestInfo value = keyValuePair.Value;
				if (settings == null || settings.Manifests == null || !settings.Manifests.ContainsKey(key))
				{
					ULS.SendTraceTag(7439132U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Found new project {0}", new object[] { key });
					flag = true;
					break;
				}
				SPProjectManifestInfo spprojectManifestInfo = settings.Manifests[key];
				if (!SPManifests.SameManifest(spprojectManifestInfo.Dogfood, value.Dogfood) || !SPManifests.SameManifest(spprojectManifestInfo.OldProductionManifest, value.OldProductionManifest) || !SPManifests.SameManifest(spprojectManifestInfo.NewProductionManifest, value.NewProductionManifest))
				{
					ULS.SendTraceTag(7439133U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Found updated project {0}", new object[] { key });
					flag = true;
					break;
				}
			}
			ULS.SendTraceTag(7439134U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Calculating if there is a change in manifests...Done.  Result: {0}", new object[] { flag });
			return flag;
		}

		// Token: 0x0600625A RID: 25178 RVA: 0x002E4B44 File Offset: 0x002E2D44
		private static SPManifestInfo[] DeserializeManifestList(Stream stream, string fileLocation)
		{
			ULS.SendTraceTag(7439135U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Deserializing manifests...");
			SPManifestInfo[] array = null;
			try
			{
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(SPManifestInfo[]), new List<Type>
				{
					typeof(SPManifestInfo[]),
					typeof(SPManifestInfo),
					typeof(DateTime),
					typeof(bool),
					typeof(int),
					typeof(string),
					typeof(Guid)
				});
				array = (SPManifestInfo[])dataContractJsonSerializer.ReadObject(stream);
			}
			catch (ArgumentException ex)
			{
				ULS.SendExceptionTag(7439136U, ULSCat.msoulscat_WSS_Timer, ex, "Failed to load manifest list from '{0}' because the response could not be interpreted as JSON.", new object[] { fileLocation });
				throw;
			}
			catch (InvalidOperationException ex2)
			{
				ULS.SendExceptionTag(7439137U, ULSCat.msoulscat_WSS_Timer, ex2, "Failed to load manifest list from '{0}' because the JSON response does not appear to be a valid SPManifestInfo[] object.", new object[] { fileLocation });
				throw;
			}
			ULS.SendTraceTag(7439138U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Deserializing manifests... Done");
			return array;
		}

		// Token: 0x0600625B RID: 25179 RVA: 0x002E4C84 File Offset: 0x002E2E84
		private static bool IsBetterManifest(SPManifestInfo current, SPManifestInfo manifest)
		{
			return current == null || current.CreateDate < manifest.CreateDate;
		}

		// Token: 0x0600625C RID: 25180 RVA: 0x002E4C9C File Offset: 0x002E2E9C
		private static string NormalizeProjectName(string name)
		{
			return name.ToUpperInvariant();
		}

		// Token: 0x0600625D RID: 25181 RVA: 0x002E4CA4 File Offset: 0x002E2EA4
		[Obsolete("The SPManifests.GetResourceManifestFromService(name) is deprecated.  Use an SPOManifestSynchronizer.GetResourceManifestFromService(projectName) instead.", false)]
		internal static string GetResourceManifestFromService(string name)
		{
			return SPOManifestSynchronizer.GetResourceManifestFromService(name);
		}

		// Token: 0x0600625E RID: 25182 RVA: 0x002E4CAC File Offset: 0x002E2EAC
		internal static T GetResourceManifestFromServiceDeserialized<T>(string name, out string resourceManifest) where T : class
		{
			return SPOManifestSynchronizer.GetResourceManifestFromServiceDeserialized<T>(name, out resourceManifest);
		}

		// Token: 0x0600625F RID: 25183 RVA: 0x002E4CB5 File Offset: 0x002E2EB5
		internal static string GetResourceManifestDataById(string buildId)
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect2))
			{
				return SPOManifestSynchronizer.GetResourceManifestDataByBuildId(buildId);
			}
			throw new NotSupportedException("GetResourceManifestDataById is not supported in this configuration.");
		}

		// Token: 0x17001BCE RID: 7118
		// (get) Token: 0x06006260 RID: 25184 RVA: 0x002E4CEC File Offset: 0x002E2EEC
		internal static bool AllowDogfood
		{
			get
			{
				if (SPContext.Current == null)
				{
					return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.DogfoodManifest) || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.DogfoodManifest2);
				}
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DogfoodManifest) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DogfoodManifest2);
			}
		}

		// Token: 0x06006261 RID: 25185 RVA: 0x002E4D3C File Offset: 0x002E2F3C
		private static int ComputeHash(string input)
		{
			input = input.ToUpperInvariant();
			byte[] bytes = Encoding.UTF8.GetBytes(input);
			byte[] array = MD5.Create().ComputeHash(bytes);
			uint num = 0U;
			for (int i = 0; i < 4; i++)
			{
				num <<= 8;
				num |= (uint)array[i];
			}
			return (int)(num % 100U);
		}

		// Token: 0x06006262 RID: 25186 RVA: 0x002E4D88 File Offset: 0x002E2F88
		private static bool InNewProductionFlight(SPProjectManifestInfo projectManifests)
		{
			int deploymentPercentage = projectManifests.NewProductionManifest.DeploymentPercentage;
			ULS.SendTraceTag(7439170U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Manifest deployment is at {0}", new object[] { deploymentPercentage });
			if (deploymentPercentage >= 100)
			{
				return true;
			}
			if (deploymentPercentage <= 0)
			{
				return false;
			}
			SPSite site = SPContext.Current.Site;
			if (site != null)
			{
				int num = SPManifests.ComputeHash(SPManifests.GetSiteSubscriptionId(site).ToString());
				ULS.SendTraceTag(7439171U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Tenant is getting ramp value {0}", new object[] { num });
				return num < deploymentPercentage;
			}
			ULS.SendTraceTag(7439172U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Could not determine tenant subscription (running under timer job?) getting primary flight");
			return true;
		}

		// Token: 0x06006263 RID: 25187 RVA: 0x002E4E48 File Offset: 0x002E3048
		private static Guid GetSiteSubscriptionId(SPSite site)
		{
			Guid guid = Guid.Empty;
			if (site.SiteSubscription != null && site.SiteSubscription.Id != null)
			{
				guid = site.SiteSubscription.Id.Id;
			}
			return guid;
		}

		// Token: 0x06006264 RID: 25188 RVA: 0x002E4E88 File Offset: 0x002E3088
		private static SPManifestInfo DetermineManifest(SPProjectManifestInfo projectManifests)
		{
			SPManifestInfo spmanifestInfo;
			if (SPManifests.AllowDogfood)
			{
				if (projectManifests.Dogfood != null)
				{
					spmanifestInfo = projectManifests.Dogfood;
					ULS.SendTraceTag(7439173U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Using dogfood manifest");
				}
				else
				{
					spmanifestInfo = projectManifests.NewProductionManifest;
					ULS.SendTraceTag(7439174U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Could not find dogfood manifest, using NewProductionManifest manifest instead");
				}
			}
			else if (projectManifests.NewProductionManifest != null && projectManifests.OldProductionManifest != null)
			{
				if (SPManifests.InNewProductionFlight(projectManifests))
				{
					spmanifestInfo = projectManifests.NewProductionManifest;
					ULS.SendTraceTag(7439175U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Tenant is currently flighted for NewProductionManifest manifest");
				}
				else
				{
					spmanifestInfo = projectManifests.OldProductionManifest;
					ULS.SendTraceTag(7439176U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Tenant is currently flighted for OldProductionManifest manifest");
				}
			}
			else
			{
				spmanifestInfo = projectManifests.NewProductionManifest;
				ULS.SendTraceTag(7439177U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Tenant is using NewProductionManifest manifest");
			}
			return spmanifestInfo;
		}

		// Token: 0x0200093E RID: 2366
		private enum ManifestState
		{
			// Token: 0x04003AA3 RID: 15011
			Good,
			// Token: 0x04003AA4 RID: 15012
			Bad,
			// Token: 0x04003AA5 RID: 15013
			Dev
		}
	}
}
