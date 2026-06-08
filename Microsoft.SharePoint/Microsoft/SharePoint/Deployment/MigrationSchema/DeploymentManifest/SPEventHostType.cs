using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001934 RID: 6452
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[Serializable]
	public enum SPEventHostType
	{
		// Token: 0x0400A5A4 RID: 42404
		Site,
		// Token: 0x0400A5A5 RID: 42405
		Web,
		// Token: 0x0400A5A6 RID: 42406
		List,
		// Token: 0x0400A5A7 RID: 42407
		ListItem,
		// Token: 0x0400A5A8 RID: 42408
		ContentType,
		// Token: 0x0400A5A9 RID: 42409
		Feature
	}
}
