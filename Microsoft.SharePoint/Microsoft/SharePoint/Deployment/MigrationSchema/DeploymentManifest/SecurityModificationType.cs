using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001955 RID: 6485
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public enum SecurityModificationType
	{
		// Token: 0x0400A6F9 RID: 42745
		Add,
		// Token: 0x0400A6FA RID: 42746
		Delete,
		// Token: 0x0400A6FB RID: 42747
		Update,
		// Token: 0x0400A6FC RID: 42748
		MemberAdd,
		// Token: 0x0400A6FD RID: 42749
		MemberDelete,
		// Token: 0x0400A6FE RID: 42750
		RoleAdd,
		// Token: 0x0400A6FF RID: 42751
		RoleDelete,
		// Token: 0x0400A700 RID: 42752
		RoleUpdate,
		// Token: 0x0400A701 RID: 42753
		RoleAssignmentAdd,
		// Token: 0x0400A702 RID: 42754
		RoleAssignmentDelete,
		// Token: 0x0400A703 RID: 42755
		ScopeAdd,
		// Token: 0x0400A704 RID: 42756
		ScopeDelete
	}
}
