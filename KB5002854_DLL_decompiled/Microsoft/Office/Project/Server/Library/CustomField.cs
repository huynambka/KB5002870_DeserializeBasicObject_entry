using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

public class CustomField
{
	public enum LocalType
	{
		Cost = 9,
		Date = 4,
		Duration = 6,
		FinishDate = 27,
		Flag = 17,
		Number = 15,
		StartDate = 57,
		Text = 21
	}

	[ClientCallableType(ServerTypeId = "D27B1016-521B-47F0-BFA8-6A68BB253739", Name = "CustomFieldType")]
	public enum Type
	{
		COST = 9,
		DATE = 4,
		FINISHDATE = 27,
		DURATION = 6,
		FLAG = 17,
		NUMBER = 15,
		TEXT = 21
	}

	public enum Prefix
	{
		Task_And_Proj = 188743680,
		Resource = 205520896,
		Calendar = 222298112,
		Assignment = 255852544,
		BITWISEMASK = 1069547520,
		Project_Extra_Flag = 2097152,
		Impact = 524288000,
		Relative_Importance = 792723456
	}

	public enum Range
	{
		MIN_LocalCF = 16384,
		MAX_LocalCF = 32767,
		MIN_ServerCF = 32768,
		MAX_ServerCF = 65535,
		BITWISEMASK = 65535
	}

	public enum Scope
	{
		Program = 1,
		Server,
		Federation
	}

	public enum AcceptableMaxValues
	{
		DEFAULT = 1,
		ONE = 1,
		TWOHUNDREDFIFTY = 250
	}

	public enum SummaryRollup : byte
	{
		Max,
		Min,
		Count,
		Sum,
		Average,
		AverageSublevel,
		CountSublevel,
		CountNonSummary,
		StdDev,
		Formula,
		None
	}

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_DATE1 = 255868928;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_DATE2 = 255868929;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_DATE3 = 255868930;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_DATE4 = 255868931;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_DATE5 = 255868932;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_DATE6 = 255868933;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_DATE7 = 255868934;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_DATE8 = 255868935;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_DATE9 = 255868936;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_DATE10 = 255868937;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FLAG1 = 255868938;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FLAG2 = 255868939;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FLAG3 = 255868940;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FLAG4 = 255868941;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FLAG5 = 255868942;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FLAG6 = 255868943;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FLAG7 = 255868944;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FLAG8 = 255868945;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FLAG9 = 255868946;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FLAG10 = 255868947;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FLAG11 = 255868948;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FLAG12 = 255868949;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FLAG13 = 255868950;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FLAG14 = 255868951;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FLAG15 = 255868952;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FLAG16 = 255868953;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FLAG17 = 255868954;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FLAG18 = 255868955;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FLAG19 = 255868956;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FLAG20 = 255868957;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_COST1 = 255868958;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_COST2 = 255868959;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_COST3 = 255868960;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_COST4 = 255868961;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_COST5 = 255868962;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_COST6 = 255868963;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_COST7 = 255868964;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_COST8 = 255868965;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_COST9 = 255868966;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_COST10 = 255868967;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_DURATION1 = 255868968;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_DURATION2 = 255868969;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_DURATION3 = 255868970;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_DURATION4 = 255868971;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_DURATION5 = 255868972;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_DURATION6 = 255868973;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_DURATION7 = 255868974;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_DURATION8 = 255868975;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_DURATION9 = 255868976;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_DURATION10 = 255868977;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FINISH1 = 255868978;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FINISH2 = 255868979;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FINISH3 = 255868980;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FINISH4 = 255868981;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FINISH5 = 255868982;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FINISH6 = 255868983;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FINISH7 = 255868984;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FINISH8 = 255868985;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FINISH9 = 255868986;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_FINISH10 = 255868987;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_NUMBER1 = 255868988;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_NUMBER2 = 255868989;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_NUMBER3 = 255868990;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_NUMBER4 = 255868991;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_NUMBER5 = 255868992;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_NUMBER6 = 255868993;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_NUMBER7 = 255868994;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_NUMBER8 = 255868995;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_NUMBER9 = 255868996;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_NUMBER10 = 255868997;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_NUMBER11 = 255868998;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_NUMBER12 = 255868999;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_NUMBER13 = 255869000;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_NUMBER14 = 255869001;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_NUMBER15 = 255869002;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_NUMBER16 = 255869003;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_NUMBER17 = 255869004;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_NUMBER18 = 255869005;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_NUMBER19 = 255869006;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_NUMBER20 = 255869007;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_OUTLINECODE1 = 255869008;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_OUTLINECODE2 = 255869009;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_OUTLINECODE3 = 255869010;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_OUTLINECODE4 = 255869011;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_OUTLINECODE5 = 255869012;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_OUTLINECODE6 = 255869013;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_OUTLINECODE7 = 255869014;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_OUTLINECODE8 = 255869015;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_OUTLINECODE9 = 255869016;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_OUTLINECODE10 = 255869017;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_START1 = 255869018;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_START2 = 255869019;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_START3 = 255869020;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_START4 = 255869021;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_START5 = 255869022;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_START6 = 255869023;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_START7 = 255869024;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_START8 = 255869025;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_START9 = 255869026;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_START10 = 255869027;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT1 = 255869028;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT2 = 255869029;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT3 = 255869030;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT4 = 255869031;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT5 = 255869032;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT6 = 255869033;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT7 = 255869034;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT8 = 255869035;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT9 = 255869036;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT10 = 255869037;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT11 = 255869038;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT12 = 255869039;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT13 = 255869040;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT14 = 255869041;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT15 = 255869042;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT16 = 255869043;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT17 = 255869044;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT18 = 255869045;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT19 = 255869046;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT20 = 255869047;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT21 = 255869048;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT22 = 255869049;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT23 = 255869050;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT24 = 255869051;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT25 = 255869052;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT26 = 255869053;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT27 = 255869054;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT28 = 255869055;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT29 = 255869056;

	public const int LOCAL_CUSTOM_FIELD_MD_PROP_ID_TASK_ASSIGNMENT_TEXT30 = 255869057;

	private static readonly char[] _INVALID_MD_PROP_NAME_CHARS = new char[2] { '[', ']' };

	public static readonly int MAX_LEN_MD_PROP_NAME = 50;

	public static readonly int NEW_CF_PER_REQUEST_LIMIT = 250;

	public static readonly int MAX_MD_PROP_DESCRIPTION_LENGTH = 1000;

	public static readonly Guid RBS_MD_PROP_UID = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400284");

	public static readonly int RBS_MD_PROP_ID = 205521540;

	public static readonly Guid RBS_MD_PROP_UID_SECONDARY = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40023e");

	public static readonly int RBS_MD_PROP_ID_SECONDARY = 255853118;

	public static readonly Guid TEAM_MD_PROP_UID = new Guid("0000740f-cf67-4b93-a405-f0c12c5bc942");

	public static readonly int TEAM_MD_PROP_ID = 205553664;

	public static readonly Guid TEAM_MD_PROP_UID_SECONDARY = new Guid("0000d9e8-4fe4-4af5-bdd1-f9e262061f2b");

	public static readonly int TEAM_MD_PROP_ID_SECONDARY = 255885312;

	public static readonly Guid COST_TYPE_MD_PROP_UID = new Guid("0000783f-de84-434b-9564-284e5b7b3f49");

	public static readonly int COST_TYPE_MD_PROP_ID = 205553665;

	public static readonly Guid COST_TYPE_MD_PROP_UID_SECONDARY = new Guid("00005a8b-34c0-41e5-bf90-8260ad54a0b9");

	public static readonly int COST_TYPE_MD_PROP_ID_SECONDARY = 255885313;

	public static readonly Guid PROJECT_STATE_MD_PROP_UID = new Guid("00003211-dc7f-4fcc-b740-53b2ae7fe2c0");

	public static readonly int PROJECT_STATE_MD_PROP_ID = 190873600;

	public static readonly Guid TASK_HEALTH_MD_PROP_UID = new Guid("0000e8d9-65f1-4769-9bd2-819d38036fcc");

	public static readonly int TASK_HEALTH_MD_PROP_ID = 188776449;

	public static readonly Guid TASK_HEALTH_MD_PROP_UID_SECONDARY = new Guid("00004f6d-90a2-439a-8cc2-1c1ef6d2da4f");

	public static readonly int TASK_HEALTH_MD_PROP_ID_SECONDARY = 255885314;

	public static readonly Guid PROJECT_IMPACT_MD_PROP_UID = new Guid("1728D080-BA74-4d86-A29A-27E4318001C4");

	public static readonly Guid RELATIVE_IMPORTANCE_MD_PROP_UID = new Guid("2CD29B66-4CCA-4c3e-8421-1E54C6D06DCA");

	public static readonly Guid PROJECT_DEPARTMENT_MD_PROP_UID = new Guid("9D77D62A-A92E-4D40-ADC8-446C90EB7456");

	public static readonly int PROJECT_DEPARTMENT_MD_PROP_ID = 190873602;

	public static readonly Guid RESOURCE_DEPARTMENT_MD_PROP_UID = new Guid("7FE55F85-B0B9-4F9B-AAC0-DE4142ED1A21");

	public static readonly Guid RESOURCE_DEPARTMENT_MD_PROP_UID_SECONDARY = new Guid("971C62D8-C5C7-430E-A305-DF38C40BC4C1");

	public static readonly Guid TASK_FLAG_STATUS_MD_PROP_UID = new Guid("3b951e85-9267-4d0a-a4ca-a6c4ee5958e2");

	public static readonly Guid TASK_FLAG_STATUS_MD_PROP_UID_SECONDARY = new Guid("50472811-a4d6-4697-976d-707e3c645cbb");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400033");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400034");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400035");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400036");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400037");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400038");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400039");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40003a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40003b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40003c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40003d");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40003e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40003f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400040");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400041");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400042");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400043");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400044");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400045");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400046");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400048");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400049");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40004a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40004b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40004c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40004d");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40004e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40004f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400050");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400051");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400057");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400058");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400059");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40005a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40005b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DURATION1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400067");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DURATION2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400068");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DURATION3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400069");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_COST1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40006a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_COST2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40006b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_COST3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40006c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_COST4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400102");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_COST5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400103");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_COST6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400104");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_COST7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400105");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_COST8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400106");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_COST9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400107");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_COST10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400108");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DATE1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400109");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DATE2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40010a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DATE3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40010b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DATE4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40010c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DATE5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40010d");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DATE6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40010e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DATE7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40010f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DATE8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400110");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DATE9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400111");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DATE10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400112");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DURATION4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400113");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DURATION5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400114");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DURATION6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400115");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DURATION7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400116");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DURATION8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400117");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DURATION9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400118");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_DURATION10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400119");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40011a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40011b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40011c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40011d");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40011e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40011f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400120");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400121");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400122");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400123");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400124");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400125");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400126");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400127");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400128");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400129");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40012a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40012b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40012c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FLAG20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40012d");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40012e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40012f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400130");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400131");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400132");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400133");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400134");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400135");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400136");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400137");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400138");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400139");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40013a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40013b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_NUMBER20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40013c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40013d");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40013e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40013f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400140");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400141");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400142");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400143");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400144");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400145");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400146");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT21 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400147");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT22 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400148");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT23 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400149");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT24 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40014a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT25 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40014b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT26 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40014c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT27 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40014d");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT28 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40014e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT29 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40014f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_TEXT30 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400150");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001a0");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001a2");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001a4");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001a6");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001a8");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001aa");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001ac");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001ae");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001b0");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_OUTLINECODE10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001b2");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400008");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400009");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40001e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40001f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400020");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400061");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400062");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400063");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400064");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400065");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_START1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400066");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_START2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400067");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_START3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400068");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_START4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400069");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_START5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40006a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FINISH1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40006b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FINISH2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40006c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FINISH3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40006d");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FINISH4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40006e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FINISH5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40006f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400070");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400071");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400072");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400073");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400074");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DURATION1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400075");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DURATION2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400076");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DURATION3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400077");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_COST1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40007b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_COST2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40007c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_COST3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40007d");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40007e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40007f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400080");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400081");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400082");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400083");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400084");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400085");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400086");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400087");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_COST4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000a6");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_COST5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000a7");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_COST6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000a8");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_COST7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000a9");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_COST8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000aa");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_COST9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ab");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_COST10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ac");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DATE1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ad");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DATE2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ae");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DATE3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000af");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DATE4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b0");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DATE5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b1");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DATE6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b2");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DATE7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b3");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DATE8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b4");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DATE9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b5");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DATE10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b6");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DURATION4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b7");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DURATION5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b8");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DURATION6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b9");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DURATION7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ba");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DURATION8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000bb");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DURATION9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000bc");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_DURATION10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000bd");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FINISH6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000be");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FINISH7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000bf");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FINISH8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c0");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FINISH9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c1");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FINISH10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c2");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c3");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c4");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c5");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c6");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c7");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c8");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c9");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ca");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000cb");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_FLAG20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000cc");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000cd");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ce");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000cf");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d0");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d1");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d2");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d3");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d4");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d5");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d6");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d7");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d8");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d9");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000da");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_NUMBER20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000db");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_START6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000dc");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_START7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000dd");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_START8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000de");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_START9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000df");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_START10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e0");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e1");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e2");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e3");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e4");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e5");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e6");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e7");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e8");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e9");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ea");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT21 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000eb");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT22 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ec");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT23 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ed");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT24 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ee");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT25 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ef");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT26 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000f0");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT27 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000f1");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT28 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000f2");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT29 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000f3");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_TEXT30 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000f4");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_OUTLINECODE1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400116");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_OUTLINECODE2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400118");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_OUTLINECODE3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40011a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_OUTLINECODE4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40011c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_OUTLINECODE5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40011e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_OUTLINECODE6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400120");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_OUTLINECODE7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400122");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_OUTLINECODE8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400124");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_OUTLINECODE9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400126");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_RESOURCE_OUTLINECODE10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400128");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400058");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400059");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40005a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40005b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40005c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40005d");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40005e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40005f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400060");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400061");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_START1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400062");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_START2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400063");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_START3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400064");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_START4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400065");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_START5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400066");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FINISH1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400067");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FINISH2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400068");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FINISH3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400069");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FINISH4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40006a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FINISH5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40006b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40006c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40006d");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40006e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40006f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400070");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DURATION1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400071");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DURATION2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400072");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DURATION3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400073");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_COST1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400077");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_COST2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400078");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_COST3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400079");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40007a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40007b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40007c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40007d");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40007e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40007f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400080");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400081");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400082");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400083");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_COST4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40009f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_COST5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a0");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_COST6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a1");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_COST7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a2");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_COST8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a3");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_COST9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a4");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_COST10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a5");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DATE1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a6");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DATE2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a7");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DATE3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a8");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DATE4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a9");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DATE5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000aa");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DATE6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ab");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DATE7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ac");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DATE8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ad");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DATE9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ae");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DATE10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000af");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DURATION4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b0");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DURATION5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b1");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DURATION6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b2");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DURATION7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b3");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DURATION8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b4");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DURATION9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b5");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_DURATION10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b6");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FINISH6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b7");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FINISH7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b8");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FINISH8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b9");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FINISH9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ba");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FINISH10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000bb");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000bc");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000bd");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000be");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000bf");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c0");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c1");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c2");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c3");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c4");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_FLAG20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c5");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c6");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c7");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c8");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c9");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ca");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000cb");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000cc");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000cd");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ce");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000cf");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d0");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d1");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d2");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d3");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_NUMBER20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d4");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_START6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d5");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_START7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d6");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_START8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d7");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_START9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d8");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_START10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d9");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000da");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000db");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000dc");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000dd");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000de");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000df");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e0");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e1");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e2");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e3");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT21 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e4");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT22 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e5");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT23 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e6");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT24 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e7");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT25 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e8");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT26 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e9");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT27 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ea");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT28 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000eb");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT29 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ec");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_ASSIGNMENT_TEXT30 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ed");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DATE1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404000");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DATE2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404001");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DATE3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404002");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DATE4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404003");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DATE5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404004");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DATE6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404005");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DATE7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404006");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DATE8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404007");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DATE9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404008");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DATE10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404009");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40400a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40400b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40400c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40400d");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40400e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40400f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404010");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404011");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404012");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404013");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404014");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404015");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404016");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404017");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404018");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404019");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40401a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40401b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40401c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FLAG20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40401d");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_COST1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40401e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_COST2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40401f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_COST3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404020");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_COST4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404021");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_COST5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404022");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_COST6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404023");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_COST7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404024");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_COST8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404025");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_COST9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404026");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_COST10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404027");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DURATION1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404028");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DURATION2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404029");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DURATION3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40402a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DURATION4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40402b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DURATION5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40402c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DURATION6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40402d");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DURATION7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40402e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DURATION8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40402f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DURATION9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404030");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_DURATION10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404031");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404032");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404033");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404034");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404035");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404036");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404037");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404038");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404039");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40403a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40403b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40403c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40403d");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40403e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40403f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404040");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404041");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404042");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404043");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404044");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404045");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404046");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404047");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404048");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404049");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40404a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40404b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40404c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40404d");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40404e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_NUMBER20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40404f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_OUTLINECODE1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404050");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_OUTLINECODE2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404051");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_OUTLINECODE3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404052");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_OUTLINECODE4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404053");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_OUTLINECODE5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404054");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_OUTLINECODE6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404055");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_OUTLINECODE7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404056");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_OUTLINECODE8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404057");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_OUTLINECODE9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404058");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_OUTLINECODE10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404059");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40405a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40405b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40405c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40405d");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40405e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40405f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404060");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404061");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404062");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404063");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404064");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404065");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404066");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404067");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404068");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404069");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40406a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40406b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40406c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40406d");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40406e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40406f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404070");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404071");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404072");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404073");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404074");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404075");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404076");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404077");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT21 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404078");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT22 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404079");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT23 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40407a");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT24 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40407b");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT25 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40407c");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT26 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40407d");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT27 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40407e");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT28 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40407f");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT29 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404080");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_TEXT30 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404081");

	public static readonly Guid LOCAL_CUSTOM_FIELD_MD_PROP_UID_PREFIX = new Guid("000039b7-8bbe-4ceb-82c4-fa8c00000000");

	private static Guid[] builtInCustomFields = new Guid[9] { RBS_MD_PROP_UID, COST_TYPE_MD_PROP_UID, TEAM_MD_PROP_UID, PROJECT_STATE_MD_PROP_UID, TASK_HEALTH_MD_PROP_UID, PROJECT_DEPARTMENT_MD_PROP_UID, RESOURCE_DEPARTMENT_MD_PROP_UID, PROJECT_IMPACT_MD_PROP_UID, RELATIVE_IMPORTANCE_MD_PROP_UID };

	public static char[] INVALID_MD_PROP_NAME_CHARS()
	{
		return (char[])_INVALID_MD_PROP_NAME_CHARS.Clone();
	}

	internal static bool IsBuiltInCustomField(Guid cfGuid)
	{
		return Array.IndexOf(builtInCustomFields, cfGuid, 0) >= 0;
	}
}
