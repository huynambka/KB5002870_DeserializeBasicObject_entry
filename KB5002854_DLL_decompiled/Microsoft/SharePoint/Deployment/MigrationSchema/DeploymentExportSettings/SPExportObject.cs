using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentExportSettings;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-exportsettings-schema")]
public class SPExportObject
{
	private string idField;

	private SPDeploymentObjectType typeField;

	private bool typeFieldSpecified;

	private string parentIdField;

	private string urlField;

	private bool excludeChildrenField;

	private bool excludeChildrenFieldSpecified;

	private SPIncludeDescendants includeDescendantsField;

	private bool includeDescendantsFieldSpecified;

	private string exportChangeTokenField;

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
	public SPDeploymentObjectType Type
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

	[XmlIgnore]
	public bool TypeSpecified
	{
		get
		{
			return typeFieldSpecified;
		}
		set
		{
			typeFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string ParentId
	{
		get
		{
			return parentIdField;
		}
		set
		{
			parentIdField = value;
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
	public bool ExcludeChildren
	{
		get
		{
			return excludeChildrenField;
		}
		set
		{
			excludeChildrenField = value;
		}
	}

	[XmlIgnore]
	public bool ExcludeChildrenSpecified
	{
		get
		{
			return excludeChildrenFieldSpecified;
		}
		set
		{
			excludeChildrenFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public SPIncludeDescendants IncludeDescendants
	{
		get
		{
			return includeDescendantsField;
		}
		set
		{
			includeDescendantsField = value;
		}
	}

	[XmlIgnore]
	public bool IncludeDescendantsSpecified
	{
		get
		{
			return includeDescendantsFieldSpecified;
		}
		set
		{
			includeDescendantsFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string ExportChangeToken
	{
		get
		{
			return exportChangeTokenField;
		}
		set
		{
			exportChangeTokenField = value;
		}
	}
}
