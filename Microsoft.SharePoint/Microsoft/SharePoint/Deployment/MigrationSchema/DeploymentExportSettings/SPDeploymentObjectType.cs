using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentExportSettings
{
	// Token: 0x0200190A RID: 6410
	[XmlType(Namespace = "urn:deployment-exportsettings-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public enum SPDeploymentObjectType
	{
		// Token: 0x0400A421 RID: 42017
		Site,
		// Token: 0x0400A422 RID: 42018
		Web,
		// Token: 0x0400A423 RID: 42019
		Folder,
		// Token: 0x0400A424 RID: 42020
		List,
		// Token: 0x0400A425 RID: 42021
		ListItem,
		// Token: 0x0400A426 RID: 42022
		File
	}
}
