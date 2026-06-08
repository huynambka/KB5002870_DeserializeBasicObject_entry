using System.Globalization;

namespace Microsoft.Office.Server.Diagnostics;

internal sealed class TaggingUtilities
{
	private const string s_symbolSpace = "abcdefghijklmnopqrstuvwxyz0123456789";

	private const int s_maxNumericTag = 65535;

	private const int s_minOldSchemeHighByteValue = 36;

	private TaggingUtilities()
	{
	}

	public static string GetTagFromiTag(uint tag)
	{
		if (tag <= 65535)
		{
			return tag.ToString(CultureInfo.InvariantCulture);
		}
		if (tag >> 24 >= 36)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", (char)checked((ushort)((tag >> 24) & 0xFF)), (char)checked((ushort)((tag >> 16) & 0xFF)), (char)checked((ushort)((tag >> 8) & 0xFF)), (char)checked((ushort)(tag & 0xFF)));
		}
		return checked(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}{4}", "abcdefghijklmnopqrstuvwxyz0123456789"[(int)((tag >> 24) & 0x3F)], "abcdefghijklmnopqrstuvwxyz0123456789"[(int)((tag >> 18) & 0x3F)], "abcdefghijklmnopqrstuvwxyz0123456789"[(int)((tag >> 12) & 0x3F)], "abcdefghijklmnopqrstuvwxyz0123456789"[(int)((tag >> 6) & 0x3F)], "abcdefghijklmnopqrstuvwxyz0123456789"[(int)(tag & 0x3F)]));
	}

	public static uint GetiTagFromTag(string sTag)
	{
		if (uint.TryParse(sTag, out var result) && result <= 65535)
		{
			return result;
		}
		checked
		{
			if (sTag.Length == 4)
			{
				return (uint)unchecked((int)(((uint)sTag[0] << 24) | ((uint)sTag[1] << 16) | ((uint)sTag[2] << 8) | sTag[3]));
			}
			return (uint)(("abcdefghijklmnopqrstuvwxyz0123456789".IndexOf(sTag[0]) << 24) | ("abcdefghijklmnopqrstuvwxyz0123456789".IndexOf(sTag[1]) << 18) | ("abcdefghijklmnopqrstuvwxyz0123456789".IndexOf(sTag[2]) << 12) | ("abcdefghijklmnopqrstuvwxyz0123456789".IndexOf(sTag[3]) << 6) | "abcdefghijklmnopqrstuvwxyz0123456789".IndexOf(sTag[4]));
		}
	}

	public static uint ReserveTag(uint iTag)
	{
		return iTag;
	}
}
