using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentUserGroupMap;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-usergroupmap-schema")]
public class DeploymentGroupMember
{
	private string userIdField;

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
}
