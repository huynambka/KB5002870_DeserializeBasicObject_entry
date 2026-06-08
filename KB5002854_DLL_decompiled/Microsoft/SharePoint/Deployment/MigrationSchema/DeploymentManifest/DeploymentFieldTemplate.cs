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
public class DeploymentFieldTemplate
{
	private SPField fieldField;

	private string idField;

	private string nameField;

	private string parentWebIdField;

	private string scopeField;

	private string descriptionField;

	private string groupField;

	private bool pushChangesToListField;

	private bool pushChangesToListFieldSpecified;

	public SPField Field
	{
		get
		{
			return fieldField;
		}
		set
		{
			fieldField = value;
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
	public string ParentWebId
	{
		get
		{
			return parentWebIdField;
		}
		set
		{
			parentWebIdField = value;
		}
	}

	[XmlAttribute]
	public string Scope
	{
		get
		{
			return scopeField;
		}
		set
		{
			scopeField = value;
		}
	}

	[XmlAttribute]
	public string Description
	{
		get
		{
			return descriptionField;
		}
		set
		{
			descriptionField = value;
		}
	}

	[XmlAttribute]
	public string Group
	{
		get
		{
			return groupField;
		}
		set
		{
			groupField = value;
		}
	}

	[XmlAttribute]
	public bool PushChangesToList
	{
		get
		{
			return pushChangesToListField;
		}
		set
		{
			pushChangesToListField = value;
		}
	}

	[XmlIgnore]
	public bool PushChangesToListSpecified
	{
		get
		{
			return pushChangesToListFieldSpecified;
		}
		set
		{
			pushChangesToListFieldSpecified = value;
		}
	}
}
