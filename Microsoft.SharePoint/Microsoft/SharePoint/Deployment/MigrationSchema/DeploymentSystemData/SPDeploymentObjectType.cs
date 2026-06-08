using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentSystemData
{
	// Token: 0x0200197F RID: 6527
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-systemdata-schema")]
	[Serializable]
	public enum SPDeploymentObjectType
	{
		// Token: 0x0400A8CF RID: 43215
		Site,
		// Token: 0x0400A8D0 RID: 43216
		Web,
		// Token: 0x0400A8D1 RID: 43217
		Folder,
		// Token: 0x0400A8D2 RID: 43218
		List,
		// Token: 0x0400A8D3 RID: 43219
		ListItem,
		// Token: 0x0400A8D4 RID: 43220
		File
	}
}
