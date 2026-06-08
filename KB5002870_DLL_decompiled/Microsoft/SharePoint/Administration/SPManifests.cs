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

namespace Microsoft.SharePoint.Administration;

internal static class SPManifests
{
	private enum ManifestState
	{
		Good,
		Bad,
		Dev
	}

	internal static bool AllowDogfood
	{
		get
		{
			if (SPContext.Current == null)
			{
				if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.DogfoodManifest))
				{
					return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.DogfoodManifest2);
				}
				return true;
			}
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DogfoodManifest))
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DogfoodManifest2);
			}
			return true;
		}
	}

	internal static void Retrieve()
	{
		Retrieve(null);
	}

	[Obsolete("The SPManifests.Retrieve(farmLabel) is deprecated.  Use an SPOManifestSynchronizer.Retrieve(farmLabel) instead.", false)]
	internal static void Retrieve(string farmLabel)
	{
		SPOManifestSynchronizer.RetrieveAndUpdate(farmLabel);
	}

	private static bool IsLiveManifest(SPManifestInfo manifest)
	{
		if (manifest.EntryState != 1 && !string.IsNullOrEmpty(manifest.Project))
		{
			if (!manifest.IsLive || manifest.DeploymentPercentage <= 0)
			{
				return manifest.IsDogfood;
			}
			return true;
		}
		return false;
	}

	private static Dictionary<string, SPProjectManifestInfo> GenerateManifestsListPerProject(SPManifestInfo[] manifests)
	{
		ULS.SendTraceTag(7439123u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Generating manifests list per project...");
		Dictionary<string, SPProjectManifestInfo> dictionary = new Dictionary<string, SPProjectManifestInfo>();
		foreach (SPManifestInfo sPManifestInfo in manifests)
		{
			ULS.SendTraceTag(7439124u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Processing manifest {0}", sPManifestInfo.RowKey);
			if (!IsLiveManifest(sPManifestInfo))
			{
				continue;
			}
			string text = NormalizeProjectName(sPManifestInfo.Project);
			SPProjectManifestInfo sPProjectManifestInfo = (dictionary.ContainsKey(text) ? dictionary[text] : new SPProjectManifestInfo());
			if (sPManifestInfo.IsDogfood)
			{
				if (IsBetterManifest(sPProjectManifestInfo.Dogfood, sPManifestInfo))
				{
					ULS.SendTraceTag(7439125u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Slotted {0} as dogfood manifest for project {1}", sPManifestInfo.RowKey, text);
					sPProjectManifestInfo.Dogfood = sPManifestInfo;
				}
			}
			else if (IsBetterManifest(sPProjectManifestInfo.NewProductionManifest, sPManifestInfo))
			{
				ULS.SendTraceTag(7439126u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Slotted {0} as NewProductionManifest manifest for project {1}", sPManifestInfo.RowKey, text);
				sPProjectManifestInfo.OldProductionManifest = sPProjectManifestInfo.NewProductionManifest;
				sPProjectManifestInfo.NewProductionManifest = sPManifestInfo;
			}
			else if (IsBetterManifest(sPProjectManifestInfo.OldProductionManifest, sPManifestInfo))
			{
				ULS.SendTraceTag(7439127u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Slotted {0} as OldProductionManifest manifest for project {1}", sPManifestInfo.RowKey, text);
				sPProjectManifestInfo.OldProductionManifest = sPManifestInfo;
			}
			dictionary[text] = sPProjectManifestInfo;
		}
		ULS.SendTraceTag(7439128u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Generating manifests list per project... Done");
		return dictionary;
	}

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
		ULS.SendTraceTag(7439129u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Current manifest {0} time stamp: {1}", currentManifest.RowKey, createDate);
		ULS.SendTraceTag(7439130u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "New manifest {0} time stamp: {1}", newManifest.RowKey, createDate2);
		return Math.Abs((createDate2 - createDate).TotalSeconds) < 1.0;
	}

	private static bool HasChanged(SPManifestsSettings settings, Dictionary<string, SPProjectManifestInfo> latestManifestsPerProject)
	{
		ULS.SendTraceTag(7439131u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Calculating if there is a change in manifests...");
		bool flag = false;
		foreach (KeyValuePair<string, SPProjectManifestInfo> item in latestManifestsPerProject)
		{
			string key = item.Key;
			SPProjectManifestInfo value = item.Value;
			if (settings == null || settings.Manifests == null || !settings.Manifests.ContainsKey(key))
			{
				ULS.SendTraceTag(7439132u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Found new project {0}", key);
				flag = true;
				break;
			}
			SPProjectManifestInfo sPProjectManifestInfo = settings.Manifests[key];
			if (!SameManifest(sPProjectManifestInfo.Dogfood, value.Dogfood) || !SameManifest(sPProjectManifestInfo.OldProductionManifest, value.OldProductionManifest) || !SameManifest(sPProjectManifestInfo.NewProductionManifest, value.NewProductionManifest))
			{
				ULS.SendTraceTag(7439133u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Found updated project {0}", key);
				flag = true;
				break;
			}
		}
		ULS.SendTraceTag(7439134u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Calculating if there is a change in manifests...Done.  Result: {0}", flag);
		return flag;
	}

	private static SPManifestInfo[] DeserializeManifestList(Stream stream, string fileLocation)
	{
		ULS.SendTraceTag(7439135u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Deserializing manifests...");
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
			ULS.SendExceptionTag(7439136u, ULSCat.msoulscat_WSS_Timer, ex, "Failed to load manifest list from '{0}' because the response could not be interpreted as JSON.", fileLocation);
			throw;
		}
		catch (InvalidOperationException ex2)
		{
			ULS.SendExceptionTag(7439137u, ULSCat.msoulscat_WSS_Timer, ex2, "Failed to load manifest list from '{0}' because the JSON response does not appear to be a valid SPManifestInfo[] object.", fileLocation);
			throw;
		}
		ULS.SendTraceTag(7439138u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Deserializing manifests... Done");
		return array;
	}

	private static bool IsBetterManifest(SPManifestInfo current, SPManifestInfo manifest)
	{
		if (current != null)
		{
			return current.CreateDate < manifest.CreateDate;
		}
		return true;
	}

	private static string NormalizeProjectName(string name)
	{
		return name.ToUpperInvariant();
	}

	[Obsolete("The SPManifests.GetResourceManifestFromService(name) is deprecated.  Use an SPOManifestSynchronizer.GetResourceManifestFromService(projectName) instead.", false)]
	internal static string GetResourceManifestFromService(string name)
	{
		return SPOManifestSynchronizer.GetResourceManifestFromService(name);
	}

	internal static T GetResourceManifestFromServiceDeserialized<T>(string name, out string resourceManifest) where T : class
	{
		return SPOManifestSynchronizer.GetResourceManifestFromServiceDeserialized<T>(name, out resourceManifest);
	}

	internal static string GetResourceManifestDataById(string buildId)
	{
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect2))
		{
			return SPOManifestSynchronizer.GetResourceManifestDataByBuildId(buildId);
		}
		throw new NotSupportedException("GetResourceManifestDataById is not supported in this configuration.");
	}

	private static int ComputeHash(string input)
	{
		input = input.ToUpperInvariant();
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		byte[] array = MD5.Create().ComputeHash(bytes);
		uint num = 0u;
		for (int i = 0; i < 4; i++)
		{
			num <<= 8;
			num |= array[i];
		}
		return (int)(num % 100);
	}

	private static bool InNewProductionFlight(SPProjectManifestInfo projectManifests)
	{
		int deploymentPercentage = projectManifests.NewProductionManifest.DeploymentPercentage;
		ULS.SendTraceTag(7439170u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Manifest deployment is at {0}", deploymentPercentage);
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
			int num = ComputeHash(GetSiteSubscriptionId(site).ToString());
			ULS.SendTraceTag(7439171u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Tenant is getting ramp value {0}", num);
			return num < deploymentPercentage;
		}
		ULS.SendTraceTag(7439172u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Could not determine tenant subscription (running under timer job?) getting primary flight");
		return true;
	}

	private static Guid GetSiteSubscriptionId(SPSite site)
	{
		Guid result = Guid.Empty;
		if (site.SiteSubscription != null && site.SiteSubscription.Id != null)
		{
			result = site.SiteSubscription.Id.Id;
		}
		return result;
	}

	private static SPManifestInfo DetermineManifest(SPProjectManifestInfo projectManifests)
	{
		SPManifestInfo sPManifestInfo = null;
		if (AllowDogfood)
		{
			if (projectManifests.Dogfood != null)
			{
				sPManifestInfo = projectManifests.Dogfood;
				ULS.SendTraceTag(7439173u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Using dogfood manifest");
			}
			else
			{
				sPManifestInfo = projectManifests.NewProductionManifest;
				ULS.SendTraceTag(7439174u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Could not find dogfood manifest, using NewProductionManifest manifest instead");
			}
		}
		else if (projectManifests.NewProductionManifest != null && projectManifests.OldProductionManifest != null)
		{
			if (InNewProductionFlight(projectManifests))
			{
				sPManifestInfo = projectManifests.NewProductionManifest;
				ULS.SendTraceTag(7439175u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Tenant is currently flighted for NewProductionManifest manifest");
			}
			else
			{
				sPManifestInfo = projectManifests.OldProductionManifest;
				ULS.SendTraceTag(7439176u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Tenant is currently flighted for OldProductionManifest manifest");
			}
		}
		else
		{
			sPManifestInfo = projectManifests.NewProductionManifest;
			ULS.SendTraceTag(7439177u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Tenant is using NewProductionManifest manifest");
		}
		return sPManifestInfo;
	}
}
