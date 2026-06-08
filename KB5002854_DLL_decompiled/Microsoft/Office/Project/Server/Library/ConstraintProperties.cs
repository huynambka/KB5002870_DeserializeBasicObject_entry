namespace Microsoft.Office.Project.Server.Library;

public class ConstraintProperties
{
	public class ConstraintGuid
	{
		public const int WinProjId = 239075328;

		public const string ColumnName = "ConstraintGUID";

		public const PropertyType Type = PropertyType.UidEng96;
	}

	public class PredecessorTaskId
	{
		public const int WinProjId = 239075329;

		public const string ColumnName = "PredTaskID";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class PredecessorTaskUid
	{
		public const int WinProjId = 239075330;

		public const string ColumnName = "PredTaskUID";

		public const PropertyType Type = PropertyType.UidEng96;
	}

	public class PredecessorTaskName
	{
		public const int WinProjId = 239075331;

		public const string ColumnName = "PredTaskName";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class SuccessorTaskId
	{
		public const int WinProjId = 239075332;

		public const string ColumnName = "SuccTaskID";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class SuccessorTaskUid
	{
		public const int WinProjId = 239075333;

		public const string ColumnName = "SuccTaskUID";

		public const PropertyType Type = PropertyType.UidEng96;
	}

	public class SuccessorTaskName
	{
		public const int WinProjId = 239075334;

		public const string ColumnName = "SuccTaskName";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class TypeInternal
	{
		public const int WinProjId = 239075335;

		public const string PropertyUid = "5EF8AF4B-D60B-4FBA-BE9F-DADFF5CAE828";

		public const string TableName = "MSP_LINKS";

		public const string ColumnName = "LINK_TYPE";

		public const PropertyType Type = PropertyType.LinkEng96;
	}

	public class IsCrossProject
	{
		public const int WinProjId = 239075336;

		public const string PropertyUid = "FF0A1446-4666-416B-B847-9B70A1F0328B";

		public const string TableName = "MSP_LINKS";

		public const string ColumnName = "LINK_IS_CROSS_PROJ";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class Lag
	{
		public const int WinProjId = 239075337;

		public const string PropertyUid = "BE8D01E8-ED6F-47AF-95D8-434AF96F7556";

		public const string TableName = "MSP_LINKS";

		public const string ColumnName = "LINK_LAG";

		public const PropertyType Type = PropertyType.DurationEng96;
	}

	public class LagFormat
	{
		public const int WinProjId = 239075338;

		public const string PropertyUid = "02722CC1-6814-48B1-8CCE-B42A3290F14E";

		public const string TableName = "MSP_LINKS";

		public const string ColumnName = "LINK_LAG_FMT";

		public const PropertyType Type = PropertyType.WordEng96;
	}

	public class PredecessorTask
	{
		public const int WinProjId = 239075339;

		public const string ColumnName = "PredTask";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class SuccessorTask
	{
		public const int WinProjId = 239075340;

		public const string ColumnName = "SuccTask";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class NextPredecessor
	{
		public const int WinProjId = 239075341;

		public const string ColumnName = "NextPred";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class NextSuccessor
	{
		public const int WinProjId = 239075342;

		public const string ColumnName = "NextSucc";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class ReservedInternalChangedBits
	{
		public const int WinProjId = 239075343;

		public const string ColumnName = "Reserved_InternalChangedBits";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class ReservedIsNull
	{
		public const int WinProjId = 239075344;

		public const string ColumnName = "Reserved_IsNull";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class UidOriginal
	{
		public const int WinProjId = 239075345;

		public const string ColumnName = "UIDOrig";

		public const PropertyType Type = PropertyType.LongEng96;
	}

	public class ExternalPredecessorTaskName
	{
		public const int WinProjId = 239075346;

		public const string ColumnName = "External Predecessor Task Name";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class ExternalSuccessorTaskName
	{
		public const int WinProjId = 239075347;

		public const string ColumnName = "External Successor Task Name";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class ExternalEditReferenceData
	{
		public const int WinProjId = 239075348;

		public const string PropertyUid = "984CCF63-6F79-4372-876A-6300FCF23D39";

		public const string TableName = "MSP_LINKS";

		public const string ColumnName = "EXT_EDIT_REF_DATA";

		public const PropertyType Type = PropertyType.StringEng96;
	}

	public class Uid
	{
		public const int WinProjId = 239075349;

		public const string PropertyUid = "41BF6AD7-853B-4D9F-ADF9-ABC8FDBB7590";

		public const string TableName = "MSP_LINKS";

		public const string ColumnName = "LINK_UID";

		public const PropertyType Type = PropertyType.GuidEng96;
	}

	public class PredecessorUid
	{
		public const int WinProjId = 239075350;

		public const string PropertyUid = "D9D686B7-F14C-4EBC-A588-D7E9F4F6F128";

		public const string TableName = "MSP_LINKS";

		public const string ColumnName = "LINK_PRED_UID";

		public const PropertyType Type = PropertyType.GuidEng96;
	}

	public class SuccessorUid
	{
		public const int WinProjId = 239075351;

		public const string PropertyUid = "3113A4A1-2D7D-486F-B08A-8B16B20DD7BB";

		public const string TableName = "MSP_LINKS";

		public const string ColumnName = "LINK_SUCC_UID";

		public const PropertyType Type = PropertyType.GuidEng96;
	}

	public class BinaryData
	{
		public const int WinProjId = 239075352;

		public const string PropertyUid = "1BECAEBD-819A-4b00-AD46-286BBAD3DCC4";

		public const string TableName = "MSP_LINKS";

		public const string ColumnName = "LINK_BINARY_DATA";

		public const PropertyType Type = PropertyType.InvalidEng96;
	}

	public class IsContourEdited
	{
		public const int WinProjId = 239075353;

		public const string PropertyUid = "EBBC394A-5CAD-4EDF-B43F-3FD8828B08C7";

		public const string TableName = "MSP_LINKS";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class IsExternallyEdited
	{
		public const int WinProjId = 239075354;

		public const string PropertyUid = "AA5C7FC9-4082-4393-B9B4-3AF9EA33F25F";

		public const string TableName = "MSP_LINKS";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}

	public class IsMarked
	{
		public const int WinProjId = 239075355;

		public const string PropertyUid = "F0718DDE-C9F4-46A2-9E25-7BD508AE8A8A";

		public const string TableName = "MSP_LINKS";

		public const PropertyType Type = PropertyType.YesNoEng96;
	}
}
