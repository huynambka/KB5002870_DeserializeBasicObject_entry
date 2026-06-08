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
public class DeploymentRole
{
	private string roleIdField;

	private string titleField;

	private string descriptionField;

	private string permMaskField;

	private bool hiddenField;

	private string roleOrderField;

	private string typeField;

	[XmlAttribute]
	public string RoleId
	{
		get
		{
			return roleIdField;
		}
		set
		{
			roleIdField = value;
		}
	}

	[XmlAttribute]
	public string Title
	{
		get
		{
			return titleField;
		}
		set
		{
			titleField = value;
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
	public string PermMask
	{
		get
		{
			return permMaskField;
		}
		set
		{
			permMaskField = value;
		}
	}

	[XmlAttribute]
	public bool Hidden
	{
		get
		{
			return hiddenField;
		}
		set
		{
			hiddenField = value;
		}
	}

	[XmlAttribute]
	public string RoleOrder
	{
		get
		{
			return roleOrderField;
		}
		set
		{
			roleOrderField = value;
		}
	}

	[XmlAttribute]
	public string Type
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
}
