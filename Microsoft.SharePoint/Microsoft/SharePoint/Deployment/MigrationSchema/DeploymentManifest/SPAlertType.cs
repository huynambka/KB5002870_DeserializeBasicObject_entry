using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200196F RID: 6511
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[Serializable]
	public enum SPAlertType
	{
		// Token: 0x0400A877 RID: 43127
		List,
		// Token: 0x0400A878 RID: 43128
		Item,
		// Token: 0x0400A879 RID: 43129
		Custom
	}
}
