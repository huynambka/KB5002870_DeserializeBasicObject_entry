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
public class DeploymentAssignment
{
	private string roleIdField;

	private string principalIdField;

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
	public string PrincipalId
	{
		get
		{
			return principalIdField;
		}
		set
		{
			principalIdField = value;
		}
	}
}
