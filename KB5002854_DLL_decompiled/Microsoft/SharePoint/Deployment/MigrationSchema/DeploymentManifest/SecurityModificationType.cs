using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest;

[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-manifest-schema")]
public enum SecurityModificationType
{
	Add,
	Delete,
	Update,
	MemberAdd,
	MemberDelete,
	RoleAdd,
	RoleDelete,
	RoleUpdate,
	RoleAssignmentAdd,
	RoleAssignmentDelete,
	ScopeAdd,
	ScopeDelete
}
