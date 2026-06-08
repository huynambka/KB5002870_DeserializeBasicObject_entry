using System;
using System.Globalization;

namespace Microsoft.SharePoint.SharedClient
{
	// Token: 0x02002318 RID: 8984
	internal class TimelineViewDefaultCalculations
	{
		// Token: 0x060160E8 RID: 90344 RVA: 0x0086DDEC File Offset: 0x0086BFEC
		internal static int ParseInvariant(string value)
		{
			return int.Parse(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x060160E9 RID: 90345 RVA: 0x0086DDF9 File Offset: 0x0086BFF9
		internal static int IntFromUInt(int num, int defaulValue)
		{
			if (num < 0)
			{
				return defaulValue;
			}
			if ((long)num > 4294967296L)
			{
				return defaulValue;
			}
			if (num > 2147483647)
			{
				num = (int)((long)num - 4294967296L);
			}
			return num;
		}

		// Token: 0x060160EA RID: 90346 RVA: 0x0086DE28 File Offset: 0x0086C028
		internal static string ARGBtoRGB(string argbValue)
		{
			if (argbValue == null || argbValue.Length == 0)
			{
				return "#FFFFFF";
			}
			if (argbValue.Length == 8)
			{
				return "#" + argbValue.Substring(2);
			}
			return argbValue;
		}
	}
}
