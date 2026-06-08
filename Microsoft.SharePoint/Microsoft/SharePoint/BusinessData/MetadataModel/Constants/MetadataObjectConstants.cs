using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants
{
	// Token: 0x0200366E RID: 13934
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class MetadataObjectConstants
	{
		// Token: 0x0401A70C RID: 108300
		internal const string SpGetTypeById = "proc_ar_GetTypeById";

		// Token: 0x0401A70D RID: 108301
		internal const string SpGetLocalizedNamesForMetadataObject = "proc_ar_GetAllLocalizedNamesForMetadataObjectWithCount";

		// Token: 0x0401A70E RID: 108302
		internal const string SpGetMergedLocalizedNamesForMetadataObject = "proc_ar_GetAllMergedLocalizedNamesForMetadataObjectWithCount";

		// Token: 0x0401A70F RID: 108303
		internal const string SpDeleteLocalizedNameForMetadataObjectByLCID = "proc_ar_DeleteLocalizedNameForMetadataObjectByLCID";

		// Token: 0x0401A710 RID: 108304
		internal const string SpDeleteLocalizedNamesByMetadataObjectId = "proc_ar_DeleteLocalizedNamesByMetadataObjectId";

		// Token: 0x0401A711 RID: 108305
		internal const string SpAddOrInsertLocalizedNameForMetadataObjectId = "proc_ar_AddOrInsertLocalizedNameForMetadataObjectId";

		// Token: 0x0401A712 RID: 108306
		internal const string SpGetPropertiesByMetadataObjectId = "proc_ar_GetPropertiesForMetadataObject";

		// Token: 0x0401A713 RID: 108307
		internal const string SpGetMergedPropertiesByMetadataObjectId = "proc_ar_GetMergedPropertiesForMetadataObject";

		// Token: 0x0401A714 RID: 108308
		internal const string SpDeletePropertiesById = "proc_ar_DeletePropertiesById";

		// Token: 0x0401A715 RID: 108309
		internal const string SpAddOrInsertPropertyForMetadataObjectId = "proc_ar_AddOrInsertPropertyForMetadataObjectId";

		// Token: 0x0401A716 RID: 108310
		internal const string SpDeletePropertyForMetadataObjectId = "proc_ar_DeletePropertyForMetadataObjectId";

		// Token: 0x0401A717 RID: 108311
		internal const string SpNoteImportProgress = "proc_ar_UpdateProgress";

		// Token: 0x0401A718 RID: 108312
		internal const string SpBumpCacheInvalidationCounters = "proc_ar_BumpCacheInvalidationCounters";

		// Token: 0x0401A719 RID: 108313
		internal const string SpGetAllPartitionIds = "proc_ar_GetAllPartitionIds";

		// Token: 0x0401A71A RID: 108314
		internal const string SPGetAllSlicesForMetadataObjectId = "proc_ar_GetAllSlicesForMetadataObjectId";

		// Token: 0x0401A71B RID: 108315
		internal const string ColNameId = "Id";

		// Token: 0x0401A71C RID: 108316
		internal const string ColNameName = "Name";

		// Token: 0x0401A71D RID: 108317
		internal const string ColNameIsCached = "IsCached";

		// Token: 0x0401A71E RID: 108318
		internal const string ColNameVersion = "Version";

		// Token: 0x0401A71F RID: 108319
		internal const string ColNamePartitionId = "PartitionId";

		// Token: 0x0401A720 RID: 108320
		internal const string ColNameLocalizedName = "LocalizedName";

		// Token: 0x0401A721 RID: 108321
		internal const string ColNameLcid = "LCID";

		// Token: 0x0401A722 RID: 108322
		internal const string ColNameValue = "Value";

		// Token: 0x0401A723 RID: 108323
		internal const string ColNameSettingId = "SettingId";

		// Token: 0x0401A724 RID: 108324
		internal const string ColNameProgress = "Progress";

		// Token: 0x0401A725 RID: 108325
		internal const string ParamNameId = "@Id";

		// Token: 0x0401A726 RID: 108326
		internal const string ParamNameMetadataObjectId = "@MetadataObjectId";

		// Token: 0x0401A727 RID: 108327
		internal const string ParamNameName = "@Name";

		// Token: 0x0401A728 RID: 108328
		internal const string ParamNameIsCached = "@IsCached";

		// Token: 0x0401A729 RID: 108329
		internal const string ParamNameVersion = "@Version";

		// Token: 0x0401A72A RID: 108330
		internal const string ParamNamePartitionId = "@PartitionId";

		// Token: 0x0401A72B RID: 108331
		internal const string ParamNameErrorCode = "@ErrorCode";

		// Token: 0x0401A72C RID: 108332
		internal const string ParamNameCreatedId = "@CreatedId";

		// Token: 0x0401A72D RID: 108333
		internal const string ParamNameLcid = "@LCID";

		// Token: 0x0401A72E RID: 108334
		internal const string ParamNameLocalizedName = "@LocalizedName";

		// Token: 0x0401A72F RID: 108335
		internal const string ParamNameSettingId = "@SettingId";

		// Token: 0x0401A730 RID: 108336
		internal const string ParamNameValue = "@Value";

		// Token: 0x0401A731 RID: 108337
		internal const string ParamNameCacheLineSelector = "@CacheLines";

		// Token: 0x0401A732 RID: 108338
		internal const string ParamNameJobId = "@JobKey";

		// Token: 0x0401A733 RID: 108339
		internal const string ParamNameProgress = "@Progress";

		// Token: 0x0401A734 RID: 108340
		internal const int AllIsWell = 0;

		// Token: 0x0401A735 RID: 108341
		internal const int DuplicateDataFound = -1;

		// Token: 0x0401A736 RID: 108342
		internal const int ObjectNotFound = -2;

		// Token: 0x0401A737 RID: 108343
		internal const int LimitedExceeded = -3;

		// Token: 0x0401A738 RID: 108344
		internal const int InvalidField = -4;

		// Token: 0x0401A739 RID: 108345
		internal const int UndeletedChildFound = -5;

		// Token: 0x0401A73A RID: 108346
		internal const int ConcurrencyViolation = -6;

		// Token: 0x0401A73B RID: 108347
		internal const int CannotAlterMetadataOfAnActiveEntity = -7;

		// Token: 0x0401A73C RID: 108348
		internal const int StoredProcedureLockRequestTimeout = -8;

		// Token: 0x0401A73D RID: 108349
		internal const int StoredProcedureDeadlockOrLockCancel = -1100;

		// Token: 0x0401A73E RID: 108350
		internal const int MaxLocalizedNameCount = 100;

		// Token: 0x0401A73F RID: 108351
		internal const int MaxPropertyCount = 50;

		// Token: 0x0401A740 RID: 108352
		internal static CultureInfo MetadataObjectNameCultureInfo = new CultureInfo("en");

		// Token: 0x0200366F RID: 13935
		[Flags]
		internal enum CacheLineSelector : long
		{
			// Token: 0x0401A742 RID: 108354
			None = 0L,
			// Token: 0x0401A743 RID: 108355
			LobSystemObjectCache = 1L,
			// Token: 0x0401A744 RID: 108356
			LobSystemInstanceObjectCache = 2L,
			// Token: 0x0401A745 RID: 108357
			DataClassObjectCache = 4L,
			// Token: 0x0401A746 RID: 108358
			EntityObjectCache = 8L,
			// Token: 0x0401A747 RID: 108359
			IdentifierObjectCache = 16L,
			// Token: 0x0401A748 RID: 108360
			MethodObjectCache = 32L,
			// Token: 0x0401A749 RID: 108361
			MethodInstanceObjectCache = 64L,
			// Token: 0x0401A74A RID: 108362
			FilterDescriptorObjectCache = 128L,
			// Token: 0x0401A74B RID: 108363
			ParameterObjectCache = 256L,
			// Token: 0x0401A74C RID: 108364
			TypeDescriptorObjectCache = 512L,
			// Token: 0x0401A74D RID: 108365
			ActionObjectCache = 1024L,
			// Token: 0x0401A74E RID: 108366
			ActionParameterObjectCache = 2048L,
			// Token: 0x0401A74F RID: 108367
			AssociationObjectCache = 4096L,
			// Token: 0x0401A750 RID: 108368
			AssociationGroupObjectCache = 32768L,
			// Token: 0x0401A751 RID: 108369
			DatabaseBackedMetadataCatalogCache = 65536L,
			// Token: 0x0401A752 RID: 108370
			AllObjectCaches = 40959L,
			// Token: 0x0401A753 RID: 108371
			LobSystemRelationshipCache = 1048576L,
			// Token: 0x0401A754 RID: 108372
			LobSystemInstanceRelationshipCache = 2097152L,
			// Token: 0x0401A755 RID: 108373
			DataClassRelationshipCache = 4194304L,
			// Token: 0x0401A756 RID: 108374
			EntityRelationshipCache = 8388608L,
			// Token: 0x0401A757 RID: 108375
			IdentifierRelationshipCache = 16777216L,
			// Token: 0x0401A758 RID: 108376
			MethodRelationshipCache = 33554432L,
			// Token: 0x0401A759 RID: 108377
			MethodInstanceRelationshipCache = 67108864L,
			// Token: 0x0401A75A RID: 108378
			FilterDescriptorRelationshipCache = 134217728L,
			// Token: 0x0401A75B RID: 108379
			ParameterRelationshipCache = 268435456L,
			// Token: 0x0401A75C RID: 108380
			TypeDescriptorRelationshipCache = 536870912L,
			// Token: 0x0401A75D RID: 108381
			ActionRelationshipCache = 1073741824L,
			// Token: 0x0401A75E RID: 108382
			ActionParameterRelationshipCache = 2147483648L,
			// Token: 0x0401A75F RID: 108383
			AssociationRelationshipCache = 4294967296L,
			// Token: 0x0401A760 RID: 108384
			AssociationGroupRelationshipCache = 8589934592L,
			// Token: 0x0401A761 RID: 108385
			MetadataObjectRelationshipCache = 17179869184L,
			// Token: 0x0401A762 RID: 108386
			AccessControlledMetadataObjectRelationshipCache = 34359738368L,
			// Token: 0x0401A763 RID: 108387
			AllRelationshipCaches = 68718428160L,
			// Token: 0x0401A764 RID: 108388
			AllCaches = 68718469119L
		}

		// Token: 0x02003670 RID: 13936
		internal enum MetadataObjectType
		{
			// Token: 0x0401A766 RID: 108390
			Unknown = -1,
			// Token: 0x0401A767 RID: 108391
			Action = 1,
			// Token: 0x0401A768 RID: 108392
			ActionParameter,
			// Token: 0x0401A769 RID: 108393
			ApplicationRegistry,
			// Token: 0x0401A76A RID: 108394
			AssociationGroup = 5,
			// Token: 0x0401A76B RID: 108395
			DataClass = 8,
			// Token: 0x0401A76C RID: 108396
			FilterDescriptor = 10,
			// Token: 0x0401A76D RID: 108397
			Identifier,
			// Token: 0x0401A76E RID: 108398
			Method,
			// Token: 0x0401A76F RID: 108399
			MethodInstance,
			// Token: 0x0401A770 RID: 108400
			Model,
			// Token: 0x0401A771 RID: 108401
			Parameter,
			// Token: 0x0401A772 RID: 108402
			LobSystem,
			// Token: 0x0401A773 RID: 108403
			LobSystemInstance,
			// Token: 0x0401A774 RID: 108404
			TypeDescriptor
		}
	}
}
