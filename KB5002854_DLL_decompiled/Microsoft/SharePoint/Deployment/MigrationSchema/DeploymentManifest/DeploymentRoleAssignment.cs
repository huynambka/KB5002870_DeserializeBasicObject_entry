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
public class DeploymentRoleAssignment
{
	private DeploymentAssignment[] assignmentField;

	private string scopeIdField;

	private string roleDefWebIdField;

	private string roleDefWebUrlField;

	private string objectIdField;

	private string objectTypeField;

	private string objectUrlField;

	private string anonymousPermMaskField;

	[XmlElement("Assignment")]
	public DeploymentAssignment[] Assignment
	{
		get
		{
			return assignmentField;
		}
		set
		{
			assignmentField = value;
		}
	}

	[XmlAttribute]
	public string ScopeId
	{
		get
		{
			return scopeIdField;
		}
		set
		{
			scopeIdField = value;
		}
	}

	[XmlAttribute]
	public string RoleDefWebId
	{
		get
		{
			return roleDefWebIdField;
		}
		set
		{
			roleDefWebIdField = value;
		}
	}

	[XmlAttribute]
	public string RoleDefWebUrl
	{
		get
		{
			return roleDefWebUrlField;
		}
		set
		{
			roleDefWebUrlField = value;
		}
	}

	[XmlAttribute]
	public string ObjectId
	{
		get
		{
			return objectIdField;
		}
		set
		{
			objectIdField = value;
		}
	}

	[XmlAttribute]
	public string ObjectType
	{
		get
		{
			return objectTypeField;
		}
		set
		{
			objectTypeField = value;
		}
	}

	[XmlAttribute]
	public string ObjectUrl
	{
		get
		{
			return objectUrlField;
		}
		set
		{
			objectUrlField = value;
		}
	}

	[XmlAttribute]
	public string AnonymousPermMask
	{
		get
		{
			return anonymousPermMaskField;
		}
		set
		{
			anonymousPermMaskField = value;
		}
	}
}
