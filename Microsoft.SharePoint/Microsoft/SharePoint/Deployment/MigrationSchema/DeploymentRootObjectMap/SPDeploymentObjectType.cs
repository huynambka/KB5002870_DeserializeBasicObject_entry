using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentRootObjectMap
{
	// Token: 0x0200197A RID: 6522
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-rootobjectmap-schema")]
	[Serializable]
	public enum SPDeploymentObjectType
	{
		// Token: 0x0400A8B9 RID: 43193
		Site,
		// Token: 0x0400A8BA RID: 43194
		Web,
		// Token: 0x0400A8BB RID: 43195
		Folder,
		// Token: 0x0400A8BC RID: 43196
		List,
		// Token: 0x0400A8BD RID: 43197
		ListItem,
		// Token: 0x0400A8BE RID: 43198
		File
	}
}
