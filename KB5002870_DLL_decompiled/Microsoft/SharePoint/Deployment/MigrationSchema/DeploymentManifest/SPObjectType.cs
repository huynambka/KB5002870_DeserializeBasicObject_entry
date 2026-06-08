using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest;

[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-manifest-schema")]
public enum SPObjectType
{
	SPSite,
	SPWeb,
	SPList,
	SPDocumentLibrary,
	SPPictureLibrary,
	SPListItem,
	SPFolder,
	SPFile,
	SPContentType,
	SPWebTemplate,
	SPModule,
	SPDocumentTemplate,
	SPListTemplate,
	DeploymentWebStructure,
	DeploymentUserX,
	DeploymentGroupX,
	DeploymentRoles,
	DeploymentRoleX,
	DeploymentRoleAssignments,
	DeploymentRoleAssignmentX,
	DeploymentFieldTemplate,
	SPFeature,
	SPAlert
}
