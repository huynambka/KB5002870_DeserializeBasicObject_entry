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
[XmlRoot("UserGroupMap", Namespace = "urn:deployment-usergroupmap-schema", IsNullable = false)]
[XmlType(Namespace = "urn:deployment-usergroupmap-schema")]
public class DeploymentUserGroupMap
{
	private DeploymentUser[] usersField;

	private DeploymentGroup[] groupsField;

	[XmlArrayItem("User", IsNullable = false)]
	public DeploymentUser[] Users
	{
		get
		{
			return usersField;
		}
		set
		{
			usersField = value;
		}
	}

	[XmlArrayItem("Group", IsNullable = false)]
	public DeploymentGroup[] Groups
	{
		get
		{
			return groupsField;
		}
		set
		{
			groupsField = value;
		}
	}
}
