using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001971 RID: 6513
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public enum SPAlertFrequency
	{
		// Token: 0x0400A881 RID: 43137
		Immediate,
		// Token: 0x0400A882 RID: 43138
		Daily,
		// Token: 0x0400A883 RID: 43139
		Weekly
	}
}
