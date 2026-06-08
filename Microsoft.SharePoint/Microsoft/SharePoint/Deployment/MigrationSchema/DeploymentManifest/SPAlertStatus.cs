using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001973 RID: 6515
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[Serializable]
	public enum SPAlertStatus
	{
		// Token: 0x0400A889 RID: 43145
		On,
		// Token: 0x0400A88A RID: 43146
		Off,
		// Token: 0x0400A88B RID: 43147
		Error
	}
}
