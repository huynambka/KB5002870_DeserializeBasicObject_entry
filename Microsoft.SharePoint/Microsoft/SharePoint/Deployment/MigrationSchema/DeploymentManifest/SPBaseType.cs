using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001962 RID: 6498
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public enum SPBaseType
	{
		// Token: 0x0400A7C1 RID: 42945
		UnspecifiedBaseType,
		// Token: 0x0400A7C2 RID: 42946
		GenericList,
		// Token: 0x0400A7C3 RID: 42947
		DocumentLibrary,
		// Token: 0x0400A7C4 RID: 42948
		Unused,
		// Token: 0x0400A7C5 RID: 42949
		DiscussionBoard,
		// Token: 0x0400A7C6 RID: 42950
		Survey,
		// Token: 0x0400A7C7 RID: 42951
		Issue
	}
}
