using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Manifest;

public class SPOManifestSynchronizer
{
	private static readonly Guid s_SelectiveManifestsUseProdOnly = new Guid("829F1100-1413-4832-A0C5-095791ABCFEE");

	private static bool AllowDogfood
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

	internal static bool IsDogfoodAllowedForProject(string projectName)
	{
		if (SPKillSwitch.IsActivated(s_SelectiveManifestsUseProdOnly, "11/3/2017", "Selective manifests should opt-in to Prod builds"))
		{
			return AllowDogfood;
		}
		string[] source = new string[7] { "createsite", "groupstatus", "listitemform", "loginapp", "recyclebin", "sitehub", "splist" };
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseProdForSelectiveManifests))
		{
			if (source.Contains(projectName, StringComparer.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(25511111u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Opting-in to prod manifest because '{0}' is on the selective projects list and UseProdForSelectiveManifests flight is on", projectName);
				return false;
			}
			ULS.SendTraceTag(25511112u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "UseProdForSelectiveManifests flight is enabled but '{0}' is NOT on the selective projects list, using default manifest selection behavior", projectName);
			return AllowDogfood;
		}
		return AllowDogfood;
	}

	internal static void RetrieveAndUpdate()
	{
		RetrieveAndUpdate(null);
	}

	internal static void RetrieveAndUpdate(string farmLabel)
	{
		SPManifestStore sPManifestStore = new SPManifestStore();
		string text = GenerateEndpointForFarm(sPManifestStore.ManifestEndpoint, farmLabel);
		WebServiceManifestStore latestManifestStore = new WebServiceManifestStore(text);
		try
		{
			ManifestSynchronizer.RetrieveAndUpdate(sPManifestStore, latestManifestStore);
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendExceptionTag(18208899u, ULSCat.msoulscat_WSS_Timer, ex, "Failed to load a resource manifest from the URI '{0}' because of a network error.", text);
			throw;
		}
	}

	internal static void RetrieveAndUpdate(string farmId, string farmLabel)
	{
		SPManifestStore sPManifestStore = new SPManifestStore();
		string text = GenerateEndpointForFarm(sPManifestStore.ManifestEndpoint, farmId, farmLabel);
		ULS.SendTraceTag(34940002u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "RetrieveAndUpdate: Initializing WebServiceManifestStore [FarmId={0}, FarmLabel={1}, Endpoint={2}]", farmId, farmLabel, text);
		WebServiceManifestStore latestManifestStore = new WebServiceManifestStore(text);
		try
		{
			ManifestSynchronizer.RetrieveAndUpdate(sPManifestStore, latestManifestStore);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(22053779u, ULSCat.msoulscat_WSS_Timer, ex, "Failed to download manifests from [{0}].", text);
			throw;
		}
	}

	internal static string GetResourceManifestDataByBuildId(string buildId)
	{
		SPManifestStore sPManifestStore = new SPManifestStore();
		Uri uri = GenerateEndpointForManifestBuildId(sPManifestStore.ManifestEndpoint, buildId);
		if (SPWebRequest.SafeCreate(uri, SPContext.Current) is HttpWebRequest httpWebRequest)
		{
			HttpWebResponse httpWebResponse = null;
			Stream stream = null;
			try
			{
				httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				if (httpWebResponse.StatusCode == HttpStatusCode.OK)
				{
					stream = httpWebResponse.GetResponseStream();
					using StreamReader streamReader = new StreamReader(stream);
					return streamReader.ReadToEnd();
				}
				ULS.SendTraceTag(18941777u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Failed to load a resource manifest from the URI '{0}' because request returned status '{1}'.", uri, httpWebResponse.StatusCode);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(18941778u, ULSCat.msoulscat_WSS_Timer, ex, "Failed to load a resource manifest from the URI '{0}' because of a network error.", uri);
			}
			finally
			{
				httpWebResponse?.Dispose();
				stream?.Dispose();
			}
		}
		return null;
	}

	internal static string GetResourceManifestFromService(string projectName)
	{
		ULS.SendTraceTag(18208900u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Retrieving manifests...");
		string text = null;
		SPManifestStore manifestStore = new SPManifestStore();
		new ManifestSynchronizer();
		int siteHashValue = GetSiteHashValue();
		text = ManifestSynchronizer.GetDataForProject(projectName, manifestStore, IsDogfoodAllowedForProject(projectName), siteHashValue);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		ULS.SendTraceTag(18208901u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Could not find any matching manifest");
		ULS.SendTraceTag(18208902u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Retrieving manifests...Done");
		return text;
	}

	internal static T GetResourceManifestFromServiceDeserialized<T>(string projectName, out string resourceManifest) where T : class
	{
		ULS.SendTraceTag(21292032u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Retrieving deserialized manifests...");
		resourceManifest = string.Empty;
		ManifestInfo manifestInfo = null;
		SPManifestStore manifestStore = new SPManifestStore();
		int siteHashValue = GetSiteHashValue();
		T manifestInfoAndDeserializedObjectForProject = ManifestSynchronizer.GetManifestInfoAndDeserializedObjectForProject<T>(projectName, manifestStore, IsDogfoodAllowedForProject(projectName), siteHashValue, out manifestInfo);
		if (manifestInfoAndDeserializedObjectForProject == null)
		{
			ULS.SendTraceTag(21292033u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Could not deserialize manifest.  Project: {0}", projectName);
		}
		if (manifestInfo == null)
		{
			ULS.SendTraceTag(21292034u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Could not get manifest.  Project: {0}", projectName);
		}
		else
		{
			resourceManifest = manifestInfo.Data;
		}
		return manifestInfoAndDeserializedObjectForProject;
	}

	public static string GetRowKeyOfManifestFromService(string projectName)
	{
		ULS.SendTraceTag(19703317u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Trying to retrieve the manifest for the project {0}.", projectName);
		string text = null;
		SPManifestStore manifestStore = new SPManifestStore();
		new ManifestSynchronizer();
		int siteHashValue = GetSiteHashValue();
		text = ManifestSynchronizer.GetRowKeyForProject(projectName, manifestStore, IsDogfoodAllowedForProject(projectName), siteHashValue);
		if (!string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(19703318u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Successfully retrieve the manifest for the project {0}, the RowKey is {1}.", projectName, text);
		}
		else
		{
			ULS.SendTraceTag(19703319u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Could not find the manifest for the project {0}", projectName);
		}
		return text;
	}

	internal static Uri GenerateEndpointForManifestBuildId(string defaultEndpoint, string buildId)
	{
		return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/method/data?id={1}", new object[2]
		{
			defaultEndpoint,
			SPHttpUtility.UrlKeyValueEncode(buildId)
		}));
	}

	internal static string GenerateEndpointForFarm(string defaultEndpoint, string farmLabel)
	{
		bool flag = !string.IsNullOrEmpty(farmLabel);
		string result = defaultEndpoint;
		if (flag)
		{
			result = string.Format(CultureInfo.InvariantCulture, "{0}/method/farm/{1}/", new object[2] { defaultEndpoint, farmLabel });
		}
		return result;
	}

	internal static string GenerateEndpointForFarm(string defaultEndpoint, string farmId, string farmLabel)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}/method/farm?farmId={1}&farmLabel={2}", new object[3] { defaultEndpoint, farmId, farmLabel });
	}

	internal static int GetSiteHashValue()
	{
		int num = 0;
		if (SPContext.Current != null)
		{
			SPSite site = SPContext.Current.Site;
			if (site != null)
			{
				num = ComputeHash(GetSiteSubscriptionId(site).ToString());
				ULS.SendTraceTag(18208903u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Tenant is getting ramp value {0}", num);
			}
			else
			{
				ULS.SendTraceTag(18208904u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Could not determine tenant subscription (running under timer job?) getting primary flight");
			}
		}
		return num;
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
}
