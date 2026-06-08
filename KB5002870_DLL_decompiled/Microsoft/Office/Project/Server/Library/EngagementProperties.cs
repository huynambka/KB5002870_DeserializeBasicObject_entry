namespace Microsoft.Office.Project.Server.Library;

public class EngagementProperties
{
	public class UniqueId
	{
		public const int WinProjId = 440401920;

		public const string ColumnName = "EGMT_ID";

		public const PropertyType Type = PropertyType.UidEng96;
	}

	public class Uid
	{
		public const int WinProjId = 440401921;

		public const string PropertyUid = "C7EE8B08-9A50-4661-9FA6-379487C3276A";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "EGMT_UID";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.GuidEng96;
	}

	public class EngagementName
	{
		public const int WinProjId = 440401922;

		public const string PropertyUid = "697E0F3F-676F-44B8-85FD-11A453AC6DD8";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "EGMT_NAME";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class ProjectGuid
	{
		public const int WinProjId = 440401923;

		public const string PropertyUid = "9C4F0AD2-88F8-4DB4-A149-7E4DC0E8E4F4";

		public const string TableName = "MSP_PROJECTS";

		public const string ColumnName = "PROJ_UID";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.GuidEng96;
	}

	public class ProjectName
	{
		public const int WinProjId = 440401924;

		public const string PropertyUid = "9811DC38-289E-4A43-8410-93A5F34F6E71";

		public const string ColumnName = "PROJ_NAME";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class ResourceElem
	{
		public const int WinProjId = 440401925;

		public const string ColumnName = "ResourceElem";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class ResourceUid
	{
		public const int WinProjId = 440401926;

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "RES_ID";

		public const PropertyType Type = PropertyType.UidEng96;
	}

	public class ResourceGuid
	{
		public const int WinProjId = 440401927;

		public const string PropertyUid = "5438FC57-D41B-4278-B97F-8E86F6CCFF48";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "RES_UID";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.GuidEng96;
	}

	public class ResourceName
	{
		public const int WinProjId = 440401928;

		public const string PropertyUid = "B0DA0651-AEC2-4C34-A83F-A9159B1847CC";

		public const string ColumnName = "RES_NAME";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class ResourceId
	{
		public const int WinProjId = 440401929;

		public const string ColumnName = "ResID";

		public const PropertyType Type = PropertyType.ExIdEng96;
	}

	public class ModifiedByGuid
	{
		public const int WinProjId = 440401930;

		public const string PropertyUid = "6BEAE759-B970-4063-B53A-B839B46A4E14";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "LAST_MODIFIED_BY_RES_UID";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.GuidEng96;
	}

	public class ModifiedByName
	{
		public const int WinProjId = 440401931;

		public const string ColumnName = "LAST_MODIFIED_BY_RES_NAME";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class SubmittedByGuid
	{
		public const int WinProjId = 440401932;

		public const string PropertyUid = "11135E93-299C-427E-A64C-7216EDB00E0B";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "SUBMITTER_RES_UID";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.GuidEng96;
	}

	public class SubmittedByName
	{
		public const int WinProjId = 440401933;

		public const string PropertyUid = "7A5C0DE5-64E6-4946-A9A0-6013270FA70E";

		public const string ColumnName = "SUBMITTER_RES_NAME";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class ReviewedByGuid
	{
		public const int WinProjId = 440401934;

		public const string PropertyUid = "61DE2A3F-DA87-4938-B20C-F3C6006C612C";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "REVIEWER_RES_UID";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.GuidEng96;
	}

	public class ReviewedByName
	{
		public const int WinProjId = 440401935;

		public const string PropertyUid = "87762373-6405-48DF-851D-70B6B5E5E55C";

		public const string ColumnName = "REVIEWER_RES_NAME";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class CreatedDate
	{
		public const int WinProjId = 440401936;

		public const string PropertyUid = "5A3A483E-841D-4173-8ED0-C5239B1B2347";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "CREATED_DATE";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class SubmittedDate
	{
		public const int WinProjId = 440401937;

		public const string PropertyUid = "9EEA5629-14B2-41E7-AA7E-E64498351578";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "SUBMITTED_DATE";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class ReviewedDate
	{
		public const int WinProjId = 440401938;

		public const string PropertyUid = "55197495-E845-4430-8695-C43594D45094";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "REVIEWED_DATE";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class ModifiedDate
	{
		public const int WinProjId = 440401939;

		public const string PropertyUid = "22C30156-AA42-455F-80C6-B954C5AFECDE";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "LAST_MODIFIED_DATE";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class DraftStartForUIDate
	{
		public const int WinProjId = 440401940;

		public const string PropertyUid = "10936CF2-DDEF-4341-B0CA-187979AC1C27";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "DRAFTSTARTFORUI";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class ProposedStartForUIDate
	{
		public const int WinProjId = 440401941;

		public const string PropertyUid = "10936CF2-DDEF-4341-B0CA-187979AC1C27";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "PROPOSEDSTARTFORUI";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class CommittedStartForUIDate
	{
		public const int WinProjId = 440401942;

		public const string PropertyUid = "10936CF2-DDEF-4341-B0CA-187979AC1C27";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "COMMITTEDSTARTFORUI";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class DraftFinishDateForUI
	{
		public const int WinProjId = 440401943;

		public const string PropertyUid = "9B6DB208-30E0-4DE0-BD0F-D826C55BEC00";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "DRAFTFINISHFORUI";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class ProposedFinishForUIDate
	{
		public const int WinProjId = 440401944;

		public const string PropertyUid = "9B6DB208-30E0-4DE0-BD0F-D826C55BEC00";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "PROPOSEDFINISHFORUI";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class CommittedFinishForUIDate
	{
		public const int WinProjId = 440401945;

		public const string PropertyUid = "9B6DB208-30E0-4DE0-BD0F-D826C55BEC00";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "COMMITTEDFINISHFORUI";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class DraftMaxUnits
	{
		public const int WinProjId = 440401946;

		public const string PropertyUid = "E5A06C3E-DBD0-463B-A558-5F649647A3B7";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "DRAFT_MAX_UNITS";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.UnitsEng96;
	}

	public class ProposedMaxUnits
	{
		public const int WinProjId = 440401947;

		public const string PropertyUid = "E5A06C3E-DBD0-463B-A558-5F649647A3B7";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "PROPOSED_MAX_UNITS";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.UnitsEng96;
	}

	public class CommittedMaxUnits
	{
		public const int WinProjId = 440401948;

		public const string PropertyUid = "E5A06C3E-DBD0-463B-A558-5F649647A3B7";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "COMMITTED_MAX_UNITS";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.UnitsEng96;
	}

	public class DraftWork
	{
		public const int WinProjId = 440401949;

		public const string PropertyUid = "40C1E56A-A01A-4829-8E5E-6EF09728695C";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "DRAFT_WORK";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class DraftWorkUnits
	{
		public const int WinProjId = 440401950;

		public const string ColumnName = "DraftWorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class ProposedWork
	{
		public const int WinProjId = 440401951;

		public const string PropertyUid = "40C1E56A-A01A-4829-8E5E-6EF09728695C";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "PROPOSED_WORK";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class ProposedWorkUnits
	{
		public const int WinProjId = 440401952;

		public const string ColumnName = "ProposedWorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class CommittedWork
	{
		public const int WinProjId = 440401953;

		public const string PropertyUid = "40C1E56A-A01A-4829-8E5E-6EF09728695C";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "COMMITTED_WORK";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.WorkEng96;
	}

	public class CommittedWorkUnits
	{
		public const int WinProjId = 440401954;

		public const string ColumnName = "CommittedWorkUnits";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class Status
	{
		public const int WinProjId = 440401955;

		public const string PropertyUid = "07212D35-A6CB-4483-A741-80E374D0E681";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "STATUS";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.EngagementStatusEng96;
	}

	public class DraftRevCounter
	{
		public const int WinProjId = 440401956;

		public const string PropertyUid = "18D0A847-88C6-4611-99EA-46C8FE21279A";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "DRAFT_REV_COUNTER";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class ProposedRevCounter
	{
		public const int WinProjId = 440401957;

		public const string PropertyUid = "9EC197EE-6019-4617-809C-0E46E7B613EA";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "PROPOSED_REV_COUNTER";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class CommittedRevCounter
	{
		public const int WinProjId = 440401958;

		public const string PropertyUid = "5687711D-FF23-4338-A2AC-A5C183683958";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "COMMITTED_REV_COUNTER";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class RequestedWork
	{
		public const int WinProjId = 440401959;

		public const string ColumnName = "RequestedWork";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class ApprovedWork
	{
		public const int WinProjId = 440401960;

		public const string ColumnName = "ApprovedWork";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class IsNull
	{
		public const int WinProjId = 440401961;

		public const string PropertyUid = "18640477-F1EA-4DC9-8879-2B090B0D9834";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "EGMT_IS_NULL";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class NextEngagementElem
	{
		public const int WinProjId = 440401962;

		public const string ColumnName = "NextEngagementElem";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class IsEngagement
	{
		public const int WinProjId = 440401963;

		public const string ColumnName = "IsEngagement";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class IsVisible
	{
		public const int WinProjId = 440401964;

		public const string ColumnName = "IsVisible";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Delete
	{
		public const int WinProjId = 440401965;

		public const string ColumnName = "Delete";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Parent
	{
		public const int WinProjId = 440401966;

		public const string ColumnName = "Parent";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class Application
	{
		public const int WinProjId = 440401967;

		public const string ColumnName = "Application";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EngagementIndex
	{
		public const int WinProjId = 440401968;

		public const string ColumnName = "EngagementIndex";

		public const PropertyType Type = PropertyType.UidEng96;
	}

	public class GetField
	{
		public const int WinProjId = 440401969;

		public const string ColumnName = "GetField";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class SetField
	{
		public const int WinProjId = 440401970;

		public const string ColumnName = "SetField";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class IndicatorFlag
	{
		public const int WinProjId = 440401971;

		public const string ColumnName = "IndicatorFlag";

		public const PropertyType Type = PropertyType.IndicatorEng96;
	}

	public class ContourUserEdited
	{
		public const int WinProjId = 440401984;

		public const string ColumnName = "ContourUserEdited";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class HasUnsubmittedChanges
	{
		public const int WinProjId = 440401985;

		public const string ColumnName = "HasUnsubmittedChanges";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class DraftWorkContour
	{
		public const int WinProjId = 440401986;

		public const string ColumnName = "DraftWorkContour";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class EngagementComments
	{
		public const int WinProjId = 440401987;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class HasOfflineChanges
	{
		public const int WinProjId = 440401988;

		public const string ColumnName = "HasOfflineChanges";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class DraftExceptions
	{
		public const int WinProjId = 440401989;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class ProposedExceptions
	{
		public const int WinProjId = 440401990;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class CommittedExceptions
	{
		public const int WinProjId = 440401991;

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class CommittedContourUserEdited
	{
		public const int WinProjId = 440401992;

		public const string ColumnName = "CommittedContourUserEdited";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class DraftStartDate
	{
		public const int WinProjId = 440401993;

		public const string PropertyUid = "10936CF2-DDEF-4341-B0CA-187979AC1C27";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "DRAFT_START_DATE";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class ProposedStartDate
	{
		public const int WinProjId = 440401994;

		public const string PropertyUid = "10936CF2-DDEF-4341-B0CA-187979AC1C27";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "PROPOSED_START_DATE";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class CommittedStartDate
	{
		public const int WinProjId = 440401995;

		public const string PropertyUid = "10936CF2-DDEF-4341-B0CA-187979AC1C27";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "COMMITTED_START_DATE";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.DateEng96;
	}

	public class DraftFinishDate
	{
		public const int WinProjId = 440401996;

		public const string PropertyUid = "9B6DB208-30E0-4DE0-BD0F-D826C55BEC00";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "DRAFT_FINISH_DATE";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class ProposedFinishDate
	{
		public const int WinProjId = 440401997;

		public const string PropertyUid = "9B6DB208-30E0-4DE0-BD0F-D826C55BEC00";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "PROPOSED_FINISH_DATE";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}

	public class CommittedFinishDate
	{
		public const int WinProjId = 440401998;

		public const string PropertyUid = "9B6DB208-30E0-4DE0-BD0F-D826C55BEC00";

		public const string TableName = "MSP_ENGAGEMENTS";

		public const string ColumnName = "COMMITTED_FINISH_DATE";

		public const Classification PropertyClassification = Classification.Core;

		public const PropertyType Type = PropertyType.FinishDateEng96;
	}
}
