using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200196D RID: 6509
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public enum WebASPXPageIndexMode
	{
		// Token: 0x0400A871 RID: 43121
		Automatic,
		// Token: 0x0400A872 RID: 43122
		Always,
		// Token: 0x0400A873 RID: 43123
		Never
	}
}
