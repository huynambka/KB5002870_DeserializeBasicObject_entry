using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Xml;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public static class HostEnvironmentSettings
{
	public struct AdapterSettingInformation
	{
		public string DefaultTypeName;

		public bool AllowNonPublicConstructorToMatch;
	}

	private static bool _loadOnlyBasicAdaptersFromSettings;

	private static bool _hostEnvironmentInitialized;

	private static Dictionary<string, AdapterSettingInformation> _adapterInformation;

	private static EventWaitHandle _initializedEvent;

	private const string EnvironmentSettingsXmlFile = "EnvironmentSettings.xml";

	private const string AdapterSettingXPath = "//AdapterSettings/AdapterSetting";

	private const string AdapterSettingInterfaceAttribute = "adapterInterface";

	private const string AdapterSettingTypeNameAttribute = "typeName";

	private const string AdapterSettingAssemblyNameAttribute = "assemblyName";

	private const string AdapterSettingAllowPublicConstructorAttribute = "allowNonPublicConstructorToMatch";

	internal static bool HostEnvironmentInitialized
	{
		get
		{
			return _hostEnvironmentInitialized;
		}
		set
		{
			if (!value)
			{
				throw new InvalidOperationException("You cannot uninitialize the HostEnvironment!");
			}
			_initializedEvent.Set();
			_hostEnvironmentInitialized = value;
		}
	}

	public static bool LoadOnlyBasicAdaptersFromSettings
	{
		get
		{
			return _loadOnlyBasicAdaptersFromSettings;
		}
		set
		{
			if (_hostEnvironmentInitialized)
			{
				throw new InvalidOperationException("You cannot change the host environment settings once it has already been initialized!");
			}
			_loadOnlyBasicAdaptersFromSettings = value;
		}
	}

	public static Dictionary<string, AdapterSettingInformation> AdapterInformation
	{
		get
		{
			if (_adapterInformation == null)
			{
				_adapterInformation = ReadDefaultAdapterInformationFromConfigFile();
			}
			return _adapterInformation;
		}
	}

	static HostEnvironmentSettings()
	{
		_initializedEvent = new ManualResetEvent(initialState: false);
		_loadOnlyBasicAdaptersFromSettings = false;
		_hostEnvironmentInitialized = false;
	}

	public static void WaitForInitialization()
	{
		_initializedEvent.WaitOne();
	}

	public static void WaitForInitialization(TimeSpan timeout)
	{
		_initializedEvent.WaitOne(timeout, exitContext: false);
	}

	public static void WaitForInitialization(int timeout)
	{
		_initializedEvent.WaitOne(timeout, exitContext: false);
	}

	public static string GetDefaultTypeName(string adapterInterface)
	{
		if (!string.IsNullOrWhiteSpace(adapterInterface) && AdapterInformation.TryGetValue(adapterInterface, out var value))
		{
			return value.DefaultTypeName;
		}
		return null;
	}

	public static bool GetAllowNonPublicConstructorToMatch(string adapterInterface)
	{
		if (!string.IsNullOrWhiteSpace(adapterInterface) && AdapterInformation.TryGetValue(adapterInterface, out var value))
		{
			return value.AllowNonPublicConstructorToMatch;
		}
		return false;
	}

	private static Dictionary<string, AdapterSettingInformation> ReadDefaultAdapterInformationFromConfigFile()
	{
		Dictionary<string, AdapterSettingInformation> dictionary = new Dictionary<string, AdapterSettingInformation>(StringComparer.OrdinalIgnoreCase);
		using Stream input = Assembly.GetExecutingAssembly().GetManifestResourceStream("EnvironmentSettings.xml");
		XmlDocument xmlDocument = new XmlDocument();
		XmlReaderSettings settings = new XmlReaderSettings
		{
			ConformanceLevel = ConformanceLevel.Document,
			IgnoreWhitespace = true,
			IgnoreComments = true
		};
		using (XmlReader reader = XmlReader.Create(input, settings))
		{
			xmlDocument.Load(reader);
		}
		foreach (XmlNode item in xmlDocument.SelectNodes("//AdapterSettings/AdapterSetting"))
		{
			string value = item.Attributes["adapterInterface"].Value;
			string defaultTypeName = Assembly.CreateQualifiedName(item.Attributes["assemblyName"].Value, item.Attributes["typeName"].Value);
			bool result = false;
			XmlAttribute xmlAttribute = item.Attributes["allowNonPublicConstructorToMatch"];
			if (xmlAttribute != null)
			{
				bool.TryParse(xmlAttribute.Value, out result);
			}
			AdapterSettingInformation value2 = new AdapterSettingInformation
			{
				DefaultTypeName = defaultTypeName,
				AllowNonPublicConstructorToMatch = result
			};
			dictionary[value] = value2;
		}
		return dictionary;
	}
}
