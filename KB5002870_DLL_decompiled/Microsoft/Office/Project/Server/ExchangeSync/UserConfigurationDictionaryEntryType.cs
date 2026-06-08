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
public class UserConfigurationDictionaryEntryType
{
	private UserConfigurationDictionaryObjectType dictionaryKeyField;

	private UserConfigurationDictionaryObjectType dictionaryValueField;

	public UserConfigurationDictionaryObjectType DictionaryKey
	{
		get
		{
			return dictionaryKeyField;
		}
		set
		{
			dictionaryKeyField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public UserConfigurationDictionaryObjectType DictionaryValue
	{
		get
		{
			return dictionaryValueField;
		}
		set
		{
			dictionaryValueField = value;
		}
	}
}
