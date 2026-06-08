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
public class DeploymentRoleX
{
	private SecurityModificationType operationField;

	private string operationCodeField;

	private string webIdField;

	private string webUrlField;

	private string roleIdField;

	private string titleField;

	private string descriptionField;

	private string permMaskField;

	private bool hiddenField;

	private bool hiddenFieldSpecified;

	private string roleOrderField;

	private string typeField;

	private string userIdField;

	private string userLoginField;

	[XmlAttribute]
	public SecurityModificationType Operation
	{
		get
		{
			return operationField;
		}
		set
		{
			operationField = value;
		}
	}

	[XmlAttribute]
	public string OperationCode
	{
		get
		{
			return operationCodeField;
		}
		set
		{
			operationCodeField = value;
		}
	}

	[XmlAttribute]
	public string WebId
	{
		get
		{
			return webIdField;
		}
		set
		{
			webIdField = value;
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

	[XmlIgnore]
	public bool HiddenSpecified
	{
		get
		{
			return hiddenFieldSpecified;
		}
		set
		{
			hiddenFieldSpecified = value;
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

	[XmlAttribute]
	public string UserId
	{
		get
		{
			return userIdField;
		}
		set
		{
			userIdField = value;
		}
	}

	[XmlAttribute]
	public string UserLogin
	{
		get
		{
			return userLoginField;
		}
		set
		{
			userLoginField = value;
		}
	}
}
