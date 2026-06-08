using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x0200272E RID: 10030
	internal sealed class TaggingUtilities
	{
		// Token: 0x06018308 RID: 99080 RVA: 0x00920F89 File Offset: 0x0091F189
		private TaggingUtilities()
		{
		}

		// Token: 0x06018309 RID: 99081 RVA: 0x00920F94 File Offset: 0x0091F194
		public static string GetTagFromiTag(uint tag)
		{
			if (tag <= 65535U)
			{
				return tag.ToString(CultureInfo.InvariantCulture);
			}
			if (tag >> 24 >= 36U)
			{
				return string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", new object[]
				{
					(char)((tag >> 24) & 255U),
					(char)((tag >> 16) & 255U),
					(char)((tag >> 8) & 255U),
					(char)(tag & 255U)
				});
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}{4}", new object[]
			{
				"abcdefghijklmnopqrstuvwxyz0123456789"[(int)((tag >> 24) & 63U)],
				"abcdefghijklmnopqrstuvwxyz0123456789"[(int)((tag >> 18) & 63U)],
				"abcdefghijklmnopqrstuvwxyz0123456789"[(int)((tag >> 12) & 63U)],
				"abcdefghijklmnopqrstuvwxyz0123456789"[(int)((tag >> 6) & 63U)],
				"abcdefghijklmnopqrstuvwxyz0123456789"[(int)(tag & 63U)]
			});
		}

		// Token: 0x0601830A RID: 99082 RVA: 0x009210B0 File Offset: 0x0091F2B0
		public static uint GetiTagFromTag(string sTag)
		{
			uint num;
			if (uint.TryParse(sTag, out num) && num <= 65535U)
			{
				return num;
			}
			if (sTag.Length == 4)
			{
				num = (uint)(((uint)sTag[0] << 24) | ((uint)sTag[1] << 16) | ((uint)sTag[2] << 8) | sTag[3]);
			}
			else
			{
				num = (uint)(("abcdefghijklmnopqrstuvwxyz0123456789".IndexOf(sTag[0]) << 24) | ("abcdefghijklmnopqrstuvwxyz0123456789".IndexOf(sTag[1]) << 18) | ("abcdefghijklmnopqrstuvwxyz0123456789".IndexOf(sTag[2]) << 12) | ("abcdefghijklmnopqrstuvwxyz0123456789".IndexOf(sTag[3]) << 6) | "abcdefghijklmnopqrstuvwxyz0123456789".IndexOf(sTag[4]));
			}
			return num;
		}

		// Token: 0x0601830B RID: 99083 RVA: 0x0092116A File Offset: 0x0091F36A
		public static uint ReserveTag(uint iTag)
		{
			return iTag;
		}

		// Token: 0x0400F63C RID: 63036
		private const string s_symbolSpace = "abcdefghijklmnopqrstuvwxyz0123456789";

		// Token: 0x0400F63D RID: 63037
		private const int s_maxNumericTag = 65535;

		// Token: 0x0400F63E RID: 63038
		private const int s_minOldSchemeHighByteValue = 36;
	}
}
