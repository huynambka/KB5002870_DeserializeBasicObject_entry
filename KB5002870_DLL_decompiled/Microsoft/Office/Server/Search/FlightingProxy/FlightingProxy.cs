using System;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Ceres.Flighting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.FlightingProxy;

[ClassInterface(ClassInterfaceType.None)]
[ComVisible(true)]
[Guid("0FF1CE16-0046-0000-0000-000000000000")]
[ProgId("OSearch16.FlightingProxy")]
internal class FlightingProxy : MarshalByRefObject, IFlightingProxy
{
	private static DateTime azurePluginFlightLastCheckedTime = DateTime.MinValue;

	private static volatile bool azurePluginFlightEnabled = true;

	private static volatile bool azurePluginFlightInitialized;

	public ulong IsAzurePluginEnabled(Guid tenantID, out bool isEnabled)
	{
		ulong result = 0uL;
		isEnabled = azurePluginFlightEnabled;
		DateTime utcNow = DateTime.UtcNow;
		if (utcNow - azurePluginFlightLastCheckedTime > TimeSpan.FromMinutes(15.0))
		{
			try
			{
				if (azurePluginFlightInitialized)
				{
					azurePluginFlightLastCheckedTime = utcNow;
				}
				bool flag = false;
				ULS.SendTraceTag(17942105u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.Medium, "Running property check for SCS (current state: {0}, last check {1:u})", isEnabled, azurePluginFlightLastCheckedTime);
				foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
				{
					SearchServiceApplication searchServiceApplication = item as SearchServiceApplication;
					if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null)
					{
						ULS.SendTraceTag(17942106u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.Medium, "Checking for SCS in " + ((SPPersistedObject)searchServiceApplication).Name);
						if (IsAzurePluginConfigured(searchServiceApplication))
						{
							flag = (isEnabled = (azurePluginFlightEnabled = true));
							break;
						}
					}
				}
				if (!flag)
				{
					ULS.SendTraceTag(17942108u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.Medium, "No flight for AzurePlugin, turning off AzurePlugin");
					isEnabled = (azurePluginFlightEnabled = false);
				}
				azurePluginFlightInitialized = true;
				azurePluginFlightLastCheckedTime = utcNow;
				ULS.SendTraceTag(17942109u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.Medium, "Check for SCS completed (current state: {0}, last check {1:u})", isEnabled, azurePluginFlightLastCheckedTime);
				Thread.MemoryBarrier();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6296342u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "FlightingProxy::IsAzurePluginEnabled: exception thrown, message {0}", ex.Message);
				return (ulong)ex.HResult;
			}
		}
		return result;
	}

	private bool IsAzurePluginConfigured(SearchServiceApplication searchApp)
	{
		string value = searchApp.TryGetProperty("SPOServiceTenantID") as string;
		return !string.IsNullOrEmpty(value);
	}

	public ulong IsPeopleDeletesFromWebServiceEnabled(Guid tenantID, out bool isEnabled)
	{
		ulong result = 0uL;
		isEnabled = false;
		try
		{
			string text = tenantID.ToString("D");
			if (VariantConfiguration.IsFeatureEnabled((ExpFeatureId)77, text))
			{
				isEnabled = true;
				ULS.SendTraceTag(6571106u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.High, "*** D IsEnabled = {0} for strTenantID = {1} ", isEnabled.ToString(), text);
				return result;
			}
			text = tenantID.ToString("B");
			if (VariantConfiguration.IsFeatureEnabled((ExpFeatureId)77, text))
			{
				isEnabled = true;
				ULS.SendTraceTag(6571107u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.High, "*** B IsEnabled = {0} for strTenantID = {1} ", isEnabled.ToString(), text);
				return result;
			}
			text = tenantID.ToString();
			if (VariantConfiguration.IsFeatureEnabled((ExpFeatureId)77, text))
			{
				isEnabled = true;
				ULS.SendTraceTag(6571136u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.High, "*** Plain IsEnabled = {0} for strTenantID = {1} ", isEnabled.ToString(), text);
				return result;
			}
			return result;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6571137u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.High, "FlightingProxy::IsPeopleDeletesFromWebServiceEnabled: exception thrown, message {0}", ex.Message);
			return (ulong)ex.HResult;
		}
	}

	public ulong IsSpAclHeaderEnabled(Guid tenantID, out bool isEnabled)
	{
		ulong result = 0uL;
		isEnabled = true;
		ULS.SendTraceTag(8214599u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "FlightingProxy::IsSpAclHeaderEnabled: enabled by default for tenant {0}", tenantID);
		return result;
	}

	public ulong IsCrawlWCSReadyEnabled(Guid tenantID, out bool isEnabled)
	{
		ulong result = 0uL;
		isEnabled = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CrawlWCSReady);
		ULS.SendTraceTag(25179297u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Medium, "FlightingProxy::IsCrawlWCSReadyEnabled: {0}", isEnabled);
		return result;
	}
}
