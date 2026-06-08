using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentExportSettings
{
	// Token: 0x02001910 RID: 6416
	[XmlType(Namespace = "urn:deployment-exportsettings-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public enum SPSourceType
	{
		// Token: 0x0400A43B RID: 42043
		Undefined,
		// Token: 0x0400A43C RID: 42044
		FileShare,
		// Token: 0x0400A43D RID: 42045
		SharePoint,
		// Token: 0x0400A43E RID: 42046
		Other
	}
}
