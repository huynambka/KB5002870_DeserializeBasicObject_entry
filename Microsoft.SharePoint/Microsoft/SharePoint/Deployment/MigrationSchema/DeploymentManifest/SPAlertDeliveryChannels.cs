using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001972 RID: 6514
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public enum SPAlertDeliveryChannels
	{
		// Token: 0x0400A885 RID: 43141
		Email,
		// Token: 0x0400A886 RID: 43142
		Sms,
		// Token: 0x0400A887 RID: 43143
		Wns
	}
}
