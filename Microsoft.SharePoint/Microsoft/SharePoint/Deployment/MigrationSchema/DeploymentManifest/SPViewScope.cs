using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001922 RID: 6434
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public enum SPViewScope
	{
		// Token: 0x0400A4E8 RID: 42216
		Default,
		// Token: 0x0400A4E9 RID: 42217
		Recursive,
		// Token: 0x0400A4EA RID: 42218
		RecursiveAll,
		// Token: 0x0400A4EB RID: 42219
		FilesOnly
	}
}
