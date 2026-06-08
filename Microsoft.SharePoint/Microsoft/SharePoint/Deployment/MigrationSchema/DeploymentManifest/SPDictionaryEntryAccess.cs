using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001931 RID: 6449
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public enum SPDictionaryEntryAccess
	{
		// Token: 0x0400A58D RID: 42381
		ReadOnly,
		// Token: 0x0400A58E RID: 42382
		ReadWrite
	}
}
