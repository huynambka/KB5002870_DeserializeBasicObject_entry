using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001935 RID: 6453
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[Serializable]
	public enum SPEventReceiverSynchronization
	{
		// Token: 0x0400A5AB RID: 42411
		Default,
		// Token: 0x0400A5AC RID: 42412
		Synchronous,
		// Token: 0x0400A5AD RID: 42413
		Asynchronous
	}
}
