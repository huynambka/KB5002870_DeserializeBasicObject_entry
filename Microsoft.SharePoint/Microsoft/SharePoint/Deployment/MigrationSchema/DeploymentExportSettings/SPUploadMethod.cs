using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentExportSettings
{
	// Token: 0x0200190F RID: 6415
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-exportsettings-schema")]
	[Serializable]
	public enum SPUploadMethod
	{
		// Token: 0x0400A438 RID: 42040
		Network,
		// Token: 0x0400A439 RID: 42041
		ShipDisk
	}
}
