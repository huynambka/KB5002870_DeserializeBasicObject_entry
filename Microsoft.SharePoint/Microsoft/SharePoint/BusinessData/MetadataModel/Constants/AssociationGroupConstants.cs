using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants
{
	// Token: 0x02003662 RID: 13922
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class AssociationGroupConstants
	{
		// Token: 0x0401A5CD RID: 107981
		internal const string SpGetAssociationGroupById = "proc_ar_GetAssociationGroupById";

		// Token: 0x0401A5CE RID: 107982
		internal const string SpGetAssociationGroupsForEntityId = "proc_ar_GetAssociationGroupsForEntityWithCount";

		// Token: 0x0401A5CF RID: 107983
		internal const string SpCreateAssociationGroup = "proc_ar_CreateAssociationGroup";

		// Token: 0x0401A5D0 RID: 107984
		internal const string SpUpdateAssociationGroupById = "proc_ar_UpdateAssociationGroupById";

		// Token: 0x0401A5D1 RID: 107985
		internal const string SpDeleteAssociationGroupById = "proc_ar_DeleteAssociationGroupById";

		// Token: 0x0401A5D2 RID: 107986
		internal const string SpGetAssociationReferencesForAssociationGroupWithCount = "proc_ar_GetAssociationReferencesForAssociationGroupWithCount";

		// Token: 0x0401A5D3 RID: 107987
		internal const string SpCreateAssociationReference = "proc_ar_CreateAssociationReference";

		// Token: 0x0401A5D4 RID: 107988
		internal const string SpDeleteAssociationReferenceById = "proc_ar_DeleteAssociationReferenceById";

		// Token: 0x0401A5D5 RID: 107989
		internal const string ColNameEntityId = "EntityId";

		// Token: 0x0401A5D6 RID: 107990
		internal const string ColNameIsReverse = "IsReverse";

		// Token: 0x0401A5D7 RID: 107991
		internal const string ColNameAssociationGroupId = "AssociationGroupId";

		// Token: 0x0401A5D8 RID: 107992
		internal const string ColNameAssociationId = "AssociationId";

		// Token: 0x0401A5D9 RID: 107993
		internal const string ColName_AssociationName = "_AssociationName";

		// Token: 0x0401A5DA RID: 107994
		internal const string ColName_AssociationEntityName = "_AssociationEntityName";

		// Token: 0x0401A5DB RID: 107995
		internal const string ColName_AssociationEntityNamespace = "_AssociationEntityNamespace";

		// Token: 0x0401A5DC RID: 107996
		internal const string ParamNameEntityId = "@EntityId";

		// Token: 0x0401A5DD RID: 107997
		internal const string ParamNameAssociationGroupId = "@AssociationGroupId";

		// Token: 0x0401A5DE RID: 107998
		internal const string ParamName_AssociationName = "@_AssociationName";

		// Token: 0x0401A5DF RID: 107999
		internal const string ParamName_AssociationEntityName = "@_AssociationEntityName";

		// Token: 0x0401A5E0 RID: 108000
		internal const string ParamName_AssociationEntityNamespace = "@_AssociationEntityNamespace";

		// Token: 0x0401A5E1 RID: 108001
		internal const string ParamNameIsReverse = "@IsReverse";

		// Token: 0x0401A5E2 RID: 108002
		internal const int MaxAssociationGroupCount = 15000;

		// Token: 0x0401A5E3 RID: 108003
		internal const int MaxAssociationGroupsPerEntity = 100;

		// Token: 0x0401A5E4 RID: 108004
		internal const int MaxAssociationReferencesPerAssociationGroup = 20;
	}
}
