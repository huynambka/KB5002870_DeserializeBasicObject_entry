using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentExportSettings;

[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-exportsettings-schema")]
public enum SPIncludeVersions
{
	LastMajor,
	CurrentVersion,
	LastMajorAndMinor,
	All
}
