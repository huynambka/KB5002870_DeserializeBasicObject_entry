using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001964 RID: 6500
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public enum DefaultItemOpen
	{
		// Token: 0x0400A7CD RID: 42957
		Browser,
		// Token: 0x0400A7CE RID: 42958
		PreferClient
	}
}
