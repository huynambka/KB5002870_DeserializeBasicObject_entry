using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Reflection;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public class AdapterLoader
{
	private static readonly object Lock = new object();

	private static bool _adaptersLoaded;

	private static readonly Dictionary<string, string> DefaultAdapterMappings = new Dictionary<string, string>
	{
		{ "EnvironmentInitAdapterAssemblyQualifiedTypeName", "IEnvironmentInitAdapter" },
		{ "LogAdapterAssemblyQualifiedTypeName", "ILogAdapter" },
		{ "AssertAdapterAssemblyQualifiedTypeName", "IAssertAdapter" },
		{ "ExceptionReportingAdapterAssemblyQualifiedTypeName", "IExceptionReportingAdapter" },
		{ "EventLogAdapterAssemblyQualifiedTypeName", "IEventLogAdapter" },
		{ "DefinitionsAdapterAssemblyQualifiedTypeName", "IDefinitionsAdapter" },
		{ "PerfCounterAdapterAssemblyQualifiedTypeName", "IPerfCounterAdapter" },
		{ "ConfigAdapterAssemblyQualifiedTypeName", "IConfigAdapter" },
		{ "HttpHelperAdapterAssemblyQualifiedTypeName", "IHttpHelperAdapter" },
		{ "PiiScrubberAdapterAssemblyQualifiedTypeName", "IPiiScrubberAdapter" },
		{ "SqmAdapterAssemblyQualifiedTypeName", "ISqmAdapter" },
		{ "ServiceInstanceFinderAdapterAssemblyQualifiedTypeName", "IServiceInstanceFinderAdapter" },
		{ "HealthReportingAdapterAssemblyQualifiedTypeName", "IHealthReportingAdapter" }
	};

	public static void LoadAdapters(string configFileName, Dictionary<string, string> adapterMappings = null)
	{
		lock (Lock)
		{
			if (!_adaptersLoaded)
			{
				_adaptersLoaded = true;
				LoadAdaptersImpl(configFileName, adapterMappings ?? DefaultAdapterMappings);
			}
		}
	}

	private static void LoadAdaptersImpl(string configFileName, Dictionary<string, string> adapterMappings)
	{
		KeyValueConfigurationCollection appSettings = AppSettingsFromFile(configFileName);
		foreach (KeyValuePair<string, HostEnvironmentSettings.AdapterSettingInformation> item in CalculateAdapterSettingInformation(adapterMappings, appSettings))
		{
			HostEnvironmentSettings.AdapterInformation[item.Key] = item.Value;
		}
	}

	private static KeyValueConfigurationCollection AppSettingsFromFile(string configFileName)
	{
		return ConfigurationManager.OpenMappedExeConfiguration(new ExeConfigurationFileMap
		{
			ExeConfigFilename = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), configFileName)
		}, ConfigurationUserLevel.None).AppSettings.Settings;
	}

	internal static Dictionary<string, HostEnvironmentSettings.AdapterSettingInformation> CalculateAdapterSettingInformation(Dictionary<string, string> adapterMappings, KeyValueConfigurationCollection appSettings)
	{
		Dictionary<string, HostEnvironmentSettings.AdapterSettingInformation> dictionary = new Dictionary<string, HostEnvironmentSettings.AdapterSettingInformation>();
		foreach (KeyValuePair<string, string> adapterMapping in adapterMappings)
		{
			string key = adapterMapping.Key;
			string value = adapterMapping.Value;
			if (appSettings[key] != null)
			{
				dictionary[value] = new HostEnvironmentSettings.AdapterSettingInformation
				{
					DefaultTypeName = appSettings[key].Value,
					AllowNonPublicConstructorToMatch = true
				};
			}
		}
		return dictionary;
	}
}
