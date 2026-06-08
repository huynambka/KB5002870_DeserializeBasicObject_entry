using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Visio.Server.Model;

internal static class ThemeHelper
{
	private const int lidJapanese = 1041;

	private const int lidKorean = 1042;

	private const int lidChina = 2052;

	private const int lidYi = 1144;

	private const int lidArabic = 1025;

	private const int lidHebrew = 1037;

	private const int lidFarsi = 1065;

	private const int lidUrdu = 1056;

	private const int lidYiddish = 1085;

	private const int lidSyriac = 1114;

	private const int lidPashto = 1123;

	private const int lidMaldivian = 1125;

	private const int lidTamazight = 1119;

	private const int lidTamazightLatin = 2143;

	private const int lidSindhi = 1113;

	private const int lidSindhiPakistan = 2137;

	private const int lidPunjabi = 1094;

	private const int lidPunjabiPakistan = 2118;

	private const int lidKashmiri = 1120;

	private const int lidKashmiriIndia = 2144;

	private const int lidThai = 1054;

	private const int lidTibetan = 1105;

	private const int lidKhmer = 1107;

	private const int lidLao = 1108;

	private const int lidMongolian = 1104;

	private const int lidAssamese = 1101;

	private const int lidMarathi = 1102;

	private const int lidSanskrit = 1103;

	private const int lidBengali = 1093;

	private const int lidGujarati = 1095;

	private const int lidHindi = 1081;

	private const int lidKonkani = 1111;

	private const int lidManipuri = 1112;

	private const int lidMalayalam = 1100;

	private const int lidOriya = 1096;

	private const int lidTamil = 1097;

	private const int lidTelugu = 1098;

	private const int lidKannada = 1099;

	private const int lidBurmese = 1109;

	private const int lidSinhalese = 1115;

	private const int lidNepali = 1121;

	private const ushort primaryLIDPart = 1023;

	private static Dictionary<int, ScriptTag> NonLatinLocaleToScriptTagTable = CreateNonLatinLocaleToScriptTagTable();

	private static Dictionary<string, ScriptTag> StringToScriptTagTable = CreateStringToScriptTagTable();

	internal static ScriptTag CultureInfoToScriptTagID(CultureInfo cultureInfo)
	{
		if (!NonLatinLocaleToScriptTagTable.TryGetValue(cultureInfo.LCID, out var value))
		{
			return ScriptTag.INVALID;
		}
		return value;
	}

	internal static bool TryGetScriptTagFromString(string stringVal, out ScriptTag tag)
	{
		if (StringToScriptTagTable.TryGetValue(stringVal, out tag))
		{
			return true;
		}
		return false;
	}

	internal static bool IsLanguageFarEast(CultureInfo cultureInfo)
	{
		switch (cultureInfo.LCID & 0x3FF)
		{
		case 4:
		case 17:
		case 18:
		case 120:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsLanguageComplexScript(CultureInfo cultureInfo)
	{
		int lCID = cultureInfo.LCID;
		if (!IsLcidBiDi(lCID))
		{
			return IsLcidSouthAsia(lCID);
		}
		return true;
	}

	private static bool IsLcidBiDi(int LCID)
	{
		switch (LCID & 0x3FF)
		{
		case 1:
		case 13:
		case 32:
		case 41:
		case 61:
		case 90:
		case 99:
		case 101:
			return true;
		case 95:
			if (2143 != LCID)
			{
				return true;
			}
			break;
		case 89:
			if (2137 == LCID)
			{
				return true;
			}
			break;
		case 70:
			if (2118 == LCID)
			{
				return true;
			}
			break;
		case 96:
			if (2144 != LCID)
			{
				return true;
			}
			break;
		}
		return false;
	}

	private static bool IsLcidSouthAsia(int LCID)
	{
		switch (LCID & 0x3FF)
		{
		case 30:
		case 81:
		case 83:
		case 84:
			return true;
		case 80:
			if (LCID != 1104)
			{
				return true;
			}
			break;
		default:
			if (IsLidIndianNative(LCID))
			{
				return true;
			}
			break;
		}
		return false;
	}

	private static bool IsLidIndianNative(int LCID)
	{
		switch (LCID & 0x3FF)
		{
		case 57:
		case 69:
		case 71:
		case 72:
		case 73:
		case 74:
		case 75:
		case 76:
		case 77:
		case 78:
		case 79:
		case 85:
		case 87:
		case 88:
		case 91:
		case 97:
			return true;
		case 70:
			if (2118 != LCID)
			{
				return true;
			}
			break;
		case 89:
			if (2137 != LCID)
			{
				return true;
			}
			break;
		case 96:
			if (2144 == LCID)
			{
				return true;
			}
			break;
		}
		return false;
	}

	private static Dictionary<string, ScriptTag> CreateStringToScriptTagTable()
	{
		StringToScriptTagTable = new Dictionary<string, ScriptTag>();
		StringToScriptTagTable.Add("HANS", ScriptTag.HANS);
		StringToScriptTagTable.Add("HANT", ScriptTag.HANT);
		StringToScriptTagTable.Add("JPAN", ScriptTag.JPAN);
		StringToScriptTagTable.Add("HANG", ScriptTag.HANG);
		StringToScriptTagTable.Add("ARAB", ScriptTag.ARAB);
		StringToScriptTagTable.Add("HEBR", ScriptTag.HEBR);
		StringToScriptTagTable.Add("THAI", ScriptTag.THAI);
		StringToScriptTagTable.Add("ETHI", ScriptTag.ETHI);
		StringToScriptTagTable.Add("BENG", ScriptTag.BENG);
		StringToScriptTagTable.Add("GUJR", ScriptTag.GUJR);
		StringToScriptTagTable.Add("KHMR", ScriptTag.KHMR);
		StringToScriptTagTable.Add("KNDA", ScriptTag.KNDA);
		StringToScriptTagTable.Add("GURU", ScriptTag.GURU);
		StringToScriptTagTable.Add("CANS", ScriptTag.CANS);
		StringToScriptTagTable.Add("CHER", ScriptTag.CHER);
		StringToScriptTagTable.Add("YIII", ScriptTag.YIII);
		StringToScriptTagTable.Add("TIBT", ScriptTag.TIBT);
		StringToScriptTagTable.Add("THAA", ScriptTag.THAA);
		StringToScriptTagTable.Add("DEVA", ScriptTag.DEVA);
		StringToScriptTagTable.Add("TELU", ScriptTag.TELU);
		StringToScriptTagTable.Add("TAML", ScriptTag.TAML);
		StringToScriptTagTable.Add("SYRC", ScriptTag.SYRC);
		StringToScriptTagTable.Add("ORYA", ScriptTag.ORYA);
		StringToScriptTagTable.Add("MLYM", ScriptTag.MLYM);
		StringToScriptTagTable.Add("LAOO", ScriptTag.LAOO);
		StringToScriptTagTable.Add("SINH", ScriptTag.SINH);
		StringToScriptTagTable.Add("MONG", ScriptTag.MONG);
		StringToScriptTagTable.Add("VIET", ScriptTag.VIET);
		StringToScriptTagTable.Add("UIGH", ScriptTag.UIGH);
		StringToScriptTagTable.Add("GEOR", ScriptTag.GEOR);
		return StringToScriptTagTable;
	}

	private static Dictionary<int, ScriptTag> CreateNonLatinLocaleToScriptTagTable()
	{
		NonLatinLocaleToScriptTagTable = new Dictionary<int, ScriptTag>();
		NonLatinLocaleToScriptTagTable.Add(1, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(1025, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(2049, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(3073, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(4097, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(5121, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(6145, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(7169, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(8193, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(9217, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(10241, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(11265, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(12289, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(13313, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(14337, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(15361, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(16385, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(4, ScriptTag.HANS);
		NonLatinLocaleToScriptTagTable.Add(1028, ScriptTag.HANT);
		NonLatinLocaleToScriptTagTable.Add(2052, ScriptTag.HANS);
		NonLatinLocaleToScriptTagTable.Add(3076, ScriptTag.HANT);
		NonLatinLocaleToScriptTagTable.Add(4100, ScriptTag.HANS);
		NonLatinLocaleToScriptTagTable.Add(5124, ScriptTag.HANT);
		NonLatinLocaleToScriptTagTable.Add(31748, ScriptTag.HANT);
		NonLatinLocaleToScriptTagTable.Add(13, ScriptTag.HEBR);
		NonLatinLocaleToScriptTagTable.Add(1037, ScriptTag.HEBR);
		NonLatinLocaleToScriptTagTable.Add(17, ScriptTag.JPAN);
		NonLatinLocaleToScriptTagTable.Add(1041, ScriptTag.JPAN);
		NonLatinLocaleToScriptTagTable.Add(18, ScriptTag.HANG);
		NonLatinLocaleToScriptTagTable.Add(1042, ScriptTag.HANG);
		NonLatinLocaleToScriptTagTable.Add(2066, ScriptTag.HANG);
		NonLatinLocaleToScriptTagTable.Add(30, ScriptTag.THAI);
		NonLatinLocaleToScriptTagTable.Add(1054, ScriptTag.THAI);
		NonLatinLocaleToScriptTagTable.Add(32, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(1056, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(2080, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(41, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(1065, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(55, ScriptTag.GEOR);
		NonLatinLocaleToScriptTagTable.Add(1079, ScriptTag.GEOR);
		NonLatinLocaleToScriptTagTable.Add(57, ScriptTag.DEVA);
		NonLatinLocaleToScriptTagTable.Add(1081, ScriptTag.DEVA);
		NonLatinLocaleToScriptTagTable.Add(61, ScriptTag.HEBR);
		NonLatinLocaleToScriptTagTable.Add(1085, ScriptTag.HEBR);
		NonLatinLocaleToScriptTagTable.Add(69, ScriptTag.BENG);
		NonLatinLocaleToScriptTagTable.Add(1093, ScriptTag.BENG);
		NonLatinLocaleToScriptTagTable.Add(2117, ScriptTag.BENG);
		NonLatinLocaleToScriptTagTable.Add(70, ScriptTag.GURU);
		NonLatinLocaleToScriptTagTable.Add(1094, ScriptTag.GURU);
		NonLatinLocaleToScriptTagTable.Add(2118, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(71, ScriptTag.GUJR);
		NonLatinLocaleToScriptTagTable.Add(1095, ScriptTag.GUJR);
		NonLatinLocaleToScriptTagTable.Add(72, ScriptTag.ORYA);
		NonLatinLocaleToScriptTagTable.Add(1096, ScriptTag.ORYA);
		NonLatinLocaleToScriptTagTable.Add(73, ScriptTag.TAML);
		NonLatinLocaleToScriptTagTable.Add(1097, ScriptTag.TAML);
		NonLatinLocaleToScriptTagTable.Add(74, ScriptTag.TELU);
		NonLatinLocaleToScriptTagTable.Add(1098, ScriptTag.TELU);
		NonLatinLocaleToScriptTagTable.Add(75, ScriptTag.KNDA);
		NonLatinLocaleToScriptTagTable.Add(1099, ScriptTag.KNDA);
		NonLatinLocaleToScriptTagTable.Add(76, ScriptTag.MLYM);
		NonLatinLocaleToScriptTagTable.Add(1100, ScriptTag.MLYM);
		NonLatinLocaleToScriptTagTable.Add(77, ScriptTag.BENG);
		NonLatinLocaleToScriptTagTable.Add(1101, ScriptTag.BENG);
		NonLatinLocaleToScriptTagTable.Add(78, ScriptTag.DEVA);
		NonLatinLocaleToScriptTagTable.Add(1102, ScriptTag.DEVA);
		NonLatinLocaleToScriptTagTable.Add(79, ScriptTag.DEVA);
		NonLatinLocaleToScriptTagTable.Add(1103, ScriptTag.DEVA);
		NonLatinLocaleToScriptTagTable.Add(2128, ScriptTag.MONG);
		NonLatinLocaleToScriptTagTable.Add(81, ScriptTag.TIBT);
		NonLatinLocaleToScriptTagTable.Add(1105, ScriptTag.TIBT);
		NonLatinLocaleToScriptTagTable.Add(2129, ScriptTag.TIBT);
		NonLatinLocaleToScriptTagTable.Add(83, ScriptTag.KHMR);
		NonLatinLocaleToScriptTagTable.Add(1107, ScriptTag.KHMR);
		NonLatinLocaleToScriptTagTable.Add(84, ScriptTag.LAOO);
		NonLatinLocaleToScriptTagTable.Add(1108, ScriptTag.LAOO);
		NonLatinLocaleToScriptTagTable.Add(87, ScriptTag.DEVA);
		NonLatinLocaleToScriptTagTable.Add(1111, ScriptTag.DEVA);
		NonLatinLocaleToScriptTagTable.Add(1112, ScriptTag.BENG);
		NonLatinLocaleToScriptTagTable.Add(1113, ScriptTag.DEVA);
		NonLatinLocaleToScriptTagTable.Add(2137, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(90, ScriptTag.SYRC);
		NonLatinLocaleToScriptTagTable.Add(1114, ScriptTag.SYRC);
		NonLatinLocaleToScriptTagTable.Add(1115, ScriptTag.SINH);
		NonLatinLocaleToScriptTagTable.Add(1116, ScriptTag.CHER);
		NonLatinLocaleToScriptTagTable.Add(1117, ScriptTag.CANS);
		NonLatinLocaleToScriptTagTable.Add(1118, ScriptTag.ETHI);
		NonLatinLocaleToScriptTagTable.Add(1119, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(1120, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(2144, ScriptTag.DEVA);
		NonLatinLocaleToScriptTagTable.Add(1121, ScriptTag.DEVA);
		NonLatinLocaleToScriptTagTable.Add(2145, ScriptTag.DEVA);
		NonLatinLocaleToScriptTagTable.Add(1123, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(101, ScriptTag.THAA);
		NonLatinLocaleToScriptTagTable.Add(1125, ScriptTag.THAA);
		NonLatinLocaleToScriptTagTable.Add(1138, ScriptTag.ETHI);
		NonLatinLocaleToScriptTagTable.Add(1139, ScriptTag.ETHI);
		NonLatinLocaleToScriptTagTable.Add(2163, ScriptTag.ETHI);
		NonLatinLocaleToScriptTagTable.Add(1144, ScriptTag.YIII);
		NonLatinLocaleToScriptTagTable.Add(1151, ScriptTag.ARAB);
		NonLatinLocaleToScriptTagTable.Add(1152, ScriptTag.UIGH);
		NonLatinLocaleToScriptTagTable.Add(42, ScriptTag.VIET);
		NonLatinLocaleToScriptTagTable.Add(1066, ScriptTag.VIET);
		return NonLatinLocaleToScriptTagTable;
	}
}
