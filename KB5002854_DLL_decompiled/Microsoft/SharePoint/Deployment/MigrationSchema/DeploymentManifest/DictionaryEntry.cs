using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-manifest-schema")]
public class DictionaryEntry
{
	private string nameField;

	private string valueField;

	private string value2Field;

	private string idField;

	private SPDictionaryEntryValueType typeField;

	private SPDictionaryEntryAccess accessField;

	private bool noFixupField;

	private bool noFixupFieldSpecified;

	[XmlAttribute]
	public string Name
	{
		get
		{
			return nameField;
		}
		set
		{
			nameField = value;
		}
	}

	[XmlAttribute]
	public string Value
	{
		get
		{
			return valueField;
		}
		set
		{
			valueField = value;
		}
	}

	[XmlAttribute]
	public string Value2
	{
		get
		{
			return value2Field;
		}
		set
		{
			value2Field = value;
		}
	}

	[XmlAttribute]
	public string Id
	{
		get
		{
			return idField;
		}
		set
		{
			idField = value;
		}
	}

	[DefaultValue(SPDictionaryEntryValueType.String)]
	[XmlAttribute]
	public SPDictionaryEntryValueType Type
	{
		get
		{
			return typeField;
		}
		set
		{
			typeField = value;
		}
	}

	[DefaultValue(SPDictionaryEntryAccess.ReadWrite)]
	[XmlAttribute]
	public SPDictionaryEntryAccess Access
	{
		get
		{
			return accessField;
		}
		set
		{
			accessField = value;
		}
	}

	[XmlAttribute]
	public bool NoFixup
	{
		get
		{
			return noFixupField;
		}
		set
		{
			noFixupField = value;
		}
	}

	[XmlIgnore]
	public bool NoFixupSpecified
	{
		get
		{
			return noFixupFieldSpecified;
		}
		set
		{
			noFixupFieldSpecified = value;
		}
	}

	public DictionaryEntry()
	{
		typeField = SPDictionaryEntryValueType.String;
		accessField = SPDictionaryEntryAccess.ReadWrite;
	}
}
