using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class UserConfigurationType
{
	private UserConfigurationNameType userConfigurationNameField;

	private ItemIdType itemIdField;

	private UserConfigurationDictionaryEntryType[] dictionaryField;

	private byte[] xmlDataField;

	private byte[] binaryDataField;

	public UserConfigurationNameType UserConfigurationName
	{
		get
		{
			return userConfigurationNameField;
		}
		set
		{
			userConfigurationNameField = value;
		}
	}

	public ItemIdType ItemId
	{
		get
		{
			return itemIdField;
		}
		set
		{
			itemIdField = value;
		}
	}

	[XmlArrayItem("DictionaryEntry", IsNullable = false)]
	public UserConfigurationDictionaryEntryType[] Dictionary
	{
		get
		{
			return dictionaryField;
		}
		set
		{
			dictionaryField = value;
		}
	}

	[XmlElement(DataType = "base64Binary")]
	public byte[] XmlData
	{
		get
		{
			return xmlDataField;
		}
		set
		{
			xmlDataField = value;
		}
	}

	[XmlElement(DataType = "base64Binary")]
	public byte[] BinaryData
	{
		get
		{
			return binaryDataField;
		}
		set
		{
			binaryDataField = value;
		}
	}
}
