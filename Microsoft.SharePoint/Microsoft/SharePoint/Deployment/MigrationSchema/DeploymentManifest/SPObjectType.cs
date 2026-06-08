using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001974 RID: 6516
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[Serializable]
	public enum SPObjectType
	{
		// Token: 0x0400A88D RID: 43149
		SPSite,
		// Token: 0x0400A88E RID: 43150
		SPWeb,
		// Token: 0x0400A88F RID: 43151
		SPList,
		// Token: 0x0400A890 RID: 43152
		SPDocumentLibrary,
		// Token: 0x0400A891 RID: 43153
		SPPictureLibrary,
		// Token: 0x0400A892 RID: 43154
		SPListItem,
		// Token: 0x0400A893 RID: 43155
		SPFolder,
		// Token: 0x0400A894 RID: 43156
		SPFile,
		// Token: 0x0400A895 RID: 43157
		SPContentType,
		// Token: 0x0400A896 RID: 43158
		SPWebTemplate,
		// Token: 0x0400A897 RID: 43159
		SPModule,
		// Token: 0x0400A898 RID: 43160
		SPDocumentTemplate,
		// Token: 0x0400A899 RID: 43161
		SPListTemplate,
		// Token: 0x0400A89A RID: 43162
		DeploymentWebStructure,
		// Token: 0x0400A89B RID: 43163
		DeploymentUserX,
		// Token: 0x0400A89C RID: 43164
		DeploymentGroupX,
		// Token: 0x0400A89D RID: 43165
		DeploymentRoles,
		// Token: 0x0400A89E RID: 43166
		DeploymentRoleX,
		// Token: 0x0400A89F RID: 43167
		DeploymentRoleAssignments,
		// Token: 0x0400A8A0 RID: 43168
		DeploymentRoleAssignmentX,
		// Token: 0x0400A8A1 RID: 43169
		DeploymentFieldTemplate,
		// Token: 0x0400A8A2 RID: 43170
		SPFeature,
		// Token: 0x0400A8A3 RID: 43171
		SPAlert
	}
}
