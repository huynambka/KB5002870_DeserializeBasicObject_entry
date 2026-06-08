using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

[ClientCallableType(ServerTypeId = "17D4153D-A3D7-4C5E-9282-23E76D25197D")]
public class LookupTables
{
	public enum LocalMaskSequence
	{
		Digits = 0,
		UpperCase = 1,
		LowerCase = 2,
		Characters = 3,
		Date = 4,
		Cost = 5,
		Duration = 6,
		Number = 7,
		Flag = 8,
		FinishDate = 9,
		StartDate = 18
	}

	[ClientCallableType(ServerTypeId = "771996C1-84E6-422D-BD41-1361AE211100", Name = "LookupTableMaskSequence")]
	public enum MaskSequence
	{
		NUMBER_TEXT,
		UPPERCASE,
		LOWERCASE,
		CHARACTERS,
		DATE,
		COST,
		DURATION,
		NUMBER_DECIMAL,
		FLAG
	}

	[ClientCallableType(ServerTypeId = "33188D65-10AC-40FB-8FDA-A20A954EA814", Name = "LookupTableSortOrder")]
	public enum SortOrder
	{
		UserDefined,
		Ascending,
		Descending
	}

	public const int MAX_SEPARATOR_LENGTH = 3;

	public const int ANY_LENGTH_SEQUENCE = 0;

	public const int MIN_VALUE_LEN = 1;

	public const int MAX_VALUE_LEN = 255;

	public const int MAX_DESCRIPTION_LEN = 255;

	public const int MAX_PHONETICS_LEN = 255;

	public const int MAX_COOKIE_LEN = 32766;

	public const int MIN_LEVEL = 1;

	public const int MAX_LEVEL = 255;

	public const int NO_SORT_ORDER = 0;

	private static readonly char[] _INVALID_LT_NAME_CHARS = new char[2] { '[', ']' };

	public static readonly int MAX_LEN_LT_NAME = 50;

	public static readonly Guid RBS_LT_UID = new Guid("00008e67-65a3-4898-baaa-d82d995bbb02");

	public static readonly Guid COST_TYPE_LT_UID = new Guid("0000e630-4965-42b3-a697-88f060891b22");

	public static readonly Guid PROJECT_STATE_LT_UID = new Guid("0000d944-db4c-40a7-ac91-3a15e904aaed");

	public static readonly Guid TASK_HEALTH_LT_UID = new Guid("0000a4aa-160e-499a-905f-d498472dfb35");

	public static readonly Guid PROJECT_IMPACT_LT_UID = new Guid("E8BCEC5D-8707-4048-8FF0-4D386457EDF7");

	public static readonly Guid RELATIVE_IMPORTANCE_LT_UID = new Guid("5AD95F2A-CB3E-43d4-B42B-FAF2DB138590");

	public static readonly Guid DEPARTMENTS_LT_UID = new Guid("E7397277-1AB0-4096-B2DD-57029A055BA4");

	public static readonly Guid PROJECT_STATE_PROPOSED_LT_STRUCT_UID = new Guid("3440A8B9-740D-4A61-A0A2-551FF309E098");

	public static readonly Guid PROJECT_STATE_APPROVED_LT_STRUCT_UID = new Guid("5C66E3FE-5272-4AE6-85C8-ACCAE320E41E");

	public static readonly Guid PROJECT_STATE_REJECTED_LT_STRUCT_UID = new Guid("2352833D-45BD-4A07-990A-40BEF5CB0996");

	public static readonly Guid TASK_HEALTH_ON_SCHEDULE_LT_STRUCT_UID = new Guid("0000bb21-b2ae-410a-88b6-82c108903823");

	public static readonly Guid TASK_HEALTH_LATE_LT_STRUCT_UID = new Guid("0000c45d-8a43-4eb0-9b74-e535b391988a");

	public static readonly Guid TASK_HEALTH_EARLY_LT_STRUCT_UID = new Guid("00001441-3cf6-4710-b877-2e17914fa97c");

	public static readonly Guid TASK_HEALTH_BLOCKED_LT_STRUCT_UID = new Guid("0000eee0-9844-4de1-97c1-357d94cd8802");

	public static readonly Guid TASK_HEALTH_COMPLETED_LT_STRUCT_UID = new Guid("00001db0-125e-4641-b5fc-2a52ba36e278");

	public static readonly Guid TASK_HEALTH_BLANK_LT_STRUCT_UID = new Guid("000079d2-4a43-41fc-b264-98d23fadd84b");

	public static readonly Guid PROJECT_IMPACT_NONE_LT_STRUCT_UID = new Guid("53C910B9-F205-4d77-A093-058858F9F297");

	public static readonly int PROJECT_IMPACT_NONE_LT_DEFAULT_BACK_COLOR = 14477042;

	public static readonly int PROJECT_IMPACT_NONE_LT_DEFAULT_FORE_COLOR = 0;

	public static readonly double PROJECT_IMPACT_NONE_LT_DEFAULT_WEIGHT = 0.0;

	public static readonly Guid PROJECT_IMPACT_LOW_LT_STRUCT_UID = new Guid("779271C4-894D-4385-9E33-1251A9E80541");

	public static readonly int PROJECT_IMPACT_LOW_LT_DEFAULT_BACK_COLOR = 12176869;

	public static readonly int PROJECT_IMPACT_LOW_LT_DEFAULT_FORE_COLOR = 0;

	public static readonly double PROJECT_IMPACT_LOW_LT_DEFAULT_WEIGHT = 1.0;

	public static readonly Guid PROJECT_IMPACT_MODERATE_LT_STRUCT_UID = new Guid("877999EE-97F7-4048-9052-AEF6C161039C");

	public static readonly int PROJECT_IMPACT_MODERATE_LT_DEFAULT_BACK_COLOR = 9810903;

	public static readonly int PROJECT_IMPACT_MODERATE_LT_DEFAULT_FORE_COLOR = 0;

	public static readonly double PROJECT_IMPACT_MODERATE_LT_DEFAULT_WEIGHT = 3.0;

	public static readonly Guid PROJECT_IMPACT_STRONG_LT_STRUCT_UID = new Guid("426F8D32-6961-4b4b-91AB-705F0200F45E");

	public static readonly int PROJECT_IMPACT_STRONG_LT_DEFAULT_BACK_COLOR = 3629202;

	public static readonly int PROJECT_IMPACT_STRONG_LT_DEFAULT_FORE_COLOR = 16777215;

	public static readonly double PROJECT_IMPACT_STRONG_LT_DEFAULT_WEIGHT = 6.0;

	public static readonly Guid PROJECT_IMPACT_EXTREME_LT_STRUCT_UID = new Guid("628B9396-D788-4f0f-A62F-242A20091CAB");

	public static readonly int PROJECT_IMPACT_EXTREME_LT_DEFAULT_BACK_COLOR = 2441313;

	public static readonly int PROJECT_IMPACT_EXTREME_LT_DEFAULT_FORE_COLOR = 16777215;

	public static readonly double PROJECT_IMPACT_EXTREME_LT_DEFAULT_WEIGHT = 9.0;

	public static readonly Guid RELATIVE_IMPORTANCE_EXTREME_LESS_LT_STRUCT_UID = new Guid("C073A7AF-23F8-463b-9555-9A15A435A078");

	public static readonly int RELATIVE_IMPORTANCE_EXTREME_LESS_LT_DEFAULT_BACK_COLOR = 15791610;

	public static readonly int RELATIVE_IMPORTANCE_EXTREME_LESS_LT_DEFAULT_FORE_COLOR = 0;

	public static readonly double RELATIVE_IMPORTANCE_EXTREME_LESS_LT_DEFAULT_WEIGHT = 1.0 / 9.0;

	public static readonly Guid RELATIVE_IMPORTANCE_STRONG_LESS_LT_STRUCT_UID = new Guid("4EF61D74-54DF-453f-9707-99937D46430A");

	public static readonly int RELATIVE_IMPORTANCE_STRONG_LESS_LT_DEFAULT_BACK_COLOR = 14477042;

	public static readonly int RELATIVE_IMPORTANCE_STRONG_LESS_LT_DEFAULT_FORE_COLOR = 0;

	public static readonly double RELATIVE_IMPORTANCE_STRONG_LESS_LT_DEFAULT_WEIGHT = 1.0 / 6.0;

	public static readonly Guid RELATIVE_IMPORTANCE_MODERATE_LESS_LT_STRUCT_UID = new Guid("9CECF611-8F36-4ca2-89E4-640537848513");

	public static readonly int RELATIVE_IMPORTANCE_MODERATE_LESS_LT_DEFAULT_BACK_COLOR = 12176869;

	public static readonly int RELATIVE_IMPORTANCE_MODERATE_LESS_LT_DEFAULT_FORE_COLOR = 0;

	public static readonly double RELATIVE_IMPORTANCE_MODERATE_LESS_LT_DEFAULT_WEIGHT = 1.0 / 3.0;

	public static readonly Guid RELATIVE_IMPORTANCE_EQUAL_LT_STRUCT_UID = new Guid("70C6D37A-17DB-4e32-A35E-B1DB2E58A0AF");

	public static readonly int RELATIVE_IMPORTANCE_EQUAL_LT_DEFAULT_BACK_COLOR = 9810903;

	public static readonly int RELATIVE_IMPORTANCE_EQUAL_LT_DEFAULT_FORE_COLOR = 0;

	public static readonly double RELATIVE_IMPORTANCE_EQUAL_LT_DEFAULT_WEIGHT = 1.0;

	public static readonly Guid RELATIVE_IMPORTANCE_MODERATE_MORE_LT_STRUCT_UID = new Guid("3E0D4FFF-52A6-4235-9B2D-8FB26D74A139");

	public static readonly int RELATIVE_IMPORTANCE_MODERATE_MORE_LT_DEFAULT_BACK_COLOR = 3629202;

	public static readonly int RELATIVE_IMPORTANCE_MODERATE_MORE_LT_DEFAULT_FORE_COLOR = 16777215;

	public static readonly double RELATIVE_IMPORTANCE_MODERATE_MORE_LT_DEFAULT_WEIGHT = 3.0;

	public static readonly Guid RELATIVE_IMPORTANCE_STRONG_MORE_LT_STRUCT_UID = new Guid("F3EC95C9-FD01-4a24-AE79-D93E8F33DB2B");

	public static readonly int RELATIVE_IMPORTANCE_STRONG_MORE_LT_DEFAULT_BACK_COLOR = 2441313;

	public static readonly int RELATIVE_IMPORTANCE_STRONG_MORE_LT_DEFAULT_FORE_COLOR = 16777215;

	public static readonly double RELATIVE_IMPORTANCE_STRONG_MORE_LT_DEFAULT_WEIGHT = 6.0;

	public static readonly Guid RELATIVE_IMPORTANCE_EXTREME_MORE_LT_STRUCT_UID = new Guid("42CA55A4-DDD2-431b-84D3-B8CC21FD1FB9");

	public static readonly int RELATIVE_IMPORTANCE_EXTREME_MORE_LT_DEFAULT_BACK_COLOR = 1058111;

	public static readonly int RELATIVE_IMPORTANCE_EXTREME_MORE_LT_DEFAULT_FORE_COLOR = 16777215;

	public static readonly double RELATIVE_IMPORTANCE_EXTREME_MORE_LT_DEFAULT_WEIGHT = 9.0;

	public static readonly Guid ReportingLookupTableMemberNotSetUid = new Guid("9D50D50F-4B3E-4BC7-929D-DE2CBCAF097B");

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "InvalidNameCharacters")]
	public static char[] INVALID_LT_NAME_CHARS()
	{
		return (char[])_INVALID_LT_NAME_CHARS.Clone();
	}

	public static bool IsTextMaskSequence(MaskSequence maskSequence)
	{
		return maskSequence switch
		{
			MaskSequence.NUMBER_TEXT => true, 
			MaskSequence.UPPERCASE => true, 
			MaskSequence.LOWERCASE => true, 
			MaskSequence.CHARACTERS => true, 
			_ => false, 
		};
	}

	public static Guid GetRelativeImportanceComplement(Guid relativeImportanceValue)
	{
		if (relativeImportanceValue.CompareTo(RELATIVE_IMPORTANCE_EXTREME_LESS_LT_STRUCT_UID) == 0)
		{
			return RELATIVE_IMPORTANCE_EXTREME_MORE_LT_STRUCT_UID;
		}
		if (relativeImportanceValue.CompareTo(RELATIVE_IMPORTANCE_STRONG_LESS_LT_STRUCT_UID) == 0)
		{
			return RELATIVE_IMPORTANCE_STRONG_MORE_LT_STRUCT_UID;
		}
		if (relativeImportanceValue.CompareTo(RELATIVE_IMPORTANCE_MODERATE_LESS_LT_STRUCT_UID) == 0)
		{
			return RELATIVE_IMPORTANCE_MODERATE_MORE_LT_STRUCT_UID;
		}
		if (relativeImportanceValue.CompareTo(RELATIVE_IMPORTANCE_EQUAL_LT_STRUCT_UID) == 0)
		{
			return RELATIVE_IMPORTANCE_EQUAL_LT_STRUCT_UID;
		}
		if (relativeImportanceValue.CompareTo(RELATIVE_IMPORTANCE_MODERATE_MORE_LT_STRUCT_UID) == 0)
		{
			return RELATIVE_IMPORTANCE_MODERATE_LESS_LT_STRUCT_UID;
		}
		if (relativeImportanceValue.CompareTo(RELATIVE_IMPORTANCE_STRONG_MORE_LT_STRUCT_UID) == 0)
		{
			return RELATIVE_IMPORTANCE_STRONG_LESS_LT_STRUCT_UID;
		}
		if (relativeImportanceValue.CompareTo(RELATIVE_IMPORTANCE_EXTREME_MORE_LT_STRUCT_UID) == 0)
		{
			return RELATIVE_IMPORTANCE_EXTREME_LESS_LT_STRUCT_UID;
		}
		return Guid.Empty;
	}

	public static bool IsValidRelativeImportance(Guid relativeImportanceValue)
	{
		if (!relativeImportanceValue.Equals(RELATIVE_IMPORTANCE_EXTREME_LESS_LT_STRUCT_UID) && !relativeImportanceValue.Equals(RELATIVE_IMPORTANCE_STRONG_LESS_LT_STRUCT_UID) && !relativeImportanceValue.Equals(RELATIVE_IMPORTANCE_MODERATE_LESS_LT_STRUCT_UID) && !relativeImportanceValue.Equals(RELATIVE_IMPORTANCE_EQUAL_LT_STRUCT_UID) && !relativeImportanceValue.Equals(RELATIVE_IMPORTANCE_MODERATE_MORE_LT_STRUCT_UID) && !relativeImportanceValue.Equals(RELATIVE_IMPORTANCE_STRONG_MORE_LT_STRUCT_UID))
		{
			return relativeImportanceValue.Equals(RELATIVE_IMPORTANCE_EXTREME_MORE_LT_STRUCT_UID);
		}
		return true;
	}

	public static bool IsValidProjectImpact(Guid projectIMpactValue)
	{
		if (projectIMpactValue.CompareTo(PROJECT_IMPACT_NONE_LT_STRUCT_UID) != 0 && projectIMpactValue.CompareTo(PROJECT_IMPACT_LOW_LT_STRUCT_UID) != 0 && projectIMpactValue.CompareTo(PROJECT_IMPACT_MODERATE_LT_STRUCT_UID) != 0 && projectIMpactValue.CompareTo(PROJECT_IMPACT_STRONG_LT_STRUCT_UID) != 0)
		{
			return projectIMpactValue.CompareTo(PROJECT_IMPACT_EXTREME_LT_STRUCT_UID) == 0;
		}
		return true;
	}
}
