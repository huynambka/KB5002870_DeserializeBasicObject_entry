using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentRequirements;

[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-requirements-schema")]
public enum SPRequirementObjectType
{
	FeatureDefinition,
	WebTemplate,
	WebPart,
	Language
}
