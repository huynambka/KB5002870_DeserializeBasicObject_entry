using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentExportSettings
{
	// Token: 0x0200190B RID: 6411
	[XmlType(Namespace = "urn:deployment-exportsettings-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public enum SPIncludeDescendants
	{
		// Token: 0x0400A428 RID: 42024
		None,
		// Token: 0x0400A429 RID: 42025
		Content,
		// Token: 0x0400A42A RID: 42026
		All
	}
}
