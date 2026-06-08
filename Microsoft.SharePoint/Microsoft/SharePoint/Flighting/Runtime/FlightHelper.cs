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

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AA5 RID: 6821
	internal static class FlightHelper
	{
		// Token: 0x06011095 RID: 69781 RVA: 0x00697C80 File Offset: 0x00695E80
		public static bool IsFlightChanged(string flightName, long cachedGlobalVersion, long currentGlobalVersion)
		{
			if (currentGlobalVersion != -1L && currentGlobalVersion < cachedGlobalVersion)
			{
				ULS.SendTraceTag(6862232U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Possible Error: The global version of flight {1} is reduced from {2} to {3}", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					flightName,
					cachedGlobalVersion,
					currentGlobalVersion
				});
			}
			return currentGlobalVersion == -1L || cachedGlobalVersion != currentGlobalVersion;
		}

		// Token: 0x06011096 RID: 69782 RVA: 0x00697CE0 File Offset: 0x00695EE0
		public static string GetFlightDataSourceName(string flightName)
		{
			if (flightName != null && flightName.Length > 1)
			{
				return "flight" + flightName;
			}
			throw new ArgumentException("flightName is null or empty");
		}

		// Token: 0x06011097 RID: 69783 RVA: 0x00697D04 File Offset: 0x00695F04
		public static string GetFlightName(string flightDataSourceName)
		{
			if (flightDataSourceName != null && flightDataSourceName.Length > 1)
			{
				return flightDataSourceName.Substring("flight".Length);
			}
			throw new ArgumentException("dataSourceName is null or empty");
		}

		// Token: 0x06011098 RID: 69784 RVA: 0x00697D2D File Offset: 0x00695F2D
		public static bool IsFlightDataSourceName(string dataSourceName)
		{
			if (dataSourceName != null && dataSourceName.Length > 1)
			{
				return dataSourceName.StartsWith("flight", StringComparison.OrdinalIgnoreCase);
			}
			throw new ArgumentException("dataSourceName is null or empty");
		}

		// Token: 0x06011099 RID: 69785 RVA: 0x00697D54 File Offset: 0x00695F54
		public static void Validate(IFlight flight)
		{
			RotationHash rotationHash = RotationHash.CreateInstance(flight);
			string text = "user@microsoft.com";
			string text2 = Guid.NewGuid().ToString();
			string text3 = Guid.NewGuid().ToString();
			rotationHash.ShouldRotate(text, text2, text3);
		}

		// Token: 0x0601109A RID: 69786 RVA: 0x00697DA4 File Offset: 0x00695FA4
		public static void LogActiveFlight(ExpFeatureId featureId, IExpFeature feature)
		{
			IExpFeatureToggle expFeatureToggle = feature as IExpFeatureToggle;
			if (expFeatureToggle != null && !string.IsNullOrWhiteSpace(expFeatureToggle.ActiveFlight))
			{
				Microsoft.SharePoint.Instrumentation.DataContract.FlightingEvent flightingEvent = new Microsoft.SharePoint.Instrumentation.DataContract.FlightingEvent(featureId.ToString(), expFeatureToggle.ActiveFlight);
				InstrumentationManager.LogToStream(flightingEvent);
			}
		}

		// Token: 0x0601109B RID: 69787 RVA: 0x00697DE8 File Offset: 0x00695FE8
		public static void LogActiveFlight(ExpFeatureId featureId, string activeFlight)
		{
			if (!string.IsNullOrWhiteSpace(activeFlight))
			{
				Microsoft.SharePoint.Instrumentation.DataContract.FlightingEvent flightingEvent = new Microsoft.SharePoint.Instrumentation.DataContract.FlightingEvent(featureId.ToString(), activeFlight);
				InstrumentationManager.LogToStream(flightingEvent);
			}
		}

		// Token: 0x0601109C RID: 69788 RVA: 0x00697E18 File Offset: 0x00696018
		public static string GetCurrentAppDomain()
		{
			AppDomain currentDomain = AppDomain.CurrentDomain;
			string text = currentDomain.FriendlyName;
			if (!string.IsNullOrWhiteSpace(text))
			{
				text = text.Replace("/", "_");
			}
			return string.Format("[{0},{1}]", currentDomain.Id, text);
		}

		// Token: 0x0601109D RID: 69789 RVA: 0x00697E64 File Offset: 0x00696064
		public static void LogLongListToMultipleLines(string header, IEnumerable<string> values, ULSTraceLevel level)
		{
			if (values == null || !values.Any<string>() || !ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, level))
			{
				return;
			}
			List<string> list = new List<string>();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in values)
			{
				if (stringBuilder.Length + text.Length > 700 && stringBuilder.Length > 0)
				{
					list.Add(stringBuilder.ToString().Trim(" ".ToCharArray()));
					stringBuilder.Clear();
				}
				stringBuilder.Append(text + " ");
			}
			list.Add(stringBuilder.ToString().Trim(" ".ToCharArray()));
			for (int i = 0; i < list.Count; i++)
			{
				ULS.SendTraceTag(6845271U, ULSCat.msoulscat_WSS_Flighting, level, "{0} {1} ({2}/{3}): {4}", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					header,
					i + 1,
					list.Count,
					list[i]
				});
			}
		}

		// Token: 0x0601109E RID: 69790 RVA: 0x00698000 File Offset: 0x00696200
		public static bool HasOnlyFarmVariants(IEnumerable<KeyValuePair<string, string>> variantFilters)
		{
			if (variantFilters == null)
			{
				throw new ArgumentNullException("variantFilters");
			}
			return variantFilters.All<KeyValuePair<string, string>>((KeyValuePair<string, string> filter) => filter.Key.Equals("farm", StringComparison.OrdinalIgnoreCase) || filter.Key.Equals("farmlabel", StringComparison.OrdinalIgnoreCase) || (filter.Key.Equals("uilanguage", StringComparison.OrdinalIgnoreCase) && filter.Value.Equals("any", StringComparison.OrdinalIgnoreCase)));
		}

		// Token: 0x0601109F RID: 69791 RVA: 0x0069805C File Offset: 0x0069625C
		public static IEnumerable<KeyValuePair<string, string>> GetVariantFilters(IStore dom, string dataSourceName)
		{
			if (dom == null)
			{
				throw new ArgumentNullException("dom");
			}
			IDataSource dataSource = dom.DataSources.Where<IDataSource>((IDataSource ds) => ds.Name.Equals(dataSourceName, StringComparison.OrdinalIgnoreCase)).Single<IDataSource>();
			return dataSource.VariantFilters;
		}

		// Token: 0x060110A0 RID: 69792 RVA: 0x006980AC File Offset: 0x006962AC
		public static IDictionary<string, IEnumerable<KeyValuePair<string, string>>> GetAllVariantFilters(IStore dom)
		{
			if (dom == null)
			{
				throw new ArgumentNullException("dom");
			}
			IDictionary<string, IEnumerable<KeyValuePair<string, string>>> dictionary = new Dictionary<string, IEnumerable<KeyValuePair<string, string>>>();
			foreach (IDataSource dataSource in dom.DataSources)
			{
				string text = dataSource.Name.ToLowerInvariant();
				if (!dictionary.ContainsKey(text))
				{
					dictionary.Add(text, dataSource.VariantFilters);
				}
			}
			return dictionary;
		}

		// Token: 0x060110A1 RID: 69793 RVA: 0x0069813C File Offset: 0x0069633C
		public static List<string> GetDefinedVariantNames()
		{
			FieldInfo[] fields = typeof(VariantType).GetFields();
			return fields.Select<FieldInfo, string>((FieldInfo field) => field.GetRawConstantValue().ToString()).ToList<string>();
		}

		// Token: 0x060110A2 RID: 69794 RVA: 0x00698184 File Offset: 0x00696384
		public static string Serialize(object obj)
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			return javaScriptSerializer.Serialize(obj);
		}

		// Token: 0x060110A3 RID: 69795 RVA: 0x006981A0 File Offset: 0x006963A0
		internal static string GetFlightRingFromRegistry()
		{
			string text;
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS"))
			{
				if (registryKey == null || registryKey.GetValue("DeploymentRing") == null)
				{
					ULS.SendTraceTag(18691993U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "The registry key WSS or registry value DeploymentRing doesn't exist");
					text = null;
				}
				else
				{
					string text2 = registryKey.GetValue("DeploymentRing").ToString();
					ULS.SendTraceTag(18691994U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Getting the registry value DeploymentRing: {0}", new object[] { text2 });
					text = text2;
				}
			}
			return text;
		}

		// Token: 0x060110A4 RID: 69796 RVA: 0x0069823C File Offset: 0x0069643C
		internal static void ImportFlightRingSettingFromRegistry()
		{
			string flightRingFromRegistry = FlightHelper.GetFlightRingFromRegistry();
			if (!string.IsNullOrEmpty(flightRingFromRegistry))
			{
				SPFlightRing.EnsureInitialized();
				SPFlightRing.Local.FlightingRing = flightRingFromRegistry;
				SPFlightRing.Local.Update();
			}
		}

		// Token: 0x060110A5 RID: 69797 RVA: 0x00698274 File Offset: 0x00696474
		internal static bool ShouldEnableProdCustomerSet()
		{
			if (!SPGlobal.IsSPO)
			{
				return false;
			}
			string value = SPFarm.Local.InitializationSettings.GetValue<string>("Deployment_TargetEnvironmentSubtype");
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(21760154U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} ShouldEnableProdCustomerSet - empty targetEnvironmentSubtype", new object[] { FlightHelper.GetCurrentAppDomain() });
				return true;
			}
			ULS.SendTraceTag(21760155U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} ShouldEnableProdCustomerSet - targetEnvironmentSubtype {1}", new object[]
			{
				FlightHelper.GetCurrentAppDomain(),
				value
			});
			return value.Equals("Edog", StringComparison.OrdinalIgnoreCase) || value.Equals("ProdBubble", StringComparison.OrdinalIgnoreCase) || value.Equals("Prod", StringComparison.OrdinalIgnoreCase) || value.StartsWith("DProd", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x060110A6 RID: 69798 RVA: 0x00698334 File Offset: 0x00696534
		internal static string CalculateSHA1(HashAlgorithm hashAlgorithm, string text)
		{
			string text2 = string.Empty;
			byte[] array = hashAlgorithm.ComputeHash(Encoding.UTF8.GetBytes(text));
			if (array != null)
			{
				text2 = BitConverter.ToString(array);
				text2 = text2.Replace("-", string.Empty);
			}
			else
			{
				text2 = string.Empty;
			}
			return text2;
		}

		// Token: 0x0400AEBA RID: 44730
		internal static readonly Guid SPEED_Flighting_FlightDataSourcesRuntime3KillSwitch = new Guid("d878356e-252f-41de-aa82-f1faac577fe6");

		// Token: 0x0400AEBB RID: 44731
		internal static readonly Guid SPEED_Flighting_FlightDataSourcesRuntime4KillSwitch = new Guid("c1eaecfe-8040-4c2c-9866-329fc143745b");

		// Token: 0x0400AEBC RID: 44732
		internal static readonly Guid AutoReserve_Feature_Runtime_KillSwitch = new Guid("fd6d8202-2e0c-4b6a-ac59-ddf33691c7b3");

		// Token: 0x0400AEBD RID: 44733
		internal static readonly Guid Cache_Loaded_FlightDataSource_NameSet_KillSwitch = new Guid("4bff3213-a9ce-4ffa-87f1-eac59f16f2a0");

		// Token: 0x0400AEBE RID: 44734
		internal static readonly Guid AutoReserve_Feature_Refresh_Runtime_KillSwitch = new Guid("b826532f-d1fa-4c59-9043-99cd325d5e53");

		// Token: 0x0400AEBF RID: 44735
		internal static readonly Guid AutoReserve_Feature_Refresh_Runtime1_KillSwitch = new Guid("3d8180c3-4e4a-451a-a7d5-5b2f91b6e005");

		// Token: 0x0400AEC0 RID: 44736
		internal static readonly Guid AutoReserve_Feature_Log_Runtime_KillSwitch = new Guid("3107548e-e659-4759-b2cb-9b513654d04b");

		// Token: 0x0400AEC1 RID: 44737
		internal static readonly Guid AutoReserve_Feature_FlightStatus_Runtime_KillSwitch = new Guid("35d6e4cc-8e3e-4acb-951a-2d15662bbc20");

		// Token: 0x0400AEC2 RID: 44738
		internal static readonly Guid AutoReserve_Refresh_Feature_Runtime_KillSwitch = new Guid("6b73c29f-62c1-4ee8-9c6c-f540a5eb00eb");

		// Token: 0x0400AEC3 RID: 44739
		internal static readonly Guid AutoReserve_Feature_FlightStatus_Provider_Runtime_KillSwitch = new Guid("5368c70a-a430-4ce1-ba55-c12852696da8");
	}
}
