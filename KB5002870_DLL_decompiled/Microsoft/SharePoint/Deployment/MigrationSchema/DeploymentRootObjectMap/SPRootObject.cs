using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentRootObjectMap;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-rootobjectmap-schema")]
public class SPRootObject
{
	private string idField;

	private SPDeploymentObjectType typeField;

	private bool typeFieldSpecified;

	private string parentIdField;

	private string webUrlField;

	private string urlField;

	private bool isDependencyField;

	private bool isDependencyFieldSpecified;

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
	public string WebUrl
	{
		get
		{
			return webUrlField;
		}
		set
		{
			webUrlField = value;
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
	public bool IsDependency
	{
		get
		{
			return isDependencyField;
		}
		set
		{
			isDependencyField = value;
		}
	}

	[XmlIgnore]
	public bool IsDependencySpecified
	{
		get
		{
			return isDependencyFieldSpecified;
		}
		set
		{
			isDependencyFieldSpecified = value;
		}
	}
}
