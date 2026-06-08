using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest;

[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-manifest-schema")]
public enum SPBaseType
{
	UnspecifiedBaseType,
	GenericList,
	DocumentLibrary,
	Unused,
	DiscussionBoard,
	Survey,
	Issue
}
