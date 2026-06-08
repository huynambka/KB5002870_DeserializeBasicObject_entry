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

namespace Microsoft.SharePoint.Administration.Manifest
{
	// Token: 0x02000AEE RID: 2798
	public class SPOManifestSynchronizer
	{
		// Token: 0x17002319 RID: 8985
		// (get) Token: 0x06007881 RID: 30849 RVA: 0x0037DC7C File Offset: 0x0037BE7C
		private static bool AllowDogfood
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

		// Token: 0x06007882 RID: 30850 RVA: 0x0037DCCC File Offset: 0x0037BECC
		internal static bool IsDogfoodAllowedForProject(string projectName)
		{
			if (SPKillSwitch.IsActivated(SPOManifestSynchronizer.s_SelectiveManifestsUseProdOnly, "11/3/2017", "Selective manifests should opt-in to Prod builds"))
			{
				return SPOManifestSynchronizer.AllowDogfood;
			}
			string[] array = new string[] { "createsite", "groupstatus", "listitemform", "loginapp", "recyclebin", "sitehub", "splist" };
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseProdForSelectiveManifests))
			{
				return SPOManifestSynchronizer.AllowDogfood;
			}
			if (array.Contains(projectName, StringComparer.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(25511111U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Opting-in to prod manifest because '{0}' is on the selective projects list and UseProdForSelectiveManifests flight is on", new object[] { projectName });
				return false;
			}
			ULS.SendTraceTag(25511112U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "UseProdForSelectiveManifests flight is enabled but '{0}' is NOT on the selective projects list, using default manifest selection behavior", new object[] { projectName });
			return SPOManifestSynchronizer.AllowDogfood;
		}

		// Token: 0x06007883 RID: 30851 RVA: 0x0037DDA1 File Offset: 0x0037BFA1
		internal static void RetrieveAndUpdate()
		{
			SPOManifestSynchronizer.RetrieveAndUpdate(null);
		}

		// Token: 0x06007884 RID: 30852 RVA: 0x0037DDAC File Offset: 0x0037BFAC
		internal static void RetrieveAndUpdate(string farmLabel)
		{
			SPManifestStore spmanifestStore = new SPManifestStore();
			string text = SPOManifestSynchronizer.GenerateEndpointForFarm(spmanifestStore.ManifestEndpoint, farmLabel);
			WebServiceManifestStore webServiceManifestStore = new WebServiceManifestStore(text);
			try
			{
				ManifestSynchronizer.RetrieveAndUpdate(spmanifestStore, webServiceManifestStore);
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendExceptionTag(18208899U, ULSCat.msoulscat_WSS_Timer, ex, "Failed to load a resource manifest from the URI '{0}' because of a network error.", new object[] { text });
				throw;
			}
		}

		// Token: 0x06007885 RID: 30853 RVA: 0x0037DE14 File Offset: 0x0037C014
		internal static void RetrieveAndUpdate(string farmId, string farmLabel)
		{
			SPManifestStore spmanifestStore = new SPManifestStore();
			string text = SPOManifestSynchronizer.GenerateEndpointForFarm(spmanifestStore.ManifestEndpoint, farmId, farmLabel);
			ULS.SendTraceTag(34940002U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "RetrieveAndUpdate: Initializing WebServiceManifestStore [FarmId={0}, FarmLabel={1}, Endpoint={2}]", new object[] { farmId, farmLabel, text });
			WebServiceManifestStore webServiceManifestStore = new WebServiceManifestStore(text);
			try
			{
				ManifestSynchronizer.RetrieveAndUpdate(spmanifestStore, webServiceManifestStore);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(22053779U, ULSCat.msoulscat_WSS_Timer, ex, "Failed to download manifests from [{0}].", new object[] { text });
				throw;
			}
		}

		// Token: 0x06007886 RID: 30854 RVA: 0x0037DEAC File Offset: 0x0037C0AC
		internal static string GetResourceManifestDataByBuildId(string buildId)
		{
			SPManifestStore spmanifestStore = new SPManifestStore();
			Uri uri = SPOManifestSynchronizer.GenerateEndpointForManifestBuildId(spmanifestStore.ManifestEndpoint, buildId);
			HttpWebRequest httpWebRequest = SPWebRequest.SafeCreate(uri, SPContext.Current) as HttpWebRequest;
			if (httpWebRequest != null)
			{
				HttpWebResponse httpWebResponse = null;
				Stream stream = null;
				try
				{
					httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
					if (httpWebResponse.StatusCode == HttpStatusCode.OK)
					{
						stream = httpWebResponse.GetResponseStream();
						using (StreamReader streamReader = new StreamReader(stream))
						{
							return streamReader.ReadToEnd();
						}
					}
					ULS.SendTraceTag(18941777U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Failed to load a resource manifest from the URI '{0}' because request returned status '{1}'.", new object[] { uri, httpWebResponse.StatusCode });
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(18941778U, ULSCat.msoulscat_WSS_Timer, ex, "Failed to load a resource manifest from the URI '{0}' because of a network error.", new object[] { uri });
				}
				finally
				{
					if (httpWebResponse != null)
					{
						httpWebResponse.Dispose();
					}
					if (stream != null)
					{
						stream.Dispose();
					}
				}
			}
			return null;
		}

		// Token: 0x06007887 RID: 30855 RVA: 0x0037DFD0 File Offset: 0x0037C1D0
		internal static string GetResourceManifestFromService(string projectName)
		{
			ULS.SendTraceTag(18208900U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Retrieving manifests...");
			SPManifestStore spmanifestStore = new SPManifestStore();
			new ManifestSynchronizer();
			int siteHashValue = SPOManifestSynchronizer.GetSiteHashValue();
			string dataForProject = ManifestSynchronizer.GetDataForProject(projectName, spmanifestStore, SPOManifestSynchronizer.IsDogfoodAllowedForProject(projectName), siteHashValue);
			if (!string.IsNullOrEmpty(dataForProject))
			{
				return dataForProject;
			}
			ULS.SendTraceTag(18208901U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Could not find any matching manifest");
			ULS.SendTraceTag(18208902U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Retrieving manifests...Done");
			return dataForProject;
		}

		// Token: 0x06007888 RID: 30856 RVA: 0x0037E050 File Offset: 0x0037C250
		internal static T GetResourceManifestFromServiceDeserialized<T>(string projectName, out string resourceManifest) where T : class
		{
			ULS.SendTraceTag(21292032U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Retrieving deserialized manifests...");
			resourceManifest = string.Empty;
			ManifestInfo manifestInfo = null;
			SPManifestStore spmanifestStore = new SPManifestStore();
			int siteHashValue = SPOManifestSynchronizer.GetSiteHashValue();
			T manifestInfoAndDeserializedObjectForProject = ManifestSynchronizer.GetManifestInfoAndDeserializedObjectForProject<T>(projectName, spmanifestStore, SPOManifestSynchronizer.IsDogfoodAllowedForProject(projectName), siteHashValue, out manifestInfo);
			if (manifestInfoAndDeserializedObjectForProject == null)
			{
				ULS.SendTraceTag(21292033U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Could not deserialize manifest.  Project: {0}", new object[] { projectName });
			}
			if (manifestInfo == null)
			{
				ULS.SendTraceTag(21292034U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Could not get manifest.  Project: {0}", new object[] { projectName });
			}
			else
			{
				resourceManifest = manifestInfo.Data;
			}
			return manifestInfoAndDeserializedObjectForProject;
		}

		// Token: 0x06007889 RID: 30857 RVA: 0x0037E0FC File Offset: 0x0037C2FC
		public static string GetRowKeyOfManifestFromService(string projectName)
		{
			ULS.SendTraceTag(19703317U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Trying to retrieve the manifest for the project {0}.", new object[] { projectName });
			SPManifestStore spmanifestStore = new SPManifestStore();
			new ManifestSynchronizer();
			int siteHashValue = SPOManifestSynchronizer.GetSiteHashValue();
			string rowKeyForProject = ManifestSynchronizer.GetRowKeyForProject(projectName, spmanifestStore, SPOManifestSynchronizer.IsDogfoodAllowedForProject(projectName), siteHashValue);
			if (!string.IsNullOrEmpty(rowKeyForProject))
			{
				ULS.SendTraceTag(19703318U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Successfully retrieve the manifest for the project {0}, the RowKey is {1}.", new object[] { projectName, rowKeyForProject });
			}
			else
			{
				ULS.SendTraceTag(19703319U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Could not find the manifest for the project {0}", new object[] { projectName });
			}
			return rowKeyForProject;
		}

		// Token: 0x0600788A RID: 30858 RVA: 0x0037E1A8 File Offset: 0x0037C3A8
		internal static Uri GenerateEndpointForManifestBuildId(string defaultEndpoint, string buildId)
		{
			return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/method/data?id={1}", new object[]
			{
				defaultEndpoint,
				SPHttpUtility.UrlKeyValueEncode(buildId)
			}));
		}

		// Token: 0x0600788B RID: 30859 RVA: 0x0037E1E0 File Offset: 0x0037C3E0
		internal static string GenerateEndpointForFarm(string defaultEndpoint, string farmLabel)
		{
			bool flag = !string.IsNullOrEmpty(farmLabel);
			string text = defaultEndpoint;
			if (flag)
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}/method/farm/{1}/", new object[] { defaultEndpoint, farmLabel });
			}
			return text;
		}

		// Token: 0x0600788C RID: 30860 RVA: 0x0037E220 File Offset: 0x0037C420
		internal static string GenerateEndpointForFarm(string defaultEndpoint, string farmId, string farmLabel)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}/method/farm?farmId={1}&farmLabel={2}", new object[] { defaultEndpoint, farmId, farmLabel });
		}

		// Token: 0x0600788D RID: 30861 RVA: 0x0037E254 File Offset: 0x0037C454
		internal static int GetSiteHashValue()
		{
			int num = 0;
			if (SPContext.Current != null)
			{
				SPSite site = SPContext.Current.Site;
				if (site != null)
				{
					num = SPOManifestSynchronizer.ComputeHash(SPOManifestSynchronizer.GetSiteSubscriptionId(site).ToString());
					ULS.SendTraceTag(18208903U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Tenant is getting ramp value {0}", new object[] { num });
				}
				else
				{
					ULS.SendTraceTag(18208904U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Could not determine tenant subscription (running under timer job?) getting primary flight");
				}
			}
			return num;
		}

		// Token: 0x0600788E RID: 30862 RVA: 0x0037E2D4 File Offset: 0x0037C4D4
		private static Guid GetSiteSubscriptionId(SPSite site)
		{
			Guid guid = Guid.Empty;
			if (site.SiteSubscription != null && site.SiteSubscription.Id != null)
			{
				guid = site.SiteSubscription.Id.Id;
			}
			return guid;
		}

		// Token: 0x0600788F RID: 30863 RVA: 0x0037E314 File Offset: 0x0037C514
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

		// Token: 0x0400448B RID: 17547
		private static readonly Guid s_SelectiveManifestsUseProdOnly = new Guid("829F1100-1413-4832-A0C5-095791ABCFEE");
	}
}
