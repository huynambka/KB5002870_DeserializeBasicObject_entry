using System.Globalization;

namespace Microsoft.Office.Visio.Server.Model;

internal static class LegacyFontScheme
{
	private const int TotalEffectSchemeNum = 16;

	private const int TotalScriptTagNum = 30;

	private static string[] FontTable = CreateFontTable();

	private static byte[,] SchemeNonLatinFont = CreateSchemeNonLatinFont();

	internal static bool TryGetFontFaceFromSchemeIndex(CultureInfo cultureInfo, int schemeIndex, out string fontface)
	{
		fontface = string.Empty;
		if (schemeIndex <= 0 || schemeIndex > 16)
		{
			return false;
		}
		ScriptTag scriptTag = ThemeHelper.CultureInfoToScriptTagID(cultureInfo);
		if (scriptTag == ScriptTag.INVALID || (int)scriptTag >= 30)
		{
			return false;
		}
		byte b = SchemeNonLatinFont[checked(schemeIndex - 1), (uint)scriptTag];
		if (b >= FontTable.Length)
		{
			return false;
		}
		fontface = FontTable[b];
		return true;
	}

	private static string[] CreateFontTable()
	{
		return new string[56]
		{
			"黑体", "宋体", "KaiTi_GB2312", "FangSong_GB2312", "Microsoft JhengHei", "PMingLiU", "MS PGothic", "MS PMincho", "HGMaruGothicMPRO", "HGSoeiKakupoptai",
			"HGMinchoE", "HGSoeiKakugothicUB", "HGGothicM", "Gautami", "Gulim", "Malgun Gothic", "Dotum", "Batang", "HYGothic-Extra", "Estrangelo Edessa",
			"Kalinga", "Times New Roman", "Kartika", "DokChampa", "Tahoma", "Aria", "Levenim MT", "Iskoola Pota", "David", "Aharoni",
			"Miriam", "Courier New", "Mongolian Baiti", "Cordia New", "Browallia New", "Angsana New", "Latha", "DilleniaUPC", "EucrosiaUPC", "JasmineUPC",
			"FreesiaUPC", "Nyala", "Vrinda", "Shruti", "MoolBoran", "DaunPenh", "Tunga", "Raavi", "Euphemia", "Plantagenet Cherokee",
			"Microsoft Yi Baiti", "Microsoft Himalaya", "MV Boli", "Manga", "Microsoft Uighur", "Sylfaen"
		};
	}

	private static byte[,] CreateSchemeNonLatinFont()
	{
		return new byte[16, 30]
		{
			{
				0, 4, 6, 14, 25, 25, 33, 41, 42, 43,
				45, 46, 47, 48, 49, 50, 51, 52, 53, 13,
				36, 19, 20, 22, 23, 27, 32, 21, 54, 55
			},
			{
				1, 4, 6, 15, 21, 26, 34, 41, 42, 43,
				45, 46, 47, 48, 49, 50, 51, 52, 53, 13,
				36, 19, 20, 22, 23, 27, 32, 21, 54, 55
			},
			{
				0, 4, 6, 14, 25, 25, 33, 41, 42, 43,
				45, 46, 47, 48, 49, 50, 51, 52, 53, 13,
				36, 19, 20, 22, 23, 27, 32, 21, 54, 55
			},
			{
				0, 4, 6, 14, 25, 25, 33, 41, 42, 43,
				44, 46, 47, 48, 49, 50, 51, 52, 53, 13,
				36, 19, 20, 22, 23, 27, 32, 21, 54, 55
			},
			{
				1, 5, 7, 15, 21, 21, 35, 41, 42, 43,
				45, 46, 47, 48, 49, 50, 51, 52, 53, 13,
				36, 19, 20, 22, 23, 27, 32, 21, 54, 55
			},
			{
				0, 4, 8, 14, 24, 25, 33, 41, 42, 43,
				44, 46, 47, 48, 49, 50, 51, 52, 53, 13,
				36, 19, 20, 22, 23, 27, 32, 21, 54, 55
			},
			{
				2, 5, 9, 16, 25, 26, 37, 41, 42, 43,
				44, 46, 47, 48, 49, 50, 51, 52, 53, 13,
				36, 19, 20, 22, 23, 27, 32, 21, 54, 55
			},
			{
				1, 4, 12, 18, 24, 30, 40, 41, 42, 43,
				45, 46, 47, 48, 49, 50, 51, 52, 53, 13,
				36, 19, 20, 22, 23, 27, 32, 21, 54, 55
			},
			{
				1, 4, 12, 18, 24, 30, 40, 41, 42, 43,
				44, 46, 47, 48, 49, 50, 51, 52, 53, 13,
				36, 19, 20, 22, 23, 27, 32, 21, 54, 55
			},
			{
				0, 4, 6, 14, 25, 25, 33, 41, 42, 43,
				45, 46, 47, 48, 49, 50, 51, 52, 53, 13,
				36, 19, 20, 22, 23, 27, 32, 21, 54, 55
			},
			{
				0, 4, 11, 16, 24, 29, 39, 41, 42, 43,
				45, 46, 47, 48, 49, 50, 51, 52, 53, 13,
				36, 19, 20, 22, 23, 27, 32, 21, 54, 55
			},
			{
				3, 5, 10, 17, 21, 28, 38, 41, 42, 43,
				45, 46, 47, 48, 49, 50, 51, 52, 53, 13,
				36, 19, 20, 22, 23, 27, 32, 21, 54, 55
			},
			{
				0, 4, 6, 14, 25, 25, 33, 41, 42, 43,
				44, 46, 47, 48, 49, 50, 51, 52, 53, 13,
				36, 19, 20, 22, 23, 27, 32, 21, 54, 55
			},
			{
				1, 4, 6, 14, 24, 31, 40, 41, 42, 43,
				44, 46, 47, 48, 49, 50, 51, 52, 53, 13,
				36, 19, 20, 22, 23, 27, 32, 21, 54, 55
			},
			{
				0, 4, 8, 14, 24, 29, 33, 41, 42, 43,
				45, 46, 47, 48, 49, 50, 51, 52, 53, 13,
				36, 19, 20, 22, 23, 27, 32, 21, 54, 55
			},
			{
				1, 4, 6, 15, 21, 26, 34, 41, 42, 43,
				45, 46, 47, 48, 49, 50, 51, 52, 53, 13,
				36, 19, 20, 22, 23, 27, 32, 21, 54, 55
			}
		};
	}
}
