using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants
{
	// Token: 0x02003664 RID: 13924
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class EntityConstants
	{
		// Token: 0x0401A5F2 RID: 108018
		public const string DefaultActionPropertyName = "DefaultAction";

		// Token: 0x0401A5F3 RID: 108019
		public const string DoNotDetectConflictsPropertyName = "DoNotDetectConflicts";

		// Token: 0x0401A5F4 RID: 108020
		public const string AuditSuppressPropertyName = "Audit";

		// Token: 0x0401A5F5 RID: 108021
		public const string CanonicalNamePropertyName = "Title";

		// Token: 0x0401A5F6 RID: 108022
		public const string VersionFieldPropertyName = "__BdcLastModifiedTimestamp";

		// Token: 0x0401A5F7 RID: 108023
		public const string DisplaySearchResultRightsMaskPropertyName = "DisplaySearchResultRightsMask";

		// Token: 0x0401A5F8 RID: 108024
		public const string ClassPropertyName = "Class";

		// Token: 0x0401A5F9 RID: 108025
		public const string DisableReadBeforeOperation = "DisableReadBeforeOperation";

		// Token: 0x0401A5FA RID: 108026
		public const string DisableOperationFolding = "DisableOperationFolding";

		// Token: 0x0401A5FB RID: 108027
		public const string ColNameSerializedId = "BdcIdentity";

		// Token: 0x0401A5FC RID: 108028
		internal const string SpGetEntityById = "proc_ar_GetEntityById";

		// Token: 0x0401A5FD RID: 108029
		internal const string SpCreateEntity = "proc_ar_CreateEntity";

		// Token: 0x0401A5FE RID: 108030
		internal const string SpUpdateEntityById = "proc_ar_UpdateEntityById";

		// Token: 0x0401A5FF RID: 108031
		internal const string SpDeleteEntityById = "proc_ar_DeleteEntityById";

		// Token: 0x0401A600 RID: 108032
		internal const string SpSetDefaultAction = "proc_ar_SetDefaultAction";

		// Token: 0x0401A601 RID: 108033
		internal const string SpActivateEntity = "proc_ar_ActivateEntity";

		// Token: 0x0401A602 RID: 108034
		internal const string SpDeactivateEntity = "proc_ar_DeactivateEntity";

		// Token: 0x0401A603 RID: 108035
		internal const string SpBulkSwitchActiveEntity = "proc_ar_BulkSwitchActive";

		// Token: 0x0401A604 RID: 108036
		internal const string SpGetEntitiesForSystemWithCount = "proc_ar_GetEntitiesForSystemWithCount";

		// Token: 0x0401A605 RID: 108037
		internal const string SpGetEntitiesForAssociationAndRoleWithCount = "proc_ar_GetEntitiesForAssociationAndRoleWithCount";

		// Token: 0x0401A606 RID: 108038
		internal const string SpGetEntitiesLikeNameAndNamespace = "proc_ar_GetEntitiesLikeNameAndNamespace";

		// Token: 0x0401A607 RID: 108039
		internal const string SpGetEntityWithNameAndNamespace = "proc_ar_GetEntityWithNameAndNamespace";

		// Token: 0x0401A608 RID: 108040
		internal const string SpGetEntityWithNameAndNamespaceAndVersion = "proc_ar_GetEntityWithNameAndNamespaceAndVersion";

		// Token: 0x0401A609 RID: 108041
		internal const string SpGetEntitiesReferencedByModelId = "proc_ar_GetEntitiesReferencedByModelId";

		// Token: 0x0401A60A RID: 108042
		internal const string SpGetEntityNamesForAssociationAndRole = "proc_ar_GetEntityNamesForAssociationAndRole";

		// Token: 0x0401A60B RID: 108043
		internal const string ColNameEstimatedInstanceCount = "EstimatedInstanceCount";

		// Token: 0x0401A60C RID: 108044
		internal const string ColNameCacheUsage = "CacheUsage";

		// Token: 0x0401A60D RID: 108045
		internal const string ColNameErrorCode = "ErrorCode";

		// Token: 0x0401A60E RID: 108046
		internal const string ColNameContainingEntityName = "ContainingEntityName";

		// Token: 0x0401A60F RID: 108047
		internal const string ColNameContainingEntityNamespace = "ContainingEntityNamespace";

		// Token: 0x0401A610 RID: 108048
		internal const string ColNameContainingEntityVersion = "ContainingEntityVersion";

		// Token: 0x0401A611 RID: 108049
		internal const string ColNameContainingMethodName = "ContainingMethodName";

		// Token: 0x0401A612 RID: 108050
		internal const string ColNameContainingParameterName = "ContainingParameterName";

		// Token: 0x0401A613 RID: 108051
		internal const string ColNameContainingTypeDescriptorName = "ContainingTypeDescriptorName";

		// Token: 0x0401A614 RID: 108052
		internal const string ColNameContainingTypeDescriptorId = "ContainingTypeDescriptorId";

		// Token: 0x0401A615 RID: 108053
		internal const string ColNameContainingAssociationGroupName = "ContainingAssociationGroupName";

		// Token: 0x0401A616 RID: 108054
		internal const string ColNameTDIDReferenceName = "TDIDReferenceName";

		// Token: 0x0401A617 RID: 108055
		internal const string ColNameTDIDReferenceTypeName = "TDIDReferenceTypeName";

		// Token: 0x0401A618 RID: 108056
		internal const string ColNameTDIDEntityReferenceName = "TDIDEntityReferenceName";

		// Token: 0x0401A619 RID: 108057
		internal const string ColNameTDIDEntityReferenceNamespace = "TDIDEntityReferenceNamespace";

		// Token: 0x0401A61A RID: 108058
		internal const string ColNameTDAssociationReferenceName = "TDAssociationReferenceName";

		// Token: 0x0401A61B RID: 108059
		internal const string ColNameTDAssociationEntityReferenceName = "TDAssociationEntityReferenceName";

		// Token: 0x0401A61C RID: 108060
		internal const string ColNameTDAssociationEntityReferenceNamespace = "TDAssociationEntityReferenceNamespace";

		// Token: 0x0401A61D RID: 108061
		internal const string ColNameAGAssociationReferenceName = "AGAssociationReferenceName";

		// Token: 0x0401A61E RID: 108062
		internal const string ColNameAGAssociationEntityReferenceName = "AGAssociationEntityReferenceName";

		// Token: 0x0401A61F RID: 108063
		internal const string ColNameAGAssociationEntityReferenceNamespace = "AGAssociationEntityReferenceNamespace";

		// Token: 0x0401A620 RID: 108064
		internal const string ParamNameActiveOnly = "@ActiveOnly";

		// Token: 0x0401A621 RID: 108065
		internal const string ParamNameAssociationId = "@AssociationId";

		// Token: 0x0401A622 RID: 108066
		internal const string ParamNameEntityRole = "@EntityRole";

		// Token: 0x0401A623 RID: 108067
		internal const string ParamNameSystemId = "@SystemId";

		// Token: 0x0401A624 RID: 108068
		internal const string ParamNameModelId = "@ModelId";

		// Token: 0x0401A625 RID: 108069
		internal const string ParamNameMode = "@Mode";

		// Token: 0x0401A626 RID: 108070
		internal const string ParamNameNamespace = "@Namespace";

		// Token: 0x0401A627 RID: 108071
		internal const string ParamNameWildcardedName = "@WildcardedName";

		// Token: 0x0401A628 RID: 108072
		internal const string ParamNameWildcardedNamespace = "@WildcardedNamespace";

		// Token: 0x0401A629 RID: 108073
		internal const string ParamNameMajorVersion = "@MajorVersion";

		// Token: 0x0401A62A RID: 108074
		internal const string ParamNameMinorVersion = "@MinorVersion";

		// Token: 0x0401A62B RID: 108075
		internal const string ParamNameBuildVersion = "@BuildVersion";

		// Token: 0x0401A62C RID: 108076
		internal const string ParamNameRevisionVersion = "@RevisionVersion";

		// Token: 0x0401A62D RID: 108077
		internal const string ParamNameEstimatedInstanceCount = "@EstimatedInstanceCount";

		// Token: 0x0401A62E RID: 108078
		internal const string ParamNameCacheUsage = "@CacheUsage";

		// Token: 0x0401A62F RID: 108079
		internal const string ParamNameUniqueSessionId = "@UniqueSessionId";

		// Token: 0x0401A630 RID: 108080
		internal const string ParamNameEntityIdList = "@EntityIdList";

		// Token: 0x0401A631 RID: 108081
		internal const string ParamNameUpdatedEntityIdList = "@UpdatedEntityIdList";

		// Token: 0x0401A632 RID: 108082
		internal const string ParamNameValidateMode = "@Mode";

		// Token: 0x0401A633 RID: 108083
		internal const string ParamNameErrorEntityId = "@ErrorEntityId";

		// Token: 0x0401A634 RID: 108084
		internal const int MaxEntityCount = 5000;

		// Token: 0x0401A635 RID: 108085
		internal const int MaxEntitiesPerLobSystem = 500;

		// Token: 0x0401A636 RID: 108086
		internal const int MaxSourceEntitiesPerAssociation = 10;

		// Token: 0x0401A637 RID: 108087
		internal const int BoundReferencesExistToInactiveEntity = -1000;

		// Token: 0x0401A638 RID: 108088
		internal const int UnboundReferencesExistToActiveEntity = -1001;

		// Token: 0x0401A639 RID: 108089
		internal const int ActiveEntityAlreadyExists = -1002;

		// Token: 0x0401A63A RID: 108090
		internal const int UnboundIdentifierReferencesRemainAfterActivation = -1003;

		// Token: 0x0401A63B RID: 108091
		internal const int UnboundAssociationReferencesRemainAfterActivation = -1004;

		// Token: 0x0401A63C RID: 108092
		internal const int IdentifierSetsDifferDuringSwitchOrActivateEntityOperation = -1005;

		// Token: 0x0401A63D RID: 108093
		internal const int MultipleActiveEntitiesFound = -1006;

		// Token: 0x0401A63E RID: 108094
		internal const int NameChangeCollidesWithUnboundReference = -1007;

		// Token: 0x0401A63F RID: 108095
		internal const int UnboundAssociationGroupAssociationReferencesRemainAfterActivation = -1008;

		// Token: 0x0401A640 RID: 108096
		internal const int CannotActivateActiveEntity = -1009;

		// Token: 0x0401A641 RID: 108097
		internal const int CannotDeactivateInactiveEntity = -1010;

		// Token: 0x0401A642 RID: 108098
		internal const int DestinationNotFromContainingLobSystem = -1011;

		// Token: 0x0401A643 RID: 108099
		internal const int AssociationCardinalityMismatch = -1012;

		// Token: 0x0401A644 RID: 108100
		internal const int AssociationGroupSourceMismatch = -800;

		// Token: 0x0401A645 RID: 108101
		internal const int AssociationGroupNotOnCorrectEntityOrReverseSourceViolation = -801;

		// Token: 0x0401A646 RID: 108102
		internal const int AssociationGroupMoreThanOneAssociatorOrDisassociator = -802;

		// Token: 0x0401A647 RID: 108103
		internal const int AssociationGroupIdEnumeratorCountMismatch = -803;

		// Token: 0x0401A648 RID: 108104
		internal const int AssociationGroupInvalidReverse = -804;

		// Token: 0x0401A649 RID: 108105
		internal const int AssociationGroupAloneBulkNavigator = -805;

		// Token: 0x0401A64A RID: 108106
		internal const int AssociationReferenceInMultipleGroups = -806;

		// Token: 0x0401A64B RID: 108107
		internal const int ActivationError = -999;

		// Token: 0x0401A64C RID: 108108
		internal const string NotificationFormatSpecificFinderPropertyName = "NotificationDataFormatSpecificFinder";

		// Token: 0x02003665 RID: 13925
		public enum EntitiesInModelQuery
		{
			// Token: 0x0401A64E RID: 108110
			AllEntitiesInModel,
			// Token: 0x0401A64F RID: 108111
			OwnedEntitiesInModel,
			// Token: 0x0401A650 RID: 108112
			SharedEntitiesInModel
		}
	}
}
