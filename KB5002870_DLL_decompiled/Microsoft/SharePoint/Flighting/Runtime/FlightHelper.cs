using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.Search.Platform.Parallax.Dom;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Instrumentation.DataContract;
using Microsoft.SharePoint.Instrumentation.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Flighting.Runtime;

internal static class FlightHelper
{
	internal static readonly Guid SPEED_Flighting_FlightDataSourcesRuntime3KillSwitch = new Guid("d878356e-252f-41de-aa82-f1faac577fe6");

	internal static readonly Guid SPEED_Flighting_FlightDataSourcesRuntime4KillSwitch = new Guid("c1eaecfe-8040-4c2c-9866-329fc143745b");

	internal static readonly Guid AutoReserve_Feature_Runtime_KillSwitch = new Guid("fd6d8202-2e0c-4b6a-ac59-ddf33691c7b3");

	internal static readonly Guid Cache_Loaded_FlightDataSource_NameSet_KillSwitch = new Guid("4bff3213-a9ce-4ffa-87f1-eac59f16f2a0");

	internal static readonly Guid AutoReserve_Feature_Refresh_Runtime_KillSwitch = new Guid("b826532f-d1fa-4c59-9043-99cd325d5e53");

	internal static readonly Guid AutoReserve_Feature_Refresh_Runtime1_KillSwitch = new Guid("3d8180c3-4e4a-451a-a7d5-5b2f91b6e005");

	internal static readonly Guid AutoReserve_Feature_Log_Runtime_KillSwitch = new Guid("3107548e-e659-4759-b2cb-9b513654d04b");

	internal static readonly Guid AutoReserve_Feature_FlightStatus_Runtime_KillSwitch = new Guid("35d6e4cc-8e3e-4acb-951a-2d15662bbc20");

	internal static readonly Guid AutoReserve_Refresh_Feature_Runtime_KillSwitch = new Guid("6b73c29f-62c1-4ee8-9c6c-f540a5eb00eb");

	internal static readonly Guid AutoReserve_Feature_FlightStatus_Provider_Runtime_KillSwitch = new Guid("5368c70a-a430-4ce1-ba55-c12852696da8");

	public static bool IsFlightChanged(string flightName, long cachedGlobalVersion, long currentGlobalVersion)
	{
		if (currentGlobalVersion != -1 && currentGlobalVersion < cachedGlobalVersion)
		{
			ULS.SendTraceTag(6862232u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Possible Error: The global version of flight {1} is reduced from {2} to {3}", GetCurrentAppDomain(), flightName, cachedGlobalVersion, currentGlobalVersion);
		}
		if (currentGlobalVersion != -1)
		{
			return cachedGlobalVersion != currentGlobalVersion;
		}
		return true;
	}

	public static string GetFlightDataSourceName(string flightName)
	{
		if (flightName != null && flightName.Length > 1)
		{
			return "flight" + flightName;
		}
		throw new ArgumentException("flightName is null or empty");
	}

	public static string GetFlightName(string flightDataSourceName)
	{
		if (flightDataSourceName != null && flightDataSourceName.Length > 1)
		{
			return flightDataSourceName.Substring("flight".Length);
		}
		throw new ArgumentException("dataSourceName is null or empty");
	}

	public static bool IsFlightDataSourceName(string dataSourceName)
	{
		if (dataSourceName != null && dataSourceName.Length > 1)
		{
			return dataSourceName.StartsWith("flight", StringComparison.OrdinalIgnoreCase);
		}
		throw new ArgumentException("dataSourceName is null or empty");
	}

	public static void Validate(IFlight flight)
	{
		RotationHash rotationHash = RotationHash.CreateInstance(flight);
		string user = "user@microsoft.com";
		string siteSubscriptionId = Guid.NewGuid().ToString();
		string companyId = Guid.NewGuid().ToString();
		rotationHash.ShouldRotate(user, siteSubscriptionId, companyId);
	}

	public static void LogActiveFlight(ExpFeatureId featureId, IExpFeature feature)
	{
		if (feature is IExpFeatureToggle expFeatureToggle && !string.IsNullOrWhiteSpace(expFeatureToggle.ActiveFlight))
		{
			Microsoft.SharePoint.Instrumentation.DataContract.FlightingEvent e = new Microsoft.SharePoint.Instrumentation.DataContract.FlightingEvent(featureId.ToString(), expFeatureToggle.ActiveFlight);
			InstrumentationManager.LogToStream(e);
		}
	}

	public static void LogActiveFlight(ExpFeatureId featureId, string activeFlight)
	{
		if (!string.IsNullOrWhiteSpace(activeFlight))
		{
			Microsoft.SharePoint.Instrumentation.DataContract.FlightingEvent e = new Microsoft.SharePoint.Instrumentation.DataContract.FlightingEvent(featureId.ToString(), activeFlight);
			InstrumentationManager.LogToStream(e);
		}
	}

	public static string GetCurrentAppDomain()
	{
		AppDomain currentDomain = AppDomain.CurrentDomain;
		string text = currentDomain.FriendlyName;
		if (!string.IsNullOrWhiteSpace(text))
		{
			text = text.Replace("/", "_");
		}
		return $"[{currentDomain.Id},{text}]";
	}

	public static void LogLongListToMultipleLines(string header, IEnumerable<string> values, ULSTraceLevel level)
	{
		if (values == null || !values.Any() || !ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, level))
		{
			return;
		}
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string value in values)
		{
			if (stringBuilder.Length + value.Length > 700 && stringBuilder.Length > 0)
			{
				list.Add(stringBuilder.ToString().Trim(" ".ToCharArray()));
				stringBuilder.Clear();
			}
			stringBuilder.Append(value + " ");
		}
		list.Add(stringBuilder.ToString().Trim(" ".ToCharArray()));
		for (int i = 0; i < list.Count; i++)
		{
			ULS.SendTraceTag(6845271u, ULSCat.msoulscat_WSS_Flighting, level, "{0} {1} ({2}/{3}): {4}", GetCurrentAppDomain(), header, i + 1, list.Count, list[i]);
		}
	}

	public static bool HasOnlyFarmVariants(IEnumerable<KeyValuePair<string, string>> variantFilters)
	{
		if (variantFilters == null)
		{
			throw new ArgumentNullException("variantFilters");
		}
		return variantFilters.All((KeyValuePair<string, string> filter) => filter.Key.Equals("farm", StringComparison.OrdinalIgnoreCase) || filter.Key.Equals("farmlabel", StringComparison.OrdinalIgnoreCase) || (filter.Key.Equals("uilanguage", StringComparison.OrdinalIgnoreCase) && filter.Value.Equals("any", StringComparison.OrdinalIgnoreCase)));
	}

	public static IEnumerable<KeyValuePair<string, string>> GetVariantFilters(IStore dom, string dataSourceName)
	{
		if (dom == null)
		{
			throw new ArgumentNullException("dom");
		}
		IDataSource val = dom.DataSources.Where((IDataSource ds) => ds.Name.Equals(dataSourceName, StringComparison.OrdinalIgnoreCase)).Single();
		return ((IVariantDomElement)val).VariantFilters;
	}

	public static IDictionary<string, IEnumerable<KeyValuePair<string, string>>> GetAllVariantFilters(IStore dom)
	{
		if (dom == null)
		{
			throw new ArgumentNullException("dom");
		}
		IDictionary<string, IEnumerable<KeyValuePair<string, string>>> dictionary = new Dictionary<string, IEnumerable<KeyValuePair<string, string>>>();
		foreach (IDataSource dataSource in dom.DataSources)
		{
			string key = dataSource.Name.ToLowerInvariant();
			if (!dictionary.ContainsKey(key))
			{
				dictionary.Add(key, ((IVariantDomElement)dataSource).VariantFilters);
			}
		}
		return dictionary;
	}

	public static List<string> GetDefinedVariantNames()
	{
		FieldInfo[] fields = typeof(VariantType).GetFields();
		return fields.Select((FieldInfo field) => field.GetRawConstantValue().ToString()).ToList();
	}

	public static string Serialize(object obj)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		return javaScriptSerializer.Serialize(obj);
	}

	internal static string GetFlightRingFromRegistry()
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS");
		if (registryKey == null || registryKey.GetValue("DeploymentRing") == null)
		{
			ULS.SendTraceTag(18691993u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "The registry key WSS or registry value DeploymentRing doesn't exist");
			return null;
		}
		string text = registryKey.GetValue("DeploymentRing").ToString();
		ULS.SendTraceTag(18691994u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Getting the registry value DeploymentRing: {0}", text);
		return text;
	}

	internal static void ImportFlightRingSettingFromRegistry()
	{
		string flightRingFromRegistry = GetFlightRingFromRegistry();
		if (!string.IsNullOrEmpty(flightRingFromRegistry))
		{
			SPFlightRing.EnsureInitialized();
			SPFlightRing.Local.FlightingRing = flightRingFromRegistry;
			SPFlightRing.Local.Update();
		}
	}

	internal static bool ShouldEnableProdCustomerSet()
	{
		if (!SPGlobal.IsSPO)
		{
			return false;
		}
		string value = SPFarm.Local.InitializationSettings.GetValue<string>("Deployment_TargetEnvironmentSubtype");
		if (string.IsNullOrEmpty(value))
		{
			ULS.SendTraceTag(21760154u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} ShouldEnableProdCustomerSet - empty targetEnvironmentSubtype", GetCurrentAppDomain());
			return true;
		}
		ULS.SendTraceTag(21760155u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} ShouldEnableProdCustomerSet - targetEnvironmentSubtype {1}", GetCurrentAppDomain(), value);
		if (value.Equals("Edog", StringComparison.OrdinalIgnoreCase) || value.Equals("ProdBubble", StringComparison.OrdinalIgnoreCase) || value.Equals("Prod", StringComparison.OrdinalIgnoreCase) || value.StartsWith("DProd", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	internal static string CalculateSHA1(HashAlgorithm hashAlgorithm, string text)
	{
		string empty = string.Empty;
		byte[] array = hashAlgorithm.ComputeHash(Encoding.UTF8.GetBytes(text));
		if (array != null)
		{
			empty = BitConverter.ToString(array);
			return empty.Replace("-", string.Empty);
		}
		return string.Empty;
	}
}
