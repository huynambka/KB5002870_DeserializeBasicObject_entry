using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentExportSettings
{
	// Token: 0x0200190E RID: 6414
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-exportsettings-schema")]
	[Serializable]
	public enum SPExportMethodType
	{
		// Token: 0x0400A435 RID: 42037
		ExportAll,
		// Token: 0x0400A436 RID: 42038
		ExportChanges
	}
}
