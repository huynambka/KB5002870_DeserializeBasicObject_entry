using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200193A RID: 6458
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[Serializable]
	public enum SPModerationStatusType
	{
		// Token: 0x0400A60B RID: 42507
		Approved,
		// Token: 0x0400A60C RID: 42508
		Denied,
		// Token: 0x0400A60D RID: 42509
		Pending,
		// Token: 0x0400A60E RID: 42510
		Draft,
		// Token: 0x0400A60F RID: 42511
		Scheduled
	}
}
