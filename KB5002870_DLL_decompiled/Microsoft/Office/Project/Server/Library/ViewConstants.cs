using System;

namespace Microsoft.Office.Project.Server.Library;

public class ViewConstants
{
	public enum ViewType
	{
		NONE = -1,
		PROJECT = 0,
		PORTFOLIO = 1,
		RESOURCEASSN = 2,
		RESCENTER = 3,
		MYWORK = 5,
		RESPLAN = 6,
		RESTEAM = 7,
		BUILDTEAM = 8,
		TIMESHEET = 9,
		ANALYSIS = 10,
		ANALYSIS_PROJECT_SELECTION = 11,
		ENGAGEMENT = 12,
		PROJECTENGAGEMENT = 13
	}

	public enum FieldType
	{
		UnknownField = -1,
		IntrinsicField,
		EnterpriseCustomField,
		LocalCustomField
	}

	public enum CustomFieldCategory
	{
		Enterprise = 1,
		Local
	}

	public const int minDividerOffset = 0;

	public const int maxDividerOffset = 10000;

	public const int minFieldWidth = 1;

	public const int maxFieldWidth = 1000;

	public const int maxDisplayedFieldsListItemNumber = 256;

	public const int maxViewNameLength = 255;

	public const int maxViewDescLength = 255;

	public const int GanttType_PERSONAL = 0;

	public const int GanttType_WEBCLIENT = 1;

	public const int GanttType_PROJECT = 2;

	public const string ViewTABLE_TASK_UID = "{EBAD93E7-2149-410D-9A39-A8680738329D}";

	public const string ViewTABLE_ASSN_UID = "{BED1FDB9-6D08-4197-8BC2-9B6D6AA1D1CA}";

	public const string ViewTABLE_RES_UID = "{C8C72436-F730-4443-B82B-52341ABFF84C}";

	public const string ViewTABLE_PROJ_UID = "{CECFE271-6660-4ABE-97ED-208D3C71FC18}";

	public const string ViewTABLE_EGMT_UID = "{1CE7000B-9642-46BD-8941-42B8D7462592}";

	public const int VisionDisplayPivot = 3;

	public const int VisionDisplayChart = 4;

	public const int VisionDisplayPivotAndChart = 5;

	public const int ViewDISPLAYTYPE_GRID = 0;

	public const int ViewDISPLAYTYPE_GANTT = 1;

	public const int ViewDISPLAYTYPE_USAGE = 2;

	public const string ViewProjectOwnerUID = "{759C6AD4-AAA3-4B50-9522-548229854CD8}";

	public const string ViewDefaultProjectTaskIdUID = "{BA823A66-2A25-4255-8081-62D831F49ABF}";

	public const string ViewDefaultProjectTaskNameUID = "{4416BE74-1D09-4D29-A3C6-C3DF35D26FB7}";

	public const string ViewDefaultProjectStartUID = "{E7DFA981-BC7F-4794-8916-A44DED42AD5B}";

	public const string ViewDefaultProjectFinishUID = "{64C7217E-A6D9-4429-B3DE-CA8A66B3216A}";

	public const string ViewDefaultProjectResourceNamesUID = "{C6943DC6-26C9-463E-AE97-6CBF34DE9726}";

	public const string ViewDefaultProjectCenterProjectNameUID = "{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}";

	public const string ViewDefaultProjectCenterStartUID = "{3317C796-5FA1-4231-9212-A4C90A2CE05F}";

	public const string ViewDefaultProjectCenterProjectIdentifierUID = "{2D2EDD11-A80A-45E1-ACA3-31EA22728EDA}";

	public const string ViewDefaultProjectCenterFinishUID = "{39BBFF4F-B576-4E78-A3F2-A1C03F9C9AC9}";

	public const string ViewDefaultProjectCenterResourceUniqueIDUID = "{F1317C4D-F1DE-422d-BD41-3443FC701329}";

	public const string ViewDefaultResourceUniqueIDUID = "{97690613-9F65-4B05-B45D-EFEB7F066FCA}";

	public const string ViewDefaultResourceTypeUID = "{6F0BBE1D-5BA6-491D-B616-C3EB6A03686C}";

	public const string ViewDefaultResourceResourceNameUID = "{71540659-3299-4CDB-8A78-F6507550E4AD}";

	[Obsolete("Use ViewDefaultResourceResourceNameUID instead")]
	public const string ViewDefaultResourceResourceEntNameUID = "{C47404A6-E4D7-442f-9D6D-D1B9C665428A}";

	public const string ViewDefaultAssignmentResourceNameUID = "{8FCCC5B8-C14F-4E9E-8569-FB9995E7C072}";

	public const string ViewDefaultAssignmentTaskNameUID = "{E24F29B2-34A8-455D-9F27-CE7E1F3F929B}";

	public const string ViewDefaultAssignmentStartUID = "{E7DFA981-BC7F-4794-8916-A44DED42AD5B}";

	public const string ViewDefaultAssignmentEndUID = "{64C7217E-A6D9-4429-B3DE-CA8A66B3216A}";

	public const string ViewStatusingDetailsViewUID = "{3524BB38-C387-4d21-BCDC-CDBC33305AD8}";

	public const string ViewDefaultMyWorkTaskNameUID = "{4416BE74-1D09-4D29-A3C6-C3DF35D26FB7}";

	public const string ViewDefaultMyWorkProgressUID = "{514bb470-c822-4902-b56c-6c8bd1594c19}";

	public const string ViewDefaultMyWorkStartDate = "{E7DFA981-BC7F-4794-8916-A44DED42AD5B}";

	public const string ViewDefaultMyWorkFinishDate = "{64C7217E-A6D9-4429-B3DE-CA8A66B3216A}";

	internal static readonly int ObsoleteDataAnalysisViewTypeId = 4;

	public static readonly Guid ViewTaskTableUid = new Guid("{EBAD93E7-2149-410D-9A39-A8680738329D}");

	public static readonly Guid ViewAssignmentTableUid = new Guid("{BED1FDB9-6D08-4197-8BC2-9B6D6AA1D1CA}");

	public static readonly Guid ViewResourceTableUid = new Guid("{C8C72436-F730-4443-B82B-52341ABFF84C}");

	public static readonly Guid ViewProjectTableUid = new Guid("{CECFE271-6660-4ABE-97ED-208D3C71FC18}");

	public static readonly Guid ViewEngagementTableUid = new Guid("{1CE7000B-9642-46BD-8941-42B8D7462592}");

	public static readonly Guid MyWorkDetailProgressUID = new Guid("514BB470-C822-4902-B56C-6C8BD1594C19");

	public static readonly Guid MyWorkDetailTaskProjectNameUID = new Guid("8452F6A8-BC6C-4367-8836-A6AE55BBDDA4");

	public static readonly Guid MyWorkDetailTaskTaskNameUID = new Guid("E24F29B2-34A8-455D-9F27-CE7E1F3F929B");

	public static readonly Guid MyWorkDetailWorkUID = new Guid("faca4cf4-8335-4555-98e1-b860601d8a20");

	public static readonly Guid MyWorkDetailRES_ACWP = new Guid("9E3C3045-8429-4728-80E5-CEA2731B7859");

	public static readonly Guid MyWorkDetailASSN_ACWP = new Guid("88E91437-DDEE-49A8-97DD-F03A54B036BD");

	public static readonly Guid MyWorkDetailTASK_ACWP = new Guid("33505920-4536-497A-80EB-93A05D7A3BCC");

	public static readonly Guid MyWorkDetailASSN_OWNER_NAME = new Guid("6671FD2E-9555-4DB7-9118-49A6C63FE05E");

	public static readonly Guid MyWorkDetailTB_BASE_COST_0 = new Guid("38610AAA-7536-481C-AC1A-42CB0697A514");

	public static readonly Guid MyWorkDetailTB_BASE_DUR_0 = new Guid("74D06D7E-FCFF-4B94-B163-A6C68104E71E");

	public static readonly Guid MyWorkDetailTB_BASE_FINISH_0 = new Guid("89CED775-7580-4807-A193-B339FAE4DA1E");

	public static readonly Guid MyWorkDetailTB_BASE_START_0 = new Guid("B8B9E381-5DE7-4DEF-9ADD-21BF909A381D");

	public static readonly Guid MyWorkDetailTB_BASE_WORK_0 = new Guid("EA580F02-9BD0-4BD0-84C1-BE4704C87B73");

	public static readonly Guid MyWorkDetailTASK_BCWP = new Guid("F9CC2486-093C-41CD-BEA6-EEE61CDBA0EF");

	public static readonly Guid MyWorkDetailASSN_BCWP = new Guid("CA2B751E-9D20-48D7-9517-B0E322197D9A");

	public static readonly Guid MyWorkDetailRES_BCWP = new Guid("8BE5E822-EA99-4889-85CC-DE3D4649DBBE");

	public static readonly Guid MyWorkDetailRES_BCWS = new Guid("B40E799C-06D8-452E-846D-85FC83047872");

	public static readonly Guid MyWorkDetailASSN_BCWS = new Guid("699412EF-3360-4D1D-823C-24B987BA6D01");

	public static readonly Guid MyWorkDetailTASK_BCWS = new Guid("DEA2AC52-E6FF-4BDA-90F8-FC313563AE2D");

	public static readonly Guid MyWorkDetailASSN_BOOKING_TYPE = new Guid("9F478014-577B-4F24-8897-14510BA806B2");

	public static readonly Guid MyWorkDetailRES_BOOKING_TYPE = new Guid("009D72C4-DFF8-47C1-B433-F0027EE57D84");

	public static readonly Guid MyWorkDetailTASK_CONSTRAINT_DATE = new Guid("DBC45045-1971-440D-A182-56399A953108");

	public static readonly Guid MyWorkDetailTASK_CONSTRAINT_TYPE = new Guid("1327CB12-F721-4435-9098-BA0CB1EB0CF4");

	public static readonly Guid MyWorkDetailTASK_CONTACT = new Guid("F993A26E-220A-4C84-B589-AF0D2849528F");

	public static readonly Guid MyWorkDetailRES_COST_VAR = new Guid("E1917683-A0DF-4BDD-8F64-1052717554A9");

	public static readonly Guid MyWorkDetailASSN_COST_VAR = new Guid("D0EB857B-0572-4F10-9EE1-F4ECF719F4FB");

	public static readonly Guid MyWorkDetailTASK_COST_VAR = new Guid("F6C77784-B05F-4028-9BB4-9768C11316C3");

	public static readonly Guid MyWorkDetailTASK_CPI = new Guid("148F45F3-4174-4D85-9AF3-7BEE1808C2CD");

	public static readonly Guid MyWorkDetailCREATED_DATE = new Guid("FDB7A6B0-F33D-4F99-9549-728FEEE4EF8D");

	public static readonly Guid MyWorkDetailTASK_IS_CRITICAL = new Guid("18A1F415-572C-40D3-BFE5-D76C33699267");

	public static readonly Guid MyWorkDetailTASK_CV = new Guid("F62B4FF9-3787-49C9-9547-3DF36F9596ED");

	public static readonly Guid MyWorkDetailASSN_CV = new Guid("2948EAB3-45CE-4367-BCE2-D0F6B85E50B2");

	public static readonly Guid MyWorkDetailRES_CV = new Guid("FA2279A2-5417-48AB-8C39-1E493F0255A8");

	public static readonly Guid MyWorkDetailTaskCVP = new Guid("E1B65E05-1D09-456E-9AF6-D3CF72B44F87");

	public static readonly Guid MyWorkDetailTASK_DEADLINE = new Guid("A52A35B3-0E65-44D9-AAA1-F16E92A54718");

	public static readonly Guid MyWorkDetailTASK_SCHED_DUR = new Guid("4D230089-F03D-415D-90C1-DE82CDF3D138");

	public static readonly Guid MyWorkDetailTASK_DUR_VAR = new Guid("2499812A-3A73-4FB3-BF01-97C93291716B");

	public static readonly Guid MyWorkDetailTASK_EAC = new Guid("8686A01B-455F-4DD4-9FD9-8986848B8086");

	public static readonly Guid MyWorkDetailTASK_EARLY_FINISH = new Guid("04FC7B5C-22EC-43F0-9CFE-3325EC760761");

	public static readonly Guid MyWorkDetailTASK_EARLY_START = new Guid("F0978726-1539-4B00-9987-0649A09489DF");

	public static readonly Guid MyWorkDetailTASK_EVMETHOD = new Guid("A84F85D9-D071-445C-A0B5-46D2074CF1FE");

	public static readonly Guid MyWorkDetailTASK_FINISH_VAR = new Guid("1FD02453-EA29-419D-BED7-E2AA92508394");

	public static readonly Guid MyWorkDetailASSN_FINISH_VAR = new Guid("47B60EFE-85E6-460B-8291-0378C8F8E932");

	public static readonly Guid MyWorkDetailTASK_FIXED_COST = new Guid("1ACEA310-82B9-4870-895E-12EC5F7495E9");

	public static readonly Guid MyWorkDetailTASK_FIXED_COST_ACCRUAL = new Guid("58D9D575-3AB6-4231-B7C8-E3643EF6DB50");

	public static readonly Guid MyWorkDetailTASK_FREE_SLACK = new Guid("69508F27-495F-43D8-A848-4B3EA6073822");

	public static readonly Guid MyWorkDetailTASK_HYPERLINK_FRIENDLY_NAME = new Guid("0455E7F2-9160-470C-925A-1059ABC9D4C6");

	public static readonly Guid MyWorkDetailASSN_HYPERLINK_FRIENDLY_NAME = new Guid("3391DC31-9FFA-4BA0-9D44-916783709350");

	public static readonly Guid MyWorkDetailRES_HYPERLINK_FRIENDLY_NAME = new Guid("4CBBB3E3-CA5E-4E78-BDBD-FCBE18DA6F17");

	public static readonly Guid MyWorkDetailRES_HYPERLINK_ADDRESS = new Guid("EB3BA98D-811C-424C-B11A-BC9C1F8CD01E");

	public static readonly Guid MyWorkDetailASSN_HYPERLINK_ADDRESS = new Guid("B77C9F0B-8B79-4EDF-B002-6203EF90CE7F");

	public static readonly Guid MyWorkDetailTASK_HYPERLINK_ADDRESS = new Guid("573DF92A-CC79-485D-81F4-2469F4FB9574");

	public static readonly Guid MyWorkDetailAssignmentHyperlinkHref = new Guid("38D5CBE6-97B0-4744-9FEE-06A64A8AA9AC");

	public static readonly Guid MyWorkDetailRES_ID = new Guid("EE9F0704-E547-4AD3-A717-DB4538F9693B");

	public static readonly Guid MyWorkDetailTASK_LATE_FINISH = new Guid("01908AA6-7E63-47A6-995E-80A4B28251F2");

	public static readonly Guid MyWorkDetailTASK_LATE_START = new Guid("C9516AE9-010B-4EAC-B302-FE0CA5EB9FBC");

	public static readonly Guid MyWorkDetailTASK_IS_MARKED = new Guid("E587456A-A905-47BC-BC4A-5B675F58CF30");

	public static readonly Guid MyWorkDetailTASK_IS_MILESTONE = new Guid("A359BA77-2214-4B58-8F02-967121ECB9F1");

	public static readonly Guid MyWorkDetailTASK_IS_OVERALLOCATED = new Guid("A60AD791-A712-4E5E-B7B2-C95C56794562");

	public static readonly Guid MyWorkDetailRES_IS_OVERALLOCATED = new Guid("7B2F5D34-B360-4A13-8AD4-AA9DC5D319D0");

	public static readonly Guid MyWorkDetailASSN_IS_OVERALLOCATED = new Guid("9FEEEB2E-E6BE-4B74-A8E2-7283E32C4138");

	public static readonly Guid MyWorkDetailPredecessors = new Guid("ee2da190-a892-4680-becc-acbb9481d487");

	public static readonly Guid MyWorkDetailTASK_PRIORITY = new Guid("ECBC8A08-0165-4528-9DB0-11CD061CAC76");

	public static readonly Guid MyWorkDetailAssignmentProcessStatus = new Guid("659199DD-A452-4095-9173-48332D868B7E");

	public static readonly Guid MyWorkDetailTASK_IS_RECURRING = new Guid("DEA931F2-BB1C-4BFF-8C9B-6AAAB68C1F4A");

	public static readonly Guid MyWorkDetailRES_REM_COST = new Guid("908F0BEB-A291-4B06-A0D9-9B0B069ACA46");

	public static readonly Guid MyWorkDetailASSN_REM_COST = new Guid("B100670F-D780-4C9E-8073-096A040AE2BD");

	public static readonly Guid MyWorkDetailTASK_REM_COST = new Guid("AF3FC898-59AF-489F-829E-9ED1B8F1362C");

	public static readonly Guid MyWorkDetailTASK_REM_DUR = new Guid("0BAD0918-40E3-4400-99AD-BBF8ADCCBBCA");

	public static readonly Guid MyWorkDetailTASK_SPI = new Guid("57E33F44-86B8-4457-B860-1DF9611943A2");

	public static readonly Guid MyWorkDetailTASK_START_SLACK = new Guid("12FE6875-EAC6-4296-8C8C-6C91CDE961FB");

	public static readonly Guid MyWorkDetailASSN_START_VAR = new Guid("CB32D4DD-841A-44FC-A824-1D746FB2076C");

	public static readonly Guid MyWorkDetailTASK_START_VAR = new Guid("475FF8E0-90B4-4B0F-85E3-40AAE0A9058D");

	public static readonly Guid MyWorkDetailSuccessors = new Guid("8d2b2e53-ac05-4291-b84a-ff97c44d4bea");

	public static readonly Guid MyWorkDetailASSN_SV = new Guid("F76F333A-2457-4C1C-A9E7-D2390DC47014");

	public static readonly Guid MyWorkDetailRES_SV = new Guid("A8CF337C-9858-43ED-B1B0-9E92FA421FC9");

	public static readonly Guid MyWorkDetailTASK_SV = new Guid("2B23CF4A-98A0-46E5-9628-A81446722C4E");

	public static readonly Guid MyWorkDetailTaskSVP = new Guid("EE3AC02A-900F-46C1-B8A7-8077FE6DB1F6");

	public static readonly Guid MyWorkDetailTASK_TCPI = new Guid("ABF586C0-9796-4EAF-ACE9-677F845B789F");

	public static readonly Guid MyWorkDetailTASK_TOTAL_SLACK = new Guid("5CC4D194-D0FC-4CD4-AC39-45EDFD696DDF");

	public static readonly Guid MyWorkDetailRES_VAC = new Guid("8ACDFFEF-58DD-4F86-A5B4-B2692C5E5BFF");

	public static readonly Guid MyWorkDetailASSN_VAC = new Guid("CB6EC106-540E-4E9A-83DF-55EB82913758");

	public static readonly Guid MyWorkDetailTASK_VAC = new Guid("ACBCF600-8CB5-428A-8276-790218F5DF0B");

	public static readonly Guid MyWorkDetailTASK_WBS = new Guid("EE813509-3E63-45D7-A038-79A3FBC69C19");

	public static readonly Guid MyWorkDetailTASK_WORK_VAR = new Guid("4DF6FCC6-1669-4BB3-8E43-F4F706EDBA46");

	public static readonly Guid MyWorkDetailASSN_WORK_VAR = new Guid("C36FBEFB-7727-4938-8E36-0E56CDAF2DB2");

	public static readonly Guid MyWorkDetailRES_WORK_VAR = new Guid("EA280C0E-BBDC-4B16-B224-CEB041554A31");

	public static readonly Guid MyWorkDetailTB_BASE_COMMITMENT_START_0 = new Guid("C9EA7B68-5C57-440D-8695-F6AC13E1D736");

	public static readonly Guid MyWorkDetailTB_BASE_COMMITMENT_FINISH_0 = new Guid("655F655A-6582-4B9A-8FB9-4FCC7C678631");

	public static readonly Guid ViewApprovalUID = new Guid("0000d086-5b9c-4e42-9e3b-c460fb74bcae");

	public static readonly Guid MyWorkDetailsViewUID = new Guid("3524BB38-C387-4d21-BCDC-CDBC33305AD8");

	public static readonly Guid MyTimesheetViewUID = new Guid("0000d146-db0d-411f-b41d-d6551a4626db");

	public static readonly Guid SingleEntryViewUID = new Guid("28986db8-fc93-49f8-bad8-058d781da925");

	public static readonly Guid GanntSchemeUIDGanttChartViews = new Guid("93A0B09C-333A-4367-931A-39767A28BBCA");

	public static readonly Guid GanttSchemeUidProjectCenter = new Guid("585fa5ea-6810-4e34-aaba-90aaa23894d2");

	public static readonly Guid MyWorkTaskHierarchyUID = new Guid("0000C8D7-9B8D-491B-9F80-3662546E59F9");

	public static readonly Guid MyWorkAssignmentActualStart = new Guid("6D02E635-D40E-4A70-B7D6-368E0C8E1DB5");

	public static readonly Guid TimeViewProjectNameUID = new Guid("b2304472-2b30-42e8-a81f-aefbc61eff50");

	public static readonly Guid TimeViewTaskNameUID = new Guid("4167d08f-10d2-473d-8020-c6fd3b3a1afd");

	public static readonly Guid TimeViewCommentUID = new Guid("fdb8cc9e-0538-4e01-bc29-b0efa5fb1e68");

	public static readonly Guid TimeViewClassNameUID = new Guid("ef784920-0db6-4b29-bc3e-e3e016bf8af1");

	public static readonly Guid TimeViewLineStatusUID = new Guid("ac81a504-913a-4730-b02d-40529400d81a");

	public static readonly Guid TimeViewLineStatusManagerUID = new Guid("64e49a33-f45c-4b36-8eac-9647e788c5d7");

	public static readonly Guid TimeViewRemainingWorkUID = new Guid("46FA5EFB-AC98-4A06-9542-3814A5F3AC01");

	public static readonly Guid TimeViewProgressUID = new Guid("514BB470-C822-4902-B56C-6C8BD1594C19");

	public static readonly Guid TimeViewTaskHierarchyUID = new Guid("CCCC4B76-30AC-40C5-BC98-BA73D3F06B19");

	public static readonly Guid TaskPCTComplete = new Guid("60b758f8-62e7-42cc-ab66-5eca80642f35");

	public static readonly Guid AssignmentActualCost = new Guid("05b54f89-20d9-4a5b-818d-dd39ddc4f5d8");

	public static readonly Guid TaskActualDuration = new Guid("395324fb-57f8-4c6c-b039-89af01eeda4e");

	public static readonly Guid AssignmentActualOvertimeCost = new Guid("4c5a4cf4-afc1-49a9-ac0d-bc8c178ac50b");

	public static readonly Guid AssignmentDelay = new Guid("d6a0d0b4-a834-4c2c-83a8-d08fe70ef32c");

	public static readonly Guid AssignmentOwner = new Guid("6671fd2e-9555-4db7-9118-49a6c63fe05e");

	public static readonly Guid TaskBaselineCost = new Guid("38610aaa-7536-481c-ac1a-42cb0697a514");

	public static readonly Guid TaskBaselineDuration = new Guid("74d06d7e-fcff-4b94-b163-a6c68104e71e");

	public static readonly Guid TaskBaselineFinish = new Guid("89ced775-7580-4807-a193-b339fae4da1e");

	public static readonly Guid TaskBaselineStart = new Guid("b8b9e381-5de7-4def-9add-21bf909a381d");

	public static readonly Guid TaskBaselineWork = new Guid("ea580f02-9bd0-4bd0-84c1-be4704c87b73");

	public static readonly Guid TaskConstraintDate = new Guid("dbc45045-1971-440d-a182-56399a953108");

	public static readonly Guid TaskConstraintType = new Guid("1327cb12-f721-4435-9098-ba0cb1eb0cf4");

	public static readonly Guid TaskCreated = new Guid("fdb7a6b0-f33d-4f99-9549-728feee4ef8d");

	public static readonly Guid TaskDuration = new Guid("4d230089-f03d-415d-90c1-de82cdf3d138");

	public static readonly Guid TaskId = new Guid("ba823a66-2a25-4255-8081-62d831f49abf");

	public static readonly Guid ResourceId = new Guid("ee9f0704-e547-4ad3-a717-db4538f9693b");

	public static readonly Guid TaskOutlineNumber = new Guid("87d56619-fb35-40e5-9168-4d558e6079b6");

	public static readonly Guid TaskPhysicalPCTComplete = new Guid("3a42f3d9-9dca-426b-9e6a-1fdf6cd76067");

	public static readonly Guid TaskPredecessors = new Guid("ee2da190-a892-4680-becc-acbb9481d487");

	public static readonly Guid TaskPriority = new Guid("ecbc8a08-0165-4528-9db0-11cd061cac76");

	public static readonly Guid AssignmentProcessStatus = new Guid("659199dd-a452-4095-9173-48332d868b7e");

	public static readonly Guid RequrringTask = new Guid("dea931f2-bb1c-4bff-8c9b-6aaab68c1f4a");

	public static readonly Guid TaskRemainingDuration = new Guid("0bad0918-40e3-4400-99ad-bbf8adccbbca");

	public static readonly Guid AssignmentStatusManager = new Guid("161a9990-19f9-42fd-b7cc-06ba188ae965");

	public static readonly Guid TaskSuccessors = new Guid("8d2b2e53-ac05-4291-b84a-ff97c44d4bea");

	public static readonly Guid AssignmentTaskId = new Guid("2b941172-b9eb-4547-a53b-d7a8786d2f1b");

	public static readonly Guid AssignmentTaskName = new Guid("4416be74-1d09-4d29-a3c6-c3df35d26fb7");

	public static readonly Guid TaskUniqueId = new Guid("4ba51040-4aa3-4ac4-9f08-ce8e2e22abcf");

	public static readonly Guid AssignmentUnits = new Guid("33781759-7d17-4c6c-82a7-d5b5cf0e6c57");

	public static readonly Guid AssignmentBookingType = new Guid("9f478014-577b-4f24-8897-14510ba806b2");

	public static readonly Guid ResourceBookingType = new Guid("009d72c4-dff8-47c1-b433-f0027ee57d84");

	public static readonly Guid TaskContact = new Guid("f993a26e-220a-4c84-b589-af0d2849528f");

	public static readonly Guid TaskDeadline = new Guid("a52a35b3-0e65-44d9-aaa1-f16e92a54718");

	public static readonly Guid DelayAssignment = new Guid("da8cfefa-a25f-4a5e-9477-11e9db1751ed");

	public static readonly Guid MarkedTask = new Guid("e587456a-a905-47bc-bc4a-5b675f58cf30");

	public static readonly Guid MilestoneTask = new Guid("a359ba77-2214-4b58-8f02-967121ecb9f1");

	public static readonly Guid OverAllocatedTask = new Guid("a60ad791-a712-4e5e-b7b2-c95c56794562");

	public static readonly Guid OverAllocatedResource = new Guid("7b2f5d34-b360-4a13-8ad4-aa9dc5d319d0");

	public static readonly Guid OverAllocatedAssignment = new Guid("9feeeb2e-e6be-4b74-a8e2-7283e32c4138");

	public static readonly Guid EarlyFinishTask = new Guid("04fc7b5c-22ec-43f0-9cfe-3325ec760761");

	public static readonly Guid EarlyStartTask = new Guid("f0978726-1539-4b00-9987-0649a09489df");

	public static readonly Guid LateFinishTask = new Guid("01908aa6-7e63-47a6-995e-80a4b28251f2");

	public static readonly Guid LateStartTask = new Guid("c9516ae9-010b-4eac-b302-fe0ca5eb9fbc");

	public static readonly Guid EarnedValueMethodTask = new Guid("a84f85d9-d071-445c-a0b5-46d2074cf1fe");

	public static readonly Guid HyperlinkTask = new Guid("0455e7f2-9160-470c-925a-1059abc9d4c6");

	public static readonly Guid HyperlinkAssignment = new Guid("3391dc31-9ffa-4ba0-9d44-916783709350");

	public static readonly Guid HyperlinkResource = new Guid("4cbbb3e3-ca5e-4e78-bdbd-fcbe18da6f17");

	public static readonly Guid HyperlinkAddressTask = new Guid("573df92a-cc79-485d-81f4-2469f4fb9574");

	public static readonly Guid HyperlinkAddressAssignment = new Guid("b77c9f0b-8b79-4edf-b002-6203ef90ce7f");

	public static readonly Guid HyperlinkAddressResource = new Guid("eb3ba98d-811c-424c-b11a-bc9c1f8cd01e");

	public static readonly Guid HyperlinkHRefAssignment = new Guid("38d5cbe6-97b0-4744-9fee-06a64a8aa9ac");

	public static readonly Guid DurationVarianceTask = new Guid("2499812a-3a73-4fb3-bf01-97c93291716b");

	public static readonly Guid ACWPResource = new Guid("9e3c3045-8429-4728-80e5-cea2731b7859");

	public static readonly Guid ACWPAssignment = new Guid("88e91437-ddee-49a8-97dd-f03a54b036bd");

	public static readonly Guid ACWPTask = new Guid("33505920-4536-497a-80eb-93a05d7a3bcc");

	public static readonly Guid BCWPTask = new Guid("f9cc2486-093c-41cd-bea6-eee61cdba0ef");

	public static readonly Guid BCWPAssignment = new Guid("ca2b751e-9d20-48d7-9517-b0e322197d9a");

	public static readonly Guid BCWPResource = new Guid("8be5e822-ea99-4889-85cc-de3d4649dbbe");

	public static readonly Guid BCWSTask = new Guid("dea2ac52-e6ff-4bda-90f8-fc313563ae2d");

	public static readonly Guid BCWSAssignment = new Guid("699412ef-3360-4d1d-823c-24b987ba6d01");

	public static readonly Guid BCWSResource = new Guid("b40e799c-06d8-452e-846d-85fc83047872");

	public static readonly Guid CPITask = new Guid("148f45f3-4174-4d85-9af3-7bee1808c2cd");

	public static readonly Guid CVTask = new Guid("f62b4ff9-3787-49c9-9547-3df36f9596ed");

	public static readonly Guid CVAssignment = new Guid("2948eab3-45ce-4367-bce2-d0f6b85e50b2");

	public static readonly Guid CVResource = new Guid("fa2279a2-5417-48ab-8c39-1e493f0255a8");

	public static readonly Guid CVPTask = new Guid("e1b65e05-1d09-456e-9af6-d3cf72b44f87");

	public static readonly Guid EACTask = new Guid("8686a01b-455f-4dd4-9fd9-8986848b8086");

	public static readonly Guid SVAssignment = new Guid("f76f333a-2457-4c1c-a9e7-d2390dc47014");

	public static readonly Guid SVResource = new Guid("a8cf337c-9858-43ed-b1b0-9e92fa421fc9");

	public static readonly Guid SVTask = new Guid("2b23cf4a-98a0-46e5-9628-a81446722c4e");

	public static readonly Guid SVPTask = new Guid("ee3ac02a-900f-46c1-b8a7-8077fe6db1f6");

	public static readonly Guid TCPITask = new Guid("abf586c0-9796-4eaf-ace9-677f845b789f");

	public static readonly Guid VACAssignment = new Guid("cb6ec106-540e-4e9a-83df-55eb82913758");

	public static readonly Guid VACResource = new Guid("8acdffef-58dd-4f86-a5b4-b2692c5e5bff");

	public static readonly Guid VACTask = new Guid("acbcf600-8cb5-428a-8276-790218f5df0b");

	public static readonly Guid WBSTask = new Guid("ee813509-3e63-45d7-a038-79a3fbc69c19");

	public static readonly Guid FreeSlackTask = new Guid("69508f27-495f-43d8-a848-4b3ea6073822");

	public static readonly Guid StartSlackTask = new Guid("12fe6875-eac6-4296-8c8c-6c91cde961fb");

	public static readonly Guid TotalSlackTask = new Guid("5cc4d194-d0fc-4cd4-ac39-45edfd696ddf");

	public static readonly Guid CostAssignment = new Guid("02f102bf-105a-40f6-b2c1-50c0349f2601");

	public static readonly Guid CostVarianceResource = new Guid("e1917683-a0df-4bdd-8f64-1052717554a9");

	public static readonly Guid CostVarianceAssignment = new Guid("d0eb857b-0572-4f10-9ee1-f4ecf719f4fb");

	public static readonly Guid CostVarianceTask = new Guid("f6c77784-b05f-4028-9bb4-9768c11316c3");

	public static readonly Guid FixedCostTask = new Guid("1acea310-82b9-4870-895e-12ec5f7495e9");

	public static readonly Guid FixedCostAccrualTask = new Guid("58d9d575-3ab6-4231-b7c8-e3643ef6db50");

	public static readonly Guid OvertimeCostAssignment = new Guid("169d0edf-fdbb-4cb6-a950-4c6ef217fdc3");

	public static readonly Guid RemainingCostResource = new Guid("908f0beb-a291-4b06-a0d9-9b0b069aca46");

	public static readonly Guid RemainingCostAssignment = new Guid("b100670f-d780-4c9e-8073-096a040ae2bd");

	public static readonly Guid RemainingCostTask = new Guid("af3fc898-59af-489f-829e-9ed1b8f1362c");

	public static readonly Guid RemainingOvertimeCostAssignment = new Guid("1b9d9517-28d8-4ad6-8e3a-766ed5164c10");

	public static readonly Guid FinishVarianceTask = new Guid("1fd02453-ea29-419d-bed7-e2aa92508394");

	public static readonly Guid FinishVarianceAssignment = new Guid("47b60efe-85e6-460b-8291-0378c8f8e932");

	public static readonly Guid StartVarianceAssignment = new Guid("cb32d4dd-841a-44fc-a824-1d746fb2076c");

	public static readonly Guid StartVarianceTask = new Guid("475ff8e0-90b4-4b0f-85e3-40aae0a9058d");

	public static readonly Guid WorkVarianceTask = new Guid("4df6fcc6-1669-4bb3-8e43-f4f706edba46");

	public static readonly Guid WorkVarianceResource = new Guid("ea280c0e-bbdc-4b16-b224-ceb041554a31");

	public static readonly Guid WorkVarianceAssignment = new Guid("c36fbefb-7727-4938-8e36-0e56cdaf2db2");

	public static readonly Guid AssignmentActWork = new Guid("768ECF9D-7C94-4A9F-A114-CE29D613CEF1");

	public static readonly Guid TaskMode = new Guid("b3f0418b-dd60-4bd2-b14b-3595b8f3ef9c");

	public static readonly Guid Author = new Guid("7f75e6cb-5942-4dfa-b255-2dac319d0b74");

	public static readonly Guid Company = new Guid("1844f282-eedb-4e80-8f99-72631a463ccd");

	public static readonly Guid Category = new Guid("04de85f1-6cc3-43c4-a83e-6e1e0120df97");

	public static readonly Guid Keywords = new Guid("5117e936-e976-4d94-82ad-564de6bdf94a");

	public static readonly Guid Manager = new Guid("3782da59-46e2-4590-aa79-fda9c75d28eb");

	public static readonly Guid Revision = new Guid("a2099ccf-bfd3-40f9-9de7-a593fe0cec83");

	public static readonly Guid Subject = new Guid("5171f1eb-6f4c-42bf-9b24-2a67535b454b");

	public static readonly Guid TaskLevelingDelay = new Guid("D5C8AC25-A82D-4090-8643-4C141FF79AF8");

	public static readonly Guid TaskPreleveledStart = new Guid("E3F368FC-4074-4B2F-9151-BE0CE6D5B01A");

	public static readonly Guid TaskPreleveledFinish = new Guid("CB3321E0-72FF-4EF7-992E-039345C47013");

	public static readonly Guid TaskScheduleDuration = new Guid("C4B85031-C560-4204-92CC-C45FA56A1579");

	public static readonly Guid TaskScheduleStart = new Guid("DB0DD42E-C79A-495C-8A63-42366CC01433");

	public static readonly Guid TaskScheduleFinish = new Guid("DF60EB43-AF5C-444F-B68E-FD00DBC42FFB");

	public static readonly Guid TaskSPI = new Guid("57E33F44-86B8-4457-B860-1DF9611943A2");

	public static readonly Guid PortfolioAnalysesSummaryViewUid = new Guid("07D22EB6-C790-470c-903A-A27D305D9BB9");

	public static readonly Guid SelectTasksForTLViewUID = new Guid("89E8E268-D769-4811-B49E-4E07B86770FF");

	public static readonly Guid ResourceRequiresEngagements = new Guid("0C9C97E2-5A24-4BF4-AE69-CED1B60F7A4D");

	public static readonly Guid EngagementSubmitterResName = new Guid("7A5C0DE5-64E6-4946-A9A0-6013270FA70E");

	public static readonly Guid EngagementName = new Guid("E2F71DA2-803B-48A1-B85f-73D10D34EAEF");

	public static readonly Guid EngagementProjectName = new Guid("9811DC38-289E-4A43-8410-93A5F34F6E71");

	public static readonly Guid EngagementReviewerResName = new Guid("87762373-6405-48DF-851D-70B6B5E5E55C");

	public static readonly Guid EngagementResName = new Guid("B0DA0651-AEC2-4C34-A83F-A9159B1847CC");

	public static readonly Guid EngagementState = new Guid("D27839C6-1387-42E1-8F91-1A90B85BA1F9");

	public static readonly Guid EngagementStartDate = new Guid("69213654-A589-4117-9559-843653EDAFC9");

	public static readonly Guid EngagementFinishDate = new Guid("D91FEEB5-FE70-4B35-A8C6-CFA5AE62AC02");

	public static readonly Guid EngagementWork = new Guid("B6B8EF22-BFDE-45AE-BA75-1525869B3C5F");

	public static readonly Guid EngagementMaxUnit = new Guid("935B6CA9-664C-442f-9562-30358A0FCFD6");

	public static readonly Guid EngagementLastModified = new Guid("F09A9FDA-A529-4D94-95B7-E0B1B5BD2BEC");

	public static readonly Guid EngagementCreatedDate = new Guid("83FAB946-E91E-4578-9B2D-38B78992DB1C");

	public static readonly Guid EngagementSubmittedDate = new Guid("0E1BD184-668E-49E2-9AD5-B9348A9E7E0F");

	public static readonly Guid EngagementReviewedDate = new Guid("257DFAD1-B630-4C6F-95AA-C2BA53DCB3EE");

	public static readonly Guid EngagementProposedStartDate = new Guid("2D1CA8A8-1647-499C-818B-5242A72BF763");

	public static readonly Guid EngagementProposedFinishDate = new Guid("D74CF1BA-BD6D-4820-9D99-73EC6F050CA0");

	public static readonly Guid EngagementProposedWork = new Guid("A42D1363-D962-4E4C-873F-B4F92798666E");

	public static readonly Guid EngagementProposedMaxUnit = new Guid("94DBF221-4542-4849-AF2D-2932AEC55FF5");

	public static readonly Guid EngagementCommittedStartDate = new Guid("7DE3A17E-B226-4140-B500-0B971800DC9B");

	public static readonly Guid EngagementCommittedFinishDate = new Guid("F5D36FEB-DDEA-4734-A322-3BCE653DA86E");

	public static readonly Guid EngagementCommittedWork = new Guid("F15399C5-50E9-40E3-8332-9BFCCBBEB891");

	public static readonly Guid EngagementCommittedMaxUnit = new Guid("0C753A03-F401-4590-B38B-BFF91E116DF1");

	public static readonly Guid AccrueAt = new Guid("eb414df3-7b8a-4f69-8972-ec2d0314c251");

	public static readonly Guid Active = new Guid("abd2892f-0e2c-4ef7-84a0-8fac31cc7ca7");

	public static readonly Guid BaseCalendar = new Guid("d66decc9-d830-4c59-ac15-c9f8c5588d9c");

	public static readonly Guid BookingType = new Guid("bb8bf908-7ea7-447b-af15-5173f20ab82e");

	public static readonly Guid CostCenter = new Guid("d231a087-10a2-42c3-ab91-5b0bb4ce30fd");

	public static readonly Guid CostPerUse = new Guid("4d491da2-3afe-48e3-a4ee-f4dde6146836");

	public static readonly Guid EarlistAvailable = new Guid("00005520-b0fe-48b3-bd3b-6b5022c827d8");

	public static readonly Guid Generic = new Guid("14456aee-6ee8-4b33-b722-621069b3fbd1");

	public static readonly Guid LatestAvailable = new Guid("0000430c-198a-4210-a5cd-9c846a1e248a");

	public static readonly Guid MaxUnits = new Guid("e58a6f3c-ddbc-4829-9ca4-fb0e41947caa");

	public static readonly Guid OvertimeRate = new Guid("87b3c83f-82a8-4a96-abd6-26a361fda7fe");

	public static readonly Guid StandardRate = new Guid("13440dab-332e-4eb3-8da6-280607a55310");

	public static readonly Guid TimesheetManager = new Guid("00005041-d210-4a69-97ad-d1be2c3f9e13");

	public static readonly Guid ResourceEmailAddress = new Guid("34E7E374-3141-41D3-9FBD-DE5F9C379BA0");

	public static readonly Guid ViewReportEngagementDetails = new Guid("825EC556-3ADF-4538-AE20-2EC4F9B96404");

	public static readonly Guid ViewReportEngagementSummary = new Guid("BF803E4D-9E52-4D4B-A977-D0AD20E44574");

	public static readonly Guid ViewReportProjectEngagementSummary = new Guid("A6A365E9-1756-4C96-B9A4-19BDB3B24AD9");

	public static readonly Guid ViewReportEngagementDetails2 = new Guid("E5251203-189A-4FB2-98D6-4CEBB11BCC05");

	public static readonly Guid ViewReportEngagementSummary2 = new Guid("EF1046E0-343B-464B-8D59-C285907A7ED0");

	public static readonly Guid ViewReportProjectEngagementSummary2 = new Guid("066EC3A3-84D5-41A7-A8CA-7A8EAFBB7A7E");
}
