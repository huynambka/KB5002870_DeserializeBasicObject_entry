using System.Collections.Generic;
using System.Text;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint.Utilities;

internal class SPAppSubtypeHelper
{
	internal static bool IsValidSubtype(SPAppSubtype subtype)
	{
		return (subtype & ~SPAppSubtype.All) == 0;
	}

	internal static bool DoesIncludeAllSubtypes(SPAppSubtype subtype)
	{
		return subtype == SPAppSubtype.All;
	}

	internal static bool DoesExcludeAllSubtypes(SPAppSubtype subtype)
	{
		return subtype == SPAppSubtype.None;
	}

	internal static bool DoesIncludeSubtype(SPAppSubtype subtypeToCheck, SPAppSubtype expectedSubtype)
	{
		if (IsValidSubtype(subtypeToCheck))
		{
			return (subtypeToCheck & expectedSubtype) == expectedSubtype;
		}
		return false;
	}

	internal static List<int> ConvertSubtypeFlagToIntegers(SPAppSubtype subtype)
	{
		List<int> list = new List<int>();
		uint num = (uint)subtype;
		int num2 = 0;
		while (num != 0)
		{
			if ((num & 1) != 0)
			{
				list.Add(num2 + 1);
			}
			num >>= 1;
			num2++;
		}
		return list;
	}

	public static long ConvertAppSubTypeToFlag(AppSubType appSubType)
	{
		if (appSubType != AppSubType.None)
		{
			return 1L << (int)(appSubType - 1);
		}
		return 0L;
	}

	public static string CommaDelimitedAppSubtypeDescription(SPAppSubtype subtypeFlags)
	{
		if (subtypeFlags.Equals(SPAppSubtype.None))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string value = ",";
		List<int> list = ConvertSubtypeFlagToIntegers(subtypeFlags);
		foreach (int item in list)
		{
			if (stringBuilder.Length != 0)
			{
				stringBuilder.Append(value);
			}
			stringBuilder.Append(item);
		}
		return stringBuilder.ToString();
	}
}
