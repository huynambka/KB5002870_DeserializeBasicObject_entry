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
public class SPLookupItem
{
	private string idField;

	private string docIdField;

	private string urlField;

	private bool includedField;

	private bool includedFieldSpecified;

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
	public string DocId
	{
		get
		{
			return docIdField;
		}
		set
		{
			docIdField = value;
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
