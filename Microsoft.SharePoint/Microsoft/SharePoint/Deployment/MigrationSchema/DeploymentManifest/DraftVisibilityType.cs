using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001963 RID: 6499
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public enum DraftVisibilityType
	{
		// Token: 0x0400A7C9 RID: 42953
		Reader,
		// Token: 0x0400A7CA RID: 42954
		Author,
		// Token: 0x0400A7CB RID: 42955
		Approver
	}
}
