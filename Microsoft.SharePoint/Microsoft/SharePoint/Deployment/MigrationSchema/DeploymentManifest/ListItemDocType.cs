using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200193B RID: 6459
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[Serializable]
	public enum ListItemDocType
	{
		// Token: 0x0400A611 RID: 42513
		File,
		// Token: 0x0400A612 RID: 42514
		Folder,
		// Token: 0x0400A613 RID: 42515
		Unknown
	}
}
