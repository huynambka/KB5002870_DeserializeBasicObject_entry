using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class MetadataObjectConstants
{
	[Flags]
	internal enum CacheLineSelector : long
	{
		None = 0L,
		LobSystemObjectCache = 1L,
		LobSystemInstanceObjectCache = 2L,
		DataClassObjectCache = 4L,
		EntityObjectCache = 8L,
		IdentifierObjectCache = 0x10L,
		MethodObjectCache = 0x20L,
		MethodInstanceObjectCache = 0x40L,
		FilterDescriptorObjectCache = 0x80L,
		ParameterObjectCache = 0x100L,
		TypeDescriptorObjectCache = 0x200L,
		ActionObjectCache = 0x400L,
		ActionParameterObjectCache = 0x800L,
		AssociationObjectCache = 0x1000L,
		AssociationGroupObjectCache = 0x8000L,
		DatabaseBackedMetadataCatalogCache = 0x10000L,
		AllObjectCaches = 0x9FFFL,
		LobSystemRelationshipCache = 0x100000L,
		LobSystemInstanceRelationshipCache = 0x200000L,
		DataClassRelationshipCache = 0x400000L,
		EntityRelationshipCache = 0x800000L,
		IdentifierRelationshipCache = 0x1000000L,
		MethodRelationshipCache = 0x2000000L,
		MethodInstanceRelationshipCache = 0x4000000L,
		FilterDescriptorRelationshipCache = 0x8000000L,
		ParameterRelationshipCache = 0x10000000L,
		TypeDescriptorRelationshipCache = 0x20000000L,
		ActionRelationshipCache = 0x40000000L,
		ActionParameterRelationshipCache = 0x80000000L,
		AssociationRelationshipCache = 0x100000000L,
		AssociationGroupRelationshipCache = 0x200000000L,
		MetadataObjectRelationshipCache = 0x400000000L,
		AccessControlledMetadataObjectRelationshipCache = 0x800000000L,
		AllRelationshipCaches = 0xFFFF00000L,
		AllCaches = 0xFFFF09FFFL
	}

	internal enum MetadataObjectType
	{
		Unknown = -1,
		Action = 1,
		ActionParameter = 2,
		ApplicationRegistry = 3,
		AssociationGroup = 5,
		DataClass = 8,
		FilterDescriptor = 10,
		Identifier = 11,
		Method = 12,
		MethodInstance = 13,
		Model = 14,
		Parameter = 15,
		LobSystem = 16,
		LobSystemInstance = 17,
		TypeDescriptor = 18
	}

	internal const string SpGetTypeById = "proc_ar_GetTypeById";

	internal const string SpGetLocalizedNamesForMetadataObject = "proc_ar_GetAllLocalizedNamesForMetadataObjectWithCount";

	internal const string SpGetMergedLocalizedNamesForMetadataObject = "proc_ar_GetAllMergedLocalizedNamesForMetadataObjectWithCount";

	internal const string SpDeleteLocalizedNameForMetadataObjectByLCID = "proc_ar_DeleteLocalizedNameForMetadataObjectByLCID";

	internal const string SpDeleteLocalizedNamesByMetadataObjectId = "proc_ar_DeleteLocalizedNamesByMetadataObjectId";

	internal const string SpAddOrInsertLocalizedNameForMetadataObjectId = "proc_ar_AddOrInsertLocalizedNameForMetadataObjectId";

	internal const string SpGetPropertiesByMetadataObjectId = "proc_ar_GetPropertiesForMetadataObject";

	internal const string SpGetMergedPropertiesByMetadataObjectId = "proc_ar_GetMergedPropertiesForMetadataObject";

	internal const string SpDeletePropertiesById = "proc_ar_DeletePropertiesById";

	internal const string SpAddOrInsertPropertyForMetadataObjectId = "proc_ar_AddOrInsertPropertyForMetadataObjectId";

	internal const string SpDeletePropertyForMetadataObjectId = "proc_ar_DeletePropertyForMetadataObjectId";

	internal const string SpNoteImportProgress = "proc_ar_UpdateProgress";

	internal const string SpBumpCacheInvalidationCounters = "proc_ar_BumpCacheInvalidationCounters";

	internal const string SpGetAllPartitionIds = "proc_ar_GetAllPartitionIds";

	internal const string SPGetAllSlicesForMetadataObjectId = "proc_ar_GetAllSlicesForMetadataObjectId";

	internal const string ColNameId = "Id";

	internal const string ColNameName = "Name";

	internal const string ColNameIsCached = "IsCached";

	internal const string ColNameVersion = "Version";

	internal const string ColNamePartitionId = "PartitionId";

	internal const string ColNameLocalizedName = "LocalizedName";

	internal const string ColNameLcid = "LCID";

	internal const string ColNameValue = "Value";

	internal const string ColNameSettingId = "SettingId";

	internal const string ColNameProgress = "Progress";

	internal const string ParamNameId = "@Id";

	internal const string ParamNameMetadataObjectId = "@MetadataObjectId";

	internal const string ParamNameName = "@Name";

	internal const string ParamNameIsCached = "@IsCached";

	internal const string ParamNameVersion = "@Version";

	internal const string ParamNamePartitionId = "@PartitionId";

	internal const string ParamNameErrorCode = "@ErrorCode";

	internal const string ParamNameCreatedId = "@CreatedId";

	internal const string ParamNameLcid = "@LCID";

	internal const string ParamNameLocalizedName = "@LocalizedName";

	internal const string ParamNameSettingId = "@SettingId";

	internal const string ParamNameValue = "@Value";

	internal const string ParamNameCacheLineSelector = "@CacheLines";

	internal const string ParamNameJobId = "@JobKey";

	internal const string ParamNameProgress = "@Progress";

	internal const int AllIsWell = 0;

	internal const int DuplicateDataFound = -1;

	internal const int ObjectNotFound = -2;

	internal const int LimitedExceeded = -3;

	internal const int InvalidField = -4;

	internal const int UndeletedChildFound = -5;

	internal const int ConcurrencyViolation = -6;

	internal const int CannotAlterMetadataOfAnActiveEntity = -7;

	internal const int StoredProcedureLockRequestTimeout = -8;

	internal const int StoredProcedureDeadlockOrLockCancel = -1100;

	internal const int MaxLocalizedNameCount = 100;

	internal const int MaxPropertyCount = 50;

	internal static CultureInfo MetadataObjectNameCultureInfo = new CultureInfo("en");
}
