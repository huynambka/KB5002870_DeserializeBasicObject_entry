using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentLookupListMap;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-lookuplistmap-schema")]
public class SPLookupList
{
	private SPLookupItem[] lookupItemsField;

	private string idField;

	private string urlField;

	private bool includedField;

	private bool includedFieldSpecified;

	[XmlArrayItem("LookupItem", typeof(SPLookupItem), IsNullable = false)]
	public SPLookupItem[] LookupItems
	{
		get
		{
			return lookupItemsField;
		}
		set
		{
			lookupItemsField = value;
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

	[XmlAttribute]
	public string Url
	{
		get
		{
			return urlField;
		}
		set
		{
			urlField = value;
		}
	}

	[XmlAttribute]
	public bool Included
	{
		get
		{
			return includedField;
		}
		set
		{
			includedField = value;
		}
	}

	[XmlIgnore]
	public bool IncludedSpecified
	{
		get
		{
			return includedFieldSpecified;
		}
		set
		{
			includedFieldSpecified = value;
		}
	}
}
