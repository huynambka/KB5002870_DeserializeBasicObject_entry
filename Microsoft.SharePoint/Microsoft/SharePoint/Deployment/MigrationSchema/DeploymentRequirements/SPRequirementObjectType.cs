using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentRequirements
{
	// Token: 0x02001977 RID: 6519
	[XmlType(Namespace = "urn:deployment-requirements-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public enum SPRequirementObjectType
	{
		// Token: 0x0400A8AB RID: 43179
		FeatureDefinition,
		// Token: 0x0400A8AC RID: 43180
		WebTemplate,
		// Token: 0x0400A8AD RID: 43181
		WebPart,
		// Token: 0x0400A8AE RID: 43182
		Language
	}
}
