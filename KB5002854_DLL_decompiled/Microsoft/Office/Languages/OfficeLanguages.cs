using System.Collections.Generic;

namespace Microsoft.Office.Languages;

internal sealed class OfficeLanguages : List<OfficeLanguage>
{
	private static OfficeLanguages languageCache;

	public static OfficeLanguages Current
	{
		get
		{
			if (languageCache == null)
			{
				languageCache = new OfficeLanguages();
			}
			return languageCache;
		}
	}

	private OfficeLanguages()
	{
		Add(new OfficeLanguage
		{
			Lcid = 1025,
			SpellingDictionaryFileName = "MSSP7AR.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1026,
			SpellingDictionaryFileName = "MSSP7BG.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 7194,
			SpellingDictionaryFileName = "MSSP7SRO.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 2051,
			SpellingDictionaryFileName = "MSSP7CT.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1029,
			SpellingDictionaryFileName = "MSSP7CZ.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1030,
			SpellingDictionaryFileName = "MSSP7DA.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1031,
			SpellingDictionaryFileName = "MSSP7GE.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1032,
			SpellingDictionaryFileName = "MSSP7EL.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1033,
			SpellingDictionaryFileName = "MSSP7EN.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1035,
			SpellingDictionaryFileName = "MSSP7FI.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1036,
			SpellingDictionaryFileName = "MSSP7FR.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1037,
			SpellingDictionaryFileName = "MSSP7HE.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1038,
			SpellingDictionaryFileName = "MSSP7HU.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1039,
			SpellingDictionaryFileName = "MSSP7IS.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1040,
			SpellingDictionaryFileName = "MSSP7IT.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1042,
			SpellingDictionaryFileName = "MSSP7KO.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1043,
			SpellingDictionaryFileName = "MSSP7NL.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1044,
			SpellingDictionaryFileName = "MSSP7NB.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1045,
			SpellingDictionaryFileName = "MSSP7PL.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1046,
			SpellingDictionaryFileName = "MSSP7PB.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1047,
			SpellingDictionaryFileName = "MSSP7RM.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1048,
			SpellingDictionaryFileName = "MSSP7RO.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1049,
			SpellingDictionaryFileName = "MSSP7RU.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1050,
			SpellingDictionaryFileName = "MSSP7HR.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1051,
			SpellingDictionaryFileName = "MSSP7SK.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1052,
			SpellingDictionaryFileName = "MSSP7SQ.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1053,
			SpellingDictionaryFileName = "MSSP7SW.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1054,
			SpellingDictionaryFileName = "MSSP7TH.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1055,
			SpellingDictionaryFileName = "MSSP7TR.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1056,
			SpellingDictionaryFileName = "MSSP7UR.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1057,
			SpellingDictionaryFileName = "MSSP7ID.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1058,
			SpellingDictionaryFileName = "MSSP7UK.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1060,
			SpellingDictionaryFileName = "MSSP7SL.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1061,
			SpellingDictionaryFileName = "MSSP7ET.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1062,
			SpellingDictionaryFileName = "MSSP7LV.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1063,
			SpellingDictionaryFileName = "MSSP7LT.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1065,
			SpellingDictionaryFileName = "MSSP7FA.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1066,
			SpellingDictionaryFileName = "MSSP7VN.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1067,
			SpellingDictionaryFileName = "MSSP7HY.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1068,
			SpellingDictionaryFileName = "MSSP7AZ.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1069,
			SpellingDictionaryFileName = "MSSP7EU.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1071,
			SpellingDictionaryFileName = "MSSP7MK.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1074,
			SpellingDictionaryFileName = "MSSP7TN.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1076,
			SpellingDictionaryFileName = "MSSP7XH.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1077,
			SpellingDictionaryFileName = "MSSP7ZU.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1078,
			SpellingDictionaryFileName = "MSSP7AF.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1079,
			SpellingDictionaryFileName = "MSSP7KAG.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1081,
			SpellingDictionaryFileName = "MSSP7HI.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1082,
			SpellingDictionaryFileName = "MSSP7MT.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1086,
			SpellingDictionaryFileName = "MSSP7MS.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1087,
			SpellingDictionaryFileName = "MSSP7KK.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1088,
			SpellingDictionaryFileName = "MSSP7KY.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1089,
			SpellingDictionaryFileName = "MSSP7SWK.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1091,
			SpellingDictionaryFileName = "MSSP7UZ.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1092,
			SpellingDictionaryFileName = "MSSP7TT.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1093,
			SpellingDictionaryFileName = "MSSP7BN.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1094,
			SpellingDictionaryFileName = "MSSP7PU.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1095,
			SpellingDictionaryFileName = "MSSP7GU.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1096,
			SpellingDictionaryFileName = "MSSP7OR.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1097,
			SpellingDictionaryFileName = "MSSP7TA.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1098,
			SpellingDictionaryFileName = "MSSP7TE.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1099,
			SpellingDictionaryFileName = "MSSP7KA.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1100,
			SpellingDictionaryFileName = "MSSP7ML.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1101,
			SpellingDictionaryFileName = "MSSP7AS.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1102,
			SpellingDictionaryFileName = "MSSP7MA.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1106,
			SpellingDictionaryFileName = "MSSP7CY.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1110,
			SpellingDictionaryFileName = "MSSP7GL.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1111,
			SpellingDictionaryFileName = "MSSP7KOK.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1115,
			SpellingDictionaryFileName = "MSSP7SI.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1121,
			SpellingDictionaryFileName = "MSSP7NE.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1123,
			SpellingDictionaryFileName = "MSSP7PS.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1128,
			SpellingDictionaryFileName = "MSSP7HA.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1130,
			SpellingDictionaryFileName = "MSSP7YO.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1132,
			SpellingDictionaryFileName = "MSSP7NSO.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1134,
			SpellingDictionaryFileName = "MSSP7LB.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1136,
			SpellingDictionaryFileName = "MSSP7IG.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1153,
			SpellingDictionaryFileName = "MSSP7MI.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1159,
			SpellingDictionaryFileName = "MSSP7RW.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1160,
			SpellingDictionaryFileName = "MSSP7WO.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 1169,
			SpellingDictionaryFileName = "MSSP7GD.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 2068,
			SpellingDictionaryFileName = "MSSP7NO.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 2070,
			SpellingDictionaryFileName = "MSSP7PT.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 9242,
			SpellingDictionaryFileName = "MSSP7SRM.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 2108,
			SpellingDictionaryFileName = "MSSP7GA.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 2117,
			SpellingDictionaryFileName = "MSSP7BNB.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 3082,
			SpellingDictionaryFileName = "MSSP7ES.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 5146,
			SpellingDictionaryFileName = "MSSP7BSL.LEX"
		});
		Add(new OfficeLanguage
		{
			Lcid = 8218,
			SpellingDictionaryFileName = "MSSP3BSC.LEX"
		});
	}
}
