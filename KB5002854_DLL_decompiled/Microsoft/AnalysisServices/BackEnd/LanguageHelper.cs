using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal class LanguageHelper
{
	internal const int LCID_ca_ES = 1027;

	internal const int LCID_en_US = 1033;

	internal const int LCID_fr_FR = 1036;

	internal const int LCID_ar_IQ = 2049;

	internal const int LCID_ur_PK = 1056;

	internal const int LCID_ta_IN = 1097;

	internal const int LCID_en_GB = 2057;

	internal const int LCID_am_ET = 1118;

	internal const int LCID_tn_ZA = 1074;

	internal const int LCID_ar_MA = 6145;

	internal const int LCID_ca_ES_Valencia = 2051;

	internal const int LCID_chr_Cher_US = 1116;

	internal const int LCID_ff_Latn_SN = 2151;

	internal const int LCID_haw_US = 1141;

	internal const int LCID_ku_Arab_IQ = 1170;

	internal const int LCID_pa_Arab_PK = 2118;

	internal const int LCID_ta_LK = 2121;

	internal const int LCID_ti_ER = 2163;

	internal const int LCID_ti_ET = 1139;

	internal const int LCID_tn_BW = 2098;

	internal const int LCID_tzm_Tfng_MA = 4191;

	internal static int GetFallbackLocale(int lcid)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		dictionary.Add(2051, 1027);
		dictionary.Add(1116, 1033);
		dictionary.Add(2151, 1036);
		dictionary.Add(1141, 1033);
		dictionary.Add(1170, 2049);
		dictionary.Add(2118, 1056);
		dictionary.Add(2121, 1097);
		dictionary.Add(2163, 2057);
		dictionary.Add(1139, 1118);
		dictionary.Add(2098, 1074);
		dictionary.Add(4191, 6145);
		if (!dictionary.TryGetValue(lcid, out var value))
		{
			return 1033;
		}
		return value;
	}

	internal static bool IsUnsupportedLanguageException(Exception ex)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		OperationException ex2 = (OperationException)(object)((ex is OperationException) ? ex : null);
		if (ex2 != null)
		{
			foreach (XmlaResult item in (IEnumerable)ex2.Results)
			{
				XmlaResult val = item;
				foreach (XmlaMessage item2 in (IEnumerable)val.Messages)
				{
					XmlaMessage val2 = item2;
					XmlaError val3 = (XmlaError)(object)((val2 is XmlaError) ? val2 : null);
					if (val3 != null && val3.ErrorCode == -1056112618)
					{
						return true;
					}
				}
			}
		}
		return false;
	}
}
