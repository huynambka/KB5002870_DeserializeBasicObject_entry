using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentRootObjectMap;

[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-rootobjectmap-schema")]
public enum SPDeploymentObjectType
{
	Site,
	Web,
	Folder,
	List,
	ListItem,
	File
}
