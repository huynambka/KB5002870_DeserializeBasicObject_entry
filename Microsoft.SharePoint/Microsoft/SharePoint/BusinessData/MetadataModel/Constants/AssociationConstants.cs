using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants
{
	// Token: 0x02003661 RID: 13921
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class AssociationConstants
	{
		// Token: 0x0401A5AF RID: 107951
		public const byte EntityRoleDestination = 1;

		// Token: 0x0401A5B0 RID: 107952
		public const byte EntityRoleSource = 0;

		// Token: 0x0401A5B1 RID: 107953
		internal const string SpGetAssociationById = "proc_ar_GetAssociationById";

		// Token: 0x0401A5B2 RID: 107954
		internal const string SpGetAssociationMembersInRoleWithCount = "proc_ar_GetAssociationMembersInRoleWithCount";

		// Token: 0x0401A5B3 RID: 107955
		internal const string SpGetAssociationsForEntityAndRoleWithCount = "proc_ar_GetAssociationsForEntityAndRoleWithCount";

		// Token: 0x0401A5B4 RID: 107956
		internal const string SpGetAssociationsForDataClassWithCount = "proc_ar_GetAssociationsForDataClassWithCount";

		// Token: 0x0401A5B5 RID: 107957
		internal const string SpGetAssociationsForMethodWithCount = "proc_ar_GetAssociationsForMethodWithCount";

		// Token: 0x0401A5B6 RID: 107958
		internal const string SpCreateAssociation = "proc_ar_CreateAssociation";

		// Token: 0x0401A5B7 RID: 107959
		internal const string SpUpdateAssociationById = "proc_ar_UpdateAssociationById";

		// Token: 0x0401A5B8 RID: 107960
		internal const string SpDeleteAssociationById = "proc_ar_DeleteAssociationById";

		// Token: 0x0401A5B9 RID: 107961
		internal const string ColNameEntityId = "EntityId";

		// Token: 0x0401A5BA RID: 107962
		internal const string ColName_EntityName = "_EntityName";

		// Token: 0x0401A5BB RID: 107963
		internal const string ColName_EntityNamespace = "_EntityNamespace";

		// Token: 0x0401A5BC RID: 107964
		internal const string ColNameId = "Id";

		// Token: 0x0401A5BD RID: 107965
		internal const string ColNameName = "Name";

		// Token: 0x0401A5BE RID: 107966
		internal const string ColNameIsCached = "IsCached";

		// Token: 0x0401A5BF RID: 107967
		internal const string ColNameMethodId = "MethodId";

		// Token: 0x0401A5C0 RID: 107968
		internal const string ColNameMethodInstanceType = "Type";

		// Token: 0x0401A5C1 RID: 107969
		internal const string ColNameReturnParameterId = "ReturnParameterId";

		// Token: 0x0401A5C2 RID: 107970
		internal const string ColNameAssociationGroupId = "AssociationGroupId";

		// Token: 0x0401A5C3 RID: 107971
		internal const string ParamNameAssociationId = "@AssociationId";

		// Token: 0x0401A5C4 RID: 107972
		internal const string ParamNameEntityRole = "@EntityRole";

		// Token: 0x0401A5C5 RID: 107973
		internal const string ParamNameSourceEntities = "@SourceEntities";

		// Token: 0x0401A5C6 RID: 107974
		internal const string ParamNameDestinationEntity = "@DestinationEntity";

		// Token: 0x0401A5C7 RID: 107975
		internal const string ParamNameDataClassId = "@ClassId";

		// Token: 0x0401A5C8 RID: 107976
		internal const string ParamNameEntityId = "@EntityId";

		// Token: 0x0401A5C9 RID: 107977
		internal const string ParamNameMethodId = "@MethodId";

		// Token: 0x0401A5CA RID: 107978
		internal const string ParamNameActiveOnly = "@ActiveOnly";

		// Token: 0x0401A5CB RID: 107979
		internal const int DuplicateSource = -300;

		// Token: 0x0401A5CC RID: 107980
		internal const int MaxAssociationCount = 30000;
	}
}
