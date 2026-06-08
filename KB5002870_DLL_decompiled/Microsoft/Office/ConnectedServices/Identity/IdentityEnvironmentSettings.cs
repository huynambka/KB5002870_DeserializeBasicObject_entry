using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Xml;

namespace Microsoft.Office.ConnectedServices.Identity;

public static class IdentityEnvironmentSettings
{
	private struct AdapterSettingInformation
	{
		internal string DefaultTypeName;

		internal bool AllowNonPublicConstructorToMatch;
	}

	private const string EnvironmentSettingsXmlFile = "EnvironmentSettings.xml";

	private const string AdapterSettingXPath = "//AdapterSettings/AdapterSetting";

	private const string AdapterSettingInterfaceAttribute = "adapterInterface";

	private const string AdapterSettingTypeNameAttribute = "typeName";

	private const string AdapterSettingAssemblyNameAttribute = "assemblyName";

	private const string AdapterSettingAllowPublicConstructorAttribute = "allowNonPublicConstructorToMatch";

	private static bool _identityEnvironmentInitialized;

	private static Dictionary<string, AdapterSettingInformation> _adapterInformation;

	private static EventWaitHandle _initializedEvent = new ManualResetEvent(initialState: false);

	public static bool IdentityEnvironmentInitialized
	{
		get
		{
			return _identityEnvironmentInitialized;
		}
		set
		{
			if (!value)
			{
				throw new InvalidOperationException("You cannot uninitialize the IdentityEnvironment!");
			}
			_initializedEvent.Set();
			_identityEnvironmentInitialized = value;
		}
	}

	private static Dictionary<string, AdapterSettingInformation> AdapterInformation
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
		XmlDocument xmlDocument = new XmlDocument();
		using XmlTextReader xmlTextReader = new XmlTextReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("EnvironmentSettings.xml"));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlDocument.Load(xmlTextReader);
		foreach (XmlNode item in xmlDocument.SelectNodes("//AdapterSettings/AdapterSetting"))
		{
			string value = item.Attributes["adapterInterface"].Value;
			string defaultTypeName = Assembly.CreateQualifiedName(item.Attributes["assemblyName"].Value, item.Attributes["typeName"].Value);
			bool result = false;
			XmlAttribute xmlAttribute = item.Attributes["allowNonPublicConstructorToMatch"];
			if (xmlAttribute != null && !bool.TryParse(xmlAttribute.Value, out result))
			{
				result = false;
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
