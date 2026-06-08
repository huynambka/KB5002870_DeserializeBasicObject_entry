using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class EntityConstants
{
	public enum EntitiesInModelQuery
	{
		AllEntitiesInModel,
		OwnedEntitiesInModel,
		SharedEntitiesInModel
	}

	public const string DefaultActionPropertyName = "DefaultAction";

	public const string DoNotDetectConflictsPropertyName = "DoNotDetectConflicts";

	public const string AuditSuppressPropertyName = "Audit";

	public const string CanonicalNamePropertyName = "Title";

	public const string VersionFieldPropertyName = "__BdcLastModifiedTimestamp";

	public const string DisplaySearchResultRightsMaskPropertyName = "DisplaySearchResultRightsMask";

	public const string ClassPropertyName = "Class";

	public const string DisableReadBeforeOperation = "DisableReadBeforeOperation";

	public const string DisableOperationFolding = "DisableOperationFolding";

	public const string ColNameSerializedId = "BdcIdentity";

	internal const string SpGetEntityById = "proc_ar_GetEntityById";

	internal const string SpCreateEntity = "proc_ar_CreateEntity";

	internal const string SpUpdateEntityById = "proc_ar_UpdateEntityById";

	internal const string SpDeleteEntityById = "proc_ar_DeleteEntityById";

	internal const string SpSetDefaultAction = "proc_ar_SetDefaultAction";

	internal const string SpActivateEntity = "proc_ar_ActivateEntity";

	internal const string SpDeactivateEntity = "proc_ar_DeactivateEntity";

	internal const string SpBulkSwitchActiveEntity = "proc_ar_BulkSwitchActive";

	internal const string SpGetEntitiesForSystemWithCount = "proc_ar_GetEntitiesForSystemWithCount";

	internal const string SpGetEntitiesForAssociationAndRoleWithCount = "proc_ar_GetEntitiesForAssociationAndRoleWithCount";

	internal const string SpGetEntitiesLikeNameAndNamespace = "proc_ar_GetEntitiesLikeNameAndNamespace";

	internal const string SpGetEntityWithNameAndNamespace = "proc_ar_GetEntityWithNameAndNamespace";

	internal const string SpGetEntityWithNameAndNamespaceAndVersion = "proc_ar_GetEntityWithNameAndNamespaceAndVersion";

	internal const string SpGetEntitiesReferencedByModelId = "proc_ar_GetEntitiesReferencedByModelId";

	internal const string SpGetEntityNamesForAssociationAndRole = "proc_ar_GetEntityNamesForAssociationAndRole";

	internal const string ColNameEstimatedInstanceCount = "EstimatedInstanceCount";

	internal const string ColNameCacheUsage = "CacheUsage";

	internal const string ColNameErrorCode = "ErrorCode";

	internal const string ColNameContainingEntityName = "ContainingEntityName";

	internal const string ColNameContainingEntityNamespace = "ContainingEntityNamespace";

	internal const string ColNameContainingEntityVersion = "ContainingEntityVersion";

	internal const string ColNameContainingMethodName = "ContainingMethodName";

	internal const string ColNameContainingParameterName = "ContainingParameterName";

	internal const string ColNameContainingTypeDescriptorName = "ContainingTypeDescriptorName";

	internal const string ColNameContainingTypeDescriptorId = "ContainingTypeDescriptorId";

	internal const string ColNameContainingAssociationGroupName = "ContainingAssociationGroupName";

	internal const string ColNameTDIDReferenceName = "TDIDReferenceName";

	internal const string ColNameTDIDReferenceTypeName = "TDIDReferenceTypeName";

	internal const string ColNameTDIDEntityReferenceName = "TDIDEntityReferenceName";

	internal const string ColNameTDIDEntityReferenceNamespace = "TDIDEntityReferenceNamespace";

	internal const string ColNameTDAssociationReferenceName = "TDAssociationReferenceName";

	internal const string ColNameTDAssociationEntityReferenceName = "TDAssociationEntityReferenceName";

	internal const string ColNameTDAssociationEntityReferenceNamespace = "TDAssociationEntityReferenceNamespace";

	internal const string ColNameAGAssociationReferenceName = "AGAssociationReferenceName";

	internal const string ColNameAGAssociationEntityReferenceName = "AGAssociationEntityReferenceName";

	internal const string ColNameAGAssociationEntityReferenceNamespace = "AGAssociationEntityReferenceNamespace";

	internal const string ParamNameActiveOnly = "@ActiveOnly";

	internal const string ParamNameAssociationId = "@AssociationId";

	internal const string ParamNameEntityRole = "@EntityRole";

	internal const string ParamNameSystemId = "@SystemId";

	internal const string ParamNameModelId = "@ModelId";

	internal const string ParamNameMode = "@Mode";

	internal const string ParamNameNamespace = "@Namespace";

	internal const string ParamNameWildcardedName = "@WildcardedName";

	internal const string ParamNameWildcardedNamespace = "@WildcardedNamespace";

	internal const string ParamNameMajorVersion = "@MajorVersion";

	internal const string ParamNameMinorVersion = "@MinorVersion";

	internal const string ParamNameBuildVersion = "@BuildVersion";

	internal const string ParamNameRevisionVersion = "@RevisionVersion";

	internal const string ParamNameEstimatedInstanceCount = "@EstimatedInstanceCount";

	internal const string ParamNameCacheUsage = "@CacheUsage";

	internal const string ParamNameUniqueSessionId = "@UniqueSessionId";

	internal const string ParamNameEntityIdList = "@EntityIdList";

	internal const string ParamNameUpdatedEntityIdList = "@UpdatedEntityIdList";

	internal const string ParamNameValidateMode = "@Mode";

	internal const string ParamNameErrorEntityId = "@ErrorEntityId";

	internal const int MaxEntityCount = 5000;

	internal const int MaxEntitiesPerLobSystem = 500;

	internal const int MaxSourceEntitiesPerAssociation = 10;

	internal const int BoundReferencesExistToInactiveEntity = -1000;

	internal const int UnboundReferencesExistToActiveEntity = -1001;

	internal const int ActiveEntityAlreadyExists = -1002;

	internal const int UnboundIdentifierReferencesRemainAfterActivation = -1003;

	internal const int UnboundAssociationReferencesRemainAfterActivation = -1004;

	internal const int IdentifierSetsDifferDuringSwitchOrActivateEntityOperation = -1005;

	internal const int MultipleActiveEntitiesFound = -1006;

	internal const int NameChangeCollidesWithUnboundReference = -1007;

	internal const int UnboundAssociationGroupAssociationReferencesRemainAfterActivation = -1008;

	internal const int CannotActivateActiveEntity = -1009;

	internal const int CannotDeactivateInactiveEntity = -1010;

	internal const int DestinationNotFromContainingLobSystem = -1011;

	internal const int AssociationCardinalityMismatch = -1012;

	internal const int AssociationGroupSourceMismatch = -800;

	internal const int AssociationGroupNotOnCorrectEntityOrReverseSourceViolation = -801;

	internal const int AssociationGroupMoreThanOneAssociatorOrDisassociator = -802;

	internal const int AssociationGroupIdEnumeratorCountMismatch = -803;

	internal const int AssociationGroupInvalidReverse = -804;

	internal const int AssociationGroupAloneBulkNavigator = -805;

	internal const int AssociationReferenceInMultipleGroups = -806;

	internal const int ActivationError = -999;

	internal const string NotificationFormatSpecificFinderPropertyName = "NotificationDataFormatSpecificFinder";
}
