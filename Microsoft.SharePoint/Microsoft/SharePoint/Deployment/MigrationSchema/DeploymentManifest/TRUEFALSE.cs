using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001920 RID: 6432
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public enum TRUEFALSE
	{
		// Token: 0x0400A4BB RID: 42171
		TRUE,
		// Token: 0x0400A4BC RID: 42172
		FALSE,
		// Token: 0x0400A4BD RID: 42173
		@true,
		// Token: 0x0400A4BE RID: 42174
		@false
	}
}
