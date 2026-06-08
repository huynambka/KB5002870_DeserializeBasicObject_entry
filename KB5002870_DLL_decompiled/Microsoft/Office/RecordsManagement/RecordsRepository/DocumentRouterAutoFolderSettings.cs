using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

public class DocumentRouterAutoFolderSettings
{
	internal const string AutoFolderPropertyNameStub = "%1";

	internal const string AutoFolderPropertyValueStub = "%2";

	internal const string AutoFolderDateTimeStub = "%1";

	internal const string MostRecentFolderKey = "MostRecentFolder";

	private const string SerializationRootFormat = "<AutoFolder><Properties>{0}</Properties></AutoFolder>";

	private const string SerializationPropertyFormat = "<Property Name=\"{0}\" Value=\"{1}\" />";

	private const string AutoFolderPropertyNameKey = "AutoFolderPropertyName";

	private const string AutoFolderPropertyInternalNameKey = "AutoFolderPropertyInternalName";

	private const string AutoFolderPropertyIDKey = "AutoFolderPropertyID";

	private const string AutoFolderPropertyTypeKey = "AutoFolderPropertyTypeAsString";

	private const string AutoFolderPropertyFormatKey = "AutoFolderPropertyFormat";

	private const string AutoFolderEnabledKey = "AutoFolderEnabled";

	private const string AutoFolderPropertyTermStoreKey = "AutoFolderPropertyTermStore";

	private const string MaxFolderItemsKey = "MaxFolderItems";

	private const int defaultFolderMaxCount = 2500;

	internal const int DefaultFolderMaxItemCountForRecordsCenter = 2500;

	private int folderItemMax = -1;

	private bool isDirty;

	private Dictionary<string, string> autoFolderSettingsProperties = new Dictionary<string, string>();

	internal bool IsDirty
	{
		get
		{
			return isDirty;
		}
		set
		{
			isDirty = value;
		}
	}

	public string AutoFolderPropertyName
	{
		get
		{
			if (autoFolderSettingsProperties.ContainsKey("AutoFolderPropertyName"))
			{
				return autoFolderSettingsProperties["AutoFolderPropertyName"];
			}
			return string.Empty;
		}
		set
		{
			SetAutoFolderPropertyAndDirtyBitIfAppropriate("AutoFolderPropertyName", value);
		}
	}

	public string AutoFolderPropertyInternalName
	{
		get
		{
			if (autoFolderSettingsProperties.ContainsKey("AutoFolderPropertyInternalName"))
			{
				return autoFolderSettingsProperties["AutoFolderPropertyInternalName"];
			}
			return string.Empty;
		}
		set
		{
			SetAutoFolderPropertyAndDirtyBitIfAppropriate("AutoFolderPropertyInternalName", value);
		}
	}

	public string AutoFolderPropertyTypeAsString
	{
		get
		{
			if (autoFolderSettingsProperties.ContainsKey("AutoFolderPropertyTypeAsString"))
			{
				return autoFolderSettingsProperties["AutoFolderPropertyTypeAsString"];
			}
			return string.Empty;
		}
		set
		{
			SetAutoFolderPropertyAndDirtyBitIfAppropriate("AutoFolderPropertyTypeAsString", value);
		}
	}

	public string AutoFolderFolderNameFormat
	{
		get
		{
			if (autoFolderSettingsProperties.ContainsKey("AutoFolderPropertyFormat"))
			{
				return autoFolderSettingsProperties["AutoFolderPropertyFormat"];
			}
			return string.Empty;
		}
		set
		{
			SetAutoFolderPropertyAndDirtyBitIfAppropriate("AutoFolderPropertyFormat", value);
		}
	}

	public Guid AutoFolderPropertyId
	{
		get
		{
			if (autoFolderSettingsProperties.ContainsKey("AutoFolderPropertyID"))
			{
				return new Guid(autoFolderSettingsProperties["AutoFolderPropertyID"]);
			}
			return Guid.Empty;
		}
		set
		{
			SetAutoFolderPropertyAndDirtyBitIfAppropriate("AutoFolderPropertyID", value.ToString());
		}
	}

	public int MaxFolderItems
	{
		get
		{
			int result = folderItemMax;
			if (autoFolderSettingsProperties.ContainsKey("MaxFolderItems") && int.TryParse(autoFolderSettingsProperties["MaxFolderItems"], out result) && result > 0)
			{
				return result;
			}
			return 2500;
		}
		set
		{
			SetAutoFolderPropertyAndDirtyBitIfAppropriate("MaxFolderItems", value.ToString(CultureInfo.InvariantCulture));
		}
	}

	public bool Enabled
	{
		get
		{
			if (autoFolderSettingsProperties.ContainsKey("AutoFolderEnabled"))
			{
				return bool.Parse(autoFolderSettingsProperties["AutoFolderEnabled"]);
			}
			return false;
		}
		set
		{
			SetAutoFolderPropertyAndDirtyBitIfAppropriate("AutoFolderEnabled", value.ToString());
		}
	}

	public Guid TaxTermStoreId
	{
		get
		{
			Guid result = Guid.Empty;
			if (autoFolderSettingsProperties.ContainsKey("AutoFolderPropertyTermStore"))
			{
				string value = autoFolderSettingsProperties["AutoFolderPropertyTermStore"];
				result = (string.IsNullOrEmpty(value) ? Guid.Empty : new Guid(autoFolderSettingsProperties["AutoFolderPropertyTermStore"]));
			}
			return result;
		}
		set
		{
			SetAutoFolderPropertyAndDirtyBitIfAppropriate("AutoFolderPropertyTermStore", value.ToString());
		}
	}

	internal Dictionary<string, string> Properties => autoFolderSettingsProperties;

	public override string ToString()
	{
		if (autoFolderSettingsProperties == null || autoFolderSettingsProperties.Count <= 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string key in autoFolderSettingsProperties.Keys)
		{
			stringBuilder.Append(GetPropertyString(key, autoFolderSettingsProperties[key]));
		}
		return string.Format(CultureInfo.InvariantCulture, "<AutoFolder><Properties>{0}</Properties></AutoFolder>", new object[1] { stringBuilder.ToString() });
	}

	public static DocumentRouterAutoFolderSettings CreateAutoFolderSettings(string stgsXml)
	{
		DocumentRouterAutoFolderSettings documentRouterAutoFolderSettings = new DocumentRouterAutoFolderSettings();
		if (string.IsNullOrEmpty(stgsXml))
		{
			return documentRouterAutoFolderSettings;
		}
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(stgsXml));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		while (xmlTextReader.Read())
		{
			XmlNodeType nodeType = xmlTextReader.NodeType;
			XmlNodeType xmlNodeType = nodeType;
			if (xmlNodeType == XmlNodeType.Element && xmlTextReader.LocalName.Equals("Property"))
			{
				string attribute = xmlTextReader.GetAttribute("Name");
				string attribute2 = xmlTextReader.GetAttribute("Value");
				if (!string.IsNullOrEmpty(attribute) && !documentRouterAutoFolderSettings.Properties.ContainsKey(attribute))
				{
					documentRouterAutoFolderSettings.Properties.Add(attribute, attribute2);
				}
			}
		}
		return documentRouterAutoFolderSettings;
	}

	private void SetAutoFolderPropertyAndDirtyBitIfAppropriate(string propertyKey, string propertyValue)
	{
		string text = null;
		if (autoFolderSettingsProperties.ContainsKey(propertyKey))
		{
			text = autoFolderSettingsProperties[propertyKey];
		}
		if (text != propertyValue)
		{
			autoFolderSettingsProperties[propertyKey] = propertyValue;
			isDirty = true;
		}
	}

	private static string GetPropertyString(string pName, string pValue)
	{
		return string.Format(CultureInfo.InvariantCulture, "<Property Name=\"{0}\" Value=\"{1}\" />", new object[2] { pName, pValue });
	}
}
