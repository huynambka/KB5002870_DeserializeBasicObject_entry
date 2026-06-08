using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001970 RID: 6512
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[Serializable]
	public enum SPAlertEventType
	{
		// Token: 0x0400A87B RID: 43131
		Add,
		// Token: 0x0400A87C RID: 43132
		Modify,
		// Token: 0x0400A87D RID: 43133
		Delete,
		// Token: 0x0400A87E RID: 43134
		Discussion,
		// Token: 0x0400A87F RID: 43135
		All
	}
}
