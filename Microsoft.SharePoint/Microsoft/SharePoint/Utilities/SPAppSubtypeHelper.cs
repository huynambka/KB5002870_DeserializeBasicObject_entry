using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FC7 RID: 8135
	internal class SPAppSubtypeHelper
	{
		// Token: 0x06014108 RID: 82184 RVA: 0x007C6038 File Offset: 0x007C4238
		internal static bool IsValidSubtype(SPAppSubtype subtype)
		{
			return (subtype & ~(SPAppSubtype.Taskpane | SPAppSubtype.Content | SPAppSubtype.Contextual | SPAppSubtype.Dictionary | SPAppSubtype.SPApp | SPAppSubtype.SPTheme)) == SPAppSubtype.None;
		}

		// Token: 0x06014109 RID: 82185 RVA: 0x007C6041 File Offset: 0x007C4241
		internal static bool DoesIncludeAllSubtypes(SPAppSubtype subtype)
		{
			return subtype == SPAppSubtype.All;
		}

		// Token: 0x0601410A RID: 82186 RVA: 0x007C6048 File Offset: 0x007C4248
		internal static bool DoesExcludeAllSubtypes(SPAppSubtype subtype)
		{
			return subtype == SPAppSubtype.None;
		}

		// Token: 0x0601410B RID: 82187 RVA: 0x007C604E File Offset: 0x007C424E
		internal static bool DoesIncludeSubtype(SPAppSubtype subtypeToCheck, SPAppSubtype expectedSubtype)
		{
			return SPAppSubtypeHelper.IsValidSubtype(subtypeToCheck) && (subtypeToCheck & expectedSubtype) == expectedSubtype;
		}

		// Token: 0x0601410C RID: 82188 RVA: 0x007C6060 File Offset: 0x007C4260
		internal static List<int> ConvertSubtypeFlagToIntegers(SPAppSubtype subtype)
		{
			List<int> list = new List<int>();
			uint num = (uint)subtype;
			int num2 = 0;
			while (num > 0U)
			{
				if ((num & 1U) != 0U)
				{
					list.Add(num2 + 1);
				}
				num >>= 1;
				num2++;
			}
			return list;
		}

		// Token: 0x0601410D RID: 82189 RVA: 0x007C6094 File Offset: 0x007C4294
		public static long ConvertAppSubTypeToFlag(AppSubType appSubType)
		{
			if (appSubType != AppSubType.None)
			{
				return 1L << appSubType - AppSubType.Taskpane;
			}
			return 0L;
		}

		// Token: 0x0601410E RID: 82190 RVA: 0x007C60A8 File Offset: 0x007C42A8
		public static string CommaDelimitedAppSubtypeDescription(SPAppSubtype subtypeFlags)
		{
			if (subtypeFlags.Equals(SPAppSubtype.None))
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			string text = ",";
			List<int> list = SPAppSubtypeHelper.ConvertSubtypeFlagToIntegers(subtypeFlags);
			foreach (int num in list)
			{
				if (stringBuilder.Length != 0)
				{
					stringBuilder.Append(text);
				}
				stringBuilder.Append(num);
			}
			return stringBuilder.ToString();
		}
	}
}
