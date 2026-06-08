using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200196C RID: 6508
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public enum AnonymousState
	{
		// Token: 0x0400A86D RID: 43117
		Disabled,
		// Token: 0x0400A86E RID: 43118
		Enabled,
		// Token: 0x0400A86F RID: 43119
		On
	}
}
