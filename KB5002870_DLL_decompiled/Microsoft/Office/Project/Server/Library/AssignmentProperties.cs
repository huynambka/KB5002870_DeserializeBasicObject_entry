namespace Microsoft.Office.Project.Server.Library;

public class AssignmentProperties
{
	public class AssignmentGuid
	{
		public const int WinProjId = 255852544;

		public const string ColumnName = "AssignmentGUID";

		public const PropertyType Type = PropertyType.UidEng96;
	}

	public class TaskGuid
	{
		public const int WinProjId = 255852545;

		public const string ColumnName = "TaskGUID";

		public const PropertyType Type = PropertyType.UidEng96;
	}

	public class ResourceGuid
	{
		public const int WinProjId = 255852546;

		public const string ColumnName = "ResourceGUID";

		public const PropertyType Type = PropertyType.UidEng96;
	}

	public class TaskId
	{
		public const int WinProjId = 255852547;

		public const string PropertyUid = "2B941172-B9EB-4547-A53B-D7A8786D2F1B";

		public const string ColumnName = "TaskID";

		public const PropertyType Type = PropertyType.ExIdEng96;
	}

	public class ResourceId
	{
		public const int WinProjId = 255852548;

		public const string ColumnName = "ResID";

		public const PropertyType Type = PropertyType.ExIdEng96;
	}

	public class TaskName
	{
		public const int WinProjId = 255852549;

		public const string PropertyUid = "0C691709-9A05-4DBE-950C-A4C5570D0931";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "TASK_NAME";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class ResourceName
	{
		public const int WinProjId = 255852550;

		public const string PropertyUid = "8FCCC5B8-C14F-4E9E-8569-FB9995E7C072";

		public const string ColumnName = "RES_NAME";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Units
	{
		public const int WinProjId = 255852551;

		public const string PropertyUid = "8E012374-3DC8-4E50-AE9D-7C5270EFD6D3";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_UNITS";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.UnitsEng96;
	}

	public class Work
	{
		public const int WinProjId = 255852552;

		public const string PropertyUid = "AC23A921-7041-49A7-89FC-20891460574D";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_WORK";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class OvertimeWork
	{
		public const int WinProjId = 255852553;

		public const string PropertyUid = "4FB3D805-F5EF-4952-90E0-4E976B2C2A73";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_OVT_WORK";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class ActualWork
	{
		public const int WinProjId = 255852554;

		public const string PropertyUid = "1830963C-B739-4185-BEEC-8304A5E0105E";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_ACT_WORK";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class RegularWork
	{
		public const int WinProjId = 255852555;

		public const string PropertyUid = "F5B8ED42-DEE8-4B50-BB30-3279A3D340B4";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_REG_WORK";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class RemainingWork
	{
		public const int WinProjId = 255852556;

		public const string PropertyUid = "66B501D8-A6D9-4BBE-AA3B-8133BEEA0FA7";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_REM_WORK";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class ActualOvertimeWork
	{
		public const int WinProjId = 255852557;

		public const string PropertyUid = "C9B743AF-F7C2-4914-BCD7-7AC66F4E9517";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_ACT_OVT_WORK";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class RemainingOvertimeWork
	{
		public const int WinProjId = 255852558;

		public const string PropertyUid = "7FDD5391-4644-49AF-8221-260896B9FBAF";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_REM_OVT_WORK";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class CumulativeWork
	{
		public const int WinProjId = 255852559;

		public const string ColumnName = "CumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class AssignmentBaselineWork
	{
		public const int WinProjId = 255852560;

		public const string PropertyUid = "E299A27E-4DE8-4d82-AB8F-CD704EAED7B7";

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_WORK_0";

		public const Classification PropertyClassification = Classification.Baseline;

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class OverallocatedWork
	{
		public const int WinProjId = 255852561;

		public const string ColumnName = "OverallocatedWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class PercentAllocation
	{
		public const int WinProjId = 255852562;

		public const string ColumnName = "PercentAllocation";

		public const PropertyType Type = PropertyType.R8PctEng96;
	}

	public class Peak
	{
		public const int WinProjId = 255852563;

		public const string ColumnName = "Peak";

		public const PropertyType Type = PropertyType.UnitsEng96;
	}

	public class StartDate
	{
		public const int WinProjId = 255852564;

		public const string PropertyUid = "D88CB3FF-F276-4F1F-8AB8-2701029E185B";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_START_DATE";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class FinishDate
	{
		public const int WinProjId = 255852565;

		public const string PropertyUid = "F9D29ABD-DFD9-4747-BBE6-ED0F4A10A0CF";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_FINISH_DATE";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class ActualStart
	{
		public const int WinProjId = 255852566;

		public const string PropertyUid = "6D02E635-D40E-4A70-B7D6-368E0C8E1DB5";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_ACT_START";

		public const Classification PropertyClassification = Classification.Cost;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class ActualFinish
	{
		public const int WinProjId = 255852567;

		public const string PropertyUid = "883f0cb7-9084-499d-bfc9-0524cdf6b4e4";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_ACT_FINISH";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class ResumeDate
	{
		public const int WinProjId = 255852568;

		public const string PropertyUid = "F7A6BD5D-F9ED-4805-BB00-A748E124950F";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_RESUME_DATE";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Delay
	{
		public const int WinProjId = 255852569;

		public const string PropertyUid = "DA8CFEFA-A25F-4A5E-9477-11E9DB1751ED";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_DELAY";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class Cost
	{
		public const int WinProjId = 255852570;

		public const string PropertyUid = "0714EE4B-821B-4ECF-935F-82F7CBED484E";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_COST";

		public const Classification PropertyClassification = Classification.Cost;

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class OvertimeCost
	{
		public const int WinProjId = 255852571;

		public const string PropertyUid = "5D06907D-3B82-4244-9A9C-B2E78EA976A7";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_OVT_COST";

		public const Classification PropertyClassification = Classification.Cost;

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class ActualCost
	{
		public const int WinProjId = 255852572;

		public const string PropertyUid = "2ABCCFD3-5CCB-4237-8786-FCE16CDC0838";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_ACT_COST";

		public const Classification PropertyClassification = Classification.Cost;

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class RemainingCost
	{
		public const int WinProjId = 255852573;

		public const string PropertyUid = "62D2E901-B998-4439-B227-29B5B412C91F";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_REM_COST";

		public const Classification PropertyClassification = Classification.Cost;

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class ActualOvertimeCost
	{
		public const int WinProjId = 255852574;

		public const string PropertyUid = "203E6744-1E7E-4D65-8DF9-EE17257D6B25";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_ACT_OVT_COST";

		public const Classification PropertyClassification = Classification.Cost;

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class RemainingOvertimeCost
	{
		public const int WinProjId = 255852575;

		public const string PropertyUid = "A54D9BC5-1925-42C4-B824-9D2E59374575";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_REM_OVT_COST";

		public const Classification PropertyClassification = Classification.Cost;

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class AssignmentBaselineCost
	{
		public const int WinProjId = 255852576;

		public const string PropertyUid = "E299A27E-4DE8-4d82-AB8F-CD704EAED7B7";

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_0";

		public const Classification PropertyClassification = Classification.Baseline;

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class CumulativeCost
	{
		public const int WinProjId = 255852577;

		public const string ColumnName = "CumulativeCost";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Bcws
	{
		public const int WinProjId = 255852578;

		public const string PropertyUid = "4B0A5196-50E1-40FB-AC97-938B6187AD87";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_BCWS";

		public const Classification PropertyClassification = Classification.Cost;

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Bcwp
	{
		public const int WinProjId = 255852579;

		public const string PropertyUid = "72E92866-7339-4C9C-91BF-30282189F5A7";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_BCWP";

		public const Classification PropertyClassification = Classification.Cost;

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Acwp
	{
		public const int WinProjId = 255852580;

		public const string PropertyUid = "F5E74E0D-EC31-4F6F-9BD6-FC95ABB6CA4C";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_ACWP";

		public const Classification PropertyClassification = Classification.Cost;

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class ScheduleVariance
	{
		public const int WinProjId = 255852581;

		public const string PropertyUid = "f7aaca8c-0f49-45b7-81e4-1612b90592e6";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_SV";

		public const Classification PropertyClassification = Classification.Cost;

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class CostVariance
	{
		public const int WinProjId = 255852582;

		public const string PropertyUid = "5b1df779-dda3-4443-892c-b75242a93875";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_COST_VAR";

		public const Classification PropertyClassification = Classification.Cost;

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class WorkContour
	{
		public const int WinProjId = 255852583;

		public const string PropertyUid = "46266F1C-2E66-4B12-8D7E-8D6D55F75E6C";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_WORK_CONTOUR";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.ContourTypeEng96;
	}

	public class ReservedContourUserEdited
	{
		public const int WinProjId = 255852584;

		public const string ColumnName = "Reserved_ContourUserEdited";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class ReservedHasActualStart
	{
		public const int WinProjId = 255852585;

		public const string ColumnName = "Reserved_HasActualStart";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class ReservedHasActualFinish
	{
		public const int WinProjId = 255852586;

		public const string ColumnName = "Reserved_HasActualFinish";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class PercentWorkComplete
	{
		public const int WinProjId = 255852587;

		public const string PropertyUid = "8E9AE114-DB47-4074-A6E6-4C6F28982CDC";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_PCT_WORK_COMPLETE";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.PercentEng96;
	}

	public class ProjectName
	{
		public const int WinProjId = 255852588;

		public const string PropertyUid = "00BDC0C0-FE7F-469E-82E7-802CD8637A69";

		public const string ColumnName = "ProjectName";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class NextForTask
	{
		public const int WinProjId = 255852589;

		public const string ColumnName = "NextForTask";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class NextForResource
	{
		public const int WinProjId = 255852590;

		public const string ColumnName = "NextForResource";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class TaskElem
	{
		public const int WinProjId = 255852591;

		public const string ColumnName = "TaskElem";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class ResourceElem
	{
		public const int WinProjId = 255852592;

		public const string ColumnName = "ResourceElem";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class RemainingWorkTable
	{
		public const int WinProjId = 255852593;

		public const string ColumnName = "RemainingWorkTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class ActualWorkTable
	{
		public const int WinProjId = 255852594;

		public const string ColumnName = "ActualWorkTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class ActualOvertimeWorkTable
	{
		public const int WinProjId = 255852595;

		public const string ColumnName = "ActualOvertimeWorkTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class BaselineWorkTable
	{
		public const int WinProjId = 255852596;

		public const string ColumnName = "BaselineWorkTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class BaselineCostTable
	{
		public const int WinProjId = 255852597;

		public const string ColumnName = "BaselineCostTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class BaselineSplits
	{
		public const int WinProjId = 255852598;

		public const string ColumnName = "BaselineSplits";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class DelayFormat
	{
		public const int WinProjId = 255852599;

		public const string PropertyUid = "EBA655F9-C5DC-4F18-87F3-C9C76D072A2B";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_DELAY_FMT";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class ScheduleWorkUnits
	{
		public const int WinProjId = 255852600;

		public const string ColumnName = "SchedWorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class OvertimeWorkUnits
	{
		public const int WinProjId = 255852601;

		public const string ColumnName = "OvtWorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class RegularWorkUnits
	{
		public const int WinProjId = 255852602;

		public const string ColumnName = "RegularWorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class ActualWorkUnits
	{
		public const int WinProjId = 255852603;

		public const string ColumnName = "ActualWorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class RemainingWorkUnits
	{
		public const int WinProjId = 255852604;

		public const string ColumnName = "RemainingWorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class ActualOvertimeWorkUnits
	{
		public const int WinProjId = 255852605;

		public const string ColumnName = "ActualOvtWorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class RemainingOvertimeWorkUnits
	{
		public const int WinProjId = 255852606;

		public const string ColumnName = "RemainingOvtWorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class BaselineWorkUnits
	{
		public const int WinProjId = 255852607;

		public const string ColumnName = "BaselineWorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class ReservedLastUpdatedMessageStart
	{
		public const int WinProjId = 255852608;

		public const string ColumnName = "Reserved_LastUpdatedMsgStart";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class ReservedLastUpdatedMessageFinish
	{
		public const int WinProjId = 255852609;

		public const string ColumnName = "Reserved_LastUpdatedMsgFinish";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class ReferenceSchedulePlusTask
	{
		public const int WinProjId = 255852610;

		public const string ColumnName = "refSPlusTask";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class ReservedMessageUniqueId
	{
		public const int WinProjId = 255852611;

		public const string ColumnName = "Reserved_MsgUniqueID";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class ReservedIsNull
	{
		public const int WinProjId = 255852612;

		public const string ColumnName = "Reserved_IsNull";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class IsHighlighted
	{
		public const int WinProjId = 255852613;

		public const string ColumnName = "IsHighlighted";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class HasNotes
	{
		public const int WinProjId = 255852614;

		public const string PropertyUid = "DDFE4F86-904E-4CEB-B712-86F62612FDA4";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_HAS_NOTES";

		public const Classification PropertyClassification = Classification.Optional;

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class RtfNotes
	{
		public const int WinProjId = 255852615;

		public const string PropertyUid = "DBA35E54-B0C7-4E30-9BB4-41F51D23C118";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_RTF_NOTES";

		public const Classification PropertyClassification = Classification.Optional;

		public const PropertyType Type = PropertyType.RtfEng96;
	}

	public class IsConfirmed
	{
		public const int WinProjId = 255852616;

		public const string PropertyUid = "45034FD1-5142-48E8-8A95-D59BF82EC260";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_IS_CONFIRMED";

		public const Classification PropertyClassification = Classification.NotNeeded;

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class ResponsePending
	{
		public const int WinProjId = 255852617;

		public const string PropertyUid = "B818FBE9-52B6-49C5-9EEB-A8A1CC49D56C";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_RESPONSE_PENDING";

		public const Classification PropertyClassification = Classification.NotNeeded;

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class UpdateNeeded
	{
		public const int WinProjId = 255852618;

		public const string PropertyUid = "454814CC-0341-4FD1-8F3E-E266DDA0D8FD";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_UPDATE_NEEDED";

		public const Classification PropertyClassification = Classification.NotNeeded;

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class TeamStatusPending
	{
		public const int WinProjId = 255852619;

		public const string PropertyUid = "7553650A-C4FF-4562-807C-25001C651B14";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_TEAM_STATUS_PENDING";

		public const Classification PropertyClassification = Classification.NotNeeded;

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class ReservedEmailNone
	{
		public const int WinProjId = 255852620;

		public const string ColumnName = "Reserved_EmailNone";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class ReservedMessageSchedulePlusId
	{
		public const int WinProjId = 255852621;

		public const string ColumnName = "Reserved_MsgSchedPlusID";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class ReservedHasPageBreak
	{
		public const int WinProjId = 255852622;

		public const string ColumnName = "Reserved_HasPageBreak";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Notes
	{
		public const int WinProjId = 255852623;

		public const string PropertyUid = "46ef582e-2263-4ce3-ab98-40dc4f67ae2d";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_NOTES";

		public const Classification PropertyClassification = Classification.Optional;

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class CostRateTable
	{
		public const int WinProjId = 255852624;

		public const string PropertyUid = "B1663678-674A-4A6F-AE7F-05F0CC82F3DF";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_COST_RATE_TABLE";

		public const PropertyType Type = PropertyType.RateTableEng96;
	}

	public class ReservedInternalChangedBits
	{
		public const int WinProjId = 255852625;

		public const string ColumnName = "Reserved_InternalChangedBits";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class IndicatorFlag
	{
		public const int WinProjId = 255852626;

		public const string ColumnName = "IndicatorFlag";

		public const PropertyType Type = PropertyType.IndicatorEng96;
	}

	public class ReservedIsVisibleAsTask
	{
		public const int WinProjId = 255852627;

		public const string ColumnName = "Reserved_IsVisibleAsTask";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class ReservedIsVisibleAsResource
	{
		public const int WinProjId = 255852628;

		public const string ColumnName = "Reserved_IsVisibleAsResource";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Parent
	{
		public const int WinProjId = 255852629;

		public const string ColumnName = "Parent";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Application
	{
		public const int WinProjId = 255852630;

		public const string ColumnName = "Application";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class ActualExceptions
	{
		public const int WinProjId = 255852631;

		public const string ColumnName = "ActualExceptions";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Text1
	{
		public const int WinProjId = 255852632;

		public const string ColumnName = "Text1";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text2
	{
		public const int WinProjId = 255852633;

		public const string ColumnName = "Text2";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text3
	{
		public const int WinProjId = 255852634;

		public const string ColumnName = "Text3";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text4
	{
		public const int WinProjId = 255852635;

		public const string ColumnName = "Text4";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text5
	{
		public const int WinProjId = 255852636;

		public const string ColumnName = "Text5";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text6
	{
		public const int WinProjId = 255852637;

		public const string ColumnName = "Text6";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text7
	{
		public const int WinProjId = 255852638;

		public const string ColumnName = "Text7";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text8
	{
		public const int WinProjId = 255852639;

		public const string ColumnName = "Text8";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text9
	{
		public const int WinProjId = 255852640;

		public const string ColumnName = "Text9";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text10
	{
		public const int WinProjId = 255852641;

		public const string ColumnName = "Text10";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Start1
	{
		public const int WinProjId = 255852642;

		public const string ColumnName = "Start1";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Start2
	{
		public const int WinProjId = 255852643;

		public const string ColumnName = "Start2";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Start3
	{
		public const int WinProjId = 255852644;

		public const string ColumnName = "Start3";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Start4
	{
		public const int WinProjId = 255852645;

		public const string ColumnName = "Start4";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Start5
	{
		public const int WinProjId = 255852646;

		public const string ColumnName = "Start5";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Finish1
	{
		public const int WinProjId = 255852647;

		public const string ColumnName = "Finish1";

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Finish2
	{
		public const int WinProjId = 255852648;

		public const string ColumnName = "Finish2";

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Finish3
	{
		public const int WinProjId = 255852649;

		public const string ColumnName = "Finish3";

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Finish4
	{
		public const int WinProjId = 255852650;

		public const string ColumnName = "Finish4";

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Finish5
	{
		public const int WinProjId = 255852651;

		public const string ColumnName = "Finish5";

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Number1
	{
		public const int WinProjId = 255852652;

		public const string ColumnName = "Number1";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class Number2
	{
		public const int WinProjId = 255852653;

		public const string ColumnName = "Number2";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class Number3
	{
		public const int WinProjId = 255852654;

		public const string ColumnName = "Number3";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class Number4
	{
		public const int WinProjId = 255852655;

		public const string ColumnName = "Number4";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class Number5
	{
		public const int WinProjId = 255852656;

		public const string ColumnName = "Number5";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class Duration1
	{
		public const int WinProjId = 255852657;

		public const string ColumnName = "Duration1";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class Duration2
	{
		public const int WinProjId = 255852658;

		public const string ColumnName = "Duration2";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class Duration3
	{
		public const int WinProjId = 255852659;

		public const string ColumnName = "Duration3";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class Duration1DisplayUnits
	{
		public const int WinProjId = 255852660;

		public const string ColumnName = "Duration1DisplayUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Duration2DisplayUnits
	{
		public const int WinProjId = 255852661;

		public const string ColumnName = "Duration2DisplayUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Duration3DisplayUnits
	{
		public const int WinProjId = 255852662;

		public const string ColumnName = "Duration3DisplayUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Cost1
	{
		public const int WinProjId = 255852663;

		public const string ColumnName = "Cost1";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Cost2
	{
		public const int WinProjId = 255852664;

		public const string ColumnName = "Cost2";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Cost3
	{
		public const int WinProjId = 255852665;

		public const string ColumnName = "Cost3";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Flag10
	{
		public const int WinProjId = 255852666;

		public const string ColumnName = "Flag10";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Flag1
	{
		public const int WinProjId = 255852667;

		public const string ColumnName = "Flag1";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Flag2
	{
		public const int WinProjId = 255852668;

		public const string ColumnName = "Flag2";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Flag3
	{
		public const int WinProjId = 255852669;

		public const string ColumnName = "Flag3";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Flag4
	{
		public const int WinProjId = 255852670;

		public const string ColumnName = "Flag4";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Flag5
	{
		public const int WinProjId = 255852671;

		public const string ColumnName = "Flag5";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Flag6
	{
		public const int WinProjId = 255852672;

		public const string ColumnName = "Flag6";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Flag7
	{
		public const int WinProjId = 255852673;

		public const string ColumnName = "Flag7";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Flag8
	{
		public const int WinProjId = 255852674;

		public const string ColumnName = "Flag8";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Flag9
	{
		public const int WinProjId = 255852675;

		public const string ColumnName = "Flag9";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class HasLinkedFields
	{
		public const int WinProjId = 255852676;

		public const string PropertyUid = "EB3E19BB-483E-4824-8DFB-1502C07AA659";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_HAS_LINKED_FIELDS";

		public const Classification PropertyClassification = Classification.NotNeeded;

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class ReservedLinkedProperties
	{
		public const int WinProjId = 255852677;

		public const string ColumnName = "Reserved_LinkedProps";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class IsAssignment
	{
		public const int WinProjId = 255852678;

		public const string ColumnName = "IsAssign";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class IsOverallocated
	{
		public const int WinProjId = 255852679;

		public const string PropertyUid = "1991C693-0AA5-456C-9F8B-5FA4B6D1762B";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_IS_OVERALLOCATED";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Delete
	{
		public const int WinProjId = 255852680;

		public const string ColumnName = "Delete";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class AppendNotes
	{
		public const int WinProjId = 255852681;

		public const string ColumnName = "AppendNotes";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class UidOriginal
	{
		public const int WinProjId = 255852682;

		public const string ColumnName = "UIDOrig";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class ExternalEditBits
	{
		public const int WinProjId = 255852683;

		public const string ColumnName = "ExternalEditBits";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class TimeScaleData
	{
		public const int WinProjId = 255852684;

		public const string ColumnName = "TimeScaleData";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class ReservedIsLinkSource
	{
		public const int WinProjId = 255852685;

		public const string ColumnName = "Reserved_IsLinkSource";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class TaskSummaryName
	{
		public const int WinProjId = 255852686;

		public const string ColumnName = "TASK_SUMMARY_NAME";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class ReservedWorkGroupMessageCounter
	{
		public const int WinProjId = 255852687;

		public const string ColumnName = "Reserved_WkgpMsgCounter";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class ActualCostTable
	{
		public const int WinProjId = 255852688;

		public const string ColumnName = "ActualCostTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class LevelingDelay
	{
		public const int WinProjId = 255852689;

		public const string PropertyUid = "C4E39D2B-64D3-4DAB-AE48-A74E7715DA85";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_LEVELING_DELAY";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class AssignmentBaselineStart
	{
		public const int WinProjId = 255852690;

		public const string PropertyUid = "E299A27E-4DE8-4d82-AB8F-CD704EAED7B7";

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_START_0";

		public const Classification PropertyClassification = Classification.Baseline;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class AssignmentBaselineFinish
	{
		public const int WinProjId = 255852691;

		public const string PropertyUid = "E299A27E-4DE8-4d82-AB8F-CD704EAED7B7";

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_FINISH_0";

		public const Classification PropertyClassification = Classification.Baseline;

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Name
	{
		public const int WinProjId = 255852692;

		public const string PropertyUid = "8D2FAE2E-7637-4aef-A21D-94D269A03740";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_NAME";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class SharedResourceAssignmentSummaryTask
	{
		public const int WinProjId = 255852693;

		public const string ColumnName = "SharedResAssignSummaryTask";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class HyperlinkId
	{
		public const int WinProjId = 255852694;

		public const string ColumnName = "HyperlinkID";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Pihl
	{
		public const int WinProjId = 255852695;

		public const string ColumnName = "Pihl";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class HyperlinkFriendlyName
	{
		public const int WinProjId = 255852696;

		public const string PropertyUid = "35f2e4e3-a1a7-4883-9783-02bff40dc6dc";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_HYPERLINK_FRIENDLY_NAME";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.HLFriendlyName;
	}

	public class HyperlinkAddress
	{
		public const int WinProjId = 255852697;

		public const string PropertyUid = "318d2d8d-ec0a-49af-8b9b-45b8831a4862";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_HYPERLINK_ADDRESS";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.HLTarget;
	}

	public class HyperlinkSubAddress
	{
		public const int WinProjId = 255852698;

		public const string PropertyUid = "e39df1f1-38a1-4a5a-be24-b7c1c9f3cb52";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_HYPERLINK_SUB_ADDRESS";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.HLLocation;
	}

	public class HyperlinkHref
	{
		public const int WinProjId = 255852699;

		public const string PropertyUid = "38D5CBE6-97B0-4744-9FEE-06A64A8AA9AC";

		public const string ColumnName = "HyperlinkHref";

		public const PropertyType Type = PropertyType.HLRef;
	}

	public class HyperlinkHandle
	{
		public const int WinProjId = 255852700;

		public const string ColumnName = "Hhlink";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class ReservedHasHyperlink
	{
		public const int WinProjId = 255852701;

		public const string ColumnName = "Reserved_HasHyperlink";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class ExternalEditReferenceData
	{
		public const int WinProjId = 255852702;

		public const string PropertyUid = "26D070CF-8C64-491C-B0A8-C704E565B365";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "EXT_EDIT_REF_DATA";

		public const Classification PropertyClassification = Classification.NotNeeded;

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Cost4
	{
		public const int WinProjId = 255852703;

		public const string ColumnName = "Cost4";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Cost5
	{
		public const int WinProjId = 255852704;

		public const string ColumnName = "Cost5";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Cost6
	{
		public const int WinProjId = 255852705;

		public const string ColumnName = "Cost6";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Cost7
	{
		public const int WinProjId = 255852706;

		public const string ColumnName = "Cost7";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Cost8
	{
		public const int WinProjId = 255852707;

		public const string ColumnName = "Cost8";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Cost9
	{
		public const int WinProjId = 255852708;

		public const string ColumnName = "Cost9";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Cost10
	{
		public const int WinProjId = 255852709;

		public const string ColumnName = "Cost10";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Date1
	{
		public const int WinProjId = 255852710;

		public const string ColumnName = "Date1";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Date2
	{
		public const int WinProjId = 255852711;

		public const string ColumnName = "Date2";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Date3
	{
		public const int WinProjId = 255852712;

		public const string ColumnName = "Date3";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Date4
	{
		public const int WinProjId = 255852713;

		public const string ColumnName = "Date4";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Date5
	{
		public const int WinProjId = 255852714;

		public const string ColumnName = "Date5";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Date6
	{
		public const int WinProjId = 255852715;

		public const string ColumnName = "Date6";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Date7
	{
		public const int WinProjId = 255852716;

		public const string ColumnName = "Date7";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Date8
	{
		public const int WinProjId = 255852717;

		public const string ColumnName = "Date8";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Date9
	{
		public const int WinProjId = 255852718;

		public const string ColumnName = "Date9";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Date10
	{
		public const int WinProjId = 255852719;

		public const string ColumnName = "Date10";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Duration4
	{
		public const int WinProjId = 255852720;

		public const string ColumnName = "Duration4";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class Duration5
	{
		public const int WinProjId = 255852721;

		public const string ColumnName = "Duration5";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class Duration6
	{
		public const int WinProjId = 255852722;

		public const string ColumnName = "Duration6";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class Duration7
	{
		public const int WinProjId = 255852723;

		public const string ColumnName = "Duration7";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class Duration8
	{
		public const int WinProjId = 255852724;

		public const string ColumnName = "Duration8";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class Duration9
	{
		public const int WinProjId = 255852725;

		public const string ColumnName = "Duration9";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class Duration10
	{
		public const int WinProjId = 255852726;

		public const string ColumnName = "Duration10";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class Finish6
	{
		public const int WinProjId = 255852727;

		public const string ColumnName = "Finish6";

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Finish7
	{
		public const int WinProjId = 255852728;

		public const string ColumnName = "Finish7";

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Finish8
	{
		public const int WinProjId = 255852729;

		public const string ColumnName = "Finish8";

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Finish9
	{
		public const int WinProjId = 255852730;

		public const string ColumnName = "Finish9";

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Finish10
	{
		public const int WinProjId = 255852731;

		public const string ColumnName = "Finish10";

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Flag11
	{
		public const int WinProjId = 255852732;

		public const string ColumnName = "Flag11";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Flag12
	{
		public const int WinProjId = 255852733;

		public const string ColumnName = "Flag12";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Flag13
	{
		public const int WinProjId = 255852734;

		public const string ColumnName = "Flag13";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Flag14
	{
		public const int WinProjId = 255852735;

		public const string ColumnName = "Flag14";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Flag15
	{
		public const int WinProjId = 255852736;

		public const string ColumnName = "Flag15";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Flag16
	{
		public const int WinProjId = 255852737;

		public const string ColumnName = "Flag16";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Flag17
	{
		public const int WinProjId = 255852738;

		public const string ColumnName = "Flag17";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Flag18
	{
		public const int WinProjId = 255852739;

		public const string ColumnName = "Flag18";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Flag19
	{
		public const int WinProjId = 255852740;

		public const string ColumnName = "Flag19";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Flag20
	{
		public const int WinProjId = 255852741;

		public const string ColumnName = "Flag20";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Number6
	{
		public const int WinProjId = 255852742;

		public const string ColumnName = "Number6";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class Number7
	{
		public const int WinProjId = 255852743;

		public const string ColumnName = "Number7";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class Number8
	{
		public const int WinProjId = 255852744;

		public const string ColumnName = "Number8";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class Number9
	{
		public const int WinProjId = 255852745;

		public const string ColumnName = "Number9";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class Number10
	{
		public const int WinProjId = 255852746;

		public const string ColumnName = "Number10";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class Number11
	{
		public const int WinProjId = 255852747;

		public const string ColumnName = "Number11";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class Number12
	{
		public const int WinProjId = 255852748;

		public const string ColumnName = "Number12";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class Number13
	{
		public const int WinProjId = 255852749;

		public const string ColumnName = "Number13";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class Number14
	{
		public const int WinProjId = 255852750;

		public const string ColumnName = "Number14";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class Number15
	{
		public const int WinProjId = 255852751;

		public const string ColumnName = "Number15";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class Number16
	{
		public const int WinProjId = 255852752;

		public const string ColumnName = "Number16";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class Number17
	{
		public const int WinProjId = 255852753;

		public const string ColumnName = "Number17";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class Number18
	{
		public const int WinProjId = 255852754;

		public const string ColumnName = "Number18";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class Number19
	{
		public const int WinProjId = 255852755;

		public const string ColumnName = "Number19";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class Number20
	{
		public const int WinProjId = 255852756;

		public const string ColumnName = "Number20";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class Start6
	{
		public const int WinProjId = 255852757;

		public const string ColumnName = "Start6";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Start7
	{
		public const int WinProjId = 255852758;

		public const string ColumnName = "Start7";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Start8
	{
		public const int WinProjId = 255852759;

		public const string ColumnName = "Start8";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Start9
	{
		public const int WinProjId = 255852760;

		public const string ColumnName = "Start9";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Start10
	{
		public const int WinProjId = 255852761;

		public const string ColumnName = "Start10";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Text11
	{
		public const int WinProjId = 255852762;

		public const string ColumnName = "Text11";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text12
	{
		public const int WinProjId = 255852763;

		public const string ColumnName = "Text12";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text13
	{
		public const int WinProjId = 255852764;

		public const string ColumnName = "Text13";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text14
	{
		public const int WinProjId = 255852765;

		public const string ColumnName = "Text14";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text15
	{
		public const int WinProjId = 255852766;

		public const string ColumnName = "Text15";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text16
	{
		public const int WinProjId = 255852767;

		public const string ColumnName = "Text16";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text17
	{
		public const int WinProjId = 255852768;

		public const string ColumnName = "Text17";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text18
	{
		public const int WinProjId = 255852769;

		public const string ColumnName = "Text18";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text19
	{
		public const int WinProjId = 255852770;

		public const string ColumnName = "Text19";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text20
	{
		public const int WinProjId = 255852771;

		public const string ColumnName = "Text20";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text21
	{
		public const int WinProjId = 255852772;

		public const string ColumnName = "Text21";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text22
	{
		public const int WinProjId = 255852773;

		public const string ColumnName = "Text22";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text23
	{
		public const int WinProjId = 255852774;

		public const string ColumnName = "Text23";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text24
	{
		public const int WinProjId = 255852775;

		public const string ColumnName = "Text24";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text25
	{
		public const int WinProjId = 255852776;

		public const string ColumnName = "Text25";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text26
	{
		public const int WinProjId = 255852777;

		public const string ColumnName = "Text26";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text27
	{
		public const int WinProjId = 255852778;

		public const string ColumnName = "Text27";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text28
	{
		public const int WinProjId = 255852779;

		public const string ColumnName = "Text28";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text29
	{
		public const int WinProjId = 255852780;

		public const string ColumnName = "Text29";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Text30
	{
		public const int WinProjId = 255852781;

		public const string ColumnName = "Text30";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Duration4DisplayUnits
	{
		public const int WinProjId = 255852782;

		public const string ColumnName = "Duration4DisplayUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Duration5DisplayUnits
	{
		public const int WinProjId = 255852783;

		public const string ColumnName = "Duration5DisplayUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Duration6DisplayUnits
	{
		public const int WinProjId = 255852784;

		public const string ColumnName = "Duration6DisplayUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Duration7DisplayUnits
	{
		public const int WinProjId = 255852785;

		public const string ColumnName = "Duration7DisplayUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Duration8DisplayUnits
	{
		public const int WinProjId = 255852786;

		public const string ColumnName = "Duration8DisplayUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Duration9DisplayUnits
	{
		public const int WinProjId = 255852787;

		public const string ColumnName = "Duration9DisplayUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Duration10DisplayUnits
	{
		public const int WinProjId = 255852788;

		public const string ColumnName = "Duration10DisplayUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class RateTable
	{
		public const int WinProjId = 255852789;

		public const string PropertyUid = "93290A52-7FD9-4469-A6C6-A4BEE6395609";

		public const string ColumnName = "RateTable";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class AssignmentIndex
	{
		public const int WinProjId = 255852790;

		public const string ColumnName = "AssnIndex";

		public const PropertyType Type = PropertyType.UidEng96;
	}

	public class CV
	{
		public const int WinProjId = 255852791;

		public const string PropertyUid = "b29325b3-b415-47f1-b38f-633baececb55";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_CV";

		public const Classification PropertyClassification = Classification.Cost;

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class WorkVariance
	{
		public const int WinProjId = 255852792;

		public const string PropertyUid = "1986f142-71ad-4350-8ac6-9e916d8d7656";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_WORK_VAR";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class ReservedOutlookTaskId
	{
		public const int WinProjId = 255852793;

		public const string ColumnName = "Reserved_OutlookTaskID";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Critical
	{
		public const int WinProjId = 255852794;

		public const string ColumnName = "Critical";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Marked
	{
		public const int WinProjId = 255852795;

		public const string ColumnName = "Marked";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class TaskIsMilestone
	{
		public const int WinProjId = 255852796;

		public const string ColumnName = "TASK_IS_MILESTONE";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Priority
	{
		public const int WinProjId = 255852797;

		public const string ColumnName = "Priority";

		public const PropertyType Type = PropertyType.PriorityEng96;
	}

	public class Group
	{
		public const int WinProjId = 255852798;

		public const string ColumnName = "Group";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Initials
	{
		public const int WinProjId = 255852799;

		public const string ColumnName = "Initials";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class TaskIsSummary
	{
		public const int WinProjId = 255852800;

		public const string PropertyUid = "526BE630-CF86-430D-8EE6-9725965C389B";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "TASK_IS_SUMMARY";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class UpdateNeededFlag
	{
		public const int WinProjId = 255852801;

		public const string ColumnName = "UpdateNeededFlag";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class ReservedLevelChanges
	{
		public const int WinProjId = 255852802;

		public const string ColumnName = "Reserved_LevelChanges";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class PoolGuid
	{
		public const int WinProjId = 255852803;

		public const string ColumnName = "PoolGuid";

		public const PropertyType Type = PropertyType.GuidEng96;
	}

	public class ResourceNameMirror
	{
		public const int WinProjId = 255852804;

		public const string ColumnName = "ResNameMirror";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class DocumentGuid
	{
		public const int WinProjId = 255852805;

		public const string ColumnName = "DocGuid";

		public const PropertyType Type = PropertyType.GuidEng96;
	}

	public class StartVariance
	{
		public const int WinProjId = 255852806;

		public const string PropertyUid = "36ACC3C3-5E9E-48D4-8C06-2643D660E19A";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_START_VAR";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class FinishVariance
	{
		public const int WinProjId = 255852807;

		public const string PropertyUid = "B8377C9B-3B2A-40BB-8E03-BEB3001DC296";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_FINISH_VAR";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class StopDate
	{
		public const int WinProjId = 255852808;

		public const string PropertyUid = "7AB9FEB7-F514-45c8-8323-E160DA35D9D1";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_STOP_DATE";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class ReservedContourLevelEdited
	{
		public const int WinProjId = 255852809;

		public const string ColumnName = "Reserved_ContourLevelEdited";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class SharedResourceAssignmentTaskId
	{
		public const int WinProjId = 255852810;

		public const string ColumnName = "SharedResourceAssignTaskID";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class AssignmentBaselineCostPerUse
	{
		public const int WinProjId = 255852811;

		public const string PropertyUid = "E299A27E-4DE8-4d82-AB8F-CD704EAED7B7";

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_PER_USE_0";

		public const Classification PropertyClassification = Classification.Baseline;

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class ReservedReplaceResourceUid
	{
		public const int WinProjId = 255852812;

		public const string ColumnName = "Reserved_ReplaceRuid";

		public const PropertyType Type = PropertyType.UidEng96;
	}

	public class ReservedRollup
	{
		public const int WinProjId = 255852813;

		public const string ColumnName = "Reserved_QRollup";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class MaterialRateFormat
	{
		public const int WinProjId = 255852814;

		public const string PropertyUid = "E504FDFD-53D2-4BC8-B9E2-E7F7B92C86C6";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_MATERIAL_RATE_FMT";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Vac
	{
		public const int WinProjId = 255852815;

		public const string PropertyUid = "b7b9c8e4-1c1e-4ee8-ada1-2e6caebd5aa2";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_VAC";

		public const Classification PropertyClassification = Classification.Cost;

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class ResourceLabel
	{
		public const int WinProjId = 255852816;

		public const string ColumnName = "ResourceLabel";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class IsMaterialResource
	{
		public const int WinProjId = 255852817;

		public const string PropertyUid = "76904FAF-A6F4-4909-8538-E65570E2FF7B";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_RES_TYPE";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class PeakUnitsLabel
	{
		public const int WinProjId = 255852818;

		public const string ColumnName = "PeakUnitsLabel";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class FixedMaterialAssignment
	{
		public const int WinProjId = 255852819;

		public const string ColumnName = "FixedMaterialAssignment";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class ResourceType
	{
		public const int WinProjId = 255852820;

		public const string PropertyUid = "99C6B815-5BE4-4C62-9388-6DF6FA6CAC34";

		public const string ColumnName = "ResourceType";

		public const PropertyType Type = PropertyType.RscTypeEng96;
	}

	public class SystemIgnoreResourceCalendar
	{
		public const int WinProjId = 255852821;

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_SYS_IGNORE_RES_CAL";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class ResourceNameAndUnits
	{
		public const int WinProjId = 255852822;

		public const string ColumnName = "ResourceNameAndUnits";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class HyperlinkScreenTip
	{
		public const int WinProjId = 255852823;

		public const string ColumnName = "HyperlinkScreenTip";

		public const PropertyType Type = PropertyType.HLScreenTip;
	}

	public class HasOvertimeInformation
	{
		public const int WinProjId = 255852824;

		public const string ColumnName = "HasOvertimeInfo";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class NewWCTaskDatabaseId
	{
		public const int WinProjId = 255852825;

		public const string ColumnName = "NewWCTaskDBID";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class LastParentTaskUid
	{
		public const int WinProjId = 255852826;

		public const string ColumnName = "LastParentTaskUID";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class TaskCalendarUid
	{
		public const int WinProjId = 255852827;

		public const string ColumnName = "TaskCalendarUID";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class LeadDelegated
	{
		public const int WinProjId = 255852828;

		public const string ColumnName = "LeadDelegated";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class ReservedWorkGroupWasSummaryTask
	{
		public const int WinProjId = 255852829;

		public const string ColumnName = "Reserved_WgWasSummaryTask";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Wbs
	{
		public const int WinProjId = 255852830;

		public const string ColumnName = "WBS";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class SharedResourceAssignmentWbs
	{
		public const int WinProjId = 255852831;

		public const string ColumnName = "SharedResAssignWBS";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class PidBlob
	{
		public const int WinProjId = 255852832;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline1Work
	{
		public const int WinProjId = 255852833;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_WORK_1";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline1Cost
	{
		public const int WinProjId = 255852834;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_1";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline1WorkTable
	{
		public const int WinProjId = 255852835;

		public const string ColumnName = "Baseline1WorkTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline1CostTable
	{
		public const int WinProjId = 255852836;

		public const string ColumnName = "Baseline1CostTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline1Splits
	{
		public const int WinProjId = 255852837;

		public const string ColumnName = "Baseline1Splits";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline1WorkUnits
	{
		public const int WinProjId = 255852838;

		public const string ColumnName = "Baseline1WorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Baseline1Start
	{
		public const int WinProjId = 255852839;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_START_1";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Baseline1Finish
	{
		public const int WinProjId = 255852840;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_FINISH_1";

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Baseline1CostPerUse
	{
		public const int WinProjId = 255852841;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_PER_USE_1";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline2Work
	{
		public const int WinProjId = 255852842;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_WORK_2";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline2Cost
	{
		public const int WinProjId = 255852843;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_2";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline2WorkTable
	{
		public const int WinProjId = 255852844;

		public const string ColumnName = "Baseline2WorkTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline2CostTable
	{
		public const int WinProjId = 255852845;

		public const string ColumnName = "Baseline2CostTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline2Splits
	{
		public const int WinProjId = 255852846;

		public const string ColumnName = "Baseline2Splits";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline2WorkUnits
	{
		public const int WinProjId = 255852847;

		public const string ColumnName = "Baseline2WorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Baseline2Start
	{
		public const int WinProjId = 255852848;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_START_2";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Baseline2Finish
	{
		public const int WinProjId = 255852849;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_FINISH_2";

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Baseline2CostPerUse
	{
		public const int WinProjId = 255852850;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_PER_USE_2";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline3Work
	{
		public const int WinProjId = 255852851;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_WORK_3";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline3Cost
	{
		public const int WinProjId = 255852852;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_3";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline3WorkTable
	{
		public const int WinProjId = 255852853;

		public const string ColumnName = "Baseline3WorkTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline3CostTable
	{
		public const int WinProjId = 255852854;

		public const string ColumnName = "Baseline3CostTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline3Splits
	{
		public const int WinProjId = 255852855;

		public const string ColumnName = "Baseline3Splits";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline3WorkUnits
	{
		public const int WinProjId = 255852856;

		public const string ColumnName = "Baseline3WorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Baseline3Start
	{
		public const int WinProjId = 255852857;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_START_3";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Baseline3Finish
	{
		public const int WinProjId = 255852858;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_FINISH_3";

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Baseline3CostPerUse
	{
		public const int WinProjId = 255852859;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_PER_USE_3";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline4Work
	{
		public const int WinProjId = 255852860;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_WORK_4";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline4Cost
	{
		public const int WinProjId = 255852861;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_4";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline4WorkTable
	{
		public const int WinProjId = 255852862;

		public const string ColumnName = "Baseline4WorkTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline4CostTable
	{
		public const int WinProjId = 255852863;

		public const string ColumnName = "Baseline4CostTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline4Splits
	{
		public const int WinProjId = 255852864;

		public const string ColumnName = "Baseline4Splits";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline4WorkUnits
	{
		public const int WinProjId = 255852865;

		public const string ColumnName = "Baseline4WorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Baseline4Start
	{
		public const int WinProjId = 255852866;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_START_4";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Baseline4Finish
	{
		public const int WinProjId = 255852867;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_FINISH_4";

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Baseline4CostPerUse
	{
		public const int WinProjId = 255852868;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_PER_USE_4";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline5Work
	{
		public const int WinProjId = 255852869;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_WORK_5";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline5Cost
	{
		public const int WinProjId = 255852870;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_5";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline5WorkTable
	{
		public const int WinProjId = 255852871;

		public const string ColumnName = "Baseline5WorkTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline5CostTable
	{
		public const int WinProjId = 255852872;

		public const string ColumnName = "Baseline5CostTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline5Splits
	{
		public const int WinProjId = 255852873;

		public const string ColumnName = "Baseline5Splits";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline5WorkUnits
	{
		public const int WinProjId = 255852874;

		public const string ColumnName = "Baseline5WorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Baseline5Start
	{
		public const int WinProjId = 255852875;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_START_5";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Baseline5Finish
	{
		public const int WinProjId = 255852876;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_FINISH_5";

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Baseline5CostPerUse
	{
		public const int WinProjId = 255852877;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_PER_USE_5";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline6Work
	{
		public const int WinProjId = 255852878;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_WORK_6";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline6Cost
	{
		public const int WinProjId = 255852879;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_6";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline6WorkTable
	{
		public const int WinProjId = 255852880;

		public const string ColumnName = "Baseline6WorkTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline6CostTable
	{
		public const int WinProjId = 255852881;

		public const string ColumnName = "Baseline6CostTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline6Splits
	{
		public const int WinProjId = 255852882;

		public const string ColumnName = "Baseline6Splits";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline6WorkUnits
	{
		public const int WinProjId = 255852883;

		public const string ColumnName = "Baseline6WorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Baseline6Start
	{
		public const int WinProjId = 255852884;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_START_6";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Baseline6Finish
	{
		public const int WinProjId = 255852885;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_FINISH_6";

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Baseline6CostPerUse
	{
		public const int WinProjId = 255852886;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_PER_USE_6";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline7Work
	{
		public const int WinProjId = 255852887;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_WORK_7";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline7Cost
	{
		public const int WinProjId = 255852888;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_7";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline7WorkTable
	{
		public const int WinProjId = 255852889;

		public const string ColumnName = "Baseline7WorkTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline7CostTable
	{
		public const int WinProjId = 255852890;

		public const string ColumnName = "Baseline7CostTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline7Splits
	{
		public const int WinProjId = 255852891;

		public const string ColumnName = "Baseline7Splits";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline7WorkUnits
	{
		public const int WinProjId = 255852892;

		public const string ColumnName = "Baseline7WorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Baseline7Start
	{
		public const int WinProjId = 255852893;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_START_7";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Baseline7Finish
	{
		public const int WinProjId = 255852894;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_FINISH_7";

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Baseline7CostPerUse
	{
		public const int WinProjId = 255852895;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_PER_USE_7";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline8Work
	{
		public const int WinProjId = 255852896;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_WORK_8";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline8Cost
	{
		public const int WinProjId = 255852897;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_8";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline8WorkTable
	{
		public const int WinProjId = 255852898;

		public const string ColumnName = "Baseline8WorkTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline8CostTable
	{
		public const int WinProjId = 255852899;

		public const string ColumnName = "Baseline8CostTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline8Splits
	{
		public const int WinProjId = 255852900;

		public const string ColumnName = "Baseline8Splits";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline8WorkUnits
	{
		public const int WinProjId = 255852901;

		public const string ColumnName = "Baseline8WorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Baseline8Start
	{
		public const int WinProjId = 255852902;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_START_8";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Baseline8Finish
	{
		public const int WinProjId = 255852903;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_FINISH_8";

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Baseline8CostPerUse
	{
		public const int WinProjId = 255852904;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_PER_USE_8";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline9Work
	{
		public const int WinProjId = 255852905;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_WORK_9";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline9Cost
	{
		public const int WinProjId = 255852906;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_9";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline9WorkTable
	{
		public const int WinProjId = 255852907;

		public const string ColumnName = "Baseline9WorkTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline9CostTable
	{
		public const int WinProjId = 255852908;

		public const string ColumnName = "Baseline9CostTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline9Splits
	{
		public const int WinProjId = 255852909;

		public const string ColumnName = "Baseline9Splits";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline9WorkUnits
	{
		public const int WinProjId = 255852910;

		public const string ColumnName = "Baseline9WorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Baseline9Start
	{
		public const int WinProjId = 255852911;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_START_9";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Baseline9Finish
	{
		public const int WinProjId = 255852912;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_FINISH_9";

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Baseline9CostPerUse
	{
		public const int WinProjId = 255852913;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_PER_USE_9";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline10Work
	{
		public const int WinProjId = 255852914;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_WORK_10";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline10Cost
	{
		public const int WinProjId = 255852915;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_10";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline10WorkTable
	{
		public const int WinProjId = 255852916;

		public const string ColumnName = "Baseline10WorkTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline10CostTable
	{
		public const int WinProjId = 255852917;

		public const string ColumnName = "Baseline10CostTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline10Splits
	{
		public const int WinProjId = 255852918;

		public const string ColumnName = "Baseline10Splits";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline10WorkUnits
	{
		public const int WinProjId = 255852919;

		public const string ColumnName = "Baseline10WorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Baseline10Start
	{
		public const int WinProjId = 255852920;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_START_10";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class Baseline10Finish
	{
		public const int WinProjId = 255852921;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_FINISH_10";

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class Baseline10CostPerUse
	{
		public const int WinProjId = 255852922;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_COST_PER_USE_10";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class TaskOutlineNumber
	{
		public const int WinProjId = 255852923;

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class CachedTaskOutlineNumber
	{
		public const int WinProjId = 255852924;

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseCost1
	{
		public const int WinProjId = 255852925;

		public const string ColumnName = "EnterpriseCost1";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class EnterpriseCost2
	{
		public const int WinProjId = 255852926;

		public const string ColumnName = "EnterpriseCost2";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class EnterpriseCost3
	{
		public const int WinProjId = 255852927;

		public const string ColumnName = "EnterpriseCost3";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class EnterpriseCost4
	{
		public const int WinProjId = 255852928;

		public const string ColumnName = "EnterpriseCost4";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class EnterpriseCost5
	{
		public const int WinProjId = 255852929;

		public const string ColumnName = "EnterpriseCost5";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class EnterpriseCost6
	{
		public const int WinProjId = 255852930;

		public const string ColumnName = "EnterpriseCost6";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class EnterpriseCost7
	{
		public const int WinProjId = 255852931;

		public const string ColumnName = "EnterpriseCost7";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class EnterpriseCost8
	{
		public const int WinProjId = 255852932;

		public const string ColumnName = "EnterpriseCost8";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class EnterpriseCost9
	{
		public const int WinProjId = 255852933;

		public const string ColumnName = "EnterpriseCost9";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class EnterpriseCost10
	{
		public const int WinProjId = 255852934;

		public const string ColumnName = "EnterpriseCost10";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class EnterpriseDate1
	{
		public const int WinProjId = 255852935;

		public const string ColumnName = "EnterpriseDate1";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate2
	{
		public const int WinProjId = 255852936;

		public const string ColumnName = "EnterpriseDate2";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate3
	{
		public const int WinProjId = 255852937;

		public const string ColumnName = "EnterpriseDate3";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate4
	{
		public const int WinProjId = 255852938;

		public const string ColumnName = "EnterpriseDate4";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate5
	{
		public const int WinProjId = 255852939;

		public const string ColumnName = "EnterpriseDate5";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate6
	{
		public const int WinProjId = 255852940;

		public const string ColumnName = "EnterpriseDate6";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate7
	{
		public const int WinProjId = 255852941;

		public const string ColumnName = "EnterpriseDate7";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate8
	{
		public const int WinProjId = 255852942;

		public const string ColumnName = "EnterpriseDate8";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate9
	{
		public const int WinProjId = 255852943;

		public const string ColumnName = "EnterpriseDate9";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate10
	{
		public const int WinProjId = 255852944;

		public const string ColumnName = "EnterpriseDate10";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate11
	{
		public const int WinProjId = 255852945;

		public const string ColumnName = "EnterpriseDate11";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate12
	{
		public const int WinProjId = 255852946;

		public const string ColumnName = "EnterpriseDate12";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate13
	{
		public const int WinProjId = 255852947;

		public const string ColumnName = "EnterpriseDate13";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate14
	{
		public const int WinProjId = 255852948;

		public const string ColumnName = "EnterpriseDate14";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate15
	{
		public const int WinProjId = 255852949;

		public const string ColumnName = "EnterpriseDate15";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate16
	{
		public const int WinProjId = 255852950;

		public const string ColumnName = "EnterpriseDate16";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate17
	{
		public const int WinProjId = 255852951;

		public const string ColumnName = "EnterpriseDate17";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate18
	{
		public const int WinProjId = 255852952;

		public const string ColumnName = "EnterpriseDate18";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate19
	{
		public const int WinProjId = 255852953;

		public const string ColumnName = "EnterpriseDate19";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate20
	{
		public const int WinProjId = 255852954;

		public const string ColumnName = "EnterpriseDate20";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate21
	{
		public const int WinProjId = 255852955;

		public const string ColumnName = "EnterpriseDate21";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate22
	{
		public const int WinProjId = 255852956;

		public const string ColumnName = "EnterpriseDate22";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate23
	{
		public const int WinProjId = 255852957;

		public const string ColumnName = "EnterpriseDate23";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate24
	{
		public const int WinProjId = 255852958;

		public const string ColumnName = "EnterpriseDate24";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate25
	{
		public const int WinProjId = 255852959;

		public const string ColumnName = "EnterpriseDate25";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate26
	{
		public const int WinProjId = 255852960;

		public const string ColumnName = "EnterpriseDate26";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate27
	{
		public const int WinProjId = 255852961;

		public const string ColumnName = "EnterpriseDate27";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate28
	{
		public const int WinProjId = 255852962;

		public const string ColumnName = "EnterpriseDate28";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate29
	{
		public const int WinProjId = 255852963;

		public const string ColumnName = "EnterpriseDate29";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDate30
	{
		public const int WinProjId = 255852964;

		public const string ColumnName = "EnterpriseDate30";

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class EnterpriseDuration1
	{
		public const int WinProjId = 255852965;

		public const string ColumnName = "EnterpriseDuration1";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class EnterpriseDuration2
	{
		public const int WinProjId = 255852966;

		public const string ColumnName = "EnterpriseDuration2";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class EnterpriseDuration3
	{
		public const int WinProjId = 255852967;

		public const string ColumnName = "EnterpriseDuration3";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class EnterpriseDuration4
	{
		public const int WinProjId = 255852968;

		public const string ColumnName = "EnterpriseDuration4";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class EnterpriseDuration5
	{
		public const int WinProjId = 255852969;

		public const string ColumnName = "EnterpriseDuration5";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class EnterpriseDuration6
	{
		public const int WinProjId = 255852970;

		public const string ColumnName = "EnterpriseDuration6";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class EnterpriseDuration7
	{
		public const int WinProjId = 255852971;

		public const string ColumnName = "EnterpriseDuration7";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class EnterpriseDuration8
	{
		public const int WinProjId = 255852972;

		public const string ColumnName = "EnterpriseDuration8";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class EnterpriseDuration9
	{
		public const int WinProjId = 255852973;

		public const string ColumnName = "EnterpriseDuration9";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class EnterpriseDuration10
	{
		public const int WinProjId = 255852974;

		public const string ColumnName = "EnterpriseDuration10";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class EnterpriseDuration1Units
	{
		public const int WinProjId = 255852975;

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class EnterpriseDuration2Units
	{
		public const int WinProjId = 255852976;

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class EnterpriseDuration3Units
	{
		public const int WinProjId = 255852977;

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class EnterpriseDuration4Units
	{
		public const int WinProjId = 255852978;

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class EnterpriseDuration5Units
	{
		public const int WinProjId = 255852979;

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class EnterpriseDuration6Units
	{
		public const int WinProjId = 255852980;

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class EnterpriseDuration7Units
	{
		public const int WinProjId = 255852981;

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class EnterpriseDuration8Units
	{
		public const int WinProjId = 255852982;

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class EnterpriseDuration9Units
	{
		public const int WinProjId = 255852983;

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class EnterpriseDuration10Units
	{
		public const int WinProjId = 255852984;

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class EnterpriseFlag1
	{
		public const int WinProjId = 255852985;

		public const string ColumnName = "EnterpriseFlag1";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseFlag2
	{
		public const int WinProjId = 255852986;

		public const string ColumnName = "EnterpriseFlag2";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseFlag3
	{
		public const int WinProjId = 255852987;

		public const string ColumnName = "EnterpriseFlag3";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseFlag4
	{
		public const int WinProjId = 255852988;

		public const string ColumnName = "EnterpriseFlag4";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseFlag5
	{
		public const int WinProjId = 255852989;

		public const string ColumnName = "EnterpriseFlag5";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseFlag6
	{
		public const int WinProjId = 255852990;

		public const string ColumnName = "EnterpriseFlag6";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseFlag7
	{
		public const int WinProjId = 255852991;

		public const string ColumnName = "EnterpriseFlag7";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseFlag8
	{
		public const int WinProjId = 255852992;

		public const string ColumnName = "EnterpriseFlag8";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseFlag9
	{
		public const int WinProjId = 255852993;

		public const string ColumnName = "EnterpriseFlag9";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseFlag10
	{
		public const int WinProjId = 255852994;

		public const string ColumnName = "EnterpriseFlag10";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseFlag11
	{
		public const int WinProjId = 255852995;

		public const string ColumnName = "EnterpriseFlag11";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseFlag12
	{
		public const int WinProjId = 255852996;

		public const string ColumnName = "EnterpriseFlag12";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseFlag13
	{
		public const int WinProjId = 255852997;

		public const string ColumnName = "EnterpriseFlag13";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseFlag14
	{
		public const int WinProjId = 255852998;

		public const string ColumnName = "EnterpriseFlag14";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseFlag15
	{
		public const int WinProjId = 255852999;

		public const string ColumnName = "EnterpriseFlag15";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseFlag16
	{
		public const int WinProjId = 255853000;

		public const string ColumnName = "EnterpriseFlag16";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseFlag17
	{
		public const int WinProjId = 255853001;

		public const string ColumnName = "EnterpriseFlag17";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseFlag18
	{
		public const int WinProjId = 255853002;

		public const string ColumnName = "EnterpriseFlag18";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseFlag19
	{
		public const int WinProjId = 255853003;

		public const string ColumnName = "EnterpriseFlag19";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseFlag20
	{
		public const int WinProjId = 255853004;

		public const string ColumnName = "EnterpriseFlag20";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseNumber1
	{
		public const int WinProjId = 255853005;

		public const string ColumnName = "EnterpriseNumber1";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber2
	{
		public const int WinProjId = 255853006;

		public const string ColumnName = "EnterpriseNumber2";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber3
	{
		public const int WinProjId = 255853007;

		public const string ColumnName = "EnterpriseNumber3";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber4
	{
		public const int WinProjId = 255853008;

		public const string ColumnName = "EnterpriseNumber4";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber5
	{
		public const int WinProjId = 255853009;

		public const string ColumnName = "EnterpriseNumber5";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber6
	{
		public const int WinProjId = 255853010;

		public const string ColumnName = "EnterpriseNumber6";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber7
	{
		public const int WinProjId = 255853011;

		public const string ColumnName = "EnterpriseNumber7";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber8
	{
		public const int WinProjId = 255853012;

		public const string ColumnName = "EnterpriseNumber8";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber9
	{
		public const int WinProjId = 255853013;

		public const string ColumnName = "EnterpriseNumber9";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber10
	{
		public const int WinProjId = 255853014;

		public const string ColumnName = "EnterpriseNumber10";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber11
	{
		public const int WinProjId = 255853015;

		public const string ColumnName = "EnterpriseNumber11";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber12
	{
		public const int WinProjId = 255853016;

		public const string ColumnName = "EnterpriseNumber12";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber13
	{
		public const int WinProjId = 255853017;

		public const string ColumnName = "EnterpriseNumber13";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber14
	{
		public const int WinProjId = 255853018;

		public const string ColumnName = "EnterpriseNumber14";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber15
	{
		public const int WinProjId = 255853019;

		public const string ColumnName = "EnterpriseNumber15";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber16
	{
		public const int WinProjId = 255853020;

		public const string ColumnName = "EnterpriseNumber16";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber17
	{
		public const int WinProjId = 255853021;

		public const string ColumnName = "EnterpriseNumber17";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber18
	{
		public const int WinProjId = 255853022;

		public const string ColumnName = "EnterpriseNumber18";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber19
	{
		public const int WinProjId = 255853023;

		public const string ColumnName = "EnterpriseNumber19";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber20
	{
		public const int WinProjId = 255853024;

		public const string ColumnName = "EnterpriseNumber20";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber21
	{
		public const int WinProjId = 255853025;

		public const string ColumnName = "EnterpriseNumber21";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber22
	{
		public const int WinProjId = 255853026;

		public const string ColumnName = "EnterpriseNumber22";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber23
	{
		public const int WinProjId = 255853027;

		public const string ColumnName = "EnterpriseNumber23";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber24
	{
		public const int WinProjId = 255853028;

		public const string ColumnName = "EnterpriseNumber24";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber25
	{
		public const int WinProjId = 255853029;

		public const string ColumnName = "EnterpriseNumber25";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber26
	{
		public const int WinProjId = 255853030;

		public const string ColumnName = "EnterpriseNumber26";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber27
	{
		public const int WinProjId = 255853031;

		public const string ColumnName = "EnterpriseNumber27";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber28
	{
		public const int WinProjId = 255853032;

		public const string ColumnName = "EnterpriseNumber28";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber29
	{
		public const int WinProjId = 255853033;

		public const string ColumnName = "EnterpriseNumber29";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber30
	{
		public const int WinProjId = 255853034;

		public const string ColumnName = "EnterpriseNumber30";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber31
	{
		public const int WinProjId = 255853035;

		public const string ColumnName = "EnterpriseNumber31";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber32
	{
		public const int WinProjId = 255853036;

		public const string ColumnName = "EnterpriseNumber32";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber33
	{
		public const int WinProjId = 255853037;

		public const string ColumnName = "EnterpriseNumber33";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber34
	{
		public const int WinProjId = 255853038;

		public const string ColumnName = "EnterpriseNumber34";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber35
	{
		public const int WinProjId = 255853039;

		public const string ColumnName = "EnterpriseNumber35";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber36
	{
		public const int WinProjId = 255853040;

		public const string ColumnName = "EnterpriseNumber36";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber37
	{
		public const int WinProjId = 255853041;

		public const string ColumnName = "EnterpriseNumber37";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber38
	{
		public const int WinProjId = 255853042;

		public const string ColumnName = "EnterpriseNumber38";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber39
	{
		public const int WinProjId = 255853043;

		public const string ColumnName = "EnterpriseNumber39";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseNumber40
	{
		public const int WinProjId = 255853044;

		public const string ColumnName = "EnterpriseNumber40";

		public const PropertyType Type = PropertyType.NumberEng96;
	}

	public class EnterpriseText1
	{
		public const int WinProjId = 255853045;

		public const string ColumnName = "EnterpriseText1";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText2
	{
		public const int WinProjId = 255853046;

		public const string ColumnName = "EnterpriseText2";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText3
	{
		public const int WinProjId = 255853047;

		public const string ColumnName = "EnterpriseText3";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText4
	{
		public const int WinProjId = 255853048;

		public const string ColumnName = "EnterpriseText4";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText5
	{
		public const int WinProjId = 255853049;

		public const string ColumnName = "EnterpriseText5";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText6
	{
		public const int WinProjId = 255853050;

		public const string ColumnName = "EnterpriseText6";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText7
	{
		public const int WinProjId = 255853051;

		public const string ColumnName = "EnterpriseText7";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText8
	{
		public const int WinProjId = 255853052;

		public const string ColumnName = "EnterpriseText8";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText9
	{
		public const int WinProjId = 255853053;

		public const string ColumnName = "EnterpriseText9";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText10
	{
		public const int WinProjId = 255853054;

		public const string ColumnName = "EnterpriseText10";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText11
	{
		public const int WinProjId = 255853055;

		public const string ColumnName = "EnterpriseText11";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText12
	{
		public const int WinProjId = 255853056;

		public const string ColumnName = "EnterpriseText12";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText13
	{
		public const int WinProjId = 255853057;

		public const string ColumnName = "EnterpriseText13";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText14
	{
		public const int WinProjId = 255853058;

		public const string ColumnName = "EnterpriseText14";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText15
	{
		public const int WinProjId = 255853059;

		public const string ColumnName = "EnterpriseText15";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText16
	{
		public const int WinProjId = 255853060;

		public const string ColumnName = "EnterpriseText16";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText17
	{
		public const int WinProjId = 255853061;

		public const string ColumnName = "EnterpriseText17";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText18
	{
		public const int WinProjId = 255853062;

		public const string ColumnName = "EnterpriseText18";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText19
	{
		public const int WinProjId = 255853063;

		public const string ColumnName = "EnterpriseText19";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText20
	{
		public const int WinProjId = 255853064;

		public const string ColumnName = "EnterpriseText20";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText21
	{
		public const int WinProjId = 255853065;

		public const string ColumnName = "EnterpriseText21";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText22
	{
		public const int WinProjId = 255853066;

		public const string ColumnName = "EnterpriseText22";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText23
	{
		public const int WinProjId = 255853067;

		public const string ColumnName = "EnterpriseText23";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText24
	{
		public const int WinProjId = 255853068;

		public const string ColumnName = "EnterpriseText24";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText25
	{
		public const int WinProjId = 255853069;

		public const string ColumnName = "EnterpriseText25";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText26
	{
		public const int WinProjId = 255853070;

		public const string ColumnName = "EnterpriseText26";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText27
	{
		public const int WinProjId = 255853071;

		public const string ColumnName = "EnterpriseText27";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText28
	{
		public const int WinProjId = 255853072;

		public const string ColumnName = "EnterpriseText28";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText29
	{
		public const int WinProjId = 255853073;

		public const string ColumnName = "EnterpriseText29";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText30
	{
		public const int WinProjId = 255853074;

		public const string ColumnName = "EnterpriseText30";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText31
	{
		public const int WinProjId = 255853075;

		public const string ColumnName = "EnterpriseText31";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText32
	{
		public const int WinProjId = 255853076;

		public const string ColumnName = "EnterpriseText32";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText33
	{
		public const int WinProjId = 255853077;

		public const string ColumnName = "EnterpriseText33";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText34
	{
		public const int WinProjId = 255853078;

		public const string ColumnName = "EnterpriseText34";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText35
	{
		public const int WinProjId = 255853079;

		public const string ColumnName = "EnterpriseText35";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText36
	{
		public const int WinProjId = 255853080;

		public const string ColumnName = "EnterpriseText36";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText37
	{
		public const int WinProjId = 255853081;

		public const string ColumnName = "EnterpriseText37";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText38
	{
		public const int WinProjId = 255853082;

		public const string ColumnName = "EnterpriseText38";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText39
	{
		public const int WinProjId = 255853083;

		public const string ColumnName = "EnterpriseText39";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseText40
	{
		public const int WinProjId = 255853084;

		public const string ColumnName = "EnterpriseText40";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class IsElapsedTimeUnits
	{
		public const int WinProjId = 255853085;

		public const string ColumnName = "IsElapsedTimeUnits";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class IsForceUpdateNeeded
	{
		public const int WinProjId = 255853086;

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class IsDelegateUpdated
	{
		public const int WinProjId = 255853087;

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseSummaryProjectId
	{
		public const int WinProjId = 255853088;

		public const string ColumnName = "ASSN_ENTSUMPROJID";

		public const Classification PropertyClassification = Classification.NotNeeded;

		public const PropertyType Type = PropertyType.GuidEng96;
	}

	public class EnterpriseResourceOutlineCode1
	{
		public const int WinProjId = 255853089;

		public const string ColumnName = "EnterpriseResourceOutlineCode1";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode2
	{
		public const int WinProjId = 255853090;

		public const string ColumnName = "EnterpriseResourceOutlineCode2";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode3
	{
		public const int WinProjId = 255853091;

		public const string ColumnName = "EnterpriseResourceOutlineCode3";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode4
	{
		public const int WinProjId = 255853092;

		public const string ColumnName = "EnterpriseResourceOutlineCode4";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode5
	{
		public const int WinProjId = 255853093;

		public const string ColumnName = "EnterpriseResourceOutlineCode5";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode6
	{
		public const int WinProjId = 255853094;

		public const string ColumnName = "EnterpriseResourceOutlineCode6";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode7
	{
		public const int WinProjId = 255853095;

		public const string ColumnName = "EnterpriseResourceOutlineCode7";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode8
	{
		public const int WinProjId = 255853096;

		public const string ColumnName = "EnterpriseResourceOutlineCode8";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode9
	{
		public const int WinProjId = 255853097;

		public const string ColumnName = "EnterpriseResourceOutlineCode9";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode10
	{
		public const int WinProjId = 255853098;

		public const string ColumnName = "EnterpriseResourceOutlineCode10";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode11
	{
		public const int WinProjId = 255853099;

		public const string ColumnName = "EnterpriseResourceOutlineCode11";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode12
	{
		public const int WinProjId = 255853100;

		public const string ColumnName = "EnterpriseResourceOutlineCode12";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode13
	{
		public const int WinProjId = 255853101;

		public const string ColumnName = "EnterpriseResourceOutlineCode13";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode14
	{
		public const int WinProjId = 255853102;

		public const string ColumnName = "EnterpriseResourceOutlineCode14";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode15
	{
		public const int WinProjId = 255853103;

		public const string ColumnName = "EnterpriseResourceOutlineCode15";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode16
	{
		public const int WinProjId = 255853104;

		public const string ColumnName = "EnterpriseResourceOutlineCode16";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode17
	{
		public const int WinProjId = 255853105;

		public const string ColumnName = "EnterpriseResourceOutlineCode17";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode18
	{
		public const int WinProjId = 255853106;

		public const string ColumnName = "EnterpriseResourceOutlineCode18";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode19
	{
		public const int WinProjId = 255853107;

		public const string ColumnName = "EnterpriseResourceOutlineCode19";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode20
	{
		public const int WinProjId = 255853108;

		public const string ColumnName = "EnterpriseResourceOutlineCode20";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode21
	{
		public const int WinProjId = 255853109;

		public const string ColumnName = "EnterpriseResourceOutlineCode21";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode22
	{
		public const int WinProjId = 255853110;

		public const string ColumnName = "EnterpriseResourceOutlineCode22";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode23
	{
		public const int WinProjId = 255853111;

		public const string ColumnName = "EnterpriseResourceOutlineCode23";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode24
	{
		public const int WinProjId = 255853112;

		public const string ColumnName = "EnterpriseResourceOutlineCode24";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode25
	{
		public const int WinProjId = 255853113;

		public const string ColumnName = "EnterpriseResourceOutlineCode25";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode26
	{
		public const int WinProjId = 255853114;

		public const string ColumnName = "EnterpriseResourceOutlineCode26";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode27
	{
		public const int WinProjId = 255853115;

		public const string ColumnName = "EnterpriseResourceOutlineCode27";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode28
	{
		public const int WinProjId = 255853116;

		public const string ColumnName = "EnterpriseResourceOutlineCode28";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCode29
	{
		public const int WinProjId = 255853117;

		public const string ColumnName = "EnterpriseResourceOutlineCode29";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Rbs
	{
		public const int WinProjId = 255853118;

		public const string ColumnName = "RBS";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceOutlineCodeUid1
	{
		public const int WinProjId = 255853119;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID1";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid2
	{
		public const int WinProjId = 255853120;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID2";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid3
	{
		public const int WinProjId = 255853121;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID3";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid4
	{
		public const int WinProjId = 255853122;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID4";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid5
	{
		public const int WinProjId = 255853123;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID5";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid6
	{
		public const int WinProjId = 255853124;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID6";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid7
	{
		public const int WinProjId = 255853125;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID7";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid8
	{
		public const int WinProjId = 255853126;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID8";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid9
	{
		public const int WinProjId = 255853127;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID9";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid10
	{
		public const int WinProjId = 255853128;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID10";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid11
	{
		public const int WinProjId = 255853129;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID11";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid12
	{
		public const int WinProjId = 255853130;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID12";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid13
	{
		public const int WinProjId = 255853131;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID13";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid14
	{
		public const int WinProjId = 255853132;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID14";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid15
	{
		public const int WinProjId = 255853133;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID15";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid16
	{
		public const int WinProjId = 255853134;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID16";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid17
	{
		public const int WinProjId = 255853135;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID17";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid18
	{
		public const int WinProjId = 255853136;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID18";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid19
	{
		public const int WinProjId = 255853137;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID19";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid20
	{
		public const int WinProjId = 255853138;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID20";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid21
	{
		public const int WinProjId = 255853139;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID21";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid22
	{
		public const int WinProjId = 255853140;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID22";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid23
	{
		public const int WinProjId = 255853141;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID23";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid24
	{
		public const int WinProjId = 255853142;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID24";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid25
	{
		public const int WinProjId = 255853143;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID25";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid26
	{
		public const int WinProjId = 255853144;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID26";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid27
	{
		public const int WinProjId = 255853145;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID27";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid28
	{
		public const int WinProjId = 255853146;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID28";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid29
	{
		public const int WinProjId = 255853147;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID29";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceOutlineCodeUid30
	{
		public const int WinProjId = 255853148;

		public const string ColumnName = "EnterpriseResourceOutlineCodeUID30";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class DemandRequested
	{
		public const int WinProjId = 255853149;

		public const string PropertyUid = "FFD88984-F3C2-42CA-AD76-5FE5019AD001";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_DEMAND_REQ";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.DemReqEng96;
	}

	public class LastPercentWorkComplete
	{
		public const int WinProjId = 255853150;

		public const string ColumnName = "LastPctWorkComplete";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class EnterpriseIsTeamMember
	{
		public const int WinProjId = 255853151;

		public const string ColumnName = "EntIsTeamMem";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class EnterpriseIsTeamMemberVba
	{
		public const int WinProjId = 255853152;

		public const string ColumnName = "EntIsTeamMem_VBA";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class BookingType
	{
		public const int WinProjId = 255853153;

		public const string PropertyUid = "FFD88984-F3C2-42CA-AD76-5FE5019AD001";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_BOOKING_TYPE";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.BookingEng96;
	}

	public class EnterpriseResourceMultivalue20
	{
		public const int WinProjId = 255853154;

		public const string ColumnName = "EnterpriseResourceMultiValue20";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceMultivalueUid20
	{
		public const int WinProjId = 255853155;

		public const string ColumnName = "EnterpriseResourceMultiValueUID20";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceMultivalue21
	{
		public const int WinProjId = 255853156;

		public const string ColumnName = "EnterpriseResourceMultiValue21";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceMultivalueUid21
	{
		public const int WinProjId = 255853157;

		public const string ColumnName = "EnterpriseResourceMultiValueUID21";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceMultivalue22
	{
		public const int WinProjId = 255853158;

		public const string ColumnName = "EnterpriseResourceMultiValue22";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceMultivalueUid22
	{
		public const int WinProjId = 255853159;

		public const string ColumnName = "EnterpriseResourceMultiValueUID22";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceMultivalue23
	{
		public const int WinProjId = 255853160;

		public const string ColumnName = "EnterpriseResourceMultiValue23";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceMultivalueUid23
	{
		public const int WinProjId = 255853161;

		public const string ColumnName = "EnterpriseResourceMultiValueUID23";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceMultivalue24
	{
		public const int WinProjId = 255853162;

		public const string ColumnName = "EnterpriseResourceMultiValue24";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceMultivalueUid24
	{
		public const int WinProjId = 255853163;

		public const string ColumnName = "EnterpriseResourceMultiValueUID24";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceMultivalue25
	{
		public const int WinProjId = 255853164;

		public const string ColumnName = "EnterpriseResourceMultiValue25";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceMultivalueUid25
	{
		public const int WinProjId = 255853165;

		public const string ColumnName = "EnterpriseResourceMultiValueUID25";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceMultivalue26
	{
		public const int WinProjId = 255853166;

		public const string ColumnName = "EnterpriseResourceMultiValue26";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceMultivalueUid26
	{
		public const int WinProjId = 255853167;

		public const string ColumnName = "EnterpriseResourceMultiValueUID26";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceMultivalue27
	{
		public const int WinProjId = 255853168;

		public const string ColumnName = "EnterpriseResourceMultiValue27";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceMultivalueUid27
	{
		public const int WinProjId = 255853169;

		public const string ColumnName = "EnterpriseResourceMultiValueUID27";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceMultivalue28
	{
		public const int WinProjId = 255853170;

		public const string ColumnName = "EnterpriseResourceMultiValue28";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceMultivalueUid28
	{
		public const int WinProjId = 255853171;

		public const string ColumnName = "EnterpriseResourceMultiValueUID28";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EnterpriseResourceMultivalue29
	{
		public const int WinProjId = 255853172;

		public const string ColumnName = "EnterpriseResourceMultiValue29";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class EnterpriseResourceMultivalueUid29
	{
		public const int WinProjId = 255853173;

		public const string ColumnName = "EnterpriseResourceMultiValueUID29";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class ActualWorkProtected
	{
		public const int WinProjId = 255853174;

		public const string ColumnName = "ASSN_ACT_WORK_PROT";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class ActualOvertimeWorkProtected
	{
		public const int WinProjId = 255853175;

		public const string ColumnName = "ASSN_ACT_OVT_WORK_PROT";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class ActualWorkTableProtected
	{
		public const int WinProjId = 255853176;

		public const string ColumnName = "ActualWorkTableProtected";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class ActualOvertimeWorkTableProtected
	{
		public const int WinProjId = 255853177;

		public const string ColumnName = "ActualOvertimeWorkTableProtected";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class CreationDate
	{
		public const int WinProjId = 255853178;

		public const string ColumnName = "ASSN_CREATION_DATE";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class RemainingWorkExceptions
	{
		public const int WinProjId = 255853179;

		public const string ColumnName = "RemainingWorkExceptions";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Uid
	{
		public const int WinProjId = 255853180;

		public const string PropertyUid = "27A176FA-803F-4DF9-B54F-C177370DDCCD";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_UID";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.GuidEng96;
	}

	public class TaskUid
	{
		public const int WinProjId = 255853181;

		public const string PropertyUid = "CC231039-A286-4BFF-930C-863B2F2F75D1";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "TASK_UID";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.GuidEng96;
	}

	public class ResourceUid
	{
		public const int WinProjId = 255853182;

		public const string PropertyUid = "6ACA98C6-A4E9-4AEB-B65C-2E3D247681A1";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "RES_UID";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.GuidEng96;
	}

	public class ContourData
	{
		public const int WinProjId = 255853183;

		public const string PropertyUid = "843FFFAE-D695-4c62-A988-E11EA3A38E86";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_CONTOUR_DATA";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class BinaryData
	{
		public const int WinProjId = 255853184;

		public const string PropertyUid = "C46AB377-51AE-4ce6-867C-D0BB85AE2805";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_BINARY_DATA";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class ServerLevelSummary
	{
		public const int WinProjId = 255853185;

		public const string ColumnName = "ServerLevelSummary";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class ServerLevelSummaryExpanded
	{
		public const int WinProjId = 255853186;

		public const string ColumnName = "ServerLevelSummaryExpanded";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class CostIsValid
	{
		public const int WinProjId = 255853187;

		public const string PropertyUid = "F116854F-9CF1-4D63-8503-39D84FFFF573";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_COST_IS_VALID";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class CostIsEdited
	{
		public const int WinProjId = 255853188;

		public const string PropertyUid = "F116854F-9CF1-4D63-8503-39D84FFFF573";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_COST_IS_EDITED";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class OtherType
	{
		public const int WinProjId = 255853189;

		public const string PropertyUid = "F116854F-9CF1-4D63-8503-39D84FFFF573";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_OTHER_TYPE";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class SummaryResourceAssignment
	{
		public const int WinProjId = 255853190;

		public const string ColumnName = "SummaryResourceAssn";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class SummaryResourceAssignmentActualWork
	{
		public const int WinProjId = 255853191;

		public const string ColumnName = "SummaryResourceAssnActualWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class SummaryResourceAssignmentActualOvertimeWork
	{
		public const int WinProjId = 255853192;

		public const string ColumnName = "SummaryResourceAssnActualOvtWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class SummaryResourceAssignmentActualWorkTable
	{
		public const int WinProjId = 255853193;

		public const string ColumnName = "SummaryResourceAssnActualWorkTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class SummaryResourceAssignmentActualOvertimeWorkTable
	{
		public const int WinProjId = 255853194;

		public const string ColumnName = "SummaryResourceAssnActualOvertimeWorkTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class ReservedUseCostRateTable
	{
		public const int WinProjId = 255853195;

		public const string ColumnName = "Reserved_QUseCostRateTable";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class ReservedCostRateTable
	{
		public const int WinProjId = 255853196;

		public const string ColumnName = "ReservedCostRateTable";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class AssignmentBaselineContourData
	{
		public const int WinProjId = 255853197;

		public const string PropertyUid = "4C3C0393-EF1D-469a-90F2-A8CDFEC71B27";

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_CONTOUR_DATA_0";

		public const Classification PropertyClassification = Classification.Baseline;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline1ContourData
	{
		public const int WinProjId = 255853198;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_CONTOUR_DATA_1";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline2ContourData
	{
		public const int WinProjId = 255853199;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_CONTOUR_DATA_2";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline3ContourData
	{
		public const int WinProjId = 255853200;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_CONTOUR_DATA_3";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline4ContourData
	{
		public const int WinProjId = 255853201;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_CONTOUR_DATA_4";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline5ContourData
	{
		public const int WinProjId = 255853202;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_CONTOUR_DATA_5";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline6ContourData
	{
		public const int WinProjId = 255853203;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_CONTOUR_DATA_6";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline7ContourData
	{
		public const int WinProjId = 255853204;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_CONTOUR_DATA_7";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline8ContourData
	{
		public const int WinProjId = 255853205;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_CONTOUR_DATA_8";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline9ContourData
	{
		public const int WinProjId = 255853206;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_CONTOUR_DATA_9";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline10ContourData
	{
		public const int WinProjId = 255853207;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_CONTOUR_DATA_10";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class IsPublished
	{
		public const int WinProjId = 255853208;

		public const string PropertyUid = "F116854F-9CF1-4D63-8503-39D84FFFF573";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_IS_PUBLISHED";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class ResourceUidManager
	{
		public const int WinProjId = 255853209;

		public const string PropertyUid = "F116854F-9CF1-4D63-8503-39D84FFFF573";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "WRES_UID_MANAGER";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.GuidEng96;
	}

	public class StatusManagerName
	{
		public const int WinProjId = 255853210;

		public const string ColumnName = "ASSN_STATUS_MANAGER_NAME";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class ResourceUidOwner
	{
		public const int WinProjId = 255853211;

		public const string PropertyUid = "6671FD2E-9555-4DB7-9118-49A6C63FE05E";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "RES_UID_OWNER";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.GuidEng96;
	}

	public class OwnerName
	{
		public const int WinProjId = 255853212;

		public const string ColumnName = "ASSN_OWNER_NAME";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class BudgetWork
	{
		public const int WinProjId = 255853213;

		public const string PropertyUid = "69DFF1ED-190B-4165-92F3-832DD4360F72";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_BUDGET_WORK";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class BudgetCost
	{
		public const int WinProjId = 255853214;

		public const string PropertyUid = "8A0A8013-D93C-4632-BD32-1D67F3C08CD6";

		public const string TableName = "MSP_ASSIGNMENTS";

		public const string ColumnName = "ASSN_BUDGET_COST";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class BudgetWorkTable
	{
		public const int WinProjId = 255853215;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class BudgetCostTable
	{
		public const int WinProjId = 255853216;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class AssignmentBaselineBudgetWork
	{
		public const int WinProjId = 255853217;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_WORK_0";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class AssignmentBaselineBudgetCost
	{
		public const int WinProjId = 255853218;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_COST_0";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class BaselineBudgetWorkTable
	{
		public const int WinProjId = 255853219;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class BaselineBudgetCostTable
	{
		public const int WinProjId = 255853220;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline1BudgetWork
	{
		public const int WinProjId = 255853221;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_WORK_1";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline1BudgetCost
	{
		public const int WinProjId = 255853222;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_COST_1";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline1BudgetWorkTable
	{
		public const int WinProjId = 255853223;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline1BudgetCostTable
	{
		public const int WinProjId = 255853224;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline2BudgetWork
	{
		public const int WinProjId = 255853225;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_WORK_2";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline2BudgetCost
	{
		public const int WinProjId = 255853226;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_COST_2";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline2BudgetWorkTable
	{
		public const int WinProjId = 255853227;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline2BudgetCostTable
	{
		public const int WinProjId = 255853228;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline3BudgetWork
	{
		public const int WinProjId = 255853229;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_WORK_3";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline3BudgetCost
	{
		public const int WinProjId = 255853230;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_COST_3";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline3BudgetWorkTable
	{
		public const int WinProjId = 255853231;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline3BudgetCostTable
	{
		public const int WinProjId = 255853232;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline4BudgetWork
	{
		public const int WinProjId = 255853233;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_WORK_4";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline4BudgetCost
	{
		public const int WinProjId = 255853234;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_COST_4";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline4BudgetWorkTable
	{
		public const int WinProjId = 255853235;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline4BudgetCostTable
	{
		public const int WinProjId = 255853236;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline5BudgetWork
	{
		public const int WinProjId = 255853237;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_WORK_5";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline5BudgetCost
	{
		public const int WinProjId = 255853238;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_COST_5";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline5BudgetWorkTable
	{
		public const int WinProjId = 255853239;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline5BudgetCostTable
	{
		public const int WinProjId = 255853240;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline6BudgetWork
	{
		public const int WinProjId = 255853241;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_WORK_6";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline6BudgetCost
	{
		public const int WinProjId = 255853242;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_COST_6";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline6BudgetWorkTable
	{
		public const int WinProjId = 255853243;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline6BudgetCostTable
	{
		public const int WinProjId = 255853244;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline7BudgetWork
	{
		public const int WinProjId = 255853245;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_WORK_7";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline7BudgetCost
	{
		public const int WinProjId = 255853246;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_COST_7";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline7BudgetWorkTable
	{
		public const int WinProjId = 255853247;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline7BudgetCostTable
	{
		public const int WinProjId = 255853248;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline8BudgetWork
	{
		public const int WinProjId = 255853249;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_WORK_8";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline8BudgetCost
	{
		public const int WinProjId = 255853250;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_COST_8";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline8BudgetWorkTable
	{
		public const int WinProjId = 255853251;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline8BudgetCostTable
	{
		public const int WinProjId = 255853252;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline9BudgetWork
	{
		public const int WinProjId = 255853253;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_WORK_9";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline9BudgetCost
	{
		public const int WinProjId = 255853254;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_COST_9";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline9BudgetWorkTable
	{
		public const int WinProjId = 255853255;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline9BudgetCostTable
	{
		public const int WinProjId = 255853256;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline10BudgetWork
	{
		public const int WinProjId = 255853257;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_WORK_10";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline10BudgetCost
	{
		public const int WinProjId = 255853258;

		public const string TableName = "MSP_ASSIGNMENT_BASELINES";

		public const string ColumnName = "AB_BASE_BUDGET_COST_10";

		public const PropertyType Type = PropertyType.CostEng96;
	}

	public class Baseline10BudgetWorkTable
	{
		public const int WinProjId = 255853259;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Baseline10BudgetCostTable
	{
		public const int WinProjId = 255853260;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class AdvancedDesktopReportingAssignmentPublishedStartDate
	{
		public const int WinProjId = 255853261;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class AdvancedDesktopReportingAssignmentPublishedFinishDate
	{
		public const int WinProjId = 255853262;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class AdvancedDesktopReportingAssignmentStartDate
	{
		public const int WinProjId = 255853263;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class AdvancedDesktopReportingAssignmentFinishDate
	{
		public const int WinProjId = 255853264;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class IsActive
	{
		public const int WinProjId = 255853265;

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class DispatchTask
	{
		public const int WinProjId = 255853266;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class DispatchResource
	{
		public const int WinProjId = 255853267;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class ReplanAssignment
	{
		public const int WinProjId = 255853268;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class IsManual
	{
		public const int WinProjId = 255853269;

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class IsPlaceholder
	{
		public const int WinProjId = 255853270;

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class CumulativeActualWork
	{
		public const int WinProjId = 255853271;

		public const string ColumnName = "CumulativeActualWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class RemainingCumulativeActualWork
	{
		public const int WinProjId = 255853272;

		public const string ColumnName = "RemainingCumulativeActualWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class RemainingCumulativeWork
	{
		public const int WinProjId = 255853273;

		public const string ColumnName = "RemainingCumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class BaselineRemainingCumulativeWork
	{
		public const int WinProjId = 255853274;

		public const string ColumnName = "BaselineRemainingCumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline1RemainingCumulativeWork
	{
		public const int WinProjId = 255853275;

		public const string ColumnName = "Baseline1RemainingCumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline2RemainingCumulativeWork
	{
		public const int WinProjId = 255853276;

		public const string ColumnName = "Baseline2RemainingCumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline3RemainingCumulativeWork
	{
		public const int WinProjId = 255853277;

		public const string ColumnName = "Baseline3RemainingCumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline4RemainingCumulativeWork
	{
		public const int WinProjId = 255853278;

		public const string ColumnName = "Baseline4RemainingCumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline5RemainingCumulativeWork
	{
		public const int WinProjId = 255853279;

		public const string ColumnName = "Baseline5RemainingCumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline6RemainingCumulativeWork
	{
		public const int WinProjId = 255853280;

		public const string ColumnName = "Baseline6RemainingCumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline7RemainingCumulativeWork
	{
		public const int WinProjId = 255853281;

		public const string ColumnName = "Baseline7RemainingCumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline8RemainingCumulativeWork
	{
		public const int WinProjId = 255853282;

		public const string ColumnName = "Baseline8RemainingCumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline9RemainingCumulativeWork
	{
		public const int WinProjId = 255853283;

		public const string ColumnName = "Baseline9RemainingCumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline10RemainingCumulativeWork
	{
		public const int WinProjId = 255853284;

		public const string ColumnName = "Baseline10RemainingCumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class BaselineRemainingExpectedIncomplete
	{
		public const int WinProjId = 255853285;

		public const string ColumnName = "BaselineRemainingExpectedIncomplete";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class Baseline1RemainingExpectedIncomplete
	{
		public const int WinProjId = 255853286;

		public const string ColumnName = "Baseline1RemainingExpectedIncomplete";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class Baseline2RemainingExpectedIncomplete
	{
		public const int WinProjId = 255853287;

		public const string ColumnName = "Baseline2RemainingExpectedIncomplete";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class Baseline3RemainingExpectedIncomplete
	{
		public const int WinProjId = 255853288;

		public const string ColumnName = "Baseline3RemainingExpectedIncomplete";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class Baseline4RemainingExpectedIncomplete
	{
		public const int WinProjId = 255853289;

		public const string ColumnName = "Baseline4RemainingExpectedIncomplete";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class Baseline5RemainingExpectedIncomplete
	{
		public const int WinProjId = 255853290;

		public const string ColumnName = "Baseline5RemainingExpectedIncomplete";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class Baseline6RemainingExpectedIncomplete
	{
		public const int WinProjId = 255853291;

		public const string ColumnName = "Baseline6RemainingExpectedIncomplete";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class Baseline7RemainingExpectedIncomplete
	{
		public const int WinProjId = 255853292;

		public const string ColumnName = "Baseline7RemainingExpectedIncomplete";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class Baseline8RemainingExpectedIncomplete
	{
		public const int WinProjId = 255853293;

		public const string ColumnName = "Baseline8RemainingExpectedIncomplete";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class Baseline9RemainingExpectedIncomplete
	{
		public const int WinProjId = 255853294;

		public const string ColumnName = "Baseline9RemainingExpectedIncomplete";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class Baseline10RemainingExpectedIncomplete
	{
		public const int WinProjId = 255853295;

		public const string ColumnName = "Baseline10RemainingExpectedIncomplete";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class BaselineCumulativeWork
	{
		public const int WinProjId = 255853296;

		public const string ColumnName = "BaselineCumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline1CumulativeWork
	{
		public const int WinProjId = 255853297;

		public const string ColumnName = "Baseline1CumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline2CumulativeWork
	{
		public const int WinProjId = 255853298;

		public const string ColumnName = "Baseline2CumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline3CumulativeWork
	{
		public const int WinProjId = 255853299;

		public const string ColumnName = "Baseline3CumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline4CumulativeWork
	{
		public const int WinProjId = 255853300;

		public const string ColumnName = "Baseline4CumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline5CumulativeWork
	{
		public const int WinProjId = 255853301;

		public const string ColumnName = "Baseline5CumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline6CumulativeWork
	{
		public const int WinProjId = 255853302;

		public const string ColumnName = "Baseline6CumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline7CumulativeWork
	{
		public const int WinProjId = 255853303;

		public const string ColumnName = "Baseline7CumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline8CumulativeWork
	{
		public const int WinProjId = 255853304;

		public const string ColumnName = "Baseline8CumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline9CumulativeWork
	{
		public const int WinProjId = 255853305;

		public const string ColumnName = "Baseline9CumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Baseline10CumulativeWork
	{
		public const int WinProjId = 255853306;

		public const string ColumnName = "Baseline10CumulativeWork";

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class Compliant
	{
		public const int WinProjId = 255853308;

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class TaskBoardStatus
	{
		public const int WinProjId = 255853309;

		public const string ColumnName = "TaskBoardStatus";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class IsAgile
	{
		public const int WinProjId = 255853310;

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Sprint
	{
		public const int WinProjId = 255853311;

		public const string PropertyUid = "778ddff8-5883-4b0b-a748-879fd204a782";

		public const string ColumnName = "Sprint";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class SprintStart
	{
		public const int WinProjId = 255853312;

		public const string PropertyUid = "1a075679-f1de-494c-ac33-7fb3a820993f";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class SprintFinish
	{
		public const int WinProjId = 255853313;

		public const string PropertyUid = "5ca1d76e-72ee-47d2-ab9c-71953c982ffc";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.DateEng96;
	}
}
