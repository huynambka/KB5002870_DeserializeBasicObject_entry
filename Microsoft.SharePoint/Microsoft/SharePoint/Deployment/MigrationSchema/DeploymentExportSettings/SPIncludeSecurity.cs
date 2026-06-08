using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentExportSettings
{
	// Token: 0x0200190C RID: 6412
	[XmlType(Namespace = "urn:deployment-exportsettings-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public enum SPIncludeSecurity
	{
		// Token: 0x0400A42C RID: 42028
		None,
		// Token: 0x0400A42D RID: 42029
		WssOnly,
		// Token: 0x0400A42E RID: 42030
		All
	}
}
