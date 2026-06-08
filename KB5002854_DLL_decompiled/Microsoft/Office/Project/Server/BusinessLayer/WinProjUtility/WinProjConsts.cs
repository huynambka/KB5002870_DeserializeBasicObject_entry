using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class WinProjConsts
{
	internal enum QueueMessageType : short
	{
		Unknown = -1,
		StartProjectSave = 0,
		ExecSP = 1,
		AcquireWriteLock = 2,
		ReleaseWriteLock = 3,
		FinishProjectSave = 5,
		FireProjectSavedEvent = 6,
		FireProjectCreatedEvent = 7,
		WPFailIfNotCheckedOut = 8,
		FixupAssignmentTrackingMode = 9,
		FixupInsertedProjectTypes = 10,
		RollupStaleFlagsToMaster = 11,
		UpdateGhostTasksStaleFlags = 12,
		UpdateWriteLock = 13,
		DeleteOldProjectCustomFields = 14,
		DeleteOldProjectLookupTables = 15,
		DeleteOldProjectLookupTableStructures = 16,
		DeleteOldProjectLookupTableMasks = 17,
		DeleteOldProjectProjectCustomFieldValues = 18,
		DeleteOldTaskCustomFieldValues = 19,
		DeleteOldAssignmentCustomFieldValues = 20,
		DeleteOldProjectResourceCustomFieldValues = 21,
		DeleteOldProjectAssignmentBaselines = 22,
		DeleteOldProjectTaskBaselines = 23,
		DeleteOldProjectResourceBaselines = 24,
		DeleteOldProjectAssignments = 25,
		DeleteOldProjectLinks = 26,
		DeleteOldProjectResources = 27,
		DeleteOldProjectTasks = 28,
		DeleteOldProjectCalendars = 29,
		DeleteOldProjectFrontEnds = 30,
		FixupProjectHierarchies = 31,
		ValidateProjectData = 32,
		StartProjectSave2 = 33,
		FinishProjectSave2 = 35,
		FireSwpProjectSaveFinish = 37,
		BreakLinkFromTaskListToDocLibMpp = 38,
		SaveChunk = 39
	}

	internal enum SRA_LOAD_FLAGS
	{
		SRA_FLAGS_LOAD_RESOURCE = 1,
		SRA_FLAGS_LOAD_SERVER_SRA = 2,
		SRA_FLAGS_LOAD_CURRENT_PROJ_SRA = 4,
		SRA_FLAGS_LOAD_ALL_PROJECT_SRA = 8,
		SRA_FLAGS_DONT_LOAD_STD_CAL = 0x10,
		SRA_FLAGS_CHECK_CNTR_BEFORE_LOAD = 0x20
	}

	internal const int DefaultContainerStreamSize = 16384;

	internal const int PrimordialModCounter = -2;

	internal const int SyncProcessorChunkSize = 1048576;

	internal const int InvalidDataSize = int.MaxValue;

	internal const int MaxSqlRetries = 5;

	internal const short P12RTMDataFormatVersion = 12;

	internal const short P14RTMDataFormatVersion = 14;

	internal const short CurrentDataFormatVersion = 14;

	internal const int P16MajorVersion = 16;

	internal const short P12NumberOfBaselines = 11;

	internal const short PrototypeBaselineNumber = 0;

	internal const int BaselineFixedPropertiesSize = 20;

	internal const int CustomFieldValuesFixedPropertiesSize = 20;

	internal const int CustomFieldDurationValueSize = 5;

	internal const int CustomFieldContainerMask = 0;

	internal const int CustomFieldRowGuidPid = 80;

	internal const int CustomFieldPidPid = 1;

	internal const int CustomFieldDefaultValuePid = 13;

	internal const int CustomFieldAliasNamePid = 44;

	internal const int CustomFieldFormulaPid = 62;

	internal const int CustomFieldGraphicalIndicatorTooltipPid = 65;

	internal const int CustomFieldSummaryRollupPid = 71;

	internal const int CustomFieldGraphicalIndicatorPid = 72;

	internal const int CustomFieldSummaryGraphicalIndicatorPid = 73;

	internal const int CustomFieldProjectSummaryGraphicalIndicatorPid = 74;

	internal const int CustomFieldIsRequiredPid = 76;

	internal const int CustomFieldPropTypePid = 77;

	internal const int CustomFieldMaxValuesPid = 79;

	internal const int CustomFieldLookupTableGuidPid = 81;

	internal const int CustomFieldContainerTypePid = 13107;

	internal const int CustomFieldEntityTypePid = 32767;

	internal const int CustomFieldAutoRolldownToAssn = 82;

	internal const int CustomFieldSecondaryGuidPid = 83;

	internal const int CustomFieldSecondaryPidPid = 84;

	internal const int CustomFieldUseForMatchingPid = 85;

	internal const int CustomFieldAllowOnlyLeafLTValuesPid = 86;

	internal const int CustomFieldCopyOnReassignment = 87;

	internal const int CustomFieldColumnTooltip = 88;

	internal const int CustomFieldDepartmentPid = 89;

	internal const int CustomFieldWfControlled = 90;

	internal const int EditDBContainerMask = 641728512;

	internal const int MapContainerMask = 557842432;

	internal const int UDMContainerMask = 658505728;

	internal const int VBAContainerMask = 725614592;

	internal const int TableContainerMask = 541065216;

	internal const int ViewContainerMask = 574619648;

	internal const int FilterContainerMask = 541065216;

	internal const int ReportContainerMask = 591396864;

	internal const int GroupContainerMask = 759169024;

	internal const int CommandBarContainerMask = 692060160;

	internal const int DrawingContainerMask = 792723456;

	internal const int EditDBContainerGuidPid = 641728574;

	internal const int MapContainerGuidPid = 557842464;

	internal const int UDMContainerGuidPid = 658505738;

	internal const int VBAContainerGuidPid = 725614606;

	internal const int TableContainerGuidPid = 541065226;

	internal const int ViewContainerGuidPid = 574619691;

	internal const int FilterContainerGuidPid = 541065226;

	internal const int ReportContainerGuidPid = 591396879;

	internal const int GroupContainerGuidPid = 759169034;

	internal const int CommandBarContainerGuidPid = 692060177;

	internal const int DrawingContainerGuidPid = 792723463;

	internal const ushort FrontEndContainerNameLowPid = 2;

	internal const int EditDBContainerNamePid = 641728514;

	internal const int MapContainerNamePid = 557842434;

	internal const int UDMContainerNamePid = 658505730;

	internal const int VBAContainerNamePid = 725614594;

	internal const int TableContainerNamePid = 541065218;

	internal const int ViewContainerNamePid = 574619650;

	internal const int FilterContainerNamePid = 541065218;

	internal const int ReportContainerNamePid = 591396866;

	internal const int GroupContainerNamePid = 759169026;

	internal const int CommandBarContainerNamePid = 692060162;

	internal const int DrawingContainerNamePid = 792723458;

	internal const ushort FrontEndContainerBinDataLowPid = 5060;

	internal const int EditDBContainerBinDataPid = 641733572;

	internal const int MapContainerBinDataPid = 557847492;

	internal const int UDMContainerBinDataPid = 658510788;

	internal const int VBAContainerBinDataPid = 725619652;

	internal const int TableContainerBinDataPid = 541070276;

	internal const int ViewContainerBinDataPid = 574624708;

	internal const int FilterContainerBinDataPid = 541070276;

	internal const int ReportContainerBinDataPid = 591401924;

	internal const int GroupContainerBinDataPid = 759174084;

	internal const int CommandBarContainerBinDataPid = 692065220;

	internal const int DrawingContainerBinDataPid = 792728516;

	internal const ushort ViewContainerPropertiesXmlLowPid = 47;

	internal const int ViewContainerPropertiesXmlPid = 574619695;

	internal const ushort DrawingContainerOfficeArtLowPid = 10;

	internal const int DrawingContainerOfficeArtPid = 792723466;

	internal const int FrontEndContainerEntityTypePid = 0;

	internal const int LookupTableContainerMask = 0;

	internal const int LookupTableRowGuidPid = 1;

	internal const int LookupTableFillAllLevelsPid = 2;

	internal const int LookupTablePrimaryLCIDPid = 3;

	internal const int LookupTableSortOrderPid = 8;

	internal const int LookupTableAllowCodesPid = 9;

	internal const int LookupTableAllowLeafPid = 10;

	internal const int LookupTableMaskContainerMask = 0;

	internal const int LookupTableMaskRowGuidPid = 1;

	internal const int LookupTableMaskLevelPid = 4;

	internal const int LookupTableMaskTypePid = 5;

	internal const int LookupTableMaskLengthPid = 6;

	internal const int LookupTableMaskSeparatorPid = 7;

	internal const string MSProjectKeyName = "SOFTWARE\\Microsoft\\Office\\16.0\\MS Project";

	internal const string ActiveCacheServerKeyName = "SOFTWARE\\Microsoft\\Office\\16.0\\MS Project\\Server\\ActiveCache";

	internal const string CreateGlobalKeyName = "SOFTWARE\\Microsoft\\Office\\16.0\\MS Project\\CreateGlobal";

	internal const string ValidateProjectDataOnSaveName = "ValidateProjectDataOnSave";

	internal const string UseQueueValueName = "UseQueue";

	internal const string VSGuid = "Guid";

	internal const string VSRank = "Rank";

	internal const string VSRev = "Rev";

	internal const string VSDate = "Date";

	internal const string VSLCID = "LCID";

	internal const int SizeOfUInt16 = 2;

	internal const int SizeOfUInt32 = 4;

	internal const int SizeOfInt16 = 2;

	internal const int SizeOfInt32 = 4;

	internal const int SizeOfDecimal = 16;

	internal const int SizeOfByte = 1;

	internal const int SizeOfBoolean = 1;

	internal const int SizeOfDouble = 8;

	internal const int SizeOfInt64 = 8;

	internal static readonly bool ValidateDataOnSave;

	internal static readonly TimeSpan PerfLogTimeSpan = new TimeSpan(0, 0, 5);

	internal static readonly decimal BAD_WORK = new decimal(-1E-06);

	internal static readonly decimal BAD_COST = new decimal(-1E-06);

	internal static readonly string NA_VALUE = "NA";

	internal static readonly Guid CalendarEntityTypeGuid = new Guid("C0156B9C-9593-4ada-AFC6-0D5017E057B0");

	internal static readonly Guid ProjectEntityTypeGuid = new Guid(EntityCollection.Entities.ProjectEntity.UniqueId);

	internal static readonly Guid TaskEntityTypeGuid = new Guid(EntityCollection.Entities.TaskEntity.UniqueId);

	internal static readonly Guid ResourceEntityTypeGuid = Microsoft.Office.Project.Server.Library.Resource.LocalResourceEntityTypeGuid;

	internal static readonly Guid AssignmentEntityTypeGuid = new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId);

	internal static readonly Guid LinkEntityTypeGuid = new Guid(EntityCollection.Entities.ConstraintEntity.UniqueId);

	internal static readonly Guid LookupTableEntityTypeGuid = new Guid("F5C44D42-6931-4789-9914-C01660CA8ED6");

	internal static readonly Guid EditDBEntityTypeGuid = new Guid("E9111179-C3E9-4fe4-BC61-FBF34F44AA60");

	internal static readonly Guid MapEntityTypeGuid = new Guid("6CF24DC8-ED7E-489f-906C-777F058F9010");

	internal static readonly Guid UDMEntityTypeGuid = new Guid("002B9D93-F8A5-4d35-A232-B998D263263F");

	internal static readonly Guid VBAEntityTypeGuid = new Guid("54E8013D-8B65-4861-973C-A9C73BDEEB4F");

	internal static readonly Guid TableEntityTypeGuid = new Guid("2D3D7F6A-62E9-41b4-840F-A6EBCBE49DE1");

	internal static readonly Guid ViewEntityTypeGuid = new Guid("4C93DF87-E13B-47f5-BC9B-0983A209D523");

	internal static readonly Guid FilterEntityTypeGuid = new Guid("5B7C2A59-6EA2-4ac8-B192-47C88C4BEF02");

	internal static readonly Guid ReportEntityTypeGuid = new Guid("C19CFCA3-FDD9-4294-9E41-825C9C9275EF");

	internal static readonly Guid GroupEntityTypeGuid = new Guid("AA13F5A4-65EE-4cc2-A052-D66BA5417483");

	internal static readonly Guid CommandBarEntityTypeGuid = new Guid("4DF03DB2-336C-4f7c-88D7-22E3113DAE1F");

	internal static readonly Guid DrawingEntityTypeGuid = new Guid("AB5C75CA-E0D6-4DF8-8473-F51AB3651A52");

	internal static readonly Guid EntCalendarEntityTypeGuid = new Guid(EntityCollection.Entities.CalendarEntity.UniqueId);

	internal static readonly Guid EntResourceEntityTypeGuid = new Guid(EntityCollection.Entities.ResourceEntity.UniqueId);

	internal static readonly Guid EntAssignmentEntityTypeGuid = new Guid("29B1899C-8769-4624-AEAB-908C07E74E74");

	internal static readonly Guid CustomFieldEntityTypeGuid = new Guid("F19E7CBD-DC24-491b-BD68-BE00ECC9DD34");

	internal static readonly Guid LookupTableStructureEntityTypeGuid = new Guid("72B73CB9-1C15-44da-9369-CB1006118DE4");

	internal static readonly Guid LookupTableMaskEntityTypeGuid = new Guid("43C5D62E-0AFB-4235-903E-1ADD44C257A8");

	internal static readonly Guid SprintEntityTypeGuid = new Guid(EntityCollection.Entities.SprintEntity.UniqueId);

	internal static readonly Guid BoardColumnEntityTypeGuid = new Guid(EntityCollection.Entities.BoardColumnEntity.UniqueId);

	internal static readonly Guid AssignmentCustomFieldTableGuid = new Guid("932ADCB0-5F3B-4419-B06C-93E0044EB6C2");

	internal static readonly Guid ResourceCustomFieldTableGuid = new Guid("B285CF5E-1DC1-44c4-A6F2-95F50F6838D8");

	internal static readonly Guid TaskCustomFieldTableGuid = new Guid("20734C59-ECAA-4b77-8EF4-B3F9E01C4972");

	internal static readonly Guid ProjectCustomFieldTableGuid = new Guid("8C8EE56D-1A69-4e7f-B4BF-221855D77527");

	internal static readonly int SizeOfGuid = Marshal.SizeOf(typeof(Guid));
}
