using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.XPath;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class ProviderInfo
{
	internal const string PROVIDER_ID = "Id";

	internal const string PROVIDER_INVARIANT_NAME = "InvariantName";

	internal const string PROVIDER_DISPLAY_NAME = "DisplayName";

	internal const string PROVIDER_IS_MANAGED = "IsManaged";

	internal const string PROVIDER_IS_DEFAULT = "IsDefault";

	internal const string PROVIDER_CONN_STRING = "ConnectionString";

	internal const string PROVIDER_NAME = "ProviderName";

	internal const string PROVIDER_SUPPORTED_EXTENSION = "SupportedExtension";

	private const string PROVIDER_FILE_NAME = "ProviderInfoList.xml";

	private const string DRIVER_DISPLAY_NAME = "DisplayName";

	private const string DATA_SOURCE_TYPE = "Type";

	private const string DATA_SOURCE_GROUPTYPE = "GroupType";

	private const string SUPPORT_TABLE_LIST_PAGE = "SupportTableListPage";

	private const string SUPPORT_QUERY_PAGE = "SupportQueryPage";

	private const string IS_REAL_TIME_SUPPORTED = "IsRealTimeSupported";

	private const string EXTENDED_PROPERTIES = "Extended Properties";

	private XmlDocument xmlDoc;

	private static Dictionary<string, List<DataSourceType>> unManagedProvideSourceTypeDict;

	private static Dictionary<string, List<DataSourceType>> managedProviderSourceTypeDict;

	private static Dictionary<DataSourceType, List<string>> sourceTypeUnmanagedProviderNamesDict;

	private static SortedDictionary<DataSourceTypeGroup, List<DataSourceType>> dataSourceTypeInGroupsDictionary;

	private bool isRealTimeMode;

	private int compatLevel;

	internal bool IsRealTimeMode
	{
		get
		{
			return isRealTimeMode;
		}
		set
		{
			if (value != isRealTimeMode && dataSourceTypeInGroupsDictionary != null)
			{
				dataSourceTypeInGroupsDictionary.Clear();
				dataSourceTypeInGroupsDictionary = null;
			}
			isRealTimeMode = value;
		}
	}

	internal int CompatLevel
	{
		get
		{
			return compatLevel;
		}
		set
		{
			if (value != compatLevel && dataSourceTypeInGroupsDictionary != null)
			{
				dataSourceTypeInGroupsDictionary.Clear();
				dataSourceTypeInGroupsDictionary = null;
			}
			compatLevel = value;
		}
	}

	internal ProviderInfo()
	{
		LoadXMLContent();
		GetDataSourceTypesInGroups();
	}

	private void LoadXMLContent()
	{
		try
		{
			string embeddedResourceContent = GetEmbeddedResourceContent("ProviderInfoList.xml");
			xmlDoc = new XmlDocument();
			xmlDoc.LoadXml(embeddedResourceContent);
		}
		catch
		{
		}
	}

	private string GetEmbeddedResourceContent(string resourceFileName)
	{
		string text = GetType().Namespace;
		Assembly clientSatelliteAssembly = SatelliteAssembly.GetClientSatelliteAssembly(Assembly.GetExecutingAssembly(), CultureInfo.CurrentUICulture);
		string name = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", text, resourceFileName);
		using StreamReader streamReader = new StreamReader(clientSatelliteAssembly.GetManifestResourceStream(name));
		return streamReader.ReadToEnd();
	}

	private static string GetAttributeValue(XmlNode node, string attributeName)
	{
		if (node == null || node.Attributes[attributeName] == null || node.Attributes[attributeName].Value == null)
		{
			return string.Empty;
		}
		return node.Attributes[attributeName].Value;
	}

	public ReadOnlyCollection<string> GetListOfDrivers(DataSourceType dataSourceType)
	{
		string xpath = string.Format(CultureInfo.InvariantCulture, "//DataSources/DataSource[@Type='{0}']/KnownOledbForOdbcDrivers/Driver", dataSourceType.ToString());
		XmlNodeList xmlNodeList = xmlDoc.SelectNodes(xpath);
		List<string> list = new List<string>();
		foreach (XmlNode item in xmlNodeList)
		{
			list.Add(GetAttributeValue(item, "DisplayName"));
		}
		return new ReadOnlyCollection<string>(list);
	}

	public ReadOnlyCollection<string> GetListOfProviders(DataSourceType dataSourceType)
	{
		string xpath = string.Format(CultureInfo.InvariantCulture, "//DataSources/DataSource[@Type='{0}']/Providers/Provider", dataSourceType.ToString());
		XmlNodeList xmlNodeList = xmlDoc.SelectNodes(xpath);
		List<string> list = new List<string>();
		foreach (XmlNode item in xmlNodeList)
		{
			if (!IsRealTimeMode || (int.TryParse(GetAttributeValue(item, "IsRealTimeSupported"), out var result) && result <= CompatLevel))
			{
				string attributeValue = GetAttributeValue(item, "IsManaged");
				if (!string.Equals(attributeValue, "Y", StringComparison.OrdinalIgnoreCase) || StorageUtility.IsNet4Installed())
				{
					list.Add(GetAttributeValue(item, "Id"));
				}
			}
		}
		return new ReadOnlyCollection<string>(list);
	}

	public string GetProviderInformation(DataSourceType dataSourceType, string providerID, string attributeName)
	{
		string xpath = string.Format(CultureInfo.InvariantCulture, "//DataSources/DataSource[@Type='{0}']/Providers/Provider[@{1}='{2}']", dataSourceType.ToString(), "Id", providerID);
		try
		{
			XmlNode node = xmlDoc.SelectSingleNode(xpath);
			return GetAttributeValue(node, attributeName);
		}
		catch (XPathException)
		{
			return string.Empty;
		}
	}

	public string GetProviderID(DataSourceType dataSourceType, string providerInvariantName, string attributeName)
	{
		string xpath = string.Format(CultureInfo.InvariantCulture, "//DataSources/DataSource[@Type='{0}']/Providers/Provider[@{1}='{2}']", dataSourceType.ToString(), "InvariantName", providerInvariantName);
		try
		{
			XmlNode node = xmlDoc.SelectSingleNode(xpath);
			return GetAttributeValue(node, attributeName);
		}
		catch (XPathException)
		{
			return string.Empty;
		}
	}

	public string GetProviderIDFromName(DataSourceType dataSourceType, string providerName, string attributeName)
	{
		string providerIDFromRecordedProviderName = GetProviderIDFromRecordedProviderName(dataSourceType, providerName, attributeName);
		if (string.IsNullOrEmpty(providerIDFromRecordedProviderName) && HasDotNumberSuffix(providerName))
		{
			List<string> value = null;
			Dictionary<DataSourceType, List<string>> dictionary = GetSourceTypeUnmanagedProviderNamesDict();
			if (dictionary != null && dictionary.TryGetValue(dataSourceType, out value))
			{
				string text = null;
				foreach (string item in value)
				{
					if (IsValuePrefixedWithoutDotZero(providerName, item) && (text == null || text.Length < item.Length))
					{
						text = item;
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					providerIDFromRecordedProviderName = GetProviderIDFromRecordedProviderName(dataSourceType, text, attributeName);
				}
			}
		}
		return providerIDFromRecordedProviderName;
	}

	public string GetDefaultProviderID(DataSourceType dataSourceType)
	{
		string xpath = string.Format(CultureInfo.InvariantCulture, "//DataSources/DataSource[@Type='{0}']/Providers/Provider[@{1}='{2}']", dataSourceType.ToString(), "IsDefault", "Y");
		try
		{
			XmlNode node = xmlDoc.SelectSingleNode(xpath);
			return GetAttributeValue(node, "Id");
		}
		catch (XPathException)
		{
			return string.Empty;
		}
	}

	public bool IsProviderManaged(DataSourceType dataSourceType, string providerID)
	{
		string xpath = string.Format(CultureInfo.InvariantCulture, "//DataSources/DataSource[@Type='{0}']/Providers/Provider[@{1}='{2}']", dataSourceType.ToString(), "Id", providerID);
		try
		{
			XmlNode node = xmlDoc.SelectSingleNode(xpath);
			string attributeValue = GetAttributeValue(node, "IsManaged");
			if (string.Equals(attributeValue, "Y", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}
		catch (XPathException)
		{
			return false;
		}
	}

	public SortedDictionary<DataSourceTypeGroup, List<DataSourceType>> GetDataSourceTypesInGroups()
	{
		if (dataSourceTypeInGroupsDictionary == null)
		{
			dataSourceTypeInGroupsDictionary = new SortedDictionary<DataSourceTypeGroup, List<DataSourceType>>();
			try
			{
				XmlNodeList xmlNodeList = xmlDoc.SelectNodes("//DataSources/DataSource");
				foreach (XmlNode item2 in xmlNodeList)
				{
					if (!IsRealTimeMode || (int.TryParse(GetAttributeValue(item2, "IsRealTimeSupported"), out var result) && result <= CompatLevel))
					{
						DataSourceType item = (DataSourceType)Enum.Parse(typeof(DataSourceType), GetAttributeValue(item2, "Type"), ignoreCase: true);
						DataSourceTypeGroup key = (DataSourceTypeGroup)Enum.Parse(typeof(DataSourceTypeGroup), GetAttributeValue(item2, "GroupType"), ignoreCase: true);
						if (!dataSourceTypeInGroupsDictionary.TryGetValue(key, out var value))
						{
							value = new List<DataSourceType>();
						}
						value.Add(item);
						dataSourceTypeInGroupsDictionary[key] = value;
					}
				}
			}
			catch (XPathException)
			{
			}
			catch (ArgumentException)
			{
			}
		}
		return dataSourceTypeInGroupsDictionary;
	}

	public Dictionary<string, List<DataSourceType>> GetUnManagedProviderSourceTypeDict()
	{
		if (unManagedProvideSourceTypeDict == null)
		{
			SetProviderSourceTypeDictionaries();
		}
		return unManagedProvideSourceTypeDict;
	}

	public Dictionary<string, List<DataSourceType>> GetManagedProviderSourceTypeDict()
	{
		if (managedProviderSourceTypeDict == null)
		{
			SetProviderSourceTypeDictionaries();
		}
		return managedProviderSourceTypeDict;
	}

	public Dictionary<DataSourceType, List<string>> GetSourceTypeUnmanagedProviderNamesDict()
	{
		if (sourceTypeUnmanagedProviderNamesDict == null)
		{
			SetProviderSourceTypeDictionaries();
		}
		return sourceTypeUnmanagedProviderNamesDict;
	}

	public DataSourceType TryGetSpecificSourceTypeForUnManagedProvider(string providerName, string connectionString)
	{
		string text = RemoveProviderVersion(providerName);
		if (string.Equals(text, "Microsoft.ACE.OLEDB", StringComparison.OrdinalIgnoreCase))
		{
			return GetDataSourceType(connectionString);
		}
		Dictionary<string, List<DataSourceType>> unManagedProviderSourceTypeDict = GetUnManagedProviderSourceTypeDict();
		if (unManagedProviderSourceTypeDict.TryGetValue(text, out var value) && value != null && value.Count == 1)
		{
			return value[0];
		}
		return DataSourceType.Unspecified;
	}

	public DataSourceType TryGetSpecificSourceTypeForManagedProvider(string providerInvariantName)
	{
		return TryGetSpecificSourceTypeForManagedProvider(providerInvariantName, string.Empty);
	}

	public DataSourceType TryGetSpecificSourceTypeForManagedProvider(string providerInvariantName, string dataSourceTypeValueAnnotation)
	{
		Dictionary<string, List<DataSourceType>> dictionary = GetManagedProviderSourceTypeDict();
		if (dictionary.TryGetValue(providerInvariantName, out var value))
		{
			if (value != null && value.Count == 1)
			{
				return value[0];
			}
			if (value != null && value.Count > 1 && !string.IsNullOrEmpty(dataSourceTypeValueAnnotation))
			{
				DataSourceType dataSourceType = StorageUtility.GetDataSourceType(dataSourceTypeValueAnnotation);
				if (value.Contains(dataSourceType))
				{
					return dataSourceType;
				}
			}
		}
		return DataSourceType.Unspecified;
	}

	public bool IsTableListPageSupported(DataSourceType dataSourceType)
	{
		return GetBoolAttributeValue(dataSourceType, "SupportTableListPage", defaultValue: true);
	}

	public bool IsQueryPageSupported(DataSourceType dataSourceType)
	{
		return GetBoolAttributeValue(dataSourceType, "SupportQueryPage", defaultValue: true);
	}

	public bool IsRealTimeSupported(DataSourceType dataSourceType)
	{
		string dataSourceTypeAttributeValue = GetDataSourceTypeAttributeValue(dataSourceType, "IsRealTimeSupported");
		if (string.IsNullOrEmpty(dataSourceTypeAttributeValue))
		{
			return false;
		}
		if (int.TryParse(dataSourceTypeAttributeValue, out var result) && result <= CompatLevel)
		{
			return true;
		}
		return false;
	}

	internal bool IsProviderSupported(DataSource ds)
	{
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(ds.ConnectionString);
		string xpath = string.Empty;
		if (string.IsNullOrEmpty(ds.ManagedProvider))
		{
			if (connectionStringBuilder.ContainsParameter("Provider"))
			{
				xpath = string.Format(CultureInfo.InvariantCulture, "//DataSources/DataSource/Providers/Provider[@{0}='{1}']", "ProviderName", connectionStringBuilder["Provider"]);
			}
		}
		else
		{
			xpath = string.Format(CultureInfo.InvariantCulture, "//DataSources/DataSource/Providers/Provider[@{0}='{1}']", "InvariantName", ds.ManagedProvider);
		}
		try
		{
			XmlNode node = xmlDoc.SelectSingleNode(xpath);
			string attributeValue = GetAttributeValue(node, "IsRealTimeSupported");
			if (string.IsNullOrEmpty(attributeValue))
			{
				return false;
			}
			if (int.TryParse(attributeValue, out var result) && result <= CompatLevel)
			{
				return true;
			}
			return false;
		}
		catch (XPathException)
		{
			return false;
		}
	}

	private string GetProviderIDFromRecordedProviderName(DataSourceType dataSourceType, string providerName, string attributeName)
	{
		string xpath = string.Format(CultureInfo.InvariantCulture, "//DataSources/DataSource[@Type='{0}']/Providers/Provider[@{1}='{2}']", dataSourceType.ToString(), "ProviderName", providerName);
		_ = string.Empty;
		try
		{
			XmlNode node = xmlDoc.SelectSingleNode(xpath);
			return GetAttributeValue(node, attributeName);
		}
		catch (XPathException)
		{
			return string.Empty;
		}
	}

	private string GetDataSourceTypeAttributeValue(DataSourceType dataSourceType, string attribute)
	{
		string xpath = "//DataSources/DataSource";
		XmlNodeList xmlNodeList;
		try
		{
			xmlNodeList = xmlDoc.SelectNodes(xpath);
		}
		catch (XPathException)
		{
			return null;
		}
		foreach (XmlNode item in xmlNodeList)
		{
			try
			{
				DataSourceType dataSourceType2 = (DataSourceType)Enum.Parse(typeof(DataSourceType), GetAttributeValue(item, "Type"), ignoreCase: true);
				if (dataSourceType2 == dataSourceType)
				{
					return GetAttributeValue(item, attribute);
				}
			}
			catch (ArgumentException)
			{
			}
		}
		return null;
	}

	private bool GetBoolAttributeValue(DataSourceType dataSourceType, string attribute, bool defaultValue)
	{
		string dataSourceTypeAttributeValue = GetDataSourceTypeAttributeValue(dataSourceType, attribute);
		if (string.IsNullOrEmpty(dataSourceTypeAttributeValue))
		{
			return defaultValue;
		}
		if (string.Equals(dataSourceTypeAttributeValue, "Y", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (string.Equals(dataSourceTypeAttributeValue, "N", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return false;
	}

	private void SetProviderSourceTypeDictionaries()
	{
		unManagedProvideSourceTypeDict = new Dictionary<string, List<DataSourceType>>();
		managedProviderSourceTypeDict = new Dictionary<string, List<DataSourceType>>();
		sourceTypeUnmanagedProviderNamesDict = new Dictionary<DataSourceType, List<string>>();
		try
		{
			XmlNodeList xmlNodeList = xmlDoc.SelectNodes("//DataSources/DataSource");
			foreach (XmlNode item in xmlNodeList)
			{
				DataSourceType dataSourceType = (DataSourceType)Enum.Parse(typeof(DataSourceType), GetAttributeValue(item, "Type"), ignoreCase: true);
				List<string> list = new List<string>();
				string xpath = string.Format(CultureInfo.InvariantCulture, "//DataSources/DataSource[@Type='{0}']/Providers/Provider", dataSourceType.ToString());
				XmlNodeList xmlNodeList2 = xmlDoc.SelectNodes(xpath);
				foreach (XmlNode item2 in xmlNodeList2)
				{
					List<DataSourceType> value;
					if (!string.Equals(GetAttributeValue(item2, "IsManaged"), "Y", StringComparison.OrdinalIgnoreCase))
					{
						string text = GetAttributeValue(item2, "ProviderName").Trim();
						list.Add(text);
						string key = RemoveProviderVersion(text);
						unManagedProvideSourceTypeDict.TryGetValue(key, out value);
						if (value == null)
						{
							value = new List<DataSourceType>();
							unManagedProvideSourceTypeDict[key] = value;
						}
					}
					else
					{
						string attributeValue = GetAttributeValue(item2, "InvariantName");
						managedProviderSourceTypeDict.TryGetValue(attributeValue, out value);
						if (value == null)
						{
							value = new List<DataSourceType>();
							managedProviderSourceTypeDict[attributeValue] = value;
						}
					}
					value.Add(dataSourceType);
				}
				if (list.Count > 0)
				{
					sourceTypeUnmanagedProviderNamesDict[dataSourceType] = list;
				}
			}
		}
		catch (XPathException)
		{
		}
		catch (ArgumentException)
		{
		}
	}

	private DataSourceType GetDataSourceType(string connectionString)
	{
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(connectionString);
		if (connectionStringBuilder.ContainsParameter("Extended Properties"))
		{
			string text = connectionStringBuilder["Extended Properties"];
			if (text.StartsWith("Text", StringComparison.OrdinalIgnoreCase))
			{
				return DataSourceType.Text;
			}
			if (text.StartsWith("Excel", StringComparison.OrdinalIgnoreCase))
			{
				return DataSourceType.Excel;
			}
		}
		return DataSourceType.Access;
	}

	private static string RemoveProviderVersion(string provider)
	{
		provider = provider.Trim();
		Regex regex = new Regex("^(.+)(\\.[0-9]+)+$");
		Match match = regex.Match(provider);
		while (match.Success)
		{
			provider = match.Result("$1");
			match = regex.Match(provider);
		}
		return provider;
	}

	private static string RemoveDotZeroSuffix(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}
		value = value.Trim();
		Regex regex = new Regex("^(.+)(\\.0)+$");
		Match match = regex.Match(value);
		while (match.Success)
		{
			value = match.Result("$1");
			match = regex.Match(value);
		}
		return value;
	}

	private static bool IsValuePrefixedWithoutDotZero(string value, string prefix)
	{
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		prefix = prefix.Trim();
		string text = RemoveDotZeroSuffix(prefix);
		Regex regex = new Regex("^" + text + "(\\.[0-9]+)+$");
		Match match = regex.Match(value);
		return match.Success;
	}

	private static bool HasDotNumberSuffix(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		value = value.Trim();
		Regex regex = new Regex("^(.+)(\\.[0-9]+)+$");
		Match match = regex.Match(value);
		return match.Success;
	}
}
